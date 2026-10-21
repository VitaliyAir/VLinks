using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Text.Json;
using VLinks.Application.Abstractions.Data;
using VLinks.Application.Abstractions.Services;
using VLinks.Domain.Entities;
using VLinks.Infrastructure.Persistence.Database.Configurations;

namespace VLinks.Infrastructure.Persistence.Database
{
    public class VLinksDbContext : DbContext, IApplicationDbContext
    {
        public DbSet<AuditLog> AuditLogs { get; set; } = default!;
        public DbSet<VLink> Links { get; set; } = default!;
        public DbSet<VFolder> Folders { get; set; } = default!;
        public DbSet<VShortLink> ShortLinks { get; set; } = default!;
        public DbSet<VClick> Clicks { get; set; } = default!;


        private readonly ICurrentUserService _currentUser;


        public VLinksDbContext(
            DbContextOptions<VLinksDbContext> options,
            ICurrentUserService currentUser)
        : base(options)
        {
            _currentUser = currentUser;
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new AuditLogConfiguration());
            modelBuilder.ApplyConfiguration(new VUserConfiguration());
            modelBuilder.ApplyConfiguration(new VLinkConfiguration());
            modelBuilder.ApplyConfiguration(new VFolderConfiguration());
            modelBuilder.ApplyConfiguration(new VShortLinkConfiguration());
            modelBuilder.ApplyConfiguration(new VClickConfiguration());
        }

        /// <summary>
        /// Явная реализация IApplicationDbContext.SaveChangesAsync — делегирует в SaveChangesWithAuditAsync,
        /// чтобы вызовы через абстракцию (из Application) писали AuditLog. Фоновые сервисы (метаданные, клики)
        /// вызывают обычный DbContext.SaveChangesAsync без аудита: вне HTTP-запроса нет текущего пользователя.
        /// </summary>
        Task<int> IApplicationDbContext.SaveChangesAsync(CancellationToken cancellationToken)
            => SaveChangesWithAuditAsync(cancellationToken);

        /// <summary>
        /// Сохраняет изменения с записью аудита.
        /// </summary>
        public async Task<int> SaveChangesWithAuditAsync(
            CancellationToken cancellationToken = default)
        {
            var addedEntries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added)
                .ToList();

            var modifiedEntries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Modified)
                .ToList();

            var deletedEntries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Deleted)
                .ToList();

            if (addedEntries.Any() || modifiedEntries.Any() || deletedEntries.Any())
            {
                var auditLogs = new List<AuditLog>();
                auditLogs.AddRange(BuildAuditLogs(EntityState.Added, addedEntries));
                auditLogs.AddRange(BuildAuditLogs(EntityState.Modified, modifiedEntries));
                auditLogs.AddRange(BuildAuditLogs(EntityState.Deleted, deletedEntries));

                if (auditLogs.Any())
                {
                    AuditLogs.AddRange(auditLogs);
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }

        /// <summary>
        /// Строит список логов для записей с определённым состоянием.
        /// </summary>
        private List<AuditLog> BuildAuditLogs(
            EntityState state,
            List<EntityEntry> auditEntries)
        {
            var logs = new List<AuditLog>();
            foreach (var entry in auditEntries)
            {
                // Пропускаем аудит для системных сущностей: сам AuditLog и клики (только добавление, пишутся в фоне)
                if (entry.Entity is AuditLog or VClick) continue;

                var log = new AuditLog
                {
                    EntityType = entry.Entity.GetType().Name,
                    EntityId = GetEntityId(entry),
                    Action = state.ToString(),
                    UserId = _currentUser.UserId,
                    Timestamp = DateTime.UtcNow,
                    ChangesJson = GetChangesJson(entry, state)
                };

                logs.Add(log);
            }
            return logs;
        }

        /// <summary>
        /// Извлекает первичный ключ сущности в виде строки.
        /// </summary>
        private static string GetEntityId(EntityEntry entry)
        {
            var key = entry.Metadata.FindPrimaryKey();
            if (key == null) return string.Empty;

            // Берём значения ключевых свойств из OriginalValues (для Modified/Deleted) или CurrentValues (для Added)
            var values = entry.State == EntityState.Added
                ? entry.CurrentValues
                : entry.OriginalValues;

            var keyParts = key.Properties
                .Select(p => values[p]?.ToString() ?? string.Empty)
                .Where(s => !string.IsNullOrEmpty(s))
                .ToList();

            return keyParts.Count == 1 ? keyParts[0] : string.Join("-", keyParts);
        }

        /// <summary>
        /// Возвращает JSON-строку с изменениями (для Added – полная сериализация, для Modified – только изменённые поля).
        /// </summary>
        private static string GetChangesJson(EntityEntry entry, EntityState state)
        {
            if (state == EntityState.Added)
            {
                var props = entry.CurrentValues.Properties
                    .Where(p => !p.IsPrimaryKey() && !p.IsForeignKey()) // исключаем ключи и внешние ключи (они уже есть в EntityId)
                    .ToDictionary(p => p.Name, p => entry.CurrentValues[p]);
                return JsonSerializer.Serialize(props);
            }

            if (state == EntityState.Deleted)
            {
                // Для удаления логируем только ключ и факт удаления
                return JsonSerializer.Serialize(new { DeletedAt = DateTime.UtcNow });
            }

            // Для Modified – только изменённые свойства
            var changes = new Dictionary<string, object>();
            foreach (var property in entry.OriginalValues.Properties)
            {
                var original = entry.OriginalValues[property];
                var current = entry.CurrentValues[property];
                if (!Equals(original, current))
                {
                    changes[property.Name] = new { Old = original, New = current };
                }
            }
            return changes.Any() ? JsonSerializer.Serialize(changes) : "{}";
        }
    }
}
