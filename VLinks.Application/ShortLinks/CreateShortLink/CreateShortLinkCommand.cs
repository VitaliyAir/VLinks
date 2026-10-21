using FluentValidation;
using Microsoft.EntityFrameworkCore;
using VLinks.Application.Abstractions.Data;
using VLinks.Application.Abstractions.Messaging;
using VLinks.Application.Abstractions.Services;
using VLinks.Application.ShortLinks.Common;
using VLinks.Domain.Abstractions;
using VLinks.Domain.Errors;

namespace VLinks.Application.ShortLinks
{
    /// <summary>Ещё одна короткая ссылка на сохранённую ссылку (код генерируется; свои алиасы — позже).</summary>
    public sealed record CreateShortLinkCommand(Guid LinkId, DateTime? ExpiresAt) : ICommand<ShortLinkResponse>;

    internal sealed class CreateShortLinkCommandValidator : AbstractValidator<CreateShortLinkCommand>
    {
        public CreateShortLinkCommandValidator()
        {
            RuleFor(x => x.ExpiresAt)
                .Must(e => e is null || e > DateTime.UtcNow)
                .WithMessage("Срок действия должен быть в будущем");
        }
    }

    internal sealed class CreateShortLinkCommandHandler : ICommandHandler<CreateShortLinkCommand, ShortLinkResponse>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly IShortUrlBuilder _shortUrlBuilder;

        public CreateShortLinkCommandHandler(
            IApplicationDbContext context,
            ICurrentUserService currentUser,
            IShortUrlBuilder shortUrlBuilder)
        {
            _context = context;
            _currentUser = currentUser;
            _shortUrlBuilder = shortUrlBuilder;
        }

        public async Task<Result<ShortLinkResponse>> Handle(CreateShortLinkCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            if (!await _context.Links.AnyAsync(l => l.Id == request.LinkId && l.CreatedBy == userId, cancellationToken))
            {
                return Result.Failure<ShortLinkResponse>(VLinkErrors.NotFound(request.LinkId));
            }

            var created = await ShortLinkFactory.CreateAsync(
                _context, request.LinkId, userId, request.ExpiresAt?.ToUniversalTime(), cancellationToken);

            if (created.IsFailure)
            {
                return Result.Failure<ShortLinkResponse>(created.Error);
            }

            await _context.SaveChangesAsync(cancellationToken);

            var shortLink = created.Value;

            return new ShortLinkResponse
            {
                Id = shortLink.Id,
                LinkId = shortLink.LinkId,
                Code = shortLink.Code,
                ShortUrl = _shortUrlBuilder.Build(shortLink.Code),
                IsCustomCode = shortLink.IsCustomCode,
                IsActive = shortLink.IsActive,
                ExpiresAt = shortLink.ExpiresAt,
                CreatedAt = shortLink.CreatedAt
            };
        }
    }
}
