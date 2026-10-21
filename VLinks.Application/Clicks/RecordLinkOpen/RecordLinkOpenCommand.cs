using FluentValidation;
using Microsoft.EntityFrameworkCore;
using VLinks.Application.Abstractions.Data;
using VLinks.Application.Abstractions.Messaging;
using VLinks.Application.Abstractions.Services;
using VLinks.Domain.Abstractions;
using VLinks.Domain.Enums;
using VLinks.Domain.Errors;

namespace VLinks.Application.Clicks
{
    /// <summary>Владелец открыл сохранённую ссылку из приложения или расширения (без IP и Referer).</summary>
    public sealed record RecordLinkOpenCommand(Guid LinkId, ClickSource Source, string? UserAgent) : ICommand;

    internal sealed class RecordLinkOpenCommandValidator : AbstractValidator<RecordLinkOpenCommand>
    {
        public RecordLinkOpenCommandValidator()
        {
            RuleFor(x => x.Source)
                .Must(s => s is ClickSource.App or ClickSource.Extension)
                .WithMessage("Источник открытия: App или Extension");
        }
    }

    internal sealed class RecordLinkOpenCommandHandler : ICommandHandler<RecordLinkOpenCommand>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly IClickQueue _clickQueue;

        public RecordLinkOpenCommandHandler(
            IApplicationDbContext context,
            ICurrentUserService currentUser,
            IClickQueue clickQueue)
        {
            _context = context;
            _currentUser = currentUser;
            _clickQueue = clickQueue;
        }

        public async Task<Result> Handle(RecordLinkOpenCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            if (!await _context.Links.AnyAsync(l => l.Id == request.LinkId && l.CreatedBy == userId, cancellationToken))
            {
                return Result.Failure(VLinkErrors.NotFound(request.LinkId));
            }

            var userAgent = string.IsNullOrWhiteSpace(request.UserAgent) ? null
                : request.UserAgent.Length <= 512 ? request.UserAgent : request.UserAgent[..512];

            _clickQueue.Enqueue(new ClickRecord(
                request.LinkId,
                ShortLinkId: null,
                request.Source,
                DateTime.UtcNow,
                userId,
                IpAddress: null,
                Referer: null,
                userAgent));

            return Result.Success();
        }
    }
}
