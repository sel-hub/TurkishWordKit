# Contributing to TurkishWordKit

Use a .NET 10 SDK with Turkish globalization data available on the host. Run the following commands from the repository root on Windows or Linux.

```sh
dotnet restore
dotnet build -c Release --no-restore -warnaserror
dotnet test -c Release --no-build
dotnet run --project examples/TurkishWordKit.Demo -c Release --no-build
dotnet pack src/TurkishWordKit -c Release --no-build -o artifacts
```

## Pull requests

- Explain the behavior change with a small example. For a bug fix, add a regression test that fails before the fix.
- Keep the library compatible with .NET Standard 2.0 and free of UnityEngine, network access and external runtime packages.
- Include cases for Turkish dotted and dotless I, decomposed characters, repeated letters and missing input when relevant. Avoid relying on the machine's current culture.
- Document public APIs in XML and update both [English](README.md) and [Turkish](README.tr.md) examples when behavior changes. Record user-visible changes in [CHANGELOG.md](CHANGELOG.md).
- Keep dictionary membership separate from alphabet checks. Use small, original test inputs. Leave third-party word lists, proprietary game code, binaries and generated packages out of the repository.

Contributions are distributed under the project's [MIT license](LICENSE).
