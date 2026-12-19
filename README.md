# TurkishWordKit

[![NuGet version](https://img.shields.io/nuget/v/TurkishWordKit.svg)](https://www.nuget.org/packages/TurkishWordKit/)
[![NuGet downloads](https://img.shields.io/nuget/dt/TurkishWordKit.svg)](https://www.nuget.org/packages/TurkishWordKit/)

English · [Türkçe](https://github.com/sel-hub/TurkishWordKit/blob/main/README.tr.md) · 0.1.0 · [MIT](https://github.com/sel-hub/TurkishWordKit/blob/main/LICENSE) · [GitHub](https://github.com/sel-hub/TurkishWordKit)

TurkishWordKit is a .NET Standard 2.0 library for Turkish text and word games in C# and Unity. It runs offline without UnityEngine or any additional runtime packages.

```csharp
using TurkishWordKit;

var words = new WordDictionary(new[] { "ışık", "şişe" });
string guess = "IŞIK";
bool accepted = TurkishAlphabet.ContainsOnlyLetters(guess)
    && words.Contains(guess)
    && WordGames.CanBuildWord(guess, "kışlaı"); // true
```

**You supply the word list.** For example, `zzzz` passes the alphabet check and fails the lookup above. The library ships without dictionary data.

## Install from NuGet

In the directory containing your application's `.csproj` file, install [TurkishWordKit 0.1.0 from NuGet.org](https://www.nuget.org/packages/TurkishWordKit/0.1.0).

```sh
dotnet add package TurkishWordKit --version 0.1.0
```

Add `using TurkishWordKit;` to your C# file.

## Install in Unity from GitHub Releases

1. Open the [v0.1.0 release](https://github.com/sel-hub/TurkishWordKit/releases/tag/v0.1.0). Under **Assets**, download [TurkishWordKit-v0.1.0-Unity.zip](https://github.com/sel-hub/TurkishWordKit/releases/download/v0.1.0/TurkishWordKit-v0.1.0-Unity.zip) and extract it.
2. Create `Assets/Plugins/` in your Unity project if needed. Copy `TurkishWordKit.dll` there. For code completion documentation, put `TurkishWordKit.xml` beside the DLL.
3. Let Unity import the files. Use an API compatibility level that supports .NET Standard 2.0 and check your target platforms in the [Plug-in Inspector](https://docs.unity3d.com/6000.0/Documentation/Manual/plug-ins-managed.html).
4. Add `using TurkishWordKit;` to a script and call `UnityEngine.Debug.Log(TurkishText.ToUpper("ışık"));` in `Start()`. In Play Mode, the Console should show `IŞIK`.

## Build from source (optional)

Run these commands from the repository root with the .NET 10 SDK. The tests and demo use the .NET 10 runtime. The first restore may need network access for build and test packages.

```sh
dotnet restore
dotnet build -c Release --no-restore
dotnet test -c Release --no-build
dotnet pack src/TurkishWordKit -c Release --no-build -o artifacts
```

The local package is `artifacts/TurkishWordKit.0.1.0.nupkg`. In your application directory, replace `<artifacts>` with the absolute path to that folder.

```sh
dotnet add package TurkishWordKit --version 0.1.0 --source "<artifacts>"
```

You can also add a project reference to `src/TurkishWordKit/TurkishWordKit.csproj` in a local checkout.

## Text and word operations

```csharp
using TurkishWordKit;

TurkishText.Normalize("I\u0307");                    // "İ"
TurkishText.ToUpper("ışık ve iz");                  // "IŞIK VE İZ"
TurkishText.ToLower("IĞDIR");                       // "ığdır"
TurkishText.ToAscii("Çağrı");                       // "Cagri"
TurkishText.WordLength("s\u0327işe");               // 4
TurkishText.EqualsIgnoreCase("KIR", "kir");         // false

TurkishAlphabet.IsLetter('ğ');                      // true
TurkishAlphabet.ContainsOnlyLetters("A1");          // false
var counts = WordGames.CountLetters("İki kişi!");   // counts['i'] == 4
WordGames.AreAnagrams("kalem", "kelam");            // true
WordGames.CanBuildWord("kek", "ekle");              // false

var cities = new[] { "İzmir", "Iğdır", "izmir", "Çorum" };
var unique = TurkishWords.Distinct(cities);
var ordered = TurkishWords.Sort(unique);            // Çorum, Iğdır, İzmir
```

- Text operations apply Unicode NFC first. Casing and sorting need `tr-TR` culture data on the host. `I` pairs with `ı` and `İ` with `i`. The two groups remain distinct.
- `EqualsIgnoreCase` and `Distinct` compare Turkish lowercase keys exactly, including spaces. `Distinct` keeps the first spelling. `Sort` preserves input order for tied keys. Both collection operations return new arrays.
- `ToAscii` maps Turkish letters and `âîû` while preserving other scripts and emoji. `WordLength` counts text elements, including spaces. Complex emoji boundaries depend on the runtime's `StringInfo` implementation.
- `CountLetters` counts only the 29 alphabet letters using lowercase keys. Alphabet and game checks reject empty strings, spaces, punctuation and letters outside that set such as `qwxâîû`. Anagrams require matching counts and allow identical words. Word construction allows unused tiles.
- Null alphabet, game and lookup inputs return `false`. Two nulls compare equal. Transformations, counting, length and collection operations throw `ArgumentNullException` for a null input or element. Malformed UTF-16 can raise `ArgumentException` during normalization.

## Load your own list

Use a UTF-8 file you have permission to use, with one entry per line. A UTF-8 BOM is optional. Invalid UTF-8 raises `DecoderFallbackException`. Loading builds an in-memory index once, trims entries, skips blank lines and merges duplicates. Queries are trimmed too. File errors propagate to the caller.

```csharp
using TurkishWordKit;

var dictionary = WordDictionary.FromFile("words.txt");
bool listed = dictionary.Contains("İZMİR");
int size = dictionary.Count;
```

The first command runs the demo. For the second, create `words.txt` in the repository root with `ışık` on one line. Expect `Accepted`. Change the last argument to `kış` to see `Rejected` because the second `ı` is missing.

```sh
dotnet run --project examples/TurkishWordKit.Demo -c Release --no-build
dotnet run --project examples/TurkishWordKit.Demo -c Release --no-build -- words.txt IŞIK kışlaı
```

## Use a word list in Unity

Import a UTF-8 `.txt` word list into Assets. Assign it to a `TextAsset` field called `wordList`. Initialize `var check = new WordCheck(wordList.text);` once at startup and call `check.Accept(guess)` for each guess.

```csharp
using TurkishWordKit;

public sealed class WordCheck
{
    private readonly WordDictionary words;

    public WordCheck(string lines)
    {
        words = new WordDictionary(lines.TrimStart('\uFEFF').Split('\r', '\n'));
    }

    public bool Accept(string guess)
    {
        return TurkishAlphabet.ContainsOnlyLetters(guess) && words.Contains(guess);
    }
}
```

[Contributing](https://github.com/sel-hub/TurkishWordKit/blob/main/CONTRIBUTING.md) · [Changelog](https://github.com/sel-hub/TurkishWordKit/blob/main/CHANGELOG.md) · © 2026 Selim Selvi
