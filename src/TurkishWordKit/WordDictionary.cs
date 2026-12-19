using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace TurkishWordKit
{
    /// <summary>A read-only, in-memory index of caller-provided words. No built-in list is used.</summary>
    public sealed class WordDictionary
    {
        private readonly HashSet<string> entries = new HashSet<string>(StringComparer.Ordinal);

        /// <summary>Loads the sequence once, trimming entries and skipping blanks and Turkish case duplicates.</summary>
        /// <remarks>Entries may include characters outside the Turkish alphabet.</remarks>
        /// <exception cref="ArgumentNullException">The sequence or one of its entries is null.</exception>
        public WordDictionary(IEnumerable<string> words)
        {
            if (words == null)
                throw new ArgumentNullException(nameof(words));

            foreach (string word in words)
            {
                if (word == null)
                    throw new ArgumentNullException(nameof(words), "A dictionary entry cannot be null.");

                string trimmed = word.Trim();
                if (trimmed.Length > 0)
                    entries.Add(TurkishText.ToLower(trimmed));
            }
        }

        /// <summary>Gets the number of unique, nonblank entries.</summary>
        public int Count => entries.Count;

        /// <summary>Loads a UTF-8 file with optional BOM and one entry per line. File errors propagate to the caller.</summary>
        /// <exception cref="ArgumentNullException">The path is null.</exception>
        /// <exception cref="DecoderFallbackException">The file contains invalid UTF-8.</exception>
        public static WordDictionary FromFile(string path) => new WordDictionary(ReadLines(path));

        private static IEnumerable<string> ReadLines(string path)
        {
            // Consume a UTF-8 preamble without switching decoders for other byte order marks.
            var utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true, throwOnInvalidBytes: true);
            using var reader = new StreamReader(path, utf8, detectEncodingFromByteOrderMarks: false);
            string? line;
            while ((line = reader.ReadLine()) != null)
                yield return line;
        }

        /// <summary>Looks up a trimmed word using NFC and Turkish lowercase. Null and blank queries return false.</summary>
        public bool Contains(string? word) =>
            !string.IsNullOrWhiteSpace(word) && entries.Contains(TurkishText.ToLower(word!.Trim()));
    }
}
