using VLinks.Domain.Enums;

namespace VLinks.Application.Links.Common
{
    public sealed class LinkListItemResponse
    {
        public Guid Id { get; init; }
        public string Url { get; init; } = string.Empty;
        public string Domain { get; init; } = string.Empty;
        public string? Title { get; init; }
        public string? Description { get; init; }
        public string? FaviconUrl { get; init; }
        public string? PreviewImageUrl { get; init; }
        public string[] Tags { get; init; } = Array.Empty<string>();
        public bool IsFavorite { get; init; }
        public bool IsArchived { get; init; }
        public Guid? FolderId { get; init; }
        public MetadataStatus MetadataStatus { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}
