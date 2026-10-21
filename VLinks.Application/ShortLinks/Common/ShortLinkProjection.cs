using Microsoft.EntityFrameworkCore;
using VLinks.Application.Abstractions.Data;
using VLinks.Application.Abstractions.Services;
using VLinks.Domain.Enums;

namespace VLinks.Application.ShortLinks.Common
{
    internal static class ShortLinkProjection
    {
        /// <summary>Короткие ссылки (неудалённые) с числом переходов без ботов.</summary>
        public static async Task<IReadOnlyList<ShortLinkResponse>> ForLinkAsync(
            IApplicationDbContext context, Guid linkId, IShortUrlBuilder shortUrlBuilder, CancellationToken cancellationToken)
        {
            var rows = await context.ShortLinks.AsNoTracking()
                .Where(s => s.LinkId == linkId)
                .OrderBy(s => s.CreatedAt)
                .Select(s => new
                {
                    s.Id,
                    s.LinkId,
                    s.Code,
                    s.IsCustomCode,
                    s.IsActive,
                    s.ExpiresAt,
                    s.CreatedAt,
                    ClickCount = s.Clicks.Count(c => c.DeviceType != DeviceType.Bot),
                    LastClickedAt = s.Clicks.Where(c => c.DeviceType != DeviceType.Bot).Max(c => (DateTime?)c.ClickedAt)
                })
                .ToListAsync(cancellationToken);

            return rows.Select(r => new ShortLinkResponse
            {
                Id = r.Id,
                LinkId = r.LinkId,
                Code = r.Code,
                ShortUrl = shortUrlBuilder.Build(r.Code),
                IsCustomCode = r.IsCustomCode,
                IsActive = r.IsActive,
                ExpiresAt = r.ExpiresAt,
                CreatedAt = r.CreatedAt,
                ClickCount = r.ClickCount,
                LastClickedAt = r.LastClickedAt
            }).ToList();
        }
    }
}
