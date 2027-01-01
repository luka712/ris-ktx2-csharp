# RisKtx2

**C# bindings for the [KTX-Software](https://github.com/KhronosGroup/KTX-Software) library.**

RisKtx2 provides idiomatic .NET access to the Khronos KTX2 texture
container format — including loading, writing, Basis Universal and ASTC
compression, GPU-format transcoding (BC7, ETC2, ASTC, …) and uploading to
OpenGL, Vulkan and WebGPU.

Although these bindings were created primarily to power the **Ris Game Engine**
and the surrounding Ris tooling, the public C# API is intentionally generic and
has no engine-specific dependencies, so it can be dropped into **any .NET
project** that needs to work with `.ktx2` textures.

---

## Repository layout

| Path | Contents |
| --- | --- |
| [`RisKtx2/`](./RisKtx2) | The library (`RisKtx2.csproj`, NuGet package `RisKtx2`). |
| [`RisKtx2.Tests/`](./RisKtx2.Tests) | NUnit tests. |
| [`examples/RisKtx2.Example/`](./examples/RisKtx2.Example) | Console example: inspect, load from memory, transcode, compress. |
| [`examples/RisKtx2.Examples.OpenTK/`](./examples/RisKtx2.Examples.OpenTK) | OpenTK (OpenGL) viewer. |
| [`examples/RisKtx2.Examples.SilkNet.WebGPU/`](./examples/RisKtx2.Examples.SilkNet.WebGPU) | Silk.NET WebGPU viewer. |
| [`examples/RisKtx2.Examples.SilkNet.Vulkan/`](./examples/RisKtx2.Examples.SilkNet.Vulkan) | Silk.NET Vulkan viewer (`VkUpload`). |
| [`examples/RisKtx2.Examples.SilkNet.OpenGL/`](./examples/RisKtx2.Examples.SilkNet.OpenGL) | Silk.NET OpenGL viewer (`GLUpload`). |
| [`docs/`](./docs) | DocFX documentation site: articles and the generated API reference. |
| [`scripts/`](./scripts) | `fetch-native.sh` / `fetch-native.ps1`: download the native library. |
| [`RisKtx2.slnx`](./RisKtx2.slnx) | Solution. |

