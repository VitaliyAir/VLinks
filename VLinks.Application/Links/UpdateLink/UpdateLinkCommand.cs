using FluentValidation;
using Microsoft.EntityFrameworkCore;
using VLinks.Application.Abstractions.Data;
using VLinks.Application.Abstractions.Messaging;
using VLinks.Application.Abstractions.Services;
using VLinks.Application.Common;
using VLinks.Domain.Abstractions;
using VLinks.Domain.Errors;

namespace VLinks.Application.Links
{
    public sealed record UpdateLinkCommand(Guid Id, string? Title, string? Description, string[] Tags) : ICommand;

    internal sealed class UpdateLinkCommandValidator : AbstractValidator<UpdateLinkCommand>
    {
        public UpdateLinkCommandValidator()
        {
            RuleFor(x => x.Title).MaximumLength(500);
            RuleFor(x => x.Description).MaximumLength(4000);
            RuleFor(x => x.Tags).NotNull().Must(t => t.Length <= TagNormalizer.MaxTags);
            RuleForEach(x => x.Tags).MaximumLength(TagNormalizer.MaxTagLength);
        }
    }

    internal sealed class UpdateLinkCommandHandler : ICommandHandler<UpdateLinkCommand>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public UpdateLinkCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result> Handle(UpdateLinkCommand request, CancellationToken cancellationToken)
        {
            var link = await _context.Links
                .FirstOrDefaultAsync(l => l.Id == request.Id && l.CreatedBy == _currentUser.UserId, cancellationToken);

            if (link is null)
            {
                return Result.Failure(VLinkErrors.NotFound(request.Id));
            }

            link.Title = string.IsNullOrWhiteSpace(request.Title) ? null : request.Title.Trim();
            link.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
            link.Tags = TagNormalizer.Normalize(request.Tags);
            link.UpdatedAt = DateTime.UtcNow;
            link.UpdatedBy = _currentUser.UserId;

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
