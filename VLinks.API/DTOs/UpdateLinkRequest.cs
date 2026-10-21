namespace VLinks.API.DTOs
{
    public sealed class UpdateLinkRequest
    {
        public string? Title { get; init; }
        public string? Description { get; init; }
        public string[] Tags { get; init; } = Array.Empty<string>();
    }
}
