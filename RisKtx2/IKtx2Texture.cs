namespace RisKtx2
{
    /// <summary>
    /// The KtxTexture class represents a texture loaded from a KTX file. 
    /// It provides methods for loading, transcoding, and retrieving texture data.
    /// The class manages the lifecycle of the native KTX texture object, ensuring that resources are properly released when the texture is no longer needed. 
    /// It also includes error handling to provide informative exceptions when operations fail, such as loading or transcoding errors.
    /// </summary>
    public interface IKtx2Texture : IDisposable
    {
        /// <summary>
        /// The file path to the .ktx or .ktx2 texture if it was loaded from a file.
        /// </summary>
        string? FilePath { get; }

        /// <summary>
        /// Gets the width of the texture.
        /// </summary>
        uint Width { get; }

        /// <summary>
        /// Gets the height of the texture.
        /// </summary>
        uint Height { get; }

        /// <summary>
        /// Gets the total size in bytes of the image data currently held by the texture
        /// (all mip levels, layers and faces). It changes after transcoding, compression and deflate.
        /// </summary>
        ulong DataSize { get; }

        /// <summary>
        /// Checks if the texture needs transcoding. 
        /// This is typically true for textures that are compressed using BasisU/ETC1S or UASTC formats 
        /// and have not yet been transcoded to a GPU-compatible format.
        /// </summary>
        bool NeedsTranscoding { get; }

        /// <summary>
        /// Gets the size in bytes of one image (a single layer, face or depth slice) at a mip level.
        /// Use <see cref="GetLevelSize"/> for the whole level. <c>mipLevel</c> must be less than <see cref="NumLevels"/>;
        /// the result is undefined otherwise.
        /// </summary>
        /// <param name="mipLevel">The mip level.</param>
        /// <returns>The size of one image in bytes.</returns>
        ulong GetImageSize(uint mipLevel);

        /// <summary>
        /// Gets the size in bytes of a whole mip level: all layers of an array, all 6 faces of a cube map,
        /// or all depth slices of a 3D texture. <see cref="GetImageSize"/> is the size of one image.
        /// </summary>
        /// <param name="level">The mip level, 0 for the base level.</param>
        /// <returns>The level size in bytes, or 0 if <paramref name="level"/> is out of range.</returns>
        ulong GetLevelSize(uint level);

        /// <summary>
        /// Gets the row pitch (the number of bytes between the start of one row of pixel data and the start of the next row) for a specific mip level.
        /// </summary>
        /// <param name="mipLevel">The mip level.</param>
        /// <returns>The row pitch in bytes. For block-compressed formats a row is one row of blocks.</returns>
        uint GetRowPitch(uint mipLevel);

        /// <summary>
        /// Transcode the basis texture to the specified transcoding format.
        /// </summary>
        /// <param name="transcodeFormat">The transcoding format.</param>
        /// <param name="transcodeFlags">The transcode flags.</param>
        void TranscodeBasis(KtxTranscodeFormat transcodeFormat,
            KtxTranscodeFlags transcodeFlags = KtxTranscodeFlags.NONE);

        /// <summary>
        /// Gets the offset of the image data for a specific level, layer, and face/slice of the texture.
        /// </summary>
        /// <param name="level">The mip level of the image.</param>
        /// <param name="layer">The array layer level of the image.</param>
        /// <param name="faceSlice">The cube map face or depth slice of the image. </param>
        /// <returns>The offset.</returns>
        ulong GetImageOffset(uint level, uint layer, uint faceSlice);

        /// <summary>
        /// Compresses the texture using the specified basis parameters.
        /// </summary>
        /// <param name="basisParams">The <see cref="IKtxBasisParams"/>.</param>
        void CompressBasis(IKtxBasisParams basisParams);

        /// <summary>
        /// Compresses a KTX2 texture using Basis Universal supercompression.
        ///
        /// The source images are encoded into Basis Universal format (typically ETC1S, depending on configuration)
        /// and stored in a supercompressed form inside the KTX2 container.
        ///
        /// This process replaces the original uncompressed image data and updates the texture metadata (including DFD)
        /// to reflect the new compressed state.
        ///
        /// <para/>
        /// After compression, the texture cannot be directly uploaded to the GPU. It must first be transcoded
        /// into a GPU-supported block-compressed format (such as ASTC, BC7, or ETC2) before use in rendering APIs.
        /// </summary>
        /// <param name="quality">
        /// Compression quality value in the range 1–255.
        /// If 0 is provided, a default value of 128 is used by the underlying implementation.
        /// Lower values produce faster compression and smaller files with lower quality.
        /// Higher values produce better quality but slower compression and larger output.
        /// </param>
        /// <exception cref="Exception">
        /// Thrown if the Basis compression operation fails.
        /// </exception>
        /// <remarks>
        /// Based on KTX-Software / libktx API:
        /// https://github.khronos.org/KTX-Software/libktx/group__writer.html#ga405c44d6daf8ddf83dc805810bf4f989
        /// </remarks>
        void CompressBasis(uint quality = 0);

        /// <summary>
        /// Encode and compress a ktx texture with uncompressed images to astc.
        /// The images are either encoded to ASTC block-compressed format.
        /// The encoded images replace the original images and the texture's fields including the DFD are modified to reflect the new state.
        /// Such textures can be directly uploaded to a GPU via a graphics API.
        /// </summary>
        /// <param name="quality">
        /// Compression quality, a value from 0 to 100.
        /// Higher=higher quality/slower speed.
        /// Lower=lower quality/faster speed.
        /// </param>
        void CompressAstc(uint quality);

        /// <summary>
        /// Deflate the data in a ktxTexture2 object using miniz (ZLIB).
        /// The texture's levelIndex, dataSize, DFD, data pointer, and supercompressionScheme
        /// will all be updated after successful deflation to reflect the deflated data.
        /// </summary>
        /// <param name="compressionLevel">
        /// Set speed vs. compression ratio trade-off.
        /// Values between 1 and 9 are accepted.
        /// The lower the level, the faster.</param>
        void DeflateZLIB(uint compressionLevel);

        /// <summary>
        /// Deflate the data in a ktxTexture2 object using Zstandard.
        /// The texture's levelIndex, dataSize, DFD, data pointer, and supercompressionScheme will
        /// all be updated after successful deflation to reflect the deflated data.
        /// </summary>
        /// <param name="compressionLevel">
        /// Set speed vs. compression ratio trade-off. Values between 1 and 22 are accepted.
        /// The lower the level, the faster.
        /// Values above 20 should be used with caution as they require more memory.
        /// </param>
        void DeflateZstd( uint compressionLevel);
        
        /// <summary>
        /// Gets a pointer to the native image data, advanced by <paramref name="offset"/> bytes.
        /// Use <see cref="GetImageOffset"/> to find the offset of a level, layer and face. The memory is owned
        /// by the texture: do not free it and do not use it after the texture is disposed.
        /// </summary>
        /// <param name="offset">The byte offset from the start of the image data.</param>
        /// <returns>The pointer to the data at the offset.</returns>
        IntPtr GetTextureData(ulong offset = 0);

        /// <summary>
        /// Gets the texture data from the native KTX texture object.
        /// </summary>
        /// <param name="level">The mipmap level.</param>
        /// <param name="layer">The array layer.</param>
        /// <param name="faceSlice">The face or slice index.</param>
        /// <returns>The texture data as a byte array.</returns>
        byte[] GetTextureDataAsByteArray(uint level = 0, uint layer = 0, uint faceSlice = 0);

        /// <summary>
        /// Gets the number of mip levels stored in the texture (1 if it has no mipmaps).
        /// If <see cref="GenerateMipmaps"/> is true, the remaining levels are meant to be generated on upload.
        /// </summary>
        uint NumLevels { get; }

        /// <summary>
        /// Gets the number of array layers. This is 1 for a texture that is not an array; use <see cref="IsArray"/> to tell them apart.
        /// </summary>
        uint NumLayers { get; }

        /// <summary>
        /// Gets whether the texture is an array texture.
        /// </summary>
        bool IsArray { get; }

        /// <summary>
        /// Gets the number of faces. This is 6 for a cube map and 1 otherwise.
        /// </summary>
        uint NumFaces { get; }

        /// <summary>
        /// Gets whether the texture is a cube map.
        /// </summary>
        bool IsCubemap { get; }

        /// <summary>
        /// Gets the base depth of the texture in pixels. This is 1 for a texture created with <see cref="KtxTextureCreateInfo"/>
        /// and may be 0 for a 2D texture loaded from a file whose header has a pixel depth of 0.
        /// </summary>
        uint Depth { get; }

        /// <summary>
        /// Gets the number of dimensions of the texture: 1, 2 or 3.
        /// </summary>
        uint NumDimensions { get; }

        /// <summary>
        /// Gets whether the format of the texture is block-compressed.
        /// </summary>
        bool IsCompressed { get; }

        /// <summary>
        /// Gets whether mipmaps should be generated when the texture is uploaded to a graphics API.
        /// </summary>
        bool GenerateMipmaps { get; }

        /// <summary>
        /// Gets the logical orientation of the images. libktx fills it from the <c>KTXorientation</c> metadata
        /// when a texture is loaded; without that metadata (including a newly created texture) it is
        /// <see cref="KtxOrientationX.RIGHT"/>, <see cref="KtxOrientationY.DOWN"/>, <see cref="KtxOrientationZ.OUT"/>.
        /// Adding <c>KTXorientation</c> to a texture does not change this value until the texture is written and loaded again.
        /// </summary>
        KtxOrientation Orientation { get; }

        /// <summary>
        /// Gets the color primaries of the images from the DFD.
        /// </summary>
        KhrDfPrimaries Primaries { get; }

        /// <summary>
        /// Gets whether the DFD marks the alpha of the images as premultiplied.
        /// </summary>
        bool PremultipliedAlpha { get; }

        /// <summary>
        /// Gets the number of color components of the format (for example 4 for RGBA).
        /// </summary>
        uint NumComponents { get; }

        /// <summary>
        /// Gets the number of color components and the size of one component in bytes.
        /// </summary>
        /// <param name="numComponents">Receives the number of components.</param>
        /// <param name="componentByteLength">Receives the size of one component in bytes.</param>
        void GetComponentInfo(out uint numComponents, out uint componentByteLength);

        /// <summary>
        /// Gets a copy of the Khronos Data Format descriptor (DFD), including its leading 32-bit total-size word.
        /// </summary>
        /// <returns>The DFD bytes, or an empty array if the texture has none.</returns>
        byte[] GetDfd();

        /// <summary>
        /// Gets the number of key-value metadata pairs.
        /// </summary>
        uint KVPairCount { get; }

        /// <summary>
        /// Gets all key-value metadata pairs, in libktx's hash list order (not necessarily sorted).
        /// </summary>
        /// <returns>A copy of every pair.</returns>
        IReadOnlyList<KtxKeyValuePair> GetKVPairs();

        /// <summary>
        /// Finds the value of a key-value metadata pair.
        /// </summary>
        /// <param name="key">The key, for example <c>KTXwriter</c>.</param>
        /// <returns>A copy of the value bytes (string values include their trailing NUL), or null if the key is not present.</returns>
        byte[]? FindValue(string key);

        /// <summary>
        /// Finds a string value of a key-value metadata pair.
        /// </summary>
        /// <param name="key">The key, for example <c>KTXwriter</c>.</param>
        /// <returns>The value decoded as UTF-8 without the trailing NUL, or null if the key is not present.</returns>
        string? FindStringValue(string key);

        /// <summary>
        /// Adds a key-value metadata pair. KTX2 requires unique keys: an existing pair with the same key is replaced.
        /// The pair is written by <see cref="WriteToMemory"/> and file writes.
        /// </summary>
        /// <param name="key">The UTF-8 key.</param>
        /// <param name="value">The value bytes.</param>
        /// <exception cref="ArgumentException">Thrown if <paramref name="key"/> is null or empty.</exception>
        void AddKVPair(string key, ReadOnlySpan<byte> value);

        /// <summary>
        /// Adds a string key-value metadata pair (the stored value includes the trailing NUL, as KTX2 requires for strings
        /// such as <c>KTXwriter</c>, <c>KTXorientation</c> and <c>KTXswizzle</c>). An existing pair with the same key is replaced.
        /// </summary>
        /// <param name="key">The UTF-8 key.</param>
        /// <param name="value">The string value.</param>
        /// <exception cref="ArgumentException">Thrown if <paramref name="key"/> is null or empty.</exception>
        void AddKVPairString(string key, string value);

        /// <summary>
        /// Deletes a key-value metadata pair. Does nothing if the key is not present.
        /// </summary>
        /// <param name="key">The key.</param>
        void DeleteKVPair(string key);

        /// <summary>
        /// Gets a copy of libktx's raw key-value data block. It is only available when the texture was loaded with
        /// <see cref="KtxTextureCreateFlags.TEXTURE_CREATE_RAW_KVDATA_BIT"/>; use <see cref="GetKVPairs"/> otherwise.
        /// </summary>
        /// <returns>The raw block, or null if it was not loaded.</returns>
        byte[]? GetRawKVData();

        /// <summary>
        /// Gets the transfer function (OETF) of the images from the DFD.
        /// <see cref="KhrDfTransfer.SRGB"/> means sRGB-encoded color, <see cref="KhrDfTransfer.LINEAR"/> means linear.
        /// </summary>
        KhrDfTransfer TransferFunction { get; }

        /// <summary>
        /// Gets the block layout of the texture's <see cref="VkFormat"/>, or null if the format is
        /// <see cref="RisKtx2.VkFormat.UNDEFINED"/> (e.g. a Basis Universal texture that still needs transcoding).
        /// </summary>
        TextureFormatInfo? FormatInfo { get; }

        /// <summary>
        /// Serializes the texture to a complete KTX2 file in memory.
        /// </summary>
        /// <returns>The KTX2 file bytes.</returns>
        byte[] WriteToMemory();

        /// <summary>
        /// Decodes ASTC block-compressed image data back to uncompressed RGBA8, in place.
        /// The <see cref="VkFormat"/> becomes <c>R8G8B8A8_UNORM</c> or <c>R8G8B8A8_SRGB</c>, matching the transfer function.
        /// </summary>
        void DecodeAstc();

        /// <summary>
        /// Gets the Vulkan format of the texture.
        /// </summary>
        VkFormat VkFormat { get; }

        /// <summary>
        /// Gets the KHR Data Format color model of the texture.
        /// This describes how the color channels are interpreted (e.g. RGBSDA, UASTC, ETC1S, ASTC).
        /// </summary>
        KhrDfModel ColorModel { get; }

        /// <summary>
        /// Get a TextureFormatInfo instance based on the provided KtxTranscodeFormat.
        /// </summary>
        /// <param name="format">The <see cref="KtxTranscodeFormat"/>.</param>
        /// <returns>The <see cref="TextureFormatInfo"/>.</returns>
        TextureFormatInfo GetTextureFormatInfo(KtxTranscodeFormat format);

        /// <summary>
        /// Creates an independent deep copy of the texture, including image data and metadata.
        /// The returned texture owns its own native resources and must be disposed separately.
        /// </summary>
        /// <returns>A new <see cref="IKtx2Texture"/> that is a copy of this texture.</returns>
        IKtx2Texture CreateCopy();

        /// <summary>
        /// Gets the uncompressed size in bytes of the texture's image data (wraps <c>ris_ktxTexture2_GetDataSizeUncompressed</c>).
        /// </summary>
        ulong DataSizeUncompressed => throw new NotSupportedException();

        /// <summary>
        /// Loads deferred image data into the texture's internal buffer (wraps <c>ris_ktxTexture2_LoadImageData</c>).
        /// </summary>
        void LoadImageData() => throw new NotSupportedException();

        /// <summary>
        /// Loads deferred image data into <paramref name="destination"/> (wraps <c>ris_ktxTexture2_LoadImageData</c>).
        /// </summary>
        /// <param name="destination">Buffer to receive the image data.</param>
        void LoadImageData(Span<byte> destination) => throw new NotSupportedException();

        /// <summary>
        /// Loads deferred supercompressed image data (still deflated) into the texture's internal buffer
        /// (wraps <c>ris_ktxTexture2_LoadDeflatedImageData</c>).
        /// </summary>
        void LoadDeflatedImageData() => throw new NotSupportedException();

        /// <summary>
        /// Loads deferred supercompressed image data (still deflated) into <paramref name="destination"/>
        /// (wraps <c>ris_ktxTexture2_LoadDeflatedImageData</c>).
        /// </summary>
        /// <param name="destination">Buffer to receive the deflated image data.</param>
        void LoadDeflatedImageData(Span<byte> destination) => throw new NotSupportedException();

        /// <summary>
        /// Sets the transfer function in the texture's DFD (wraps <c>ris_ktxTexture2_SetTransferFunction</c>).
        /// </summary>
        /// <param name="transferFunction">The transfer function to set.</param>
        void SetTransferFunction(KhrDfTransfer transferFunction) => throw new NotSupportedException();

        /// <summary>
        /// Sets the color primaries in the texture's DFD (wraps <c>ris_ktxTexture2_SetPrimaries</c>).
        /// </summary>
        /// <param name="primaries">The color primaries to set.</param>
        void SetPrimaries(KhrDfPrimaries primaries) => throw new NotSupportedException();

        /// <summary>
        /// Converts an uncompressed texture to a compact Vulkan format, returning a new texture
        /// (wraps <c>ris_ktxTexture2_ConvertCompact</c>).
        /// </summary>
        /// <param name="vkFormat">The target Vulkan format.</param>
        /// <returns>The newly created converted texture. The caller is responsible for disposing it.</returns>
        IKtx2Texture ConvertCompact(VkFormat vkFormat) => throw new NotSupportedException();

        /// <summary>
        /// Iterates over mip levels of a loaded texture (wraps <c>ris_ktxTexture2_IterateLevels</c>).
        /// </summary>
        /// <param name="callback">Callback invoked for each mip level.</param>
        void IterateLevels(KtxIterateCallback callback) => throw new NotSupportedException();

        /// <summary>
        /// Iterates over mip levels and faces of a loaded texture (wraps <c>ris_ktxTexture2_IterateLevelFaces</c>).
        /// </summary>
        /// <param name="callback">Callback invoked for each mip level and face.</param>
        void IterateLevelFaces(KtxIterateCallback callback) => throw new NotSupportedException();

        /// <summary>
        /// Iterates over mip levels and faces, loading each image from the underlying stream
        /// (wraps <c>ris_ktxTexture2_IterateLoadLevelFaces</c>).
        /// </summary>
        /// <param name="callback">Callback invoked for each loaded mip level and face.</param>
        void IterateLoadLevelFaces(KtxIterateCallback callback) => throw new NotSupportedException();

        /// <summary>
        /// Gets a value indicating whether the texture contains video metadata (wraps <c>ris_ktxTexture2_IsVideo</c>).
        /// </summary>
        bool IsVideo => false;

        /// <summary>
        /// Gets the video duration in <see cref="Timescale"/> units, or 0 if not a video (wraps <c>ris_ktxTexture2_GetDuration</c>).
        /// </summary>
        uint Duration => 0;

        /// <summary>
        /// Gets the video timescale in ticks per second, or 0 if not a video (wraps <c>ris_ktxTexture2_GetTimescale</c>).
        /// </summary>
        uint Timescale => 0;

        /// <summary>
        /// Gets the video loop count, or 0 if not a video (wraps <c>ris_ktxTexture2_GetLoopcount</c>).
        /// </summary>
        uint Loopcount => 0;

        /// <summary>
        /// Writes the texture in KTX2 format to <paramref name="destination"/> without closing the stream.
        /// </summary>
        /// <param name="destination">The writable stream to write KTX2 bytes to.</param>
        void WriteToStream(Stream destination) => throw new NotSupportedException();

        /// <summary>
        /// Sets image data for a mip level, layer and face/slice by reading <paramref name="srcSize"/> bytes
        /// from <paramref name="source"/> without closing the stream.
        /// </summary>
        /// <param name="level">The mip level index.</param>
        /// <param name="layer">The array layer index.</param>
        /// <param name="faceSlice">The cube face or depth slice index.</param>
        /// <param name="source">The readable stream containing the image bytes.</param>
        /// <param name="srcSize">The number of bytes to read from <paramref name="source"/>.</param>
        void SetImageFromStream(uint level, uint layer, uint faceSlice, Stream source, uint srcSize) =>
            throw new NotSupportedException();
    }
}
