namespace VLinks.Application.Common
{
    /// <summary>Теги хранятся в нижнем регистре, без пробелов по краям и без повторов.</summary>
    public static class TagNormalizer
    {
        public const int MaxTags = 20;
        public const int MaxTagLength = 50;

        public static string[] Normalize(IEnumerable<string>? tags) =>
            tags is null
                ? Array.Empty<string>()
                : tags
                    .Where(t => !string.IsNullOrWhiteSpace(t))
                    .Select(t => t.Trim().ToLowerInvariant())
                    .Distinct()
                    .ToArray();
    }
}
