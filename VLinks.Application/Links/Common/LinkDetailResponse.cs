using VLinks.Application.ShortLinks.Common;
using VLinks.Domain.Enums;

namespace VLinks.Application.Links.Common
{
    public sealed class LinkDetailResponse
    {
        public Guid Id { get; init; }
        public string Url { get; init; } = string.Empty;
        public string Domain { get; init; } = string.Empty;
        public string? Title { get; init; }
        public string? Description { get; init; }
        public string? FaviconUrl { get; init; }
        public string? PreviewImageUrl { get; init; }
        public string? SelectedText { get; init; }
        public string[] Tags { get; init; } = Array.Empty<string>();
        public bool IsFavorite { get; init; }
        public bool IsArchived { get; init; }
        public Guid? FolderId { get; init; }
        public LinkSource Source { get; init; }
        public MetadataStatus MetadataStatus { get; init; }
        public DateTime CreatedAt { get; init; }
        public DateTime UpdatedAt { get; init; }

        /// <summary>Все переходы (короткие ссылки + открытия), без ботов</summary>
        public int ClickCount { get; init; }
        public DateTime? LastClickedAt { get; init; }

        public IReadOnlyList<ShortLinkResponse> ShortLinks { get; init; } = Array.Empty<ShortLinkResponse>();
    }
}
