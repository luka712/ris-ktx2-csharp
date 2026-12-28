# RisKtx2

**C# bindings for the [KTX-Software](https://github.com/KhronosGroup/KTX-Software) library.**

RisKtx2 provides idiomatic .NET access to the Khronos KTX2 texture container format: loading, writing,
Basis Universal and ASTC compression, GPU-format transcoding (BC7, ETC2, ASTC, ...) and uploading to OpenGL,
Vulkan and WebGPU.

It was created to power the **Ris Game Engine** and the surrounding Ris tooling, but the public API has no
engine-specific dependencies and can be used in **any .NET project** that works with `.ktx2` textures.

## Install

```bash
dotnet add package RisKtx2
```

The package ships the native `ris_ktx2` library for Windows x64/arm64, Linux x64/arm64 and macOS Apple Silicon
under `runtimes/<rid>/native/`. It targets .NET 10. See [Native library](articles/native-library.md) for how the
library is found at run time.

> The 0.3.0 API documented here is not on NuGet yet; until it is, reference
> `RisKtx2/RisKtx2.csproj` from the repository with a project reference.

## Quick start

```csharp
using RisKtx2;

using var texture = new Ktx2Texture("assets/wall_basis_uastc.ktx2");

Console.WriteLine($"{texture.Width} x {texture.Height}, {texture.NumLevels} levels, {texture.VkFormat}");

if (texture.NeedsTranscoding)
{
    // Basis Universal data must be transcoded to a format the GPU can sample.
    texture.TranscodeBasis(KtxTranscodeFormat.BC7_RGBA);
}

ulong offset = texture.GetImageOffset(level: 0, layer: 0, faceSlice: 0);
IntPtr data = texture.GetTextureData(offset);
ulong size = texture.GetImageSize(0);
```

## Where to go next

- [Getting started](articles/getting-started.md): install, the first texture, error handling and disposal.
- [Loading and transcoding](articles/loading-and-transcoding.md): files, memory, inspecting, transcode targets.
- [Creating and compressing](articles/creating-and-compressing.md): build a texture from pixels, compress with ASTC or Basis, write it out.
- [GPU upload](articles/gpu-upload.md): OpenGL, Vulkan and WebGPU.
- [Native library](articles/native-library.md): lookup order and `RIS_KTX2_NATIVE_PATH`.
- [API reference](api/index.md): every public type and member.

## Links

- Source: <https://github.com/luka712/ris-ktx2-csharp>
- Native library: <https://github.com/luka712/ris-ktx2-cpp>
- KTX-Software: <https://github.com/KhronosGroup/KTX-Software>
