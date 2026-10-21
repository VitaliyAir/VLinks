using System.Security.Cryptography;

namespace VLinks.Application.Common
{
    /// <summary>Сгенерированный код короткой ссылки: 7 символов base62 с учётом регистра (≈3.5·10¹² вариантов).</summary>
    public static class ShortCode
    {
        public const int Length = 7;
        public const int MaxAttempts = 5;

        private const string Alphabet = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";

        public static string Generate() => new(RandomNumberGenerator.GetItems<char>(Alphabet, Length));
    }
}
