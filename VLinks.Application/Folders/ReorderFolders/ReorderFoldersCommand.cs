using Microsoft.EntityFrameworkCore;
using VLinks.Application.Abstractions.Data;
using VLinks.Application.Abstractions.Messaging;
using VLinks.Application.Abstractions.Services;
using VLinks.Domain.Abstractions;
using VLinks.Domain.Errors;

namespace VLinks.Application.Folders
{
    /// <summary>Новый порядок папок одного родителя (null — корневые); список должен содержать ровно эти папки.</summary>
    public sealed record ReorderFoldersCommand(Guid? ParentId, IReadOnlyList<Guid> OrderedIds) : ICommand;

    internal sealed class ReorderFoldersCommandHandler : ICommandHandler<ReorderFoldersCommand>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public ReorderFoldersCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result> Handle(ReorderFoldersCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            var folders = await _context.Folders
                .Where(f => f.ParentId == request.ParentId && f.CreatedBy == userId)
                .ToListAsync(cancellationToken);

            if (folders.Count != request.OrderedIds.Count
                || !folders.Select(f => f.Id).ToHashSet().SetEquals(request.OrderedIds))
            {
                return Result.Failure(VFolderErrors.ReorderMismatch);
            }

            var now = DateTime.UtcNow;
            var byId = folders.ToDictionary(f => f.Id);

            for (var i = 0; i < request.OrderedIds.Count; i++)
            {
                var folder = byId[request.OrderedIds[i]];
                if (folder.OrderIndex != i)
                {
                    folder.OrderIndex = i;
                    folder.UpdatedAt = now;
                    folder.UpdatedBy = userId;
                }
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
