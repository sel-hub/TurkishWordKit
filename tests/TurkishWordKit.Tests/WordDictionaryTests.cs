using System;
using System.IO;
using System.Text;
using Xunit;

namespace TurkishWordKit.Tests;

public class WordDictionaryTests
{
    [Fact]
    public void LookupsAndDistinctShareCanonicalKeysAfterCasing()
    {
        var words = new[] { "İ\u0301", "í", "i\u0301" };
        var dictionary = new WordDictionary(new[] { words[0] });
        Assert.True(dictionary.Contains("í"));
        Assert.Equal(1, new WordDictionary(words).Count);
        Assert.Equal(new[] { words[0] }, TurkishWords.Distinct(words));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CorruptUtf8CannotSilentlyCreateReplacementEntries(bool includeBom)
    {
        string path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "ışık\n", new UTF8Encoding(includeBom));
            using (var stream = File.OpenWrite(path))
            {
                stream.Seek(0, SeekOrigin.End);
                stream.WriteByte(0xC3); // Truncated two-byte sequence.
            }

            Assert.Throws<DecoderFallbackException>(() => WordDictionary.FromFile(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Utf16PreambleDoesNotOverrideTheUtf8Contract()
    {
        string path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "İzmir", Encoding.Unicode);
            Assert.Throws<DecoderFallbackException>(() => WordDictionary.FromFile(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void MembershipAndAlphabetValidationAreIndependent()
    {
        var dictionary = new WordDictionary(new[] { "İzmir'de", "kâr", "A1" });
        Assert.False(TurkishAlphabet.ContainsOnlyLetters("İzmir'de"));
        Assert.True(dictionary.Contains("izmir'de"));
        Assert.True(dictionary.Contains("KÂR"));
        Assert.False(dictionary.Contains("kar"));
        Assert.True(dictionary.Contains("a1"));
        Assert.True(TurkishAlphabet.ContainsOnlyLetters("zzzz"));
        Assert.False(dictionary.Contains("zzzz"));
    }

    [Fact]
    public void SnapshotTrimsDeduplicatesAndSeparatesIForms()
    {
        string[] source = { " IŞIK ", "ışık", "", "\t", "I\u0307ş", "iş" };
        var dictionary = new WordDictionary(source);
        source[2] = "yeni";
        Assert.Equal(2, dictionary.Count);
        Assert.True(dictionary.Contains(" ıŞıK\t"));
        Assert.True(dictionary.Contains("İŞ"));
        Assert.False(dictionary.Contains("işik"));
        Assert.False(dictionary.Contains("ış"));
        Assert.False(dictionary.Contains("yeni"));
        Assert.False(dictionary.Contains(null));
        Assert.False(dictionary.Contains(" "));
        Assert.False(dictionary.Contains(""));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void LoadsUtf8LinesAndReleasesFile(bool includeBom)
    {
        string path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "  ÇAĞ  \r\n\nçag\u0306\nİzmir", new UTF8Encoding(includeBom));
            var dictionary = WordDictionary.FromFile(path);
            File.Delete(path);
            Assert.Equal(2, dictionary.Count);
            Assert.True(dictionary.Contains("çağ"));
            Assert.True(dictionary.Contains("izmir"));
            Assert.False(dictionary.Contains("IZMIR"));
            Assert.Throws<FileNotFoundException>(() => WordDictionary.FromFile(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void EmptySourceHasNoBuiltInWords()
    {
        var dictionary = new WordDictionary(Array.Empty<string>());
        Assert.Equal(0, dictionary.Count);
        Assert.False(dictionary.Contains("elma"));
    }

    [Fact]
    public void NullSourcesAndEntriesAreRejected()
    {
        Assert.Throws<ArgumentNullException>(() => new WordDictionary(null!));
        Assert.Throws<ArgumentNullException>(() => new WordDictionary(new string[] { null! }));
        Assert.Throws<ArgumentNullException>(() => WordDictionary.FromFile(null!));
    }
}
