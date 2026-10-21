namespace VLinks.Domain.Constants
{
    /// <summary>
    /// Разрешённые ключи иконок папок (названия иконок lucide). UI рисует тот же набор.
    /// </summary>
    public static class FolderIcons
    {
        public static readonly IReadOnlySet<string> Allowed = new HashSet<string>(StringComparer.Ordinal)
        {
            "folder", "star", "bookmark", "book-open", "code", "terminal", "globe", "newspaper",
            "video", "music", "image", "shopping-cart", "briefcase", "graduation-cap", "heart", "home",
            "wrench", "gamepad-2", "plane", "utensils", "file-text", "link", "lightbulb", "cpu"
        };
    }
}
