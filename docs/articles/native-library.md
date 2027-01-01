# Native library

RisKtx2 calls into the native `ris_ktx2` shared library (a C ABI wrapper around libktx 4.4.2) with P/Invoke. The C++ side lives in
[luka712/ris-ktx2-cpp](https://github.com/luka712/ris-ktx2-cpp) and publishes prebuilt binaries as GitHub releases.

## What ships

The binaries for linux-x64, linux-arm64, osx-arm64, win-x64 and win-arm64 are committed in
`RisKtx2/runtimes/<rid>/native/`, taken from a ris-ktx2-cpp release, and packed into the NuGet package under
`runtimes/<rid>/native/`. The version comes from `<RisKtx2NativeVersion>` in `RisKtx2.csproj`. To update to a newer release, run
`scripts/fetch-native.sh` or `scripts/fetch-native.ps1`; they verify `SHA256SUMS.txt`.

## Lookup order

The first time the native library is needed, <xref:RisKtx2.Native.NativeResolver> registers an import resolver that looks for the
library in this order:

1. <xref:RisKtx2.Native.NativeResolver.LibraryPath>, if you set it before the first call. It can be the library file or its directory.
2. The `RIS_KTX2_NATIVE_PATH` environment variable: the library file, or the directory that contains it.
3. `runtimes/<rid>/native/` next to the application.
4. The application directory.
5. The default operating system search path.

## Using your own build

To test against a local ris-ktx2-cpp build, point `RIS_KTX2_NATIVE_PATH` at its output:

```bash
RIS_KTX2_NATIVE_PATH=~/src/ris-ktx2-cpp/cmake-build-release dotnet run --project examples/RisKtx2.Example
```

or in code:

```csharp
NativeResolver.LibraryPath = "/opt/ris/libris_ktx2.so";   // before the first RisKtx2 call
```

`NativeResolver.Setup()` is called by the library itself and is safe to call more than once.

## Platforms

Windows x64/arm64, Linux x64/arm64 and macOS Apple Silicon (arm64). Intel Macs are not supported. If the library cannot be found, the
first call that needs it throws a `DllNotFoundException` that lists every path searched; check that the `runtimes/<rid>/native/` folder was copied next to your application, or set one of the
two overrides above.

## Runtime dependencies

- **Windows (win-x64, win-arm64):** requires the Microsoft Visual C++ Redistributable (`MSVCP140.dll`, `VCRUNTIME140.dll`, and `VCRUNTIME140_1.dll` on x64).
- **Linux (linux-x64, linux-arm64):** standard system C/C++ runtime only (unchanged).
- **macOS (osx-arm64):** standard system libraries only (unchanged).