The bindings call into the native `ris_ktx2` shared library via P/Invoke. The native C++
library lives in its own repository, [luka712/ris-ktx2-cpp](https://github.com/luka712/ris-ktx2-cpp),
which publishes prebuilt binaries for every platform as GitHub releases.
Build instructions, licenses and the C ABI are documented there. Public C headers install to
`include/ris_ktx2/` (`webgpu.h` to `include/ris_ktx2/webgpu/`).

---

## Features

- Load `.ktx2` textures from disk (`new Ktx2Texture(path)`), memory
  (`new Ktx2Texture(byte[])`, `Ktx2Texture.FromMemory(ReadOnlySpan<byte>)`), or `System.IO.Stream`
  (`new Ktx2Texture(Stream)`, `Ktx2Texture.FromStream(Stream)`), with optional deferred loading
  (`LoadImageData`, `LoadDeflatedImageData`, `DataSizeUncompressed`).
- Create textures from scratch and populate them from raw memory
  (`new Ktx2Texture(KtxTextureCreateInfo, …)` + `SetImageFromMemory`).
- Write textures to `.ktx2` files (`WriteToNamedFile`), memory (`WriteToMemory`), or streams (`WriteToStream`).
- **Basis Universal** compression (ETC1S and UASTC) via `CompressBasis`, including full RDO, endpoint/selector, `PreSwizzle`, and threading options.
- **ASTC** compression via `CompressAstc` (block size, quality, LDR/HDR mode, normal maps,
  perceptual mode, multithreading) and decoding back to RGBA8 via `DecodeAstc`.
- Zstd / ZLIB supercompression (`DeflateZstd`, `DeflateZLIB`).
- **Transcoding** of Basis-compressed textures to GPU-native formats
  (BC7, ETC2, ASTC, RGBA8, …) via `TranscodeBasis`.
- Level size of a whole mip level, all layers, faces or depth slices included (`GetLevelSize`), next to the
  per-image size (`GetImageSize`).
- Query helpers: width, height, mip levels, array layers, `IsArray`, faces, `IsCubemap`, Vulkan format,
  block layout of any format (`FormatInfo`, `TextureFormatInfo.FromVkFormat`), color model,
  transfer function (sRGB/linear), supercompression scheme, image size/offset, row pitch, raw data.
- Key-value metadata (`FindValue`, `FindStringValue`, `AddKVPair`, `AddKVPairString`, `DeleteKVPair`, `GetKVPairs`,
  `GetRawKVData`), e.g. `KTXwriter`, `KTXorientation`, `KTXswizzle`. Adding a key replaces an existing one.
- Format, color, video and data format descriptor helpers: `Depth`, `NumDimensions`, `IsCompressed`, `GenerateMipmaps`, `Orientation`,
  `Primaries`, `SetTransferFunction`, `SetPrimaries`, `PremultipliedAlpha`, `NumComponents`, `GetComponentInfo`, `GetDfd`,
  `ConvertCompact`, `IterateLevels`/`IterateLevelFaces`/`IterateLoadLevelFaces`, `IsVideo`/`Duration`/`Timescale`/`Loopcount`, and `KtxStrings`.
- Create 1D/2D/3D textures, arrays, cube maps (`NumFaces = 6`, face order +X, -X, +Y, -Y, +Z, -Z) and cube arrays
  (`IsArray` + 6 faces), including custom DFDs (`KtxTextureCreateInfo.Dfd`), and populate images via
  `SetImageFromMemory` or `SetImageFromStream`.
- **GPU upload**: OpenGL (`KtxOpenGL.Load` + `GLUpload`, including cube maps), Vulkan (`KtxVulkanDeviceInfo` + `VkUpload`)
  and WebGPU (`KtxWebGPU.Load` + `WGPUUpload` for 1D, 2D, 2D arrays, 3D, cube maps and cube arrays, `KtxWebGPU.GetTextureFormat`).
  No graphics API is linked by the native library: you pass your API's proc-address function.
- Readable errors: failures throw `KtxException` with the `KtxErrorCode` and libktx's error string.
- Optional native debug logging (`KtxLogging.Enable`).
- Bonus: a tiny `StbImageLoader` for loading PNG/JPG/etc. as raw RGBA bytes —
  handy for feeding pixel data into a freshly created KTX2 texture.
- Deterministic cleanup through `IDisposable`.

---

## Requirements

- .NET 10 SDK.
- The native `ris_ktx2` library for your platform. Prebuilt binaries are published by
  [ris-ktx2-cpp releases](https://github.com/luka712/ris-ktx2-cpp/releases) for
  Windows x64/arm64, Linux x64/arm64 and macOS Apple Silicon (arm64; Intel Macs are not supported).
  The NuGet package ships them under `runtimes/<rid>/native/`.
  On Windows, the native DLLs require the Microsoft Visual C++ Redistributable (`MSVCP140.dll`, `VCRUNTIME140.dll`,
  and `VCRUNTIME140_1.dll` on x64).

---

## Getting started

### 1. Reference the library

Use the `RisKtx2` NuGet package, or add a project reference to
[`RisKtx2/RisKtx2.csproj`](./RisKtx2/RisKtx2.csproj). The native binaries for the five desktop
platforms are committed in `RisKtx2/runtimes/<rid>/native/`, taken from the
[ris-ktx2-cpp v0.2.0 release](https://github.com/luka712/ris-ktx2-cpp/releases), and are copied to
your output directory. To update them to a newer ris-ktx2-cpp release, run
`scripts/fetch-native.sh` / `scripts/fetch-native.ps1` (the version comes from
`<RisKtx2NativeVersion>` in `RisKtx2.csproj`):

```bash
./scripts/fetch-native.sh                 # all platforms, version from RisKtx2.csproj
./scripts/fetch-native.sh 0.2.0 linux-x64 # one platform
```

```powershell
./scripts/fetch-native.ps1 -Rids win-x64
```

They land in `RisKtx2/runtimes/<rid>/native/`; commit the updated files.

### 2. Load an existing `.ktx2` texture

```csharp
using RisKtx2;

using var texture = new Ktx2Texture("assets/wall_basis_uastc.ktx2");
// or: using var texture = Ktx2Texture.FromMemory(File.ReadAllBytes("assets/wall_basis_uastc.ktx2"));

Console.WriteLine($"{texture.Width} x {texture.Height}, {texture.NumLevels} levels, {texture.NumLayers} layers, {texture.NumFaces} faces (cubemap: {texture.IsCubemap})");
Console.WriteLine($"{texture.VkFormat}, {texture.TransferFunction}, {texture.SupercompressionScheme}");

if (texture.NeedsTranscoding)
{
    // Transcode Basis Universal data to a GPU-native format.
    texture.TranscodeBasis(KtxTranscodeFormat.BC7_RGBA);
}

TextureFormatInfo info = texture.FormatInfo!;      // e.g. 4x4x1 block, 16 bytes for BC7
ulong offset = texture.GetImageOffset(level: 0, layer: 0, faceSlice: 0);
IntPtr data   = texture.GetTextureData(offset);
ulong  size   = texture.GetImageSize(0);       // one image (one face/layer) of level 0
ulong  level  = texture.GetLevelSize(0);      // the whole level: all layers, faces or depth slices
```

### 3. Create a KTX2 texture from a PNG, compress it and write it

```csharp
using RisKtx2;

var image = new StbImageLoader().Load("assets/test.png", 4); // RGBA8

using var texture = new Ktx2Texture(new KtxTextureCreateInfo
{
    BaseWidth  = (uint)image.Width,
    BaseHeight = (uint)image.Height,
    VkFormat   = VkFormat.R8G8B8A8_SRGB,
});
texture.SetImageFromMemory(level: 0, layer: 0, faceSlice: 0, image.Bytes, (uint)image.Bytes.Length);

// Either ASTC …
texture.CompressAstc(new KtxAstcParams
{
    BlockDimension = KtxPackAstcBlockDimension.KTX_PACK_ASTC_BLOCK_DIMENSION_6X6,
    QualityLevel   = KtxPackAstcQualityLevels.MEDIUM,
    Mode           = KtxPackAstcEncoderMode.LDR,
    ThreadCount    = (uint)Environment.ProcessorCount,
});
// … or Basis Universal UASTC + Zstd:
// texture.CompressBasis(new KtxBasisParams { Uastc = true });
// texture.DeflateZstd(10);

texture.WriteToNamedFile("assets/test.ktx2");
byte[] ktx2Bytes = texture.WriteToMemory();
```

### 4. Upload to the GPU

The native library does not link any graphics API; give it your API's proc-address function once.
Uploads do not transcode, so call `TranscodeBasis` first when `NeedsTranscoding` is true.

```csharp
// OpenGL (with a current context), e.g. OpenTK:
KtxOpenGL.Load(name => GLFW.GetProcAddress(name));
texture.GLUpload(out uint glTexture, out uint glTarget);

// Vulkan: vkGetInstanceProcAddr resolves every other Vulkan function.
using var vdi = KtxVulkanDeviceInfo.Create(instance, physicalDevice, device, queue, commandPool, vkGetInstanceProcAddr);
KtxVulkanTexture vkTexture = texture.VkUpload(vdi);   // VkImage in SHADER_READ_ONLY_OPTIMAL
// … create the image view from vkTexture.ViewType / ImageFormat / LevelCount / LayerCount …
vkTexture.Destruct(device);

// WebGPU (wgpu-native or Dawn built against the current webgpu-headers):
KtxWebGPU.Load(NativeLibrary.GetExport(NativeLibrary.Load("wgpu_native"), "wgpuGetProcAddress"));
IntPtr wgpuTexture = texture.WGPUUpload(device, queue);   // release with wgpuTextureRelease
```

> The WebGPU functions use the current [webgpu-headers](https://github.com/webgpu-native/webgpu-headers)
> `webgpu.h` (as vendored by ris-ktx2-cpp). Its enum values differ from older headers such as the one in
> Silk.NET.WebGPU 2.x, so `WGPUUpload` needs a matching implementation and `WGPUTextureFormat` values
> must be converted by name, not by number.

---

## Example

[`examples/RisKtx2.Example`](./examples/RisKtx2.Example) prints the size, format, levels, layers, faces and
format info of a `.ktx2` file, loads it from memory, transcodes it, compresses a PNG to ASTC and
Basis UASTC + Zstd, and builds a small cube map in memory:

```bash
dotnet run --project examples/RisKtx2.Example -- [file.ktx2] [--out <dir>]
```

---

## Documentation

The public API is documented with XML comments, which ship in the NuGet package so IntelliSense shows them.
[`docs/`](./docs) holds a [DocFX](https://dotnet.github.io/docfx/) site with an overview, articles (getting started,
loading and transcoding, creating and compressing, GPU upload, the native library) and the generated API reference.
It is published to GitHub Pages from `main` by [`.github/workflows/docs.yml`](./.github/workflows/docs.yml).

Build and view it locally (DocFX is a local .NET tool, see [`.config/dotnet-tools.json`](./.config/dotnet-tools.json)):

```bash
dotnet tool restore
dotnet docfx docs/docfx.json --serve   # builds docs/_site and serves it at http://localhost:8080
```

The output (`docs/_site`) and the generated `docs/api/*.yml` are git-ignored.

---

## Native library

The native binaries for the five desktop RIDs (linux-x64, linux-arm64, osx-arm64, win-x64 and win-arm64)
are committed in `RisKtx2/runtimes/<rid>/native/`, from the
[ris-ktx2-cpp v0.2.0 release](https://github.com/luka712/ris-ktx2-cpp/releases). To update them to a new
release, run `scripts/fetch-native.sh` / `scripts/fetch-native.ps1`: they download the ris-ktx2-cpp
release named by `<RisKtx2NativeVersion>` in [`RisKtx2.csproj`](./RisKtx2/RisKtx2.csproj), verify
`SHA256SUMS.txt`, and place the library under `RisKtx2/runtimes/<rid>/native/`. CI does the same
before building and packing; a Release build
fails if no native binary is present, so a package without one is never published.

At run time the library is looked up in this order (see `NativeResolver`):

1. `NativeResolver.LibraryPath`, if set before the first call.
2. The `RIS_KTX2_NATIVE_PATH` environment variable: the library file or the directory that contains it,
   e.g. a local ris-ktx2-cpp CMake build:
   `RIS_KTX2_NATIVE_PATH=~/src/ris-ktx2-cpp/cmake-build-release dotnet test RisKtx2.slnx`
3. `runtimes/<rid>/native/` next to the application.
4. The application directory.
5. The default OS search path.

---

## Testing

- **Native (C++) tests** live in [ris-ktx2-cpp](https://github.com/luka712/ris-ktx2-cpp).
- **C# tests** — NUnit, in [`RisKtx2.Tests/`](./RisKtx2.Tests):

  ```bash
  dotnet test RisKtx2.slnx   # uses the committed native libraries; or set RIS_KTX2_NATIVE_PATH
  ```

---

## Used by / intended for

- The **Ris Game Engine** — used as the primary texture container loader.
- The **Ris tooling** suite (sprite/asset pipelines, content cookers, …).
- Any third-party .NET project that needs KTX2 + Basis Universal support —
  the public API has no engine dependencies and is safe to use standalone.

---

## License

See [LICENSE](./LICENSE) for license information.

This project builds on top of the excellent
[KTX-Software](https://github.com/KhronosGroup/KTX-Software) library by the
Khronos Group and [`stb_image`](https://github.com/nothings/stb) by Sean Barrett,
each of which are distributed under their own licenses.
