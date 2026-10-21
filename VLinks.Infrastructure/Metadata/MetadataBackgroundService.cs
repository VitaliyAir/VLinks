using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using VLinks.Domain.Enums;
using VLinks.Infrastructure.Persistence.Database;

namespace VLinks.Infrastructure.Metadata
{
    /// <summary>
    /// Фоновое скачивание метаданных страниц по одной ссылке за раз. При старте заново ставит в очередь
    /// ссылки в статусе Pending (очередь в памяти теряется при перезапуске).
    /// </summary>
    internal sealed class MetadataBackgroundService(
        MetadataQueue queue,
        IServiceScopeFactory scopeFactory,
        IDbContextFactory<VLinksDbContext> contextFactory,
        ILogger<MetadataBackgroundService> logger) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await RequeuePendingAsync(stoppingToken);

            await foreach (var request in queue.Reader.ReadAllAsync(stoppingToken))
            {
                try
                {
                    await ProcessAsync(request, stoppingToken);
                }
                catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
                {
                    logger.LogError(ex, "Metadata processing failed for link {LinkId}", request.LinkId);
                }
            }
        }

        private async Task RequeuePendingAsync(CancellationToken cancellationToken)
        {
            await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);

            var pendingIds = await db.Links
                .Where(l => l.MetadataStatus == MetadataStatus.Pending)
                .Select(l => l.Id)
                .ToListAsync(cancellationToken);

            foreach (var id in pendingIds)
            {
                queue.Enqueue(id);
            }
        }

        private async Task ProcessAsync(MetadataRequest request, CancellationToken cancellationToken)
        {
            await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);

            var link = await db.Links.FirstOrDefaultAsync(l => l.Id == request.LinkId, cancellationToken);
            if (link is null)
            {
                return;
            }

            using var scope = scopeFactory.CreateScope();
            var fetcher = scope.ServiceProvider.GetRequiredService<PageMetadataFetcher>();

            try
            {
                var metadata = await fetcher.FetchAsync(new Uri(link.Url), cancellationToken);

                link.Title = Pick(link.Title, metadata.Title, 500, request.Overwrite);
                link.Description = Pick(link.Description, metadata.Description, 4000, request.Overwrite);
                link.FaviconUrl = Pick(link.FaviconUrl, metadata.FaviconUrl, 2048, request.Overwrite);
                link.PreviewImageUrl = Pick(link.PreviewImageUrl, metadata.PreviewImageUrl, 2048, request.Overwrite);
                link.MetadataStatus = MetadataStatus.Fetched;
            }
            catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
            {
                logger.LogInformation(ex, "Could not fetch metadata for link {LinkId} ({Url})", link.Id, link.Url);
                link.MetadataStatus = MetadataStatus.Failed;
            }

            link.UpdatedAt = DateTime.UtcNow;

            // Базовый SaveChangesAsync (без аудита): в фоне нет текущего пользователя.
            await db.SaveChangesAsync(cancellationToken);
        }

        private static string? Pick(string? current, string? fetched, int maxLength, bool overwrite)
        {
            if (fetched is not null && fetched.Length > maxLength)
            {
                fetched = fetched[..maxLength];
            }

            return overwrite
                ? fetched ?? current
                : string.IsNullOrWhiteSpace(current) ? fetched : current;
        }
    }
}
