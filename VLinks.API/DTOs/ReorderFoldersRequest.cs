namespace VLinks.API.DTOs
{
    public sealed class ReorderFoldersRequest
    {
        public Guid? ParentId { get; init; }
        public required IReadOnlyList<Guid> OrderedIds { get; init; }
    }
}
