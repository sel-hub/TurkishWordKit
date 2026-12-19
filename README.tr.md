# TurkishWordKit

[![NuGet sürümü](https://img.shields.io/nuget/v/TurkishWordKit.svg)](https://www.nuget.org/packages/TurkishWordKit/)
[![NuGet indirme sayısı](https://img.shields.io/nuget/dt/TurkishWordKit.svg)](https://www.nuget.org/packages/TurkishWordKit/)

[English](README.md) · Türkçe · 0.1.0 · [MIT](LICENSE) · [GitHub](https://github.com/sel-hub/TurkishWordKit)

TurkishWordKit, C# ve Unity projelerinde Türkçe metinleri işlemek ve kelime oyunlarının kurallarını denetlemek için kullanılan bir .NET Standard 2.0 kütüphanesidir. Çevrimdışı çalışır. Çalışma zamanında UnityEngine veya ek NuGet paketi gerektirmez.

```csharp
using TurkishWordKit;

var words = new WordDictionary(new[] { "ışık", "şişe" });
string guess = "IŞIK";
bool accepted = TurkishAlphabet.ContainsOnlyLetters(guess)
    && words.Contains(guess)
    && WordGames.CanBuildWord(guess, "kışlaı"); // true
```

**Kelime listesini siz sağlarsınız.** Örneğin `zzzz` yalnızca Türkçe harflerden oluşur. Yukarıdaki listede bulunmadığı için oyunda kabul edilmez. Kütüphane sözlük verisi içermez.

## NuGet ile kurulum

Uygulamanızın `.csproj` dosyasının bulunduğu klasörde aşağıdaki komutu çalıştırarak [NuGet.org üzerinden TurkishWordKit 0.1.0](https://www.nuget.org/packages/TurkishWordKit/0.1.0) paketini kurun.

```sh
dotnet add package TurkishWordKit --version 0.1.0
```

C# dosyanızın başına `using TurkishWordKit;` ekleyin.

## GitHub Releases üzerinden Unity kurulumu

1. [v0.1.0 sürüm sayfasını](https://github.com/sel-hub/TurkishWordKit/releases/tag/v0.1.0) açın. **Assets** bölümünden [TurkishWordKit-v0.1.0-Unity.zip](https://github.com/sel-hub/TurkishWordKit/releases/download/v0.1.0/TurkishWordKit-v0.1.0-Unity.zip) dosyasını indirip arşivi çıkarın.
2. Unity projenizde `Assets/Plugins/` klasörü yoksa oluşturun. `TurkishWordKit.dll` dosyasını bu klasöre kopyalayın. Kod tamamlama sırasında açıklamaları görmek için `TurkishWordKit.xml` dosyasını da DLL’in yanına koyun.
3. Unity’nin dosyaları içe aktarmasını bekleyin. .NET Standard 2.0 destekleyen bir API uyumluluk düzeyi seçin ve [eklenti denetçisinde](https://docs.unity3d.com/6000.0/Documentation/Manual/plug-ins-managed.html) hedef platformlarınızı kontrol edin.
4. Bir betiğin başına `using TurkishWordKit;` ekleyin ve `Start()` içinde `UnityEngine.Debug.Log(TurkishText.ToUpper("ışık"));` çağrısını yapın. Play’e bastığınızda Console’da `IŞIK` görmelisiniz.

## Kaynak koddan derleme (isteğe bağlı)

Depo kökünde .NET 10 SDK ile aşağıdaki komutları çalıştırın. Testler ve örnek uygulama .NET 10 çalışma zamanını kullanır. İlk geri yüklemede derleme ve test paketlerini indirmek gerekebilir.

```sh
dotnet restore
dotnet build -c Release --no-restore
dotnet test -c Release --no-build
dotnet pack src/TurkishWordKit -c Release --no-build -o artifacts
```

Paket yerel olarak `artifacts/TurkishWordKit.0.1.0.nupkg` konumuna yazılır. Uygulamanızın klasöründe `<artifacts>` yerine bu dizinin tam yolunu yazın.

```sh
dotnet add package TurkishWordKit --version 0.1.0 --source "<artifacts>"
```

Kaynak kodla çalışıyorsanız doğrudan `src/TurkishWordKit/TurkishWordKit.csproj` dosyasına proje başvurusu da ekleyebilirsiniz.

## Metin ve kelime işlemleri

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

- Metin işlemleri önce Unicode NFC uygular. Harf dönüşümü ve sıralama için çalışma ortamında `tr-TR` kültür verisi bulunmalıdır. `I` ile `ı` ve `İ` ile `i` eşleşir. Bu iki grup birbirinden ayrıdır.
- `EqualsIgnoreCase` ve `Distinct` küçük harfe çevrilen metinleri birebir karşılaştırır. Boşluklar anlamlıdır. `Distinct` ilk yazımı korur. `Sort` eşit anahtarların giriş sırasını korur. İkisi de yeni dizi döndürür.
- `ToAscii` Türkçe harfleri ve `âîû` biçimlerini dönüştürür. Diğer alfabeler ve emojiler kalabilir. `WordLength` boşluklar dahil metin öğelerini sayar. Karmaşık emoji sınırları çalışma ortamının `StringInfo` uygulamasına bağlıdır.
- `CountLetters` yalnızca 29 harfi sayar. Anahtarlar küçük harftir. Alfabe ve oyun kontrolleri boş metni, boşlukları, noktalama işaretlerini ve `qwxâîû` gibi alfabe dışı karakterleri reddeder. Anagramda harf sayıları eşleşmelidir. Aynı kelime de eşleşir. Kelime oluştururken fazla taş kalabilir.
- `null` için alfabe, oyun ve sözlük kontrolleri `false` döndürür. İki `null` eşit sayılır. Dönüşümler, sayım, uzunluk ve koleksiyon işlemleri `null` girdi veya öğe için `ArgumentNullException` üretir. Geçersiz UTF-16, normalleştirme sırasında `ArgumentException` üretebilir.

## Kendi listenizi kullanın

Kullanım hakkınız olan bir UTF-8 dosyasında her satıra bir kelime yazın. UTF-8 BOM isteğe bağlıdır. Geçersiz UTF-8 verisi `DecoderFallbackException` hatasına yol açar. Sözlük verileri belleğe bir kez yüklenir. Baştaki ve sondaki boşluklar temizlenir, boş satırlar atlanır ve tekrarlar birleştirilir. Aramada da kenar boşlukları temizlenir. Dosya okuma hataları çağıran koda iletilir.

```csharp
using TurkishWordKit;

var dictionary = WordDictionary.FromFile("words.txt");
bool listed = dictionary.Contains("İZMİR");
int size = dictionary.Count;
```

İlk komut yerleşik örnekleri çalıştırır. İkinci komut için depo kökünde `words.txt` oluşturup bir satıra `ışık` yazın. Çıktıda `Accepted` görürsünüz. Son bağımsız değişkeni `kış` yaparsanız ikinci `ı` eksik olduğu için sonuç `Rejected` olur.

```sh
dotnet run --project examples/TurkishWordKit.Demo -c Release --no-build
dotnet run --project examples/TurkishWordKit.Demo -c Release --no-build -- words.txt IŞIK kışlaı
```

## Unity’de kelime listesi kullanımı

UTF-8 kelime listenizi `.txt` olarak Assets içine aktarın. `wordList` adlı bir `TextAsset` alanına bu dosyayı atayın. Başlangıçta `var check = new WordCheck(wordList.text);` ile sözlüğü bir kez yükleyin. Her tahminde `check.Accept(guess)` çağırın.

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

[Katkıda bulunma](CONTRIBUTING.md) · [Değişiklikler](CHANGELOG.md) · © 2026 Selim Selvi
