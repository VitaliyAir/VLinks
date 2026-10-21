using Microsoft.EntityFrameworkCore;
using VLinks.Application.Abstractions.Data;
using VLinks.Application.Abstractions.Messaging;
using VLinks.Application.Abstractions.Services;
using VLinks.Application.Folders.Common;
using VLinks.Domain.Abstractions;
using VLinks.Domain.Errors;

namespace VLinks.Application.Folders
{
    /// <summary>Перенос папки к другому родителю (null — в корень), в конец списка.</summary>
    public sealed record MoveFolderCommand(Guid Id, Guid? NewParentId) : ICommand;

    internal sealed class MoveFolderCommandHandler : ICommandHandler<MoveFolderCommand>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public MoveFolderCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result> Handle(MoveFolderCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            var folder = await _context.Folders
                .FirstOrDefaultAsync(f => f.Id == request.Id && f.CreatedBy == userId, cancellationToken);

            if (folder is null)
            {
                return Result.Failure(VFolderErrors.NotFound(request.Id));
            }

            if (request.NewParentId == folder.Id)
            {
                return Result.Failure(VFolderErrors.ParentIsSelf);
            }

            if (request.NewParentId is { } newParentId)
            {
                if (!await _context.Folders.AnyAsync(f => f.Id == newParentId && f.CreatedBy == userId, cancellationToken))
                {
                    return Result.Failure(VFolderErrors.ParentNotFound);
                }

                // Новый родитель не может лежать внутри переносимой папки.
                var subtree = await FolderRules.CollectSubtreeIdsAsync(_context, folder.Id, userId, cancellationToken);
                if (subtree.Contains(newParentId))
                {
                    return Result.Failure(VFolderErrors.CircularReference);
                }
            }

            if (await FolderRules.NameTakenAsync(_context, userId, request.NewParentId, folder.Name, folder.Id, cancellationToken))
            {
                return Result.Failure(VFolderErrors.NameTaken);
            }

            folder.OrderIndex = await _context.Folders
                .CountAsync(f => f.ParentId == request.NewParentId && f.CreatedBy == userId, cancellationToken);
            folder.ParentId = request.NewParentId;
            folder.UpdatedAt = DateTime.UtcNow;
            folder.UpdatedBy = userId;

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
