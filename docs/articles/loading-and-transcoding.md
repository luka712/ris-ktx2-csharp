# Loading and transcoding

## Loading

```csharp
// From a file:
using var fromFile = new Ktx2Texture("assets/wall.ktx2");

// From memory:
byte[] bytes = File.ReadAllBytes("assets/wall.ktx2");
using var fromBytes = new Ktx2Texture(bytes);
using var fromSpan = Ktx2Texture.FromMemory(bytes.AsSpan());

// From a Stream (stream is left open):
using var fromStream = Ktx2Texture.FromStream(stream);
```

Both take optional <xref:RisKtx2.KtxTextureCreateFlags>. The default loads the image data.

## Inspecting a texture

| Question | Member |
| --- | --- |
| Size | `Width`, `Height`, `Depth`, `NumDimensions` |
| Mip levels, array layers, faces | `NumLevels`, `NumLayers` (`IsArray`), `NumFaces` (`IsCubemap`) |
| Format | `VkFormat`, `FormatInfo`, `IsCompressed`, `NumComponents` |
| Color | `ColorModel`, `TransferFunction` (sRGB or linear), `Primaries`, `PremultipliedAlpha` |
| Compression | `SupercompressionScheme`, `NeedsTranscoding` |
| Sizes and offsets | `GetImageSize`, `GetLevelSize`, `GetRowPitch`, `GetImageOffset`, `DataSize` |
| Metadata | `FindValue`, `FindStringValue`, `GetKVPairs`, `AddKVPair`, `DeleteKVPair` |
| Orientation | `Orientation`: defaults to right, down, out when the file has no `KTXorientation` |
| Video | `IsVideo`, `Duration`, `Timescale`, `Loopcount` |
| Enum names | `KtxStrings.GetSupercompressionSchemeString`, `KtxStrings.GetTranscodeFormatString` |

`GetImageSize` is the size of one image (one layer, face or depth slice) of a level. `GetLevelSize` is the size of the whole
level: all layers, all 6 faces of a cube map or all depth slices. Pass a level less than `NumLevels`.

## Reading pixel data

Image data is addressed by level, layer and face (or depth slice):

```csharp
ulong offset = texture.GetImageOffset(level: 0, layer: 0, faceSlice: 0);
IntPtr data = texture.GetTextureData(offset);   // owned by the texture, do not free
ulong size = texture.GetImageSize(0);

byte[] copy = texture.GetTextureDataAsByteArray(level: 0, layer: 0, faceSlice: 0);
```

## Transcoding

Textures compressed with Basis Universal (ETC1S or UASTC supercompression) cannot be sampled by a GPU directly.
`NeedsTranscoding` is true for them. Transcode to a format your GPU supports:

```csharp
if (texture.NeedsTranscoding)
{
    texture.TranscodeBasis(KtxTranscodeFormat.BC7_RGBA);
}
```

After transcoding, `VkFormat`, the data and the sizes reflect the new format. Typical targets:

| Target | Typical hardware |
| --- | --- |
| <xref:RisKtx2.KtxTranscodeFormat.BC7_RGBA>, <xref:RisKtx2.KtxTranscodeFormat.BC3_RGBA> | Desktop GPUs |
| <xref:RisKtx2.KtxTranscodeFormat.ETC2_RGBA> | Many mobile GPUs |
| <xref:RisKtx2.KtxTranscodeFormat.ASTC_4X4_RGBA> | Mobile GPUs, Apple silicon |
| <xref:RisKtx2.KtxTranscodeFormat.RGBA32> | Everything (uncompressed) |

`TranscodeBasis` also takes <xref:RisKtx2.KtxTranscodeFlags>. Sampling an sRGB texture transcoded to a format without an sRGB variant
(BC4, BC5, ETC2 EAC R11/RG11, RGB565, BGR565, RGBA4444) does not give correct results; see the remarks on
<xref:RisKtx2.KtxTranscodeFormat>.

`GPU upload` does not transcode for you, so transcode first. See [GPU upload](gpu-upload.md).

## Decoding ASTC

`DecodeAstc()` decodes an ASTC block-compressed texture back to uncompressed RGBA8 in place.

## Deferred loading and iterating levels

Pass `KtxTextureCreateFlags.NO_FLAGS` to load only the header and metadata first, then load image data on demand (when loading from memory or a stream, RisKtx2 keeps an internal native copy of the source bytes until the texture is disposed):

```csharp
using var deferred = new Ktx2Texture("assets/wall.ktx2", KtxTextureCreateFlags.NO_FLAGS);
ulong uncompressedSize = deferred.DataSizeUncompressed;

deferred.LoadImageData(); // or deferred.LoadImageData(destinationSpan)
// For supercompressed textures, LoadDeflatedImageData() loads the still-deflated payload.
```

You can also walk levels and faces via callbacks (`IterateLevels`, `IterateLevelFaces`, and `IterateLoadLevelFaces` for deferred textures):

```csharp
texture.IterateLevelFaces((mipLevel, face, width, height, depth, pixels) =>
{
    // pixels is valid only during the callback
    return KtxErrorCode.KTX_SUCCESS;
});
```
