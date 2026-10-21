using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VLinks.Domain.Entities;

namespace VLinks.Infrastructure.Persistence.Database.Configurations
{
    internal class VClickConfiguration : IEntityTypeConfiguration<VClick>
    {
        public void Configure(EntityTypeBuilder<VClick> builder)
        {
            // Таблица; ShortLinkId заполнен тогда и только тогда, когда Source = ShortLink (0)
            builder.ToTable("VClicks", t => t.HasCheckConstraint(
                "CK_VClicks_ShortLinkId_Source",
                "(\"ShortLinkId\" IS NOT NULL) = (\"Source\" = 0)"));

            // Первичный ключ
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).UseIdentityByDefaultColumn();

            // Поля
            builder.Property(e => e.Source).IsRequired();
            builder.Property(e => e.ClickedAt).IsRequired();
            builder.Property(e => e.IpAddress).HasColumnType("inet").IsRequired(false);
            builder.Property(e => e.Referer).HasMaxLength(2048).IsRequired(false);
            builder.Property(e => e.UserAgent).HasMaxLength(512).IsRequired(false);
            builder.Property(e => e.Browser).HasMaxLength(100).IsRequired(false);
            builder.Property(e => e.Os).HasMaxLength(100).IsRequired(false);
            builder.Property(e => e.DeviceType).IsRequired();
            builder.Property(e => e.CountryCode).HasMaxLength(2).IsRequired(false);

            // Индексы
            builder.HasIndex(e => new { e.LinkId, e.ClickedAt })
                .HasDatabaseName("IX_VClicks_LinkId_ClickedAt");

            builder.HasIndex(e => new { e.ShortLinkId, e.ClickedAt })
                .HasDatabaseName("IX_VClicks_ShortLinkId_ClickedAt");

            // Клики удаляются только вместе с физически удалённой ссылкой
            builder.HasOne(e => e.Link)
                .WithMany()
                .HasForeignKey(e => e.LinkId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.ShortLink)
                .WithMany(s => s.Clicks)
                .HasForeignKey(e => e.ShortLinkId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired(false);
        }
    }
}
