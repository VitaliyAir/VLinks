using Microsoft.EntityFrameworkCore;
using VLinks.Application.Abstractions.Data;
using VLinks.Application.Abstractions.Messaging;
using VLinks.Application.Abstractions.Services;
using VLinks.Application.Folders.Common;
using VLinks.Domain.Abstractions;

namespace VLinks.Application.Folders
{
    public sealed record GetFoldersQuery : IQuery<IReadOnlyList<FolderResponse>>;

    internal sealed class GetFoldersQueryHandler : IQueryHandler<GetFoldersQuery, IReadOnlyList<FolderResponse>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public GetFoldersQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result<IReadOnlyList<FolderResponse>>> Handle(GetFoldersQuery request, CancellationToken cancellationToken)
        {
            var folders = await _context.Folders.AsNoTracking()
                .Where(f => f.CreatedBy == _currentUser.UserId)
                .OrderBy(f => f.ParentId)
                .ThenBy(f => f.OrderIndex)
                .Select(f => new FolderResponse
                {
                    Id = f.Id,
                    Name = f.Name,
                    Icon = f.Icon,
                    ParentId = f.ParentId,
                    OrderIndex = f.OrderIndex,
                    LinkCount = f.Links.Count()
                })
                .ToListAsync(cancellationToken);

            return Result.Success<IReadOnlyList<FolderResponse>>(folders);
        }
    }
}
