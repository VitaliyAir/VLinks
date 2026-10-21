using FluentValidation;
using Microsoft.EntityFrameworkCore;
using VLinks.Application.Abstractions.Data;
using VLinks.Application.Abstractions.Messaging;
using VLinks.Application.Abstractions.Services;
using VLinks.Application.Folders.Common;
using VLinks.Domain.Abstractions;
using VLinks.Domain.Errors;

namespace VLinks.Application.Folders
{
    public sealed record UpdateFolderCommand(Guid Id, string Name, string? Icon) : ICommand;

    internal sealed class UpdateFolderCommandValidator : AbstractValidator<UpdateFolderCommand>
    {
        public UpdateFolderCommandValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(FolderRules.MaxNameLength);
            RuleFor(x => x.Icon).Must(FolderRules.IsAllowedIcon).WithMessage("Неизвестная иконка папки");
        }
    }

    internal sealed class UpdateFolderCommandHandler : ICommandHandler<UpdateFolderCommand>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public UpdateFolderCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result> Handle(UpdateFolderCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            var folder = await _context.Folders
                .FirstOrDefaultAsync(f => f.Id == request.Id && f.CreatedBy == userId, cancellationToken);

            if (folder is null)
            {
                return Result.Failure(VFolderErrors.NotFound(request.Id));
            }

            var name = request.Name.Trim();

            if (await FolderRules.NameTakenAsync(_context, userId, folder.ParentId, name, folder.Id, cancellationToken))
            {
                return Result.Failure(VFolderErrors.NameTaken);
            }

            folder.Name = name;
            folder.Icon = request.Icon;
            folder.UpdatedAt = DateTime.UtcNow;
            folder.UpdatedBy = userId;

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
