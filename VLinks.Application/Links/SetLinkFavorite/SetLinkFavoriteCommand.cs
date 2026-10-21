using Microsoft.EntityFrameworkCore;
using VLinks.Application.Abstractions.Data;
using VLinks.Application.Abstractions.Messaging;
using VLinks.Application.Abstractions.Services;
using VLinks.Domain.Abstractions;
using VLinks.Domain.Errors;

namespace VLinks.Application.Links
{
    public sealed record SetLinkFavoriteCommand(Guid Id, bool IsFavorite) : ICommand;

    internal sealed class SetLinkFavoriteCommandHandler : ICommandHandler<SetLinkFavoriteCommand>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public SetLinkFavoriteCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result> Handle(SetLinkFavoriteCommand request, CancellationToken cancellationToken)
        {
            var link = await _context.Links
                .FirstOrDefaultAsync(l => l.Id == request.Id && l.CreatedBy == _currentUser.UserId, cancellationToken);

            if (link is null)
            {
                return Result.Failure(VLinkErrors.NotFound(request.Id));
            }

            link.IsFavorite = request.IsFavorite;
            link.UpdatedAt = DateTime.UtcNow;
            link.UpdatedBy = _currentUser.UserId;

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
