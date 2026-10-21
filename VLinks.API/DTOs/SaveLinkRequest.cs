using VLinks.Domain.Enums;

namespace VLinks.API.DTOs
{
    public sealed class SaveLinkRequest
    {
        public required string Url { get; init; }
        public string? Title { get; init; }
        public string? Description { get; init; }
        public string? FaviconUrl { get; init; }
        public string? PreviewImageUrl { get; init; }
        public string? SelectedText { get; init; }
        public string[]? Tags { get; init; }
        public Guid? FolderId { get; init; }
        public LinkSource Source { get; init; } = LinkSource.Manual;
        public bool CreateShortLink { get; init; }
    }
}
