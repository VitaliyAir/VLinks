using FluentValidation;
using Microsoft.EntityFrameworkCore;
using VLinks.Application.Abstractions.Data;
using VLinks.Application.Abstractions.Messaging;
using VLinks.Application.Abstractions.Services;
using VLinks.Application.Clicks.Common;
using VLinks.Application.Common;
using VLinks.Domain.Abstractions;
using VLinks.Domain.Enums;
using VLinks.Domain.Errors;

namespace VLinks.Application.Clicks
{
    public sealed record GetLinkClicksQuery(
        Guid LinkId,
        bool IncludeBots = false,
        int Page = 1,
        int PageSize = 50) : IQuery<PagedResult<ClickResponse>>;

    internal sealed class GetLinkClicksQueryValidator : AbstractValidator<GetLinkClicksQuery>
    {
        public GetLinkClicksQueryValidator()
        {
            RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
            RuleFor(x => x.PageSize).InclusiveBetween(1, 200);
        }
    }

    internal sealed class GetLinkClicksQueryHandler : IQueryHandler<GetLinkClicksQuery, PagedResult<ClickResponse>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public GetLinkClicksQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result<PagedResult<ClickResponse>>> Handle(GetLinkClicksQuery request, CancellationToken cancellationToken)
        {
            if (!await _context.Links.AnyAsync(l => l.Id == request.LinkId && l.CreatedBy == _currentUser.UserId, cancellationToken))
            {
                return Result.Failure<PagedResult<ClickResponse>>(VLinkErrors.NotFound(request.LinkId));
            }

            var query = _context.Clicks.AsNoTracking().Where(c => c.LinkId == request.LinkId);

            if (!request.IncludeBots)
            {
                query = query.Where(c => c.DeviceType != DeviceType.Bot);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var rows = await query
                .OrderByDescending(c => c.ClickedAt)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(c => new
                {
                    c.Id,
                    c.Source,
                    c.ShortLinkId,
                    ShortCode = c.ShortLink == null ? null : c.ShortLink.Code,
                    c.ClickedAt,
                    c.IpAddress,
                    c.Referer,
                    c.Browser,
                    c.Os,
                    c.DeviceType,
                    c.CountryCode
                })
                .ToListAsync(cancellationToken);

            return new PagedResult<ClickResponse>
            {
                Items = rows.Select(r => new ClickResponse
                {
                    Id = r.Id,
                    Source = r.Source,
                    ShortLinkId = r.ShortLinkId,
                    ShortCode = r.ShortCode,
                    ClickedAt = r.ClickedAt,
                    IpAddress = r.IpAddress?.ToString(),
                    Referer = r.Referer,
                    Browser = r.Browser,
                    Os = r.Os,
                    DeviceType = r.DeviceType,
                    CountryCode = r.CountryCode
                }).ToList(),
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
