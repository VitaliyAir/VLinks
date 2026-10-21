using Microsoft.EntityFrameworkCore;
using VLinks.Application.Abstractions.Data;
using VLinks.Application.Common;
using VLinks.Domain.Abstractions;
using VLinks.Domain.Entities;
using VLinks.Domain.Errors;

namespace VLinks.Application.ShortLinks.Common
{
    internal static class ShortLinkFactory
    {
        /// <summary>
        /// Новая короткая ссылка со сгенерированным кодом (добавляется в контекст, сохраняет вызывающий).
        /// Проверка уникальности идёт по всем строкам, включая удалённые: коды не переиспользуются.
        /// </summary>
        public static async Task<Result<VShortLink>> CreateAsync(
            IApplicationDbContext context, Guid linkId, Guid userId, DateTime? expiresAt, CancellationToken cancellationToken)
        {
            for (var attempt = 0; attempt < ShortCode.MaxAttempts; attempt++)
            {
                var code = ShortCode.Generate();

                var taken = await context.ShortLinks
                    .IgnoreQueryFilters()
                    .AnyAsync(s => s.Code == code, cancellationToken);

                if (taken)
                {
                    continue;
                }

                var now = DateTime.UtcNow;
                var shortLink = new VShortLink
                {
                    Code = code,
                    LinkId = linkId,
                    ExpiresAt = expiresAt,
                    CreatedBy = userId,
                    CreatedAt = now,
                    UpdatedAt = now
                };

                context.ShortLinks.Add(shortLink);
                return shortLink;
            }

            return Result.Failure<VShortLink>(VShortLinkErrors.CodeGenerationFailed);
        }
    }
}
