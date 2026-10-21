using Microsoft.EntityFrameworkCore;
using VLinks.Application.Abstractions.Data;
using VLinks.Application.Abstractions.Messaging;
using VLinks.Application.Abstractions.Services;
using VLinks.Domain.Abstractions;
using VLinks.Domain.Enums;
using VLinks.Domain.Errors;

namespace VLinks.Application.Links
{
    /// <summary>Скачать метаданные страницы заново, перезаписав заголовок, описание, иконку и превью.</summary>
    public sealed record RefreshLinkMetadataCommand(Guid Id) : ICommand;

    internal sealed class RefreshLinkMetadataCommandHandler : ICommandHandler<RefreshLinkMetadataCommand>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly IMetadataQueue _metadataQueue;

        public RefreshLinkMetadataCommandHandler(
            IApplicationDbContext context,
            ICurrentUserService currentUser,
            IMetadataQueue metadataQueue)
        {
            _context = context;
            _currentUser = currentUser;
            _metadataQueue = metadataQueue;
        }

        public async Task<Result> Handle(RefreshLinkMetadataCommand request, CancellationToken cancellationToken)
        {
            var link = await _context.Links
                .FirstOrDefaultAsync(l => l.Id == request.Id && l.CreatedBy == _currentUser.UserId, cancellationToken);

            if (link is null)
            {
                return Result.Failure(VLinkErrors.NotFound(request.Id));
            }

            link.MetadataStatus = MetadataStatus.Pending;
            link.UpdatedAt = DateTime.UtcNow;
            link.UpdatedBy = _currentUser.UserId;

            await _context.SaveChangesAsync(cancellationToken);

            _metadataQueue.Enqueue(link.Id, overwrite: true);

            return Result.Success();
        }
    }
}
