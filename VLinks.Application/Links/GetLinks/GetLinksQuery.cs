using FluentValidation;
using Microsoft.EntityFrameworkCore;
using VLinks.Application.Abstractions.Data;
using VLinks.Application.Abstractions.Messaging;
using VLinks.Application.Abstractions.Services;
using VLinks.Application.Common;
using VLinks.Application.Links.Common;
using VLinks.Domain.Abstractions;

namespace VLinks.Application.Links
{
    public sealed record GetLinksQuery(
        Guid? FolderId,
        string? Tag,
        string? Domain,
        string? Search,
        bool? IsFavorite,
        bool WithoutFolder = false,
        bool IsArchived = false,
        int Page = 1,
        int PageSize = 20) : IQuery<PagedResult<LinkListItemResponse>>;

    internal sealed class GetLinksQueryValidator : AbstractValidator<GetLinksQuery>
    {
        public GetLinksQueryValidator()
        {
            RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
            RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        }
    }

    internal sealed class GetLinksQueryHandler : IQueryHandler<GetLinksQuery, PagedResult<LinkListItemResponse>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public GetLinksQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result<PagedResult<LinkListItemResponse>>> Handle(
            GetLinksQuery request,
            CancellationToken cancellationToken)
        {
            var query = _context.Links.AsNoTracking()
                .Where(l => l.CreatedBy == _currentUser.UserId && l.IsArchived == request.IsArchived);

            // "Без папки" важнее FolderId: ссылки, не разложенные по папкам.
            if (request.WithoutFolder)
            {
                query = query.Where(l => l.FolderId == null);
            }
            else if (request.FolderId.HasValue)
            {
                query = query.Where(l => l.FolderId == request.FolderId);
            }

            if (request.IsFavorite.HasValue)
            {
                query = query.Where(l => l.IsFavorite == request.IsFavorite);
            }

            if (!string.IsNullOrWhiteSpace(request.Tag))
            {
                var tag = request.Tag.Trim().ToLowerInvariant();
                query = query.Where(l => l.Tags.Contains(tag));
            }

            if (!string.IsNullOrWhiteSpace(request.Domain))
            {
                var domain = request.Domain.Trim().ToLowerInvariant();
                query = query.Where(l => l.Domain == domain);
            }

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var pattern = request.Search.Trim().ToLower();
                query = query.Where(l =>
                    l.Url.ToLower().Contains(pattern) ||
                    (l.Title != null && l.Title.ToLower().Contains(pattern)) ||
                    (l.Description != null && l.Description.ToLower().Contains(pattern)));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(l => l.CreatedAt)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(l => new LinkListItemResponse
                {
                    Id = l.Id,
                    Url = l.Url,
                    Domain = l.Domain,
                    Title = l.Title,
                    Description = l.Description,
                    FaviconUrl = l.FaviconUrl,
                    PreviewImageUrl = l.PreviewImageUrl,
                    Tags = l.Tags,
                    IsFavorite = l.IsFavorite,
                    IsArchived = l.IsArchived,
                    FolderId = l.FolderId,
                    MetadataStatus = l.MetadataStatus,
                    CreatedAt = l.CreatedAt
                })
                .ToListAsync(cancellationToken);

            return new PagedResult<LinkListItemResponse>
            {
                Items = items,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
