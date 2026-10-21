using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VLinks.Domain.Entities;

namespace VLinks.Infrastructure.Persistence.Database.Configurations
{
    internal class VUserConfiguration : IEntityTypeConfiguration<VUser>
    {
        public void Configure(EntityTypeBuilder<VUser> builder)
        {
            // Таблица
            builder.ToTable("VUsers");

            // Первичный ключ
            builder.HasKey(e => e.UserId);
        }
    }
}
