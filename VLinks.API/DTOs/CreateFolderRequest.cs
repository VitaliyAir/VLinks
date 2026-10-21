namespace VLinks.API.DTOs
{
    public sealed class CreateFolderRequest
    {
        public required string Name { get; init; }
        public string? Icon { get; init; }
        public Guid? ParentId { get; init; }
    }
}
