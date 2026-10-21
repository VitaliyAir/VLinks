using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VLinks.Domain.Entities;

namespace VLinks.Infrastructure.Persistence.Database.Configurations
{
    internal class VShortLinkConfiguration : IEntityTypeConfiguration<VShortLink>
    {
        public void Configure(EntityTypeBuilder<VShortLink> builder)
        {
            // Таблица
            builder.ToTable("VShortLinks");

            // Первичный ключ
            builder.HasKey(e => e.Id);

            // Поля
            builder.Property(e => e.Code).IsRequired().HasMaxLength(50);
            builder.Property(e => e.IsCustomCode).IsRequired().HasDefaultValue(false);
            // Без значения по умолчанию в БД: bool со значением по умолчанию true путает EF (sentinel); true ставит инициализатор
            builder.Property(e => e.IsActive).IsRequired();
            builder.Property(e => e.ExpiresAt).IsRequired(false);
            builder.Property(e => e.IsDeleted).IsRequired().HasDefaultValue(false);

            // Индексы
            // Без фильтра по IsDeleted: код занят навсегда (сравнение в PostgreSQL с учётом регистра)
            builder.HasIndex(e => e.Code)
                .IsUnique()
                .HasDatabaseName("UX_VShortLinks_Code");

            builder.HasIndex(e => e.LinkId)
                .HasDatabaseName("IX_VShortLinks_LinkId");

            // Связь со ссылкой
            builder.HasOne(e => e.Link)
                .WithMany(l => l.ShortLinks)
                .HasForeignKey(e => e.LinkId)
                .OnDelete(DeleteBehavior.Cascade);

            // Связь с владельцем (CreatedBy)
            builder.HasOne(e => e.Owner)
                .WithMany(u => u.ShortLinks)
                .HasForeignKey(e => e.CreatedBy)
                .OnDelete(DeleteBehavior.Cascade);

            // Фильтр для мягкого удаления
            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }
}
