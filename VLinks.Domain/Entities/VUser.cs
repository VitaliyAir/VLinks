namespace VLinks.Domain.Entities
{
    /// <summary>
    /// Пользователь (строка создаётся при первом запросе, UserId = sub из Keycloak)
    /// </summary>
    public class VUser
    {
        /// <summary>
        /// Идентификатор
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Ник пользователя
        /// </summary>
        public string UserName { get; set; } = string.Empty;

        public virtual ICollection<VLink> Links { get; set; } = new List<VLink>();
        public virtual ICollection<VFolder> Folders { get; set; } = new List<VFolder>();
        public virtual ICollection<VShortLink> ShortLinks { get; set; } = new List<VShortLink>();
        public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
    }
}
