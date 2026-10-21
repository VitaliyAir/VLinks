using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VLinks.Domain.Entities;

namespace VLinks.Infrastructure.Persistence.Database.Configurations
{
    internal class VLinkConfiguration : IEntityTypeConfiguration<VLink>
    {
        public void Configure(EntityTypeBuilder<VLink> builder)
        {
            // Таблица
            builder.ToTable("VLinks");

            // Первичный ключ
            builder.HasKey(e => e.Id);

            // Поля
            builder.Property(e => e.Url).IsRequired().HasMaxLength(2048);
            builder.Property(e => e.NormalizedUrl).IsRequired().HasMaxLength(2048);
            builder.Property(e => e.Domain).IsRequired().HasMaxLength(255);
            builder.Property(e => e.Title).HasMaxLength(500).IsRequired(false);
            builder.Property(e => e.Description).HasMaxLength(4000).IsRequired(false);
            builder.Property(e => e.FaviconUrl).HasMaxLength(2048).IsRequired(false);
            builder.Property(e => e.PreviewImageUrl).HasMaxLength(2048).IsRequired(false);
            builder.Property(e => e.SelectedText).HasMaxLength(4000).IsRequired(false);

            // Теги — массив PostgreSQL: фильтр по тегу = ANY(...), GIN-индекс
            builder.Property(e => e.Tags)
                .HasColumnType("text[]")
                .HasDefaultValueSql("'{}'::text[]")
                .IsRequired();

            builder.Property(e => e.IsFavorite).IsRequired().HasDefaultValue(false);
            builder.Property(e => e.IsArchived).IsRequired().HasDefaultValue(false);
            builder.Property(e => e.IsDeleted).IsRequired().HasDefaultValue(false);
            builder.Property(e => e.Source).IsRequired();
            builder.Property(e => e.MetadataStatus).IsRequired();

            // Индексы
            // Один и тот же адрес у владельца — одна неудалённая ссылка
            builder.HasIndex(e => new { e.CreatedBy, e.NormalizedUrl })
                .IsUnique()
                .HasFilter("\"IsDeleted\" = false")
                .HasDatabaseName("UX_VLinks_CreatedBy_NormalizedUrl");

            builder.HasIndex(e => new { e.CreatedBy, e.CreatedAt })
                .HasDatabaseName("IX_VLinks_CreatedBy_CreatedAt");

            builder.HasIndex(e => new { e.CreatedBy, e.FolderId })
                .HasDatabaseName("IX_VLinks_CreatedBy_FolderId");

            builder.HasIndex(e => new { e.CreatedBy, e.Domain })
                .HasDatabaseName("IX_VLinks_CreatedBy_Domain");

            builder.HasIndex(e => e.Tags)
                .HasMethod("gin")
                .HasDatabaseName("IX_VLinks_Tags");

            // Связь с владельцем (CreatedBy)
            builder.HasOne(e => e.Owner)
                .WithMany(u => u.Links)
                .HasForeignKey(e => e.CreatedBy)
                .OnDelete(DeleteBehavior.Cascade);

            // Связь с папкой: папки удаляются только мягко, физическое удаление с ссылками запрещено
            builder.HasOne(e => e.Folder)
                .WithMany(f => f.Links)
                .HasForeignKey(e => e.FolderId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            // Фильтр для мягкого удаления
            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }
}
