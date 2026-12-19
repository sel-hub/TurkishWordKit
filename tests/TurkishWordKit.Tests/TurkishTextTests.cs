using System;
using System.Globalization;
using Xunit;

namespace TurkishWordKit.Tests;

public class TurkishTextTests
{
    [Theory]
    [InlineData("I", "I", "ı")]
    [InlineData("İ", "İ", "i")]
    [InlineData("i", "İ", "i")]
    [InlineData("ı", "I", "ı")]
    [InlineData("I\u0307", "İ", "i")]
    [InlineData("ışık İzmir", "IŞIK İZMİR", "ışık izmir")]
    [InlineData("c\u0327g\u0306o\u0308s\u0327u\u0308", "ÇĞÖŞÜ", "çğöşü")]
    [InlineData("", "", "")]
    public void CasingIsTurkishEvenInEnglish(string input, string upper, string lower)
    {
        CultureInfo previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            Assert.Equal(upper, TurkishText.ToUpper(input));
            Assert.Equal(lower, TurkishText.ToLower(input));
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Fact]
    public void AllPairsOfDottedAndDotlessIRespectTheirGroups()
    {
        const string forms = "Iıİi";
        for (int i = 0; i < forms.Length; i++)
        for (int j = 0; j < forms.Length; j++)
        {
            Assert.Equal(i / 2 == j / 2,
                TurkishText.EqualsIgnoreCase(forms[i].ToString(), forms[j].ToString()));
        }
    }

    [Theory]
    [InlineData(null, null, true)]
    [InlineData(null, "", false)]
    [InlineData("a", null, false)]
    [InlineData("", "", true)]
    [InlineData("I\u0307S\u0327", "iş", true)]
    [InlineData("KIR", "kir", false)]
    [InlineData("iş ", "iş", false)]
    [InlineData("a\0b", "ab", false)]
    [InlineData("gül", "gul", false)]
    public void EqualityUsesExactTurkishKeys(string? a, string? b, bool equal) =>
        Assert.Equal(equal, TurkishText.EqualsIgnoreCase(a, b));

    [Fact]
    public void NormalizeIsCanonicalAndIdempotent()
    {
        string result = TurkishText.Normalize("  I\u0307g\u0306 🐈 ① ");
        Assert.Equal("  İğ 🐈 ① ", result);
        Assert.Equal(result, TurkishText.Normalize(result));
    }

    [Fact]
    public void MalformedUtf16IsRejected() =>
        Assert.Throws<ArgumentException>(() => TurkishText.Normalize("\uD800"));

    [Fact]
    public void CaseMappingCanCreateNewCompositions()
    {
        Assert.Equal("í", TurkishText.ToLower("İ\u0301"));
        Assert.Equal("Í", TurkishText.ToUpper("ı\u0301"));
        Assert.True(TurkishText.EqualsIgnoreCase("İ\u0301", "í"));
    }

    [Theory]
    [InlineData("ÇĞİIÖŞÜ çğıiöşü", "CGIIOSU cgiiosu")]
    [InlineData("ÂÎÛ âîû", "AIU aiu")]
    [InlineData("C\u0327ag\u0306rı, café 🐈", "Cagri, café 🐈")]
    [InlineData("", "")]
    public void TransliterationPreservesUnrelatedCharacters(string input, string expected) =>
        Assert.Equal(expected, TurkishText.ToAscii(input));

    [Theory]
    [InlineData("", 0)]
    [InlineData("Iğdır", 5)]
    [InlineData("I\u0307s\u0327", 2)]
    [InlineData("x\u0301", 1)]
    [InlineData("🐈", 1)]
    [InlineData("a b!", 4)]
    public void LengthCountsTextElements(string word, int length) =>
        Assert.Equal(length, TurkishText.WordLength(word));

    [Fact]
    public void TransformationsRejectNull()
    {
        Assert.Throws<ArgumentNullException>(() => TurkishText.Normalize(null!));
        Assert.Throws<ArgumentNullException>(() => TurkishText.ToUpper(null!));
        Assert.Throws<ArgumentNullException>(() => TurkishText.ToLower(null!));
        Assert.Throws<ArgumentNullException>(() => TurkishText.ToAscii(null!));
        Assert.Throws<ArgumentNullException>(() => TurkishText.WordLength(null!));
    }
}
