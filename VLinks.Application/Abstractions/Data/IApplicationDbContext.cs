using Microsoft.EntityFrameworkCore;
using VLinks.Domain.Entities;

namespace VLinks.Application.Abstractions.Data
{
    /// <summary>
    /// Абстракция над VLinksDbContext, чтобы Application не зависел от Infrastructure/EF-провайдера.
    /// </summary>
    public interface IApplicationDbContext
    {
        DbSet<VLink> Links { get; }
        DbSet<VFolder> Folders { get; }
        DbSet<VShortLink> ShortLinks { get; }
        DbSet<VClick> Clicks { get; }
        DbSet<AuditLog> AuditLogs { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
