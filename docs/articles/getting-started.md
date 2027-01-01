# Getting started

## Requirements

- .NET 10 SDK.
- The native `ris_ktx2` library for your platform. The NuGet package ships it for Windows x64/arm64, Linux x64/arm64
  and macOS Apple Silicon (arm64; Intel Macs are not supported). See [Native library](native-library.md).

## Reference the library

Use the `RisKtx2` NuGet package, or add a project reference to `RisKtx2/RisKtx2.csproj` from the
[repository](https://github.com/luka712/ris-ktx2-csharp). The native binaries for the five desktop platforms are committed
in `RisKtx2/runtimes/<rid>/native/` and are copied to your output directory.

## Your first texture

```csharp
using RisKtx2;

using var texture = new Ktx2Texture("assets/wall_basis_uastc.ktx2");

Console.WriteLine($"{texture.Width} x {texture.Height}, {texture.NumLevels} levels, {texture.NumLayers} layers, {texture.NumFaces} faces (cubemap: {texture.IsCubemap})");
Console.WriteLine($"{texture.VkFormat}, {texture.TransferFunction}, {texture.SupercompressionScheme}");
```

The constructor loads the file and the image data. Pass <xref:RisKtx2.KtxTextureCreateFlags> to change what is loaded, for example
to read only the metadata without the pixels.

## Disposal

<xref:RisKtx2.Ktx2Texture> owns a native texture object. It implements `IDisposable`: use a `using` declaration or call
`Dispose()` when you are done. After disposal, pointers returned by <xref:RisKtx2.IKtx2Texture.GetTextureData*> must not be used.

## Errors

Native failures surface as <xref:RisKtx2.KtxException>. Its <xref:RisKtx2.KtxException.ErrorCode> is the libktx
<xref:RisKtx2.KtxErrorCode>, and the message includes libktx's own description. A missing file is reported as a
`FileNotFoundException`.

```csharp
try
{
    using var texture = new Ktx2Texture("missing.ktx2");
}
catch (FileNotFoundException)
{
    // the file does not exist
}
catch (KtxException ex)
{
    Console.WriteLine($"{ex.ErrorCode}: {ex.Message}");
}
```

## Logging

`KtxLogging.Enable()` turns on native debug logging to a file (default `ris_ktx2.log`):

```csharp
KtxLogging.Enable("ris_ktx2.log");
```

## Examples

The `examples/` folder has a console example (inspect, load from memory, transcode, compress) and viewers for OpenTK (OpenGL),
Silk.NET OpenGL, Silk.NET Vulkan and Silk.NET WebGPU.
