using System;
using System.Collections.Generic;

namespace TurkishWordKit
{
    /// <summary>Turkish letter counts and tile-based checks independent of dictionary membership.</summary>
    public static class WordGames
    {
        /// <summary>Counts Turkish letters after NFC, using lowercase keys and skipping all other characters.</summary>
        /// <exception cref="ArgumentNullException">The input is null.</exception>
        public static IReadOnlyDictionary<char, int> CountLetters(string text)
        {
            var counts = new Dictionary<char, int>();
            foreach (char character in TurkishText.Normalize(text))
            {
                int index = TurkishAlphabet.IndexOf(character);
                if (index < 0)
                    continue;

                char key = TurkishAlphabet.Lowercase[index];
                counts.TryGetValue(key, out int count);
                counts[key] = count + 1;
            }

            return counts;
        }

        /// <summary>Checks whether both words use exactly the same letters, including repeats, in any order.</summary>
        /// <remarks>Ignores Turkish case. Identical words qualify. Null, empty or non-alphabet inputs return false.</remarks>
        public static bool AreAnagrams(string? first, string? second) =>
            Matches(first, second, requireAll: true);

        /// <summary>Checks whether the available letters can spell the word, using each tile at most once.</summary>
        /// <remarks>Ignores Turkish case. Extra letters are allowed. Null, empty or non-alphabet inputs return false.</remarks>
        public static bool CanBuildWord(string? word, string? availableLetters) =>
            Matches(word, availableLetters, requireAll: false);

        private static bool Matches(string? word, string? available, bool requireAll)
        {
            if (string.IsNullOrEmpty(word) || string.IsNullOrEmpty(available))
                return false;

            string target = TurkishText.Normalize(word!);
            string tiles = TurkishText.Normalize(available!);
            if (target.Length > tiles.Length || (requireAll && target.Length != tiles.Length))
                return false;

            // Each alphabet letter occupies a single UTF-16 code unit after NFC.
            var counts = new int[TurkishAlphabet.Lowercase.Length];
            foreach (char tile in tiles)
            {
                int index = TurkishAlphabet.IndexOf(tile);
                if (index < 0)
                    return false;

                counts[index]++;
            }

            foreach (char letter in target)
            {
                int index = TurkishAlphabet.IndexOf(letter);
                if (index < 0 || --counts[index] < 0)
                    return false;
            }

            return true;
        }
    }
}
