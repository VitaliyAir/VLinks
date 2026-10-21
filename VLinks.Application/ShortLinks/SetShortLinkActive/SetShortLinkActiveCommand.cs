using Microsoft.EntityFrameworkCore;
using VLinks.Application.Abstractions.Data;
using VLinks.Application.Abstractions.Messaging;
using VLinks.Application.Abstractions.Services;
using VLinks.Domain.Abstractions;
using VLinks.Domain.Errors;

namespace VLinks.Application.ShortLinks
{
    public sealed record SetShortLinkActiveCommand(Guid Id, bool IsActive) : ICommand;

    internal sealed class SetShortLinkActiveCommandHandler : ICommandHandler<SetShortLinkActiveCommand>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public SetShortLinkActiveCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result> Handle(SetShortLinkActiveCommand request, CancellationToken cancellationToken)
        {
            var shortLink = await _context.ShortLinks
                .FirstOrDefaultAsync(s => s.Id == request.Id && s.CreatedBy == _currentUser.UserId, cancellationToken);

            if (shortLink is null)
            {
                return Result.Failure(VShortLinkErrors.NotFound(request.Id));
            }

            shortLink.IsActive = request.IsActive;
            shortLink.UpdatedAt = DateTime.UtcNow;
            shortLink.UpdatedBy = _currentUser.UserId;

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
