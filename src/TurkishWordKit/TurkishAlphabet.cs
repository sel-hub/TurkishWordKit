namespace TurkishWordKit
{
    /// <summary>The 29 letters of the modern Turkish alphabet, in dictionary order.</summary>
    public static class TurkishAlphabet
    {
        /// <summary>Lowercase letters, with dotless ı before dotted i.</summary>
        public const string Lowercase = "abcçdefgğhıijklmnoöprsştuüvyz";

        /// <summary>Uppercase letters in the same order as <see cref="Lowercase"/>.</summary>
        public const string Uppercase = "ABCÇDEFGĞHIİJKLMNOÖPRSŞTUÜVYZ";

        /// <summary>Tests membership in the alphabet in either case.</summary>
        public static bool IsLetter(char character) => IndexOf(character) >= 0;

        /// <summary>Returns true for nonempty NFC text made entirely of Turkish letters in either case.</summary>
        /// <remarks>Null returns false. This check does not consult a dictionary.</remarks>
        public static bool ContainsOnlyLetters(string? text)
        {
            if (string.IsNullOrEmpty(text))
                return false;

            foreach (char character in TurkishText.Normalize(text!))
            {
                if (!IsLetter(character))
                    return false;
            }

            return true;
        }

        internal static int IndexOf(char letter)
        {
            int index = Lowercase.IndexOf(letter);
            return index >= 0 ? index : Uppercase.IndexOf(letter);
        }
    }
}
