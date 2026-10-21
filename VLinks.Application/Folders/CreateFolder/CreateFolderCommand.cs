using FluentValidation;
using Microsoft.EntityFrameworkCore;
using VLinks.Application.Abstractions.Data;
using VLinks.Application.Abstractions.Messaging;
using VLinks.Application.Abstractions.Services;
using VLinks.Application.Folders.Common;
using VLinks.Domain.Abstractions;
using VLinks.Domain.Entities;
using VLinks.Domain.Errors;

namespace VLinks.Application.Folders
{
    public sealed record CreateFolderCommand(string Name, string? Icon, Guid? ParentId) : ICommand<Guid>;

    internal sealed class CreateFolderCommandValidator : AbstractValidator<CreateFolderCommand>
    {
        public CreateFolderCommandValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(FolderRules.MaxNameLength);
            RuleFor(x => x.Icon).Must(FolderRules.IsAllowedIcon).WithMessage("Неизвестная иконка папки");
        }
    }

    internal sealed class CreateFolderCommandHandler : ICommandHandler<CreateFolderCommand, Guid>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public CreateFolderCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result<Guid>> Handle(CreateFolderCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            var name = request.Name.Trim();

            if (request.ParentId is { } parentId
                && !await _context.Folders.AnyAsync(f => f.Id == parentId && f.CreatedBy == userId, cancellationToken))
            {
                return Result.Failure<Guid>(VFolderErrors.ParentNotFound);
            }

            if (await FolderRules.NameTakenAsync(_context, userId, request.ParentId, name, exceptId: null, cancellationToken))
            {
                return Result.Failure<Guid>(VFolderErrors.NameTaken);
            }

            var siblingsCount = await _context.Folders
                .CountAsync(f => f.ParentId == request.ParentId && f.CreatedBy == userId, cancellationToken);

            var now = DateTime.UtcNow;

            var folder = new VFolder
            {
                Name = name,
                Icon = request.Icon,
                ParentId = request.ParentId,
                OrderIndex = siblingsCount,
                CreatedBy = userId,
                CreatedAt = now,
                UpdatedAt = now
            };

            _context.Folders.Add(folder);
            await _context.SaveChangesAsync(cancellationToken);

            return folder.Id;
        }
    }
}
