# Changelog

## [0.3.0] - {{YYYY-MM-DD}}

Requires ris-ktx2-cpp 0.2.0 (breaking native ABI requirement: `ris_ktxBasisParams`, `ris_ktxAstcParams` and `ris_ktxTextureCreateInfo` grew in v0.2.0, so the managed package and native binaries must be updated together).

### Added
- Load from and write to memory and streams: `Ktx2Texture(byte[])`, `Ktx2Texture.FromMemory(ReadOnlySpan<byte>)`, `Ktx2Texture(Stream)`, `Ktx2Texture.FromStream(Stream)`, `WriteToMemory()`, `WriteToStream(Stream)`, `SetImageFromStream(...)`.
- Deferred loading: `DataSizeUncompressed`, `LoadImageData()`, `LoadImageData(Span<byte>)`, `LoadDeflatedImageData()`, `LoadDeflatedImageData(Span<byte>)` (textures created from memory without `TEXTURE_CREATE_LOAD_IMAGE_DATA_BIT` retain a native copy of the source buffer until disposed).
- Extended Basis Universal options on `KtxBasisParams` / `IKtxBasisParams` (`MaxEndpoints`, `EndpointRDOThreshold`, `MaxSelectors`, `SelectorRDOThreshold`, `NoEndpointRDO`, `NoSelectorRDO`, `PreSwizzle`, `UastcRDODictSize`, `UastcRDOMaxSmoothBlockErrorScale`, `UastcRDOMaxSmoothBlockStdDev`, `UastcRDODontFavorSimplerModes`, `UastcRDONoMultithreading`, `NoSSE`), `KtxAstcParams.Perceptual`, and `KtxTextureCreateInfo.Dfd`.
- Color metadata setters `SetTransferFunction(KhrDfTransfer)` and `SetPrimaries(KhrDfPrimaries)`, and uncompressed format conversion `ConvertCompact(VkFormat)`.
- Level/face iteration callbacks: `IterateLevels`, `IterateLevelFaces`, `IterateLoadLevelFaces` (`KtxIterateCallback`).
- Video metadata properties: `IsVideo`, `Duration`, `Timescale`, `Loopcount`.
- Static enum name helpers: `KtxStrings.GetSupercompressionSchemeString`, `KtxStrings.GetTranscodeFormatString` (plus `ToNativeString` extensions).
- `DecodeAstc()`, `NumLayers`, `IsArray`, `NumFaces`, `IsCubemap`, `TransferFunction` (`KhrDfTransfer`), `FormatInfo`.
  Create cube maps with `KtxTextureCreateInfo.NumFaces = 6`. `WGPUUpload` supports 1D, 2D, 2D arrays, 3D, cube maps
  and cube arrays (WebGPU rejects 1D arrays, 1D mipmaps and compressed 1D textures).
