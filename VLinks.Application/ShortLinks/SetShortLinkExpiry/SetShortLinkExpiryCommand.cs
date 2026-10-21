using Microsoft.EntityFrameworkCore;
using VLinks.Application.Abstractions.Data;
using VLinks.Application.Abstractions.Messaging;
using VLinks.Application.Abstractions.Services;
using VLinks.Domain.Abstractions;
using VLinks.Domain.Errors;

namespace VLinks.Application.ShortLinks
{
    /// <summary>Новый срок действия (null — бессрочно; дата в прошлом просто закрывает ссылку).</summary>
    public sealed record SetShortLinkExpiryCommand(Guid Id, DateTime? ExpiresAt) : ICommand;

    internal sealed class SetShortLinkExpiryCommandHandler : ICommandHandler<SetShortLinkExpiryCommand>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public SetShortLinkExpiryCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result> Handle(SetShortLinkExpiryCommand request, CancellationToken cancellationToken)
        {
            var shortLink = await _context.ShortLinks
                .FirstOrDefaultAsync(s => s.Id == request.Id && s.CreatedBy == _currentUser.UserId, cancellationToken);

            if (shortLink is null)
            {
                return Result.Failure(VShortLinkErrors.NotFound(request.Id));
            }

            shortLink.ExpiresAt = request.ExpiresAt?.ToUniversalTime();
            shortLink.UpdatedAt = DateTime.UtcNow;
            shortLink.UpdatedBy = _currentUser.UserId;

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
