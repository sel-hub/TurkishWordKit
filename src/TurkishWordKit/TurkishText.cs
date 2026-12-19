using System;
using System.Globalization;
using System.Text;

namespace TurkishWordKit
{
    /// <summary>Unicode text operations using Turkish casing rules regardless of the current culture.</summary>
    public static class TurkishText
    {
        internal static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("tr-TR");

        /// <summary>Returns the canonical composed form (NFC) without trimming or changing case.</summary>
        /// <exception cref="ArgumentNullException">The input is null.</exception>
        /// <exception cref="ArgumentException">The input contains invalid UTF-16.</exception>
        public static string Normalize(string text)
        {
            if (text == null)
                throw new ArgumentNullException(nameof(text));

            return text.Normalize(NormalizationForm.FormC);
        }

        /// <summary>Returns Turkish uppercase in NFC, mapping i to İ and ı to I.</summary>
        /// <exception cref="ArgumentNullException">The input is null.</exception>
        public static string ToUpper(string text) => Normalize(text).ToUpper(Culture).Normalize();

        /// <summary>Returns Turkish lowercase in NFC, mapping İ to i and I to ı.</summary>
        /// <exception cref="ArgumentNullException">The input is null.</exception>
        public static string ToLower(string text) => Normalize(text).ToLower(Culture).Normalize();

        /// <summary>Compares NFC Turkish lowercase forms exactly, including spaces. Two nulls are equal.</summary>
        public static bool EqualsIgnoreCase(string? left, string? right)
        {
            if (left == null || right == null)
                return left == right;

            return string.Equals(ToLower(left), ToLower(right), StringComparison.Ordinal);
        }

        /// <summary>Counts Unicode text elements after NFC, including spaces and punctuation.</summary>
        /// <remarks>Grapheme boundaries follow the host runtime's <see cref="StringInfo"/> implementation.</remarks>
        /// <exception cref="ArgumentNullException">The input is null.</exception>
        public static int WordLength(string word)
        {
            if (word == null)
                throw new ArgumentNullException(nameof(word));

            return new StringInfo(Normalize(word)).LengthInTextElements;
        }

        /// <summary>Maps Turkish letters and â, î, û to ASCII, preserving case and other NFC characters.</summary>
        /// <remarks>Other scripts and emoji can remain in the output.</remarks>
        /// <exception cref="ArgumentNullException">The input is null.</exception>
        public static string ToAscii(string text)
        {
            var result = new StringBuilder(Normalize(text));
            for (int i = 0; i < result.Length; i++)
            {
                result[i] = result[i] switch
                {
                    'Ç' => 'C', 'ç' => 'c',
                    'Ğ' => 'G', 'ğ' => 'g',
                    'İ' => 'I', 'ı' => 'i',
                    'Ö' => 'O', 'ö' => 'o',
                    'Ş' => 'S', 'ş' => 's',
                    'Ü' => 'U', 'ü' => 'u',
                    'Â' => 'A', 'â' => 'a',
                    'Î' => 'I', 'î' => 'i',
                    'Û' => 'U', 'û' => 'u',
                    _ => result[i]
                };
            }

            return result.ToString();
        }
    }
}
