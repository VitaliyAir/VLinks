namespace VLinks.Application.Folders.Common
{
    /// <summary>Плоский список: дерево UI строит по ParentId.</summary>
    public sealed class FolderResponse
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string? Icon { get; init; }
        public Guid? ParentId { get; init; }
        public int OrderIndex { get; init; }

        /// <summary>Неудалённые ссылки прямо в этой папке (включая архивные)</summary>
        public int LinkCount { get; init; }
    }
}
