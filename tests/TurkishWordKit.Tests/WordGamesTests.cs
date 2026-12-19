using System;
using Xunit;

namespace TurkishWordKit.Tests;

public class WordGamesTests
{
    [Fact]
    public void AnagramsAndTilesKeepBothIPairsSeparateAfterNormalization()
    {
        const string word = "I\u0307IŞI";
        Assert.True(WordGames.AreAnagrams(word, "şıiı"));
        Assert.False(WordGames.AreAnagrams(word, "şıii"));
        Assert.True(WordGames.CanBuildWord(word, "aşıiı"));
        Assert.False(WordGames.CanBuildWord(word, "aşıii"));
    }

    [Fact]
    public void AllAlphabetPairsMatchExactlyOneTile()
    {
        const string lower = "abcçdefgğhıijklmnoöprsştuüvyz";
        const string upper = "ABCÇDEFGĞHIİJKLMNOÖPRSŞTUÜVYZ";
        for (int i = 0; i < lower.Length; i++)
        for (int j = 0; j < upper.Length; j++)
        {
            string word = lower[i].ToString();
            string tile = upper[j].ToString();
            Assert.Equal(i == j, WordGames.CanBuildWord(word, tile));
            Assert.Equal(i == j, WordGames.AreAnagrams(word, tile));
        }
    }

    [Fact]
    public void EveryLetterBelongsToOneCasePair()
    {
        const string letters = "abcçdefgğhıijklmnoöprsştuüvyz";
        Assert.Equal(29, letters.Length);
        Assert.Equal(letters, TurkishAlphabet.Lowercase);
        Assert.Equal(TurkishAlphabet.Uppercase, TurkishText.ToUpper(letters));
        var counts = WordGames.CountLetters(letters + TurkishAlphabet.Uppercase);
        Assert.Equal(29, counts.Count);
        foreach (char letter in letters)
        {
            Assert.True(TurkishAlphabet.IsLetter(letter));
            Assert.Equal(2, counts[letter]);
        }

        Assert.True(TurkishAlphabet.ContainsOnlyLetters(TurkishAlphabet.Uppercase));
    }

    [Theory]
    [InlineData("qQwWxXâîûÂÎÛ")]
    [InlineData(" 1-!'\u0307ß")]
    public void NonAlphabetCharactersFailMembership(string characters)
    {
        foreach (char c in characters)
            Assert.False(TurkishAlphabet.IsLetter(c));
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData(" ", false)]
    [InlineData("İzmir'de", false)]
    [InlineData("iki söz", false)]
    [InlineData("a3", false)]
    [InlineData("çağ🐈", false)]
    [InlineData("zzzz", true)]
    [InlineData("I\u0307g\u0306de", true)]
    [InlineData("Iİıi", true)]
    public void AlphabetValidationChecksLettersOnly(string? text, bool expected) =>
        Assert.Equal(expected, TurkishAlphabet.ContainsOnlyLetters(text));

    [Fact]
    public void CountSkipsNonLettersAndSeparatesDottedI()
    {
        var counts = WordGames.CountLetters("ıI iİI\u0307 şS\u0327! 42🐈qx");
        Assert.Equal(3, counts.Count);
        Assert.Equal(2, counts['ı']);
        Assert.Equal(3, counts['i']);
        Assert.Equal(2, counts['ş']);
        Assert.Empty(WordGames.CountLetters(""));
        Assert.Empty(WordGames.CountLetters(" - 42"));
        Assert.Throws<ArgumentNullException>(() => WordGames.CountLetters(null!));
    }

    [Theory]
    [InlineData("kalem", "kelam", true)]
    [InlineData("kek", "ekK", true)]
    [InlineData("kek", "eek", false)]
    [InlineData("IŞIK", "kışı", true)]
    [InlineData("İŞ", "şi", true)]
    [InlineData("İŞ", "şı", false)]
    [InlineData("s\u0327i", "I\u0307Ş", true)]
    [InlineData("baş", "baş", true)]
    [InlineData("at", "ata", false)]
    [InlineData("a b", "b a", false)]
    [InlineData("q", "q", false)]
    [InlineData("", "", false)]
    [InlineData(null, null, false)]
    [InlineData(null, "a", false)]
    public void AnagramsRequireSameCountsBothWays(string? first, string? second, bool expected)
    {
        Assert.Equal(expected, WordGames.AreAnagrams(first, second));
        Assert.Equal(expected, WordGames.AreAnagrams(second, first));
    }

    [Theory]
    [InlineData("kek", "EK", false)]
    [InlineData("kek", "ekle", false)]
    [InlineData("kek", "lekK", true)]
    [InlineData("İŞ", "s\u0327i", true)]
    [InlineData("I", "i", false)]
    [InlineData("ı", "I", true)]
    [InlineData("a", "a!", false)]
    [InlineData("a!", "aaa", false)]
    [InlineData("", "a", false)]
    [InlineData("a", "", false)]
    [InlineData(null, "a", false)]
    [InlineData("a", null, false)]
    public void TilesAreConsumedAtMostOnce(string? word, string? letters, bool expected) =>
        Assert.Equal(expected, WordGames.CanBuildWord(word, letters));
}
