using Microsoft.EntityFrameworkCore;
using VLinks.Application.Abstractions.Data;
using VLinks.Application.Abstractions.Messaging;
using VLinks.Application.Abstractions.Services;
using VLinks.Application.Links.Common;
using VLinks.Application.ShortLinks.Common;
using VLinks.Domain.Abstractions;
using VLinks.Domain.Enums;
using VLinks.Domain.Errors;

namespace VLinks.Application.Links
{
    public sealed record GetLinkByIdQuery(Guid Id) : IQuery<LinkDetailResponse>;

    internal sealed class GetLinkByIdQueryHandler : IQueryHandler<GetLinkByIdQuery, LinkDetailResponse>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly IShortUrlBuilder _shortUrlBuilder;

        public GetLinkByIdQueryHandler(
            IApplicationDbContext context,
            ICurrentUserService currentUser,
            IShortUrlBuilder shortUrlBuilder)
        {
            _context = context;
            _currentUser = currentUser;
            _shortUrlBuilder = shortUrlBuilder;
        }

        public async Task<Result<LinkDetailResponse>> Handle(GetLinkByIdQuery request, CancellationToken cancellationToken)
        {
            var link = await _context.Links.AsNoTracking()
                .FirstOrDefaultAsync(l => l.Id == request.Id && l.CreatedBy == _currentUser.UserId, cancellationToken);

            if (link is null)
            {
                return Result.Failure<LinkDetailResponse>(VLinkErrors.NotFound(request.Id));
            }

            var humanClicks = _context.Clicks.AsNoTracking()
                .Where(c => c.LinkId == link.Id && c.DeviceType != DeviceType.Bot);

            var clickCount = await humanClicks.CountAsync(cancellationToken);
            var lastClickedAt = await humanClicks.MaxAsync(c => (DateTime?)c.ClickedAt, cancellationToken);

            var shortLinks = await ShortLinkProjection.ForLinkAsync(_context, link.Id, _shortUrlBuilder, cancellationToken);

            return new LinkDetailResponse
            {
                Id = link.Id,
                Url = link.Url,
                Domain = link.Domain,
                Title = link.Title,
                Description = link.Description,
                FaviconUrl = link.FaviconUrl,
                PreviewImageUrl = link.PreviewImageUrl,
                SelectedText = link.SelectedText,
                Tags = link.Tags,
                IsFavorite = link.IsFavorite,
                IsArchived = link.IsArchived,
                FolderId = link.FolderId,
                Source = link.Source,
                MetadataStatus = link.MetadataStatus,
                CreatedAt = link.CreatedAt,
                UpdatedAt = link.UpdatedAt,
                ClickCount = clickCount,
                LastClickedAt = lastClickedAt,
                ShortLinks = shortLinks
            };
        }
    }
}
