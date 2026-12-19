using System;
using System.IO;
using System.Text;
using TurkishWordKit;

Console.OutputEncoding = Encoding.UTF8;

if (args.Length != 0)
{
    if (args.Length != 3)
    {
        Console.Error.WriteLine("Usage: TurkishWordKit.Demo <words.txt> <word> <tiles>");
        Environment.ExitCode = 2;
        return;
    }

    try
    {
        var list = WordDictionary.FromFile(args[0]);
        bool letters = TurkishAlphabet.ContainsOnlyLetters(args[1]);
        bool listed = list.Contains(args[1]);
        bool playable = WordGames.CanBuildWord(args[1], args[2]);
        Console.WriteLine($"Turkish letters: {letters} | Listed: {listed} | Tiles fit: {playable}");
        Console.WriteLine(letters && listed && playable ? "Accepted" : "Rejected");
    }
    catch (Exception error) when (error is IOException or UnauthorizedAccessException or DecoderFallbackException)
    {
        Console.Error.WriteLine(error.Message);
        Environment.ExitCode = 1;
    }
    return;
}

Console.WriteLine(TurkishText.ToUpper("İzmir ve Iğdır"));
Console.WriteLine(TurkishText.ToAscii("Çağrı"));
Console.WriteLine($"Length of şişe: {TurkishText.WordLength("s\u0327işe")}");
Console.WriteLine($"Işık = IŞIK: {TurkishText.EqualsIgnoreCase("Işık", "IŞIK")}");
Console.WriteLine($"Anagrams (kalem, kelam): {WordGames.AreAnagrams("kalem", "kelam")}");
Console.WriteLine($"Can spell 'kek' from 'ek': {WordGames.CanBuildWord("kek", "ek")}");

foreach (var pair in WordGames.CountLetters("İki kişi!"))
    Console.WriteLine($"{pair.Key} × {pair.Value}");

var words = new[] { "İzmir", "Iğdır", "izmir", "Çorum", "Ankara" };
Console.WriteLine(string.Join(", ", TurkishWords.Sort(TurkishWords.Distinct(words))));

var dictionary = new WordDictionary(words);

foreach (string candidate in new[] { "İZMİR", "zzzz", "A1" })
{
    bool validLetters = TurkishAlphabet.ContainsOnlyLetters(candidate);
    Console.WriteLine($"{candidate} | Turkish letters: {validLetters} | Listed: {dictionary.Contains(candidate)}");
}
