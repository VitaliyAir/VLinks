using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using VLinks.Application.Abstractions.Services;
using VLinks.Domain.Entities;
using VLinks.Infrastructure.Persistence.Database;

namespace VLinks.Infrastructure.Clicks
{
    /// <summary>Пишет клики из очереди пачками до 100 штук.</summary>
    internal sealed class ClickWriterService(
        ClickQueue queue,
        UserAgentClassifier classifier,
        IDbContextFactory<VLinksDbContext> contextFactory,
        ILogger<ClickWriterService> logger) : BackgroundService
    {
        private const int BatchSize = 100;

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (await queue.Reader.WaitToReadAsync(stoppingToken))
            {
                var batch = new List<VClick>(BatchSize);
                while (batch.Count < BatchSize && queue.Reader.TryRead(out var record))
                {
                    batch.Add(ToEntity(record));
                }

                try
                {
                    await using var db = await contextFactory.CreateDbContextAsync(stoppingToken);
                    db.Clicks.AddRange(batch);

                    // Базовый SaveChangesAsync (без аудита).
                    await db.SaveChangesAsync(stoppingToken);
                }
                catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
                {
                    logger.LogError(ex, "Failed to write {Count} clicks", batch.Count);
                }
            }
        }

        private VClick ToEntity(ClickRecord record)
        {
            var (browser, os, deviceType) = classifier.Classify(record.UserAgent);

            return new VClick
            {
                LinkId = record.LinkId,
                ShortLinkId = record.ShortLinkId,
                Source = record.Source,
                ClickedAt = record.ClickedAt,
                VisitorUserId = record.VisitorUserId,
                IpAddress = record.IpAddress,
                Referer = record.Referer,
                UserAgent = record.UserAgent,
                Browser = browser,
                Os = os,
                DeviceType = deviceType
            };
        }
    }
}
