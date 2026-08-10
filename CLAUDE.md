# Project rules for Claude

## What this is

AesCryptFromStreamExample is a small example library that serializes data structures to an XML
string, encrypts that string with the AES Crypt file format and writes it to a file, and reads it
back the same way. The encryption itself is not implemented here, it comes from the NuGet package
[SharpAESCrypt](https://www.nuget.org/packages/SharpAESCrypt/). The repository is a code
example, it is **not** published as a NuGet package: no `GeneratePackageOnBuild`, no push script,
no installer. Consumers copy the classes or reference the project.

One solution `src/AesCryptFromStreamExample.sln` with exactly three projects:

- `src/AesCryptFromStreamExample/AesCryptFromStreamExample.csproj`, `OutputType` `Library`, the
  actual code.
- `src/AesCryptFromStreamExampleUsage/AesCryptFromStreamExampleUsage.csproj`, `OutputType`
  `WinExe`, `StartupObject` `AesCryptFromStreamExampleUsage.Program`, a demo that encrypts two
  `DbConnection` objects to `Test.txt.aes` and decrypts them again.
- `src/AesCryptFromStreamExample.Tests/AesCryptFromStreamExample.Tests.csproj`, MSTest, added in
  version 1.0.9.0.

Layout inside `src/AesCryptFromStreamExample`:

- `AesCryptor.cs` plus `IAesCryptor.cs`: the public entry point. `EncryptDbConnectionsToFile`
  serializes, encrypts and writes, `DecryptFileToDatabaseConnections` reads, decrypts and
  deserializes. The private helpers `EncryptData`, `DecryptData`, `DeleteFileIfExists` and
  `GetEncryptedFileName` do one thing each, keep new logic in that shape.
- `Services/XmlService.cs` plus `Services/IXmlService.cs`: `XmlSerializer` wrapper.
- `Datatypes/DbConnection.cs`: the payload type. `Datatypes/DbConnections.cs`: a wrapper that only
  exists so that a list can be deserialized under the XML root element `DbConnections`.
- `GlobalUsings.cs`: all usings of the project, including the alias `Crypt`.

`src/AesCryptFromStreamExampleUsage` holds only `Program.cs` and its own `GlobalUsings.cs`.

Layout inside `src/AesCryptFromStreamExample.Tests`:

- `AesCryptorTests.cs`: the roundtrip, the appended `.aes` extension, overwriting an existing file,
  the empty list, the written file format version, a wrong password, a missing file and the legacy
  file.
- `XmlServiceTests.cs`: the root element, the `utf-16` declaration, the serialize and import
  roundtrip, an empty root element and broken XML.
- `TestDataProvider.cs`: the password and the two `DbConnection`s that both test classes use. They
  are the same values the demo project writes, which is what makes the legacy file comparable.
- `TestData/LegacyFormat.txt.aes`: a file encrypted by version 1.0.8.0, copied to the output
  directory with `CopyToOutputDirectory=Always`. It is binary, `.gitattributes` marks `*.aes` as
  `binary` so that git never normalizes the `0x0A` bytes in it. Do not regenerate it, that would
  defeat its purpose.
- `GlobalUsings.cs`: all usings of the test project.

Repository root: `Readme.md` (the only user documentation, with the usage sample), `Changelog.md`,
`License.txt` (MIT), `.editorconfig` and `.gitattributes`. There is no `Updating.md`, no
`HowToUse.md` and no screenshots.

## Build

```powershell
dotnet build src/AesCryptFromStreamExample.sln
```

```powershell
dotnet test src/AesCryptFromStreamExample.sln
```

- Single target framework `net10.0` in all three projects, no multi-targeting, no
  `RuntimeIdentifiers`. Nothing in the code is Windows specific, but the demo project is `WinExe`.
- All build properties live directly in the three `.csproj` files and are duplicated there. There is
  **no** `Directory.Build.props` in this repository.
- `TreatWarningsAsErrors` is enabled in all projects, so every warning breaks the build, NuGet
  warnings (`NU****`) from restore included. A clean build reports zero warnings, keep it that way.
- `NU1803` (HTTP source usage during restore) is the one warning suppressed via `NoWarn`. Fix
  warnings instead of extending that list. `NuGetAudit` and `NuGetAuditMode=all` are on, so a
  vulnerable transitive package fails the build too.
- Versions come from GitVersion.MsBuild out of the git tags, for example `1.0.10-1` for the first
  commit after tag `1.0.9`. Never edit a version property or an assembly version by hand.
- Restore needs nuget.org. If a private feed is configured globally on the machine and answers 404
  for public packages, restore fails with `NU1301`. Then build with an explicit source:
  `dotnet build src/AesCryptFromStreamExample.sln --source https://api.nuget.org/v3/index.json`.
- Tests are MSTest, in the single test project `src/AesCryptFromStreamExample.Tests`, which follows
  the same package set as the sibling repositories: `Microsoft.NET.Test.Sdk`, `MSTest.TestAdapter`,
  `MSTest.TestFramework`, `coverlet.collector` and `GitVersion.MsBuild`. `dotnet test` runs 13 tests,
  they need no network and no fixture outside the repository. Each test of `AesCryptorTests` writes
  into its own directory below `Path.GetTempPath()` and deletes it afterwards, so a test run leaves
  the working tree untouched. Never claim a test run happened without running it.
- Beyond the tests, a behaviour change is verified by running the demo project and checking that
  `Test.txt.aes` appears next to the executable.

## Code conventions

Follow the surrounding code, it is consistent throughout every file:

- File header comment block with `<copyright file="..." company="Hämmer Electronics">` and a
  `<summary>`, then the file-scoped namespace.
- XML doc comments on every type and every member, private members included, no exceptions.
  Implementations of an interface member additionally carry `<inheritdoc cref="..."/>` and
  `<seealso cref="..."/>` pointing at that interface.
- `Nullable`, `ImplicitUsings` and `LangVersion latest` are enabled.
- New `using` directives go into the `GlobalUsings.cs` of the respective project, inside the
  existing `#pragma warning disable IDE0065` block, never at the top of a file. The editorconfig
  requires usings inside the namespace (`csharp_using_directive_placement=inside_namespace:warning`),
  which global usings cannot satisfy, that is what the pragma is for. Do not add other pragmas. The
  comment text in that block is German because Visual Studio generated it, leave it alone.
- Fields, properties, methods and events are always accessed with `this.` qualification
  (`dotnet_style_qualification_for_*` at severity `warning`).
- `src/.editorconfig` also enforces braces everywhere, no multiple blank lines, four spaces, CRLF,
  UTF-8, file scoped namespaces, `System` usings sorted first and `IDE0005` as warning. Analyzer
  warnings are fixed, not silenced.

## Known quirks

Do not silently "clean up" these, they are existing behaviour:

- **The `Crypt` alias.** `GlobalUsings.cs` aliases the static entry point of the encryption library:
  `global using Crypt = SharpAESCrypt.AESCrypt;`. The call sites in `AesCryptor.cs` use
  `Crypt.Encrypt` and `Crypt.Decrypt`, so the library can be swapped in exactly one line. The alias
  was originally needed because the old package `SharpAESCrypt.dll` named its class like its
  namespace (`SharpAESCrypt.SharpAESCrypt`), it is kept because it still earns its place.
- **The package id changed, the old one is dead.** Up to version 1.0.8.0 this repository referenced
  `SharpAESCrypt.dll`, whose last release 1.3.4 is from 2019. The maintained continuation by the
  same author is the package id `SharpAESCrypt`, which is referenced since version 1.0.9.0. Do not
  "restore" the old id, `dotnet list package --outdated` cannot see the switch because both ids look
  up to date on their own.
- **File format version 3 is not readable by version 1.0.8.0.** `EncryptionOptions.FileVersion`
  defaults to `3` with 300000 KDF iterations, and `AesCryptor` passes no options, so new files are
  written in format 3. Reading is backwards compatible, a file written by 1.0.8.0 in format 2 is
  decrypted without a hint. The other direction fails with
  `InvalidDataException: Unsuported file version: 3`. Passing
  `new EncryptionOptions(FileVersion: 2)` would restore the old format at the price of the weaker
  key derivation.
- **UTF-32 payload, `utf-16` declaration.** `EncryptData` converts the XML string with
  `Encoding.UTF32`, while `XmlSerializer` writing into a `StringWriter` puts
  `<?xml version="1.0" encoding="utf-16"?>` into that very string. The declaration therefore lies
  about the encoding of the bytes. The roundtrip works only because `DecryptData` uses
  `Encoding.UTF32` as well, and deserialization goes through a `StringReader`, which ignores the
  declaration. Switching to UTF-8 would make every file written by an earlier version unreadable.
- **Asymmetric serialization.** Writing serializes a `List<DbConnection>` with
  `new XmlRootAttribute("DbConnections")`, reading deserializes the wrapper type `DbConnections`
  with `[XmlRoot("DbConnections")]` and `[XmlElement("DbConnection")]`. Both sides agree on the
  element names, but they use different types to get there. Changing one side alone breaks the file
  format.
- **`GetEncryptedFileName` appends `.aes`.** Callers pass `Test.txt` and get `Test.txt.aes`. The
  file name that reaches `File.WriteAllBytes` and `File.ReadAllBytes` is always the extended one,
  the plain name never touches the disk.
- **`IDisposable` without anything to release.** Neither `AesCryptor` nor `XmlService` has a
  finalizer or an unmanaged resource, so their `Dispose` has nothing of its own to free. The
  interfaces are still part of the public API and the Readme sample uses `using`, so they stay.
  `AesCryptor.Dispose` passes the call on to its `IXmlService` and both keep the
  `GC.SuppressFinalize(this)` call that `CA1816` asks for.
- **The demo prints nothing.** `AesCryptFromStreamExampleUsage` is a `WinExe` whose `Main` has no
  console output, and `databaseConnectionsLoaded` is assigned but never used. Judge a run by the
  written file, not by stdout.
- **AppVeyor badge without CI in the repository.** `Readme.md` links an AppVeyor build that is
  configured outside of this repository. There is no `.github` folder and no pipeline file here.
- **`src/AesCryptFromStreamExample.sln.DotSettings`** is tracked and holds nothing but a ReSharper
  user dictionary (`asdf`, `Cryptor`, `Datatypes`, `H_00E4mmer`). Leave it alone.
- **`.gitattributes` sets `* text=auto`**, every rule of the Visual Studio template below it is
  commented out, and `*.aes binary` was added on top. Without that rule git would decide by
  heuristic whether the encrypted test file gets its line endings normalized. Any further binary
  file needs its own rule.

## Releasing

1. Make the change.
2. Add an entry at the top of `Changelog.md` in the existing format:
   `* **Version 1.0.10.0 (2026-08-11)** : Short description.`
3. Commit that.
4. Tag the commit with the plain version number, no `v` prefix (`1.0.9`, `1.0.8`, ...). The existing
   tags are lightweight tags, create new ones the same way.
5. Push the commits and the tag.

The version in the `Changelog.md` has four parts (`1.0.10.0`), the tag has three (`1.0.10`).
GitVersion turns the tag into the assembly version, so an untagged commit produces something like
`1.0.10-1+Branch.master.Sha...`. There is no installer to build and no package to push, so the
release ends with the push.

## Git

- **Never amend a commit.** No `git commit --amend`, not for a typo in the message, not to add a
  forgotten file, not even when the commit is still local. Write a follow-up commit instead. The
  release versions come from tags on exact commits, an amended commit leaves its tag pointing at a
  commit that no longer exists in the branch.

## Writing style

- Commit messages are written **in English only**: short, precise subject line, explanatory body
  when needed.
- Code comments and comments in project files such as `.csproj` are **always English**, regardless
  of the language used in the conversation.
- **No em dashes or en dashes** (`—`, `–`), neither in prose, commit messages, code comments nor
  documentation. Use a regular hyphen, comma, colon, parentheses or a separate sentence.
- German texts (documentation, chat replies) always use real umlauts and ß, never ASCII
  transliterations such as `ae`, `oe`, `ue` or `ss`. Identifiers, file names and configuration keys
  stay unchanged where umlauts are technically undesirable.
