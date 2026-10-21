using Microsoft.EntityFrameworkCore;
using VLinks.Application.Abstractions.Data;
using VLinks.Application.Abstractions.Messaging;
using VLinks.Application.Abstractions.Services;
using VLinks.Domain.Abstractions;
using VLinks.Domain.Errors;

namespace VLinks.Application.Links
{
    /// <summary>Мягкое удаление ссылки вместе с её короткими ссылками; клики остаются.</summary>
    public sealed record DeleteLinkCommand(Guid Id) : ICommand;

    internal sealed class DeleteLinkCommandHandler : ICommandHandler<DeleteLinkCommand>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public DeleteLinkCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result> Handle(DeleteLinkCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            var link = await _context.Links
                .Include(l => l.ShortLinks)
                .FirstOrDefaultAsync(l => l.Id == request.Id && l.CreatedBy == userId, cancellationToken);

            if (link is null)
            {
                return Result.Failure(VLinkErrors.NotFound(request.Id));
            }

            var now = DateTime.UtcNow;

            link.IsDeleted = true;
            link.UpdatedAt = now;
            link.UpdatedBy = userId;

            foreach (var shortLink in link.ShortLinks)
            {
                shortLink.IsDeleted = true;
                shortLink.UpdatedAt = now;
                shortLink.UpdatedBy = userId;
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
