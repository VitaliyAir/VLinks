using Microsoft.EntityFrameworkCore;
using VLinks.Application.Abstractions.Data;
using VLinks.Application.Abstractions.Messaging;
using VLinks.Application.Abstractions.Services;
using VLinks.Application.Folders.Common;
using VLinks.Domain.Abstractions;
using VLinks.Domain.Errors;

namespace VLinks.Application.Folders
{
    /// <summary>
    /// Мягкое удаление папки вместе с пустыми вложенными папками. Запрещено, если в папке или ниже есть
    /// неудалённая ссылка (архивные тоже считаются).
    /// </summary>
    public sealed record DeleteFolderCommand(Guid Id) : ICommand;

    internal sealed class DeleteFolderCommandHandler : ICommandHandler<DeleteFolderCommand>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public DeleteFolderCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result> Handle(DeleteFolderCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            if (!await _context.Folders.AnyAsync(f => f.Id == request.Id && f.CreatedBy == userId, cancellationToken))
            {
                return Result.Failure(VFolderErrors.NotFound(request.Id));
            }

            var folderIds = await FolderRules.CollectSubtreeIdsAsync(_context, request.Id, userId, cancellationToken);

            var hasLinks = await _context.Links
                .AnyAsync(l => l.FolderId != null && folderIds.Contains(l.FolderId.Value), cancellationToken);

            if (hasLinks)
            {
                return Result.Failure(VFolderErrors.NotEmpty);
            }

            var now = DateTime.UtcNow;

            var folders = await _context.Folders
                .Where(f => folderIds.Contains(f.Id))
                .ToListAsync(cancellationToken);

            foreach (var folder in folders)
            {
                folder.IsDeleted = true;
                folder.UpdatedAt = now;
                folder.UpdatedBy = userId;
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
