namespace VLinks.Application.ShortLinks.Common
{
    public sealed class ShortLinkResponse
    {
        public Guid Id { get; init; }
        public Guid LinkId { get; init; }
        public string Code { get; init; } = string.Empty;
        public string ShortUrl { get; init; } = string.Empty;
        public bool IsCustomCode { get; init; }
        public bool IsActive { get; init; }
        public DateTime? ExpiresAt { get; init; }
        public DateTime CreatedAt { get; init; }

        /// <summary>Переходы без ботов</summary>
        public int ClickCount { get; init; }
        public DateTime? LastClickedAt { get; init; }
    }
}
