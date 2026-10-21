using Microsoft.EntityFrameworkCore;
using VLinks.Application.Abstractions.Data;
using VLinks.Application.Abstractions.Messaging;
using VLinks.Application.Abstractions.Services;
using VLinks.Domain.Abstractions;
using VLinks.Domain.Errors;

namespace VLinks.Application.ShortLinks
{
    /// <summary>Мягкое удаление; код остаётся занятым навсегда.</summary>
    public sealed record DeleteShortLinkCommand(Guid Id) : ICommand;

    internal sealed class DeleteShortLinkCommandHandler : ICommandHandler<DeleteShortLinkCommand>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public DeleteShortLinkCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result> Handle(DeleteShortLinkCommand request, CancellationToken cancellationToken)
        {
            var shortLink = await _context.ShortLinks
                .FirstOrDefaultAsync(s => s.Id == request.Id && s.CreatedBy == _currentUser.UserId, cancellationToken);

            if (shortLink is null)
            {
                return Result.Failure(VShortLinkErrors.NotFound(request.Id));
            }

            shortLink.IsDeleted = true;
            shortLink.UpdatedAt = DateTime.UtcNow;
            shortLink.UpdatedBy = _currentUser.UserId;

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
