using System;
using System.Collections.Generic;
using System.Linq;

namespace TurkishWordKit
{
    /// <summary>Collection operations that preserve the original spelling of returned words.</summary>
    public static class TurkishWords
    {
        private static readonly StringComparer TurkishOrder =
            StringComparer.Create(TurkishText.Culture, ignoreCase: true);

        /// <summary>Returns a stable, case-insensitive Turkish sort of the NFC keys without modifying the source.</summary>
        /// <exception cref="ArgumentNullException">The sequence or one of its entries is null.</exception>
        public static string[] Sort(IEnumerable<string> words)
        {
            if (words == null)
                throw new ArgumentNullException(nameof(words));

            // OrderBy can skip its key selector for a single item. Validate every word first.
            return words.Select(word => (Word: word, Key: TurkishText.Normalize(word)))
                .OrderBy(item => item.Key, TurkishOrder)
                .Select(item => item.Word)
                .ToArray();
        }

        /// <summary>Returns the first occurrence of each word in input order using Turkish lowercase NFC keys.</summary>
        /// <exception cref="ArgumentNullException">The sequence or one of its entries is null.</exception>
        public static string[] Distinct(IEnumerable<string> words)
        {
            if (words == null)
                throw new ArgumentNullException(nameof(words));

            var seen = new HashSet<string>(StringComparer.Ordinal);
            var result = new List<string>();
            foreach (string word in words)
            {
                if (seen.Add(TurkishText.ToLower(word)))
                    result.Add(word);
            }

            return result.ToArray();
        }
    }
}
