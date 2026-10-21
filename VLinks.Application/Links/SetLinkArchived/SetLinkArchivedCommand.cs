using Microsoft.EntityFrameworkCore;
using VLinks.Application.Abstractions.Data;
using VLinks.Application.Abstractions.Messaging;
using VLinks.Application.Abstractions.Services;
using VLinks.Domain.Abstractions;
using VLinks.Domain.Errors;

namespace VLinks.Application.Links
{
    public sealed record SetLinkArchivedCommand(Guid Id, bool IsArchived) : ICommand;

    internal sealed class SetLinkArchivedCommandHandler : ICommandHandler<SetLinkArchivedCommand>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public SetLinkArchivedCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result> Handle(SetLinkArchivedCommand request, CancellationToken cancellationToken)
        {
            var link = await _context.Links
                .FirstOrDefaultAsync(l => l.Id == request.Id && l.CreatedBy == _currentUser.UserId, cancellationToken);

            if (link is null)
            {
                return Result.Failure(VLinkErrors.NotFound(request.Id));
            }

            link.IsArchived = request.IsArchived;
            link.UpdatedAt = DateTime.UtcNow;
            link.UpdatedBy = _currentUser.UserId;

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
