namespace VLinks.API.DTOs
{
    public sealed class UpdateFolderRequest
    {
        public required string Name { get; init; }
        public string? Icon { get; init; }
    }
}
