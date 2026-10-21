using Microsoft.EntityFrameworkCore;
using VLinks.Application.Abstractions.Data;
using VLinks.Domain.Constants;

namespace VLinks.Application.Folders.Common
{
    internal static class FolderRules
    {
        public const int MaxNameLength = 100;

        public static bool IsAllowedIcon(string? icon) => icon is null || FolderIcons.Allowed.Contains(icon);

        /// <summary>Есть ли у родителя другая папка с таким же названием (без учёта регистра).</summary>
        public static Task<bool> NameTakenAsync(
            IApplicationDbContext context, Guid userId, Guid? parentId, string name, Guid? exceptId, CancellationToken cancellationToken)
        {
            var lowered = name.ToLower();

            return context.Folders.AnyAsync(f =>
                f.CreatedBy == userId
                && f.ParentId == parentId
                && f.Name.ToLower() == lowered
                && (exceptId == null || f.Id != exceptId), cancellationToken);
        }

        /// <summary>Сама папка и все вложенные (неудалённые), обход по уровням.</summary>
        public static async Task<List<Guid>> CollectSubtreeIdsAsync(
            IApplicationDbContext context, Guid rootId, Guid userId, CancellationToken cancellationToken)
        {
            var result = new List<Guid> { rootId };
            var frontier = new List<Guid> { rootId };

            while (frontier.Count > 0)
            {
                var children = await context.Folders
                    .Where(f => f.ParentId != null && frontier.Contains(f.ParentId.Value) && f.CreatedBy == userId)
                    .Select(f => f.Id)
                    .ToListAsync(cancellationToken);

                result.AddRange(children);
                frontier = children;
            }

            return result;
        }
    }
}
