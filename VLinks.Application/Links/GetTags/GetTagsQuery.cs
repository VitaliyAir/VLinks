using Microsoft.EntityFrameworkCore;
using VLinks.Application.Abstractions.Data;
using VLinks.Application.Abstractions.Messaging;
using VLinks.Application.Abstractions.Services;
using VLinks.Application.Links.Common;
using VLinks.Domain.Abstractions;

namespace VLinks.Application.Links
{
    /// <summary>Теги владельца с числом ссылок (неудалённые, включая архивные), по убыванию числа.</summary>
    public sealed record GetTagsQuery : IQuery<IReadOnlyList<TagCountResponse>>;

    internal sealed class GetTagsQueryHandler : IQueryHandler<GetTagsQuery, IReadOnlyList<TagCountResponse>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public GetTagsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result<IReadOnlyList<TagCountResponse>>> Handle(GetTagsQuery request, CancellationToken cancellationToken)
        {
            // text[] разворачивается через unnest
            var tags = await _context.Links.AsNoTracking()
                .Where(l => l.CreatedBy == _currentUser.UserId)
                .SelectMany(l => l.Tags)
                .GroupBy(tag => tag)
                .Select(g => new TagCountResponse { Tag = g.Key, Count = g.Count() })
                .OrderByDescending(t => t.Count)
                .ThenBy(t => t.Tag)
                .ToListAsync(cancellationToken);

            return Result.Success<IReadOnlyList<TagCountResponse>>(tags);
        }
    }
}
