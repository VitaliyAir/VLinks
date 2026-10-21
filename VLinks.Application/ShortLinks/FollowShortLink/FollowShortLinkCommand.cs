using System.Net;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using VLinks.Application.Abstractions.Data;
using VLinks.Application.Abstractions.Messaging;
using VLinks.Application.Abstractions.Services;
using VLinks.Domain.Abstractions;
using VLinks.Domain.Enums;
using VLinks.Domain.Errors;

namespace VLinks.Application.ShortLinks
{
    /// <summary>
    /// Публичный переход по коду: возвращает адрес для редиректа и ставит клик в очередь.
    /// Удалённая/выключенная/истёкшая короткая ссылка или удалённая VLink — CodeNotFound.
    /// </summary>
    public sealed record FollowShortLinkCommand(
        string Code,
        IPAddress? IpAddress,
        string? UserAgent,
        string? Referer) : ICommand<string>;

    internal sealed class FollowShortLinkCommandValidator : AbstractValidator<FollowShortLinkCommand>
    {
        public FollowShortLinkCommandValidator()
        {
            RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        }
    }

    internal sealed class FollowShortLinkCommandHandler : ICommandHandler<FollowShortLinkCommand, string>
    {
        private const int MaxUserAgentLength = 512;
        private const int MaxRefererLength = 2048;

        private readonly IApplicationDbContext _context;
        private readonly IClickQueue _clickQueue;

        public FollowShortLinkCommandHandler(IApplicationDbContext context, IClickQueue clickQueue)
        {
            _context = context;
            _clickQueue = clickQueue;
        }

        public async Task<Result<string>> Handle(FollowShortLinkCommand request, CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;

            // Фильтр IsDeleted у VLink действует и через навигацию: удалённая ссылка не найдётся.
            var target = await _context.ShortLinks.AsNoTracking()
                .Where(s => s.Code == request.Code && s.IsActive && (s.ExpiresAt == null || s.ExpiresAt > now))
                .Select(s => new { s.Id, s.LinkId, s.Link.Url })
                .FirstOrDefaultAsync(cancellationToken);

            if (target is null)
            {
                return Result.Failure<string>(VShortLinkErrors.CodeNotFound);
            }

            _clickQueue.Enqueue(new ClickRecord(
                target.LinkId,
                target.Id,
                ClickSource.ShortLink,
                now,
                VisitorUserId: null,
                request.IpAddress,
                Truncate(request.Referer, MaxRefererLength),
                Truncate(request.UserAgent, MaxUserAgentLength)));

            return target.Url;
        }

        private static string? Truncate(string? value, int maxLength) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Length <= maxLength ? value : value[..maxLength];
    }
}