- Key-value metadata: `FindValue`, `FindStringValue`, `AddKVPair` (replaces an existing key), `AddKVPairString`, `DeleteKVPair`, `KVPairCount`, `GetKVPairs()` (`KtxKeyValuePair`), `GetRawKVData()` (needs `TEXTURE_CREATE_RAW_KVDATA_BIT`).
- `Depth`, `NumDimensions`, `IsCompressed`, `GenerateMipmaps`, `Orientation` (`KtxOrientation`, `KtxOrientationX/Y/Z`), `Primaries` (`KhrDfPrimaries`), `PremultipliedAlpha`, `NumComponents`, `GetComponentInfo`, `GetDfd()`.
- `GetLevelSize(level)`: byte size of a whole mip level (all layers, faces or depth slices), 0 for an out-of-range level.
- `TextureFormatInfo.FromVkFormat` / `TryFromVkFormat`: block layout of any `VkFormat`, read from libktx.
- `KtxAstcParams.Mode` (`KtxPackAstcEncoderMode`), `NormalMap` and `ThreadCount`.
- OpenGL upload: `KtxOpenGL.Load` and `Ktx2Texture.GLUpload`.
- Vulkan upload: `KtxVulkanDeviceInfo` (`Create` with `vkGetInstanceProcAddr`, or `CreateFromLoadedLoader`), `Ktx2Texture.VkUpload`, `KtxVulkanTexture` (with `Destruct`), `KtxVulkanFunctions` and the Vulkan enums it needs.
- WebGPU upload: `KtxWebGPU.Load`, `KtxWebGPU.GetTextureFormat`, `Ktx2Texture.WGPUUpload`, `WGPUTextureFormat`, `WGPUTextureUsage`.
- `KtxException` (carries the `KtxErrorCode` and libktx's error string) and `KtxError.GetString`.
- `KtxLogging` (native debug logging).
- Console example `examples/RisKtx2.Example`.
- `scripts/fetch-native.sh` / `scripts/fetch-native.ps1` download the native library from the ris-ktx2-cpp releases.
- `NativeResolver.LibraryPath` and the `RIS_KTX2_NATIVE_PATH` environment variable to point at a native library, e.g. a local build.
- CI runs the tests.
- API documentation: the package now ships its XML documentation (`GenerateDocumentationFile`) so IntelliSense shows descriptions, every public type and member is documented, and a DocFX site (`docs/`) with articles and the API reference can be built with `dotnet docfx docs/docfx.json` and is published to GitHub Pages.

### Changed
- Follows ris-ktx2-cpp `a364844`: the native `ris_ktxLoadWebGPU` is now `ris_ktxLoadWGPU` (header `ris_ktxWGPU.hpp`); the public C# name `KtxWebGPU.Load` is unchanged. The texture parameter of the P/Invoke declarations is named `This`, as in the C headers.
- `KtxWebGPU.GetTextureFormat` also maps `B8G8R8A8_UNORM`/`_SRGB` to `BGRA8Unorm`/`BGRA8UnormSrgb` and `A8B8G8R8_UNORM_PACK32`/`_SRGB_PACK32` to `RGBA8Unorm`/`RGBA8UnormSrgb`. `WGPUTextureFormat` gained `BGRA8Unorm`, `BGRA8UnormSrgb`, `R8Unorm/Snorm/Uint/Sint` and `RG8Unorm/Snorm/Uint/Sint`.
- The native C++ library moved to its own repository, [ris-ktx2-cpp](https://github.com/luka712/ris-ktx2-cpp). This repository now contains only the C# bindings.
- Native binaries for the five desktop RIDs (Windows x64/arm64, Linux x64/arm64, macOS arm64) are committed in `RisKtx2/runtimes/<rid>/native/` from the ris-ktx2-cpp v0.2.0 release (one library per platform; Windows DLLs require the Microsoft Visual C++ Redistributable); `scripts/fetch-native.sh` / `scripts/fetch-native.ps1` update them.
- Project renamed: `RisKtx2.Managed/RisKtx2/*` moved to the repository root (`RisKtx2.slnx`, `RisKtx2/`, `RisKtx2.Tests/`, `examples/`).
- Native call failures throw `KtxException` (a subclass of `Exception`) instead of `Exception`.
- `GetTextureFormatInfo(VkFormat)` supports every format libktx supports instead of five.
- `DeflateZstd` / `DeflateZLIB` throw on failure instead of ignoring the error.
- `KtxTextureCreateFlags` is a `[Flags]` enum.

### Fixed
- `ris_ktxAstcParams` layout now matches the native struct (`mode`, `normalMap`, `threadCount`).
- `ris_ktxTextureCreateInfo` booleans are marshaled as `uint32_t`, `size_t` values as `nuint`.
- Removed the binding for `ris_ktxTexture2_GetImageData`, which the native library does not export.

## [0.2.1] - {{YYYY-MM-DD}}

### Fixed
- Issue where alignment failed in certain scenarios.

## [0.2.0] - 2026-06-22

### Added
- Support for ASTC texture compression.

## [0.1.0] - 2026-05-25
- Initial release.
