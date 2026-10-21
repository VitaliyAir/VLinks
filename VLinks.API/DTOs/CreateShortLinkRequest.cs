namespace VLinks.API.DTOs
{
    public sealed class CreateShortLinkRequest
    {
        public Guid LinkId { get; init; }
        public DateTime? ExpiresAt { get; init; }
    }
}
