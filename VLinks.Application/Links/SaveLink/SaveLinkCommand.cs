using FluentValidation;
using Microsoft.EntityFrameworkCore;
using VLinks.Application.Abstractions.Data;
using VLinks.Application.Abstractions.Messaging;
using VLinks.Application.Abstractions.Services;
using VLinks.Application.Common;
using VLinks.Application.Links.Common;
using VLinks.Application.ShortLinks.Common;
using VLinks.Domain.Abstractions;
using VLinks.Domain.Entities;
using VLinks.Domain.Enums;
using VLinks.Domain.Errors;

namespace VLinks.Application.Links
{
    public sealed record SaveLinkCommand(
        string Url,
        string? Title,
        string? Description,
        string? FaviconUrl,
        string? PreviewImageUrl,
        string? SelectedText,
        string[]? Tags,
        Guid? FolderId,
        LinkSource Source,
        bool CreateShortLink) : ICommand<SaveLinkResponse>;

    internal sealed class SaveLinkCommandValidator : AbstractValidator<SaveLinkCommand>
    {
        public SaveLinkCommandValidator()
        {
            RuleFor(x => x.Url)
                .NotEmpty()
                .MaximumLength(2048)
                .Must(url => UrlNormalizer.TryNormalize(url, out _))
                .WithMessage(VLinkErrors.InvalidUrl.Description);
            RuleFor(x => x.Title).MaximumLength(500);
            RuleFor(x => x.Description).MaximumLength(4000);
            RuleFor(x => x.FaviconUrl).MaximumLength(2048);
            RuleFor(x => x.PreviewImageUrl).MaximumLength(2048);
            RuleFor(x => x.SelectedText).MaximumLength(4000);
            RuleFor(x => x.Tags).Must(t => t is null || t.Length <= TagNormalizer.MaxTags);
            RuleForEach(x => x.Tags).MaximumLength(TagNormalizer.MaxTagLength);
            RuleFor(x => x.Source).IsInEnum();
        }
    }

    internal sealed class SaveLinkCommandHandler : ICommandHandler<SaveLinkCommand, SaveLinkResponse>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly IMetadataQueue _metadataQueue;
        private readonly IShortUrlBuilder _shortUrlBuilder;

        public SaveLinkCommandHandler(
            IApplicationDbContext context,
            ICurrentUserService currentUser,
            IMetadataQueue metadataQueue,
            IShortUrlBuilder shortUrlBuilder)
        {
            _context = context;
            _currentUser = currentUser;
            _metadataQueue = metadataQueue;
            _shortUrlBuilder = shortUrlBuilder;
        }

        public async Task<Result<SaveLinkResponse>> Handle(SaveLinkCommand request, CancellationToken cancellationToken)
        {
            if (!UrlNormalizer.TryNormalize(request.Url, out var url))
            {
                return Result.Failure<SaveLinkResponse>(VLinkErrors.InvalidUrl);
            }

            var userId = _currentUser.UserId;

            if (request.FolderId is { } folderId
                && !await _context.Folders.AnyAsync(f => f.Id == folderId && f.CreatedBy == userId, cancellationToken))
            {
                return Result.Failure<SaveLinkResponse>(VLinkErrors.FolderNotFound);
            }

            var now = DateTime.UtcNow;

            var link = await _context.Links
                .FirstOrDefaultAsync(l => l.CreatedBy == userId && l.NormalizedUrl == url.Normalized, cancellationToken);

            var isNew = link is null;

            if (link is null)
            {
                link = new VLink
                {
                    Url = url.Url,
                    NormalizedUrl = url.Normalized,
                    Domain = url.Domain,
                    Source = request.Source,
                    CreatedBy = userId,
                    CreatedAt = now
                };

                _context.Links.Add(link);
            }
            else
            {
                link.UpdatedBy = userId;
            }

            // Повторное сохранение: присланные поля перезаписывают старые, пустые — не трогают, теги объединяются.
            link.Title = Clean(request.Title) ?? link.Title;
            link.Description = Clean(request.Description) ?? link.Description;
            link.FaviconUrl = Clean(request.FaviconUrl) ?? link.FaviconUrl;
            link.PreviewImageUrl = Clean(request.PreviewImageUrl) ?? link.PreviewImageUrl;
            link.SelectedText = Clean(request.SelectedText) ?? link.SelectedText;

            if (request.Tags is not null)
            {
                link.Tags = TagNormalizer.Normalize(link.Tags.Concat(request.Tags));
            }

            if (request.FolderId is not null)
            {
                link.FolderId = request.FolderId;
            }

            link.IsArchived = false;
            link.UpdatedAt = now;

            // Нет заголовка или иконки — сервер скачает страницу сам. Заполняются только пустые поля,
            // поэтому название, введённое пользователем, сохраняется.
            var needsMetadata = string.IsNullOrWhiteSpace(link.Title) || string.IsNullOrWhiteSpace(link.FaviconUrl);
            if (needsMetadata)
            {
                link.MetadataStatus = MetadataStatus.Pending;
            }
            else if (isNew)
            {
                link.MetadataStatus = MetadataStatus.Skipped;
            }

            VShortLink? shortLink = null;
            if (request.CreateShortLink)
            {
                var existing = isNew
                    ? null
                    : await _context.ShortLinks.FirstOrDefaultAsync(
                        s => s.LinkId == link.Id && s.IsActive && (s.ExpiresAt == null || s.ExpiresAt > now),
                        cancellationToken);

                if (existing is not null)
                {
                    shortLink = existing;
                }
                else
                {
                    var created = await ShortLinkFactory.CreateAsync(_context, link.Id, userId, expiresAt: null, cancellationToken);
                    if (created.IsFailure)
                    {
                        return Result.Failure<SaveLinkResponse>(created.Error);
                    }

                    shortLink = created.Value;
                }
            }

            await _context.SaveChangesAsync(cancellationToken);

            if (needsMetadata)
            {
                _metadataQueue.Enqueue(link.Id);
            }

            return new SaveLinkResponse
            {
                Id = link.Id,
                IsNew = isNew,
                ShortCode = shortLink?.Code,
                ShortUrl = shortLink is null ? null : _shortUrlBuilder.Build(shortLink.Code)
            };
        }

        private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
