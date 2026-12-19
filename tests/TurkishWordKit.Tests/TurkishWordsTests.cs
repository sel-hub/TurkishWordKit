using System;
using System.Linq;
using Xunit;

namespace TurkishWordKit.Tests;

public class TurkishWordsTests
{
    [Fact]
    public void SortOrdersAllLettersAndDoesNotMutateInput()
    {
        string[] expected = TurkishAlphabet.Lowercase.Select(c => c.ToString()).ToArray();
        string[] source = expected.Reverse().ToArray();
        Assert.Equal(expected, TurkishWords.Sort(source));
        Assert.Equal("z", source[0]);
    }

    [Fact]
    public void SortIsStableForEqualNormalizedKeys()
    {
        string[] words = { "İzmir", "ısır", "I\u0307zmir", "izmir", "Iğdır", "ılgın", "İçel" };
        Assert.Equal(new[] { "Iğdır", "ılgın", "ısır", "İçel", "İzmir", "I\u0307zmir", "izmir" },
            TurkishWords.Sort(words));
    }

    [Fact]
    public void DistinctPreservesFirstSpellingAndOrder()
    {
        string[] words = { "I", "ı", "I\u0307", "i", "İ", "ŞİŞ", "s\u0327iş", "", "", " " };
        Assert.Equal(new[] { "I", "I\u0307", "ŞİŞ", "", " " }, TurkishWords.Distinct(words));
    }

    [Fact]
    public void EmptySequencesAreAllowed()
    {
        Assert.Empty(TurkishWords.Sort(Array.Empty<string>()));
        Assert.Empty(TurkishWords.Distinct(Array.Empty<string>()));
    }

    [Fact]
    public void NullSequencesAndNullEntriesAreRejected()
    {
        Assert.Throws<ArgumentNullException>(() => TurkishWords.Sort(null!));
        Assert.Throws<ArgumentNullException>(() => TurkishWords.Distinct(null!));
        Assert.Throws<ArgumentNullException>(() => TurkishWords.Sort(new string[] { null! }));
        Assert.Throws<ArgumentNullException>(() => TurkishWords.Distinct(new string[] { null! }));
    }
}
