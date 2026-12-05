using System.Text.RegularExpressions;

namespace Business.Rules
{
    /// <summary>
    /// Kayıt, şifre sıfırlama ve şifre değiştirmede ortak şifre kuralı.
    /// Ön yüzdeki (Yup) kural ile aynıdır: en az 8 karakter, büyük harf, küçük harf ve rakam.
    /// </summary>
    public static class PasswordPolicy
    {
        public const int MinLength = 8;
        public const int MaxLength = 64;
        public const string Description = "Şifre en az 8 karakter olmalı; en az bir büyük harf, bir küçük harf ve bir rakam içermelidir.";

        private static readonly Regex Upper = new("[A-ZÇĞİÖŞÜ]", RegexOptions.Compiled);
        private static readonly Regex Lower = new("[a-zçğıöşü]", RegexOptions.Compiled);
        private static readonly Regex Digit = new("[0-9]", RegexOptions.Compiled);

        public static bool IsValid(string? password) =>
            !string.IsNullOrEmpty(password)
            && password.Length >= MinLength && password.Length <= MaxLength
            && Upper.IsMatch(password) && Lower.IsMatch(password) && Digit.IsMatch(password);

        public static void Ensure(string? password)
        {
            if (!IsValid(password))
                throw new Core.CrossCuttingConcerns.Exceptions.Types.BusinessException(Description);
        }

        /// <summary>E-posta adresleri küçük harfe çevrilip boşluklardan arındırılarak saklanır ve aranır.</summary>
        public static string NormalizeEmail(string? email) => (email ?? "").Trim().ToLowerInvariant();
    }
}
