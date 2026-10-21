namespace VLinks.API.DTOs
{
    public sealed class SetShortLinkExpiryRequest
    {
        public DateTime? ExpiresAt { get; init; }
    }
}
