using Microsoft.EntityFrameworkCore;
using VLinks.Application.Abstractions.Data;
using VLinks.Application.Abstractions.Messaging;
using VLinks.Application.Abstractions.Services;
using VLinks.Domain.Abstractions;
using VLinks.Domain.Errors;

namespace VLinks.Application.Links
{
    /// <summary>Перенос ссылки в папку (null — без папки).</summary>
    public sealed record MoveLinkCommand(Guid Id, Guid? FolderId) : ICommand;

    internal sealed class MoveLinkCommandHandler : ICommandHandler<MoveLinkCommand>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public MoveLinkCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result> Handle(MoveLinkCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            var link = await _context.Links
                .FirstOrDefaultAsync(l => l.Id == request.Id && l.CreatedBy == userId, cancellationToken);

            if (link is null)
            {
                return Result.Failure(VLinkErrors.NotFound(request.Id));
            }

            if (request.FolderId is { } folderId
                && !await _context.Folders.AnyAsync(f => f.Id == folderId && f.CreatedBy == userId, cancellationToken))
            {
                return Result.Failure(VLinkErrors.FolderNotFound);
            }

            link.FolderId = request.FolderId;
            link.UpdatedAt = DateTime.UtcNow;
            link.UpdatedBy = userId;

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
