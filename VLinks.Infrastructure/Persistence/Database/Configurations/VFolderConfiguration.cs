using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VLinks.Domain.Entities;

namespace VLinks.Infrastructure.Persistence.Database.Configurations
{
    internal class VFolderConfiguration : IEntityTypeConfiguration<VFolder>
    {
        private const string NameLower = "NameLower";

        public void Configure(EntityTypeBuilder<VFolder> builder)
        {
            // Таблица
            builder.ToTable("VFolders");

            // Первичный ключ
            builder.HasKey(e => e.Id);

            // Поля
            builder.Property(e => e.Name).IsRequired().HasMaxLength(100);
            builder.Property(e => e.Icon).HasMaxLength(50).IsRequired(false);
            builder.Property(e => e.OrderIndex).IsRequired().HasDefaultValue(0);
            builder.Property(e => e.IsDeleted).IsRequired().HasDefaultValue(false);

            // Название в нижнем регистре (вычисляемый столбец) — для уникальности без учёта регистра
            builder.Property<string>(NameLower)
                .HasMaxLength(100)
                .HasComputedColumnSql("lower(\"Name\")", stored: true);

            // Индексы
            // NULLS NOT DISTINCT: две корневые папки (ParentId = null) с одним именем тоже конфликтуют
            builder.HasIndex(nameof(VFolder.CreatedBy), nameof(VFolder.ParentId), NameLower)
                .IsUnique()
                .HasFilter("\"IsDeleted\" = false")
                .AreNullsDistinct(false)
                .HasDatabaseName("UX_VFolders_CreatedBy_ParentId_NameLower");

            builder.HasIndex(e => e.ParentId)
                .HasDatabaseName("IX_VFolders_ParentId");

            // Иерархия папок
            builder.HasOne(e => e.Parent)
                .WithMany(e => e.Children)
                .HasForeignKey(e => e.ParentId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            // Связь с владельцем (CreatedBy)
            builder.HasOne(e => e.Owner)
                .WithMany(u => u.Folders)
                .HasForeignKey(e => e.CreatedBy)
                .OnDelete(DeleteBehavior.Cascade);

            // Фильтр для мягкого удаления
            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }
}
