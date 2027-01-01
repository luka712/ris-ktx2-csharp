# Creating and compressing

## Create a texture from pixels

```csharp
using RisKtx2;

var image = new StbImageLoader().Load("assets/test.png");   // RGBA8, loaded with stb_image

using var texture = new Ktx2Texture(new KtxTextureCreateInfo
{
    BaseWidth  = (uint)image.Width,
    BaseHeight = (uint)image.Height,
    VkFormat   = VkFormat.R8G8B8A8_SRGB,
});

texture.SetImageFromMemory(level: 0, layer: 0, faceSlice: 0, image.Bytes, (uint)image.Bytes.Length);
```

<xref:RisKtx2.StbImageLoader> is a small helper for PNG, JPG and other formats. It is not needed if you already have raw pixels.
<xref:RisKtx2.KtxTextureCreateInfo> also sets the number of mip levels, array layers, faces, and an optional custom `Dfd` (when `VkFormat` is `VkFormat.UNDEFINED`). For a cube map set `NumFaces = 6` and
fill each face (order +X, -X, +Y, -Y, +Z, -Z) with `SetImageFromMemory(level, layer: 0, face, ...)` or `SetImageFromStream(...)`.

> `srcSize` is the number of bytes of one image at that level (see `GetImageSize`). Never pass more than `src.Length`: the size is not checked against the array. The texture must have image storage, which is allocated by default (<xref:RisKtx2.KtxTextureCreateStorage>).

## Compress with ASTC

```csharp
texture.CompressAstc(new KtxAstcParams
{
    BlockDimension = KtxPackAstcBlockDimension.KTX_PACK_ASTC_BLOCK_DIMENSION_6X6,
    QualityLevel   = KtxPackAstcQualityLevels.MEDIUM,
    Mode           = KtxPackAstcEncoderMode.LDR,
    ThreadCount    = (uint)Environment.ProcessorCount,
});
```

Larger blocks give a smaller file and lower quality (ASTC always uses 128 bits per block). There are shorter overloads:
`CompressAstc(KtxPackAstcQualityLevels)` and `CompressAstc(uint quality)`. <xref:RisKtx2.KtxAstcParams> also covers HDR mode, normal maps, and perceptual optimization (`Perceptual`).

## Compress with Basis Universal

```csharp
texture.CompressBasis(new KtxBasisParams { Uastc = true });   // UASTC; leave Uastc off for ETC1S
// or the quick form:
// texture.CompressBasis(quality: 128);
```

Basis Universal output is later transcoded to the GPU format at load time, see [Loading and transcoding](loading-and-transcoding.md).
<xref:RisKtx2.KtxBasisParams> exposes the ETC1S compression level, quality, endpoint/selector limits and RDO thresholds, UASTC flags (<xref:RisKtx2.KtxUastcFlags>) and RDO tuning, `PreSwizzle`, thread count, normal-map mode, and `NoSSE`.

## Supercompression

Zstandard or ZLIB can be applied on top of the compressed data:

```csharp
texture.DeflateZstd(10);    // levels 1-22, higher is slower and smaller
// texture.DeflateZLIB(6);  // levels 1-9
```

## Write it out

```csharp
texture.WriteToNamedFile("assets/test.ktx2");
byte[] ktx2Bytes = texture.WriteToMemory();
texture.WriteToStream(outputStream); // leaves outputStream open
```

`WriteToMemory` returns a complete `.ktx2` file. Load it back with `new Ktx2Texture(ktx2Bytes)` or `Ktx2Texture.FromStream(stream)`.

## Metadata

Key-value metadata such as `KTXwriter` can be added before writing:

```csharp
texture.AddKVPairString("KTXwriter", "MyTool 1.0");
```

Adding a key that already exists replaces it.

## Color metadata and compact conversion

You can update the texture's DFD color metadata directly, or convert an uncompressed texture to a more compact Vulkan format:

```csharp
texture.SetTransferFunction(KhrDfTransfer.LINEAR);
texture.SetPrimaries(KhrDfPrimaries.BT709);

using Ktx2Texture compact = texture.ConvertCompact(VkFormat.R5G6B5_UNORM_PACK16);
```
