using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using RisKtx2.Native;
using RisKtx2.Vulkan;
using static RisKtx2.Native.RisKtx2;

namespace RisKtx2;

/// <summary>
/// Callback invoked for each image visited by <see cref="Ktx2Texture.IterateLevels"/>,
/// <see cref="Ktx2Texture.IterateLevelFaces"/> or <see cref="Ktx2Texture.IterateLoadLevelFaces"/>.
/// </summary>
/// <param name="mipLevel">The mip level index (0 is the base level).</param>
/// <param name="face">The cube face index (0 for non-cubemaps, 0..5 for cubemaps).</param>
/// <param name="width">Width of the image in pixels.</param>
/// <param name="height">Height of the image in pixels.</param>
/// <param name="depth">Depth of the image in pixels (1 for 1D/2D textures).</param>
/// <param name="pixels">
/// The image bytes for this level/face. The span is only valid for the duration of the callback;
/// copy the bytes if you need to keep them.
/// </param>
/// <returns>
/// <see cref="KtxErrorCode.KTX_SUCCESS"/> to continue iterating, or another <see cref="KtxErrorCode"/>
/// to stop iteration and propagate that error.
/// </returns>
public delegate KtxErrorCode KtxIterateCallback(
    int mipLevel,
    int face,
    int width,
    int height,
    int depth,
    ReadOnlySpan<byte> pixels);

/// <summary>
/// The KtxTexture class represents a texture loaded from a KTX file. 
/// It provides methods for loading, transcoding, and retrieving texture data.
/// The class manages the lifecycle of the native KTX texture object, ensuring that resources are properly released when the texture is no longer needed. 
/// It also includes error handling to provide informative exceptions when operations fail, such as loading or transcoding errors.
/// </summary>
public class Ktx2Texture : IKtx2Texture
{
    /// <summary>
    /// The constructor for the KtxTexture class. It attempts to load a KTX texture from the specified file path. 
    /// If the loading process fails, it throws an exception with a descriptive error message.
    /// </summary>
    /// <param name="filePath">The file path to the .ktx or .ktx2 texture.</param>
    /// <param name="createFlags">The <see cref="KtxTextureCreateFlags"/>. By default, it is <c>TEXTURE_CREATE_LOAD_IMAGE_DATA_BIT</c>.</param>
    /// <exception cref="Exception">
    /// If the texture fails to load from the specified file path, an exception is thrown with details about the failure.
    /// </exception>
    public Ktx2Texture(string filePath,
        KtxTextureCreateFlags createFlags = KtxTextureCreateFlags.TEXTURE_CREATE_LOAD_IMAGE_DATA_BIT)
    {
        NativeResolver.Setup();
        FilePath = filePath;

        TexturePtr = IntPtr.Zero;

        KtxErrorCode errorCode = ris_ktxTexture2_CreateFromNamedFile(FilePath, createFlags, out IntPtr texture);
        if (errorCode == KtxErrorCode.KTX_FILE_OPEN_FAILED)
        {
            throw new FileNotFoundException($"The specified KTX file '{FilePath}' could not be found.");
        }
        else if (errorCode != KtxErrorCode.KTX_SUCCESS)
        {
            throw new KtxException(errorCode, $"Failed to load KTX texture from '{FilePath}'.");
        }

        TexturePtr = texture;
    }

    /// <summary>
    /// Creates a KTX texture using the specified creation information.
    /// </summary>
    /// <param name="createInfo">The <see cref="KtxTextureCreateInfo"/>.</param>
    /// <param name="storageAllocation">The <see cref="KtxTextureCreateStorage"/>.</param>
    /// <exception cref="Exception">
    /// Throws an exception if the texture creation fails, providing details about the error code returned by the native function.
    /// </exception>
    public unsafe Ktx2Texture(
        KtxTextureCreateInfo createInfo,
        KtxTextureCreateStorage storageAllocation = KtxTextureCreateStorage.ALLOC_STORAGE)
    {
        NativeResolver.Setup();
        TexturePtr = IntPtr.Zero;
        uint storageAllocValue = (uint)storageAllocation;
        KtxErrorCode errorCode;
        IntPtr texture;

        if (createInfo.Dfd is { Length: > 0 } dfd)
        {
            fixed (uint* pDfd = dfd)
            {
                var nativeCreateInfo = createInfo.ToNative((IntPtr)pDfd);
                errorCode = ris_ktxTexture2_Create(nativeCreateInfo, storageAllocValue, out texture);
            }
        }
        else
        {
            var nativeCreateInfo = createInfo.ToNative();
            errorCode = ris_ktxTexture2_Create(nativeCreateInfo, storageAllocValue, out texture);
        }

        if (errorCode != KtxErrorCode.KTX_SUCCESS)
        {
            throw new InvalidOperationException($"Failed to create KTX texture. Error code: {errorCode}");
        }

        TexturePtr = texture;
    }

    private IntPtr _deferredMemoryBuffer;

    /// <summary>
    /// Loads a KTX2 texture from the bytes of a .ktx2 file in memory (wraps <c>ris_ktxTexture2_CreateFromMemory</c>).
    /// When <paramref name="createFlags"/> omits <see cref="KtxTextureCreateFlags.TEXTURE_CREATE_LOAD_IMAGE_DATA_BIT"/>,
    /// an internal native copy of <paramref name="data"/> is kept alive until this texture is disposed so deferred loading works safely.
    /// </summary>
    /// <param name="data">The KTX2 file bytes.</param>
    /// <param name="createFlags">The <see cref="KtxTextureCreateFlags"/>. By default, it is <c>TEXTURE_CREATE_LOAD_IMAGE_DATA_BIT</c>.</param>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="data"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown if <paramref name="data"/> is empty.</exception>
    /// <exception cref="KtxException">Thrown if the data is not a valid KTX2 file.</exception>
    public Ktx2Texture(byte[] data,
        KtxTextureCreateFlags createFlags = KtxTextureCreateFlags.TEXTURE_CREATE_LOAD_IMAGE_DATA_BIT)
    {
        ArgumentNullException.ThrowIfNull(data);
        (TexturePtr, _deferredMemoryBuffer) = CreateFromMemory(data, createFlags);
    }

    /// <summary>
    /// Loads a KTX2 texture from a readable <see cref="Stream"/> without closing it.
    /// The stream is read from its current position to the end.
    /// </summary>
    /// <param name="stream">Readable stream containing KTX2 file bytes.</param>
    /// <param name="createFlags">The <see cref="KtxTextureCreateFlags"/>. By default, it is <c>TEXTURE_CREATE_LOAD_IMAGE_DATA_BIT</c>.</param>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="stream"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown if <paramref name="stream"/> is not readable or contains no data.</exception>
    /// <exception cref="KtxException">Thrown if the stream data is not a valid KTX2 file.</exception>
    public Ktx2Texture(Stream stream,
        KtxTextureCreateFlags createFlags = KtxTextureCreateFlags.TEXTURE_CREATE_LOAD_IMAGE_DATA_BIT)
    {
        byte[] bytes = ReadAllBytesFromStream(stream);
        (TexturePtr, _deferredMemoryBuffer) = CreateFromMemory(bytes, createFlags);
    }

    /// <summary>
    /// Loads a KTX2 texture from the bytes of a .ktx2 file in memory (wraps <c>ris_ktxTexture2_CreateFromMemory</c>).
    /// When <paramref name="createFlags"/> omits <see cref="KtxTextureCreateFlags.TEXTURE_CREATE_LOAD_IMAGE_DATA_BIT"/>,
    /// an internal native copy of <paramref name="data"/> is kept alive until the returned texture is disposed.
    /// </summary>
    /// <param name="data">The KTX2 file bytes.</param>
    /// <param name="createFlags">The <see cref="KtxTextureCreateFlags"/>.</param>
    /// <returns>The loaded texture.</returns>
    /// <exception cref="ArgumentException">Thrown if <paramref name="data"/> is empty.</exception>
    /// <exception cref="KtxException">Thrown if the data is not a valid KTX2 file.</exception>
    public static Ktx2Texture FromMemory(ReadOnlySpan<byte> data,
        KtxTextureCreateFlags createFlags = KtxTextureCreateFlags.TEXTURE_CREATE_LOAD_IMAGE_DATA_BIT)
    {
        var (texturePtr, deferredBuffer) = CreateFromMemory(data, createFlags);
        return new Ktx2Texture(texturePtr, deferredBuffer);
    }

    /// <summary>
    /// Loads a KTX2 texture from a readable <see cref="Stream"/> without closing it.
    /// The stream is read from its current position to the end.
    /// </summary>
    /// <param name="stream">Readable stream containing KTX2 file bytes.</param>
    /// <param name="createFlags">The <see cref="KtxTextureCreateFlags"/>.</param>
    /// <returns>The loaded texture.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="stream"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown if <paramref name="stream"/> is not readable or contains no data.</exception>
    /// <exception cref="KtxException">Thrown if the stream data is not a valid KTX2 file.</exception>
    public static Ktx2Texture FromStream(Stream stream,
        KtxTextureCreateFlags createFlags = KtxTextureCreateFlags.TEXTURE_CREATE_LOAD_IMAGE_DATA_BIT)
    {
        return new Ktx2Texture(stream, createFlags);
    }

    private static byte[] ReadAllBytesFromStream(Stream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);
        if (!stream.CanRead)
        {
            throw new ArgumentException("The stream must be readable.", nameof(stream));
        }

        using var ms = new MemoryStream();
        stream.CopyTo(ms);
        return ms.ToArray();
    }

    private static unsafe (IntPtr TexturePtr, IntPtr DeferredBuffer) CreateFromMemory(
        ReadOnlySpan<byte> data,
        KtxTextureCreateFlags createFlags)
    {
        if (data.IsEmpty)
        {
            throw new ArgumentException("The KTX2 data must not be empty.", nameof(data));
        }

        NativeResolver.Setup();
        bool loadImmediately = (createFlags & KtxTextureCreateFlags.TEXTURE_CREATE_LOAD_IMAGE_DATA_BIT) != 0;

        if (loadImmediately)
        {
            fixed (byte* bytes = data)
            {
                KtxErrorCode errorCode = ris_ktxTexture2_CreateFromMemory(bytes, (nuint)data.Length, createFlags, out IntPtr texture);
                errorCode.ThrowIfFailed("Failed to load KTX texture from memory.");
                return (texture, IntPtr.Zero);
            }
        }

        void* nativeCopy = NativeMemory.Alloc((nuint)data.Length);
        data.CopyTo(new Span<byte>(nativeCopy, data.Length));
        KtxErrorCode deferredError = ris_ktxTexture2_CreateFromMemory((byte*)nativeCopy, (nuint)data.Length, createFlags, out IntPtr deferredTexture);
        if (deferredError != KtxErrorCode.KTX_SUCCESS)
        {
            NativeMemory.Free(nativeCopy);
            deferredError.ThrowIfFailed("Failed to load KTX texture from memory.");
        }

        return (deferredTexture, (IntPtr)nativeCopy);
    }

    /// <summary>
    /// Wraps a pointer to a native KTX texture object. The new instance takes ownership of the pointer
    /// and destroys the native texture when disposed.
    /// </summary>
    /// <param name="texturePtr">The pointer to the native <c>ktxTexture2</c>.</param>
    /// <param name="deferredMemoryBuffer">Optional unmanaged memory buffer kept alive for deferred loading.</param>
    internal Ktx2Texture(IntPtr texturePtr, IntPtr deferredMemoryBuffer = default)
    {
        NativeResolver.Setup();
        TexturePtr = texturePtr;
        _deferredMemoryBuffer = deferredMemoryBuffer;
    }

    /// <summary>
    /// The pointer to the native KTX texture object.
    /// This should be released using the appropriate native function when no longer needed.
    /// </summary>
    internal IntPtr TexturePtr { get; private set; }

    /// <inheritdoc/>
    public string? FilePath { get; }

    /// <inheritdoc/>
    public uint Width => ris_ktxTexture2_GetWidth(TexturePtr);

    /// <inheritdoc/>
    public uint Height => ris_ktxTexture2_GetHeight(TexturePtr);

    /// <summary>
    /// Gets the total size in bytes of the image data currently held by the texture
    /// (all mip levels, layers and faces). It changes after transcoding, compression and deflate.
    /// </summary>
    public ulong DataSize => ris_ktxTexture2_GetDataSize(TexturePtr);

    /// <summary>
    /// Gets the supercompression scheme used for the texture, if any.
    /// </summary>
    public SupercompressionScheme SupercompressionScheme => ris_ktxTexture2_GetSupercompressionScheme(TexturePtr);

    /// <summary>
    /// Gets the size in bytes of one element of the texture's images: one texel for uncompressed formats,
    /// or one block for block-compressed formats. 0 once the texture has been disposed.
    /// </summary>
    public uint ElementSize => ris_ktxTexture2_GetElementSize(TexturePtr);

    /// <summary>
    /// Checks if the texture needs transcoding. 
    /// This is typically true for textures that are compressed using BasisU/ETC1S or UASTC formats 
    /// and have not yet been transcoded to a GPU-compatible format.
    /// </summary>
    public bool NeedsTranscoding => ris_ktxTexture2_NeedsTranscoding(TexturePtr);

    /// <summary>
    /// Gets a pointer to the native image data (the same data as returned by the native <c>GetData</c>), or
    /// <see cref="IntPtr.Zero"/> if no image data is loaded. The memory is owned by the texture: do not free it
    /// and do not use it after the texture is disposed.
    /// </summary>
    public IntPtr DataPtr => ris_ktxTexture2_GetPData(TexturePtr);

    /// <inheritdoc/>
    public TextureFormatInfo GetTextureFormatInfo(KtxTranscodeFormat format)
    {
        return format switch
        {
            KtxTranscodeFormat.BC7_RGBA => TextureFormatInfo.BC7,
            KtxTranscodeFormat.ETC2_RGBA => TextureFormatInfo.ETC2_RGBA,
            KtxTranscodeFormat.BC3_RGBA => TextureFormatInfo.BC3,
            KtxTranscodeFormat.ASTC_4X4_RGBA => TextureFormatInfo.ASTC_4X4_RGBA,
            KtxTranscodeFormat.RGBA32 => TextureFormatInfo.RGBA32,
            _ => throw new NotImplementedException()
        };
    }

    /// <inheritdoc/>
    public IKtx2Texture CreateCopy()
    {
        KtxErrorCode errorCode = ris_ktxTexture2_CreateCopy(TexturePtr, out IntPtr texturePtr);
        if (errorCode != KtxErrorCode.KTX_SUCCESS)
        {
            throw new KtxException(errorCode, $"Failed to create a copy of the KTX texture.");
        }

        return new Ktx2Texture(texturePtr);
    }

    /// <summary>
    /// Gets the block layout of a Vulkan format from the native library (<c>ris_ktxGetFormatInfo</c>).
    /// </summary>
    /// <param name="format">The <see cref="VkFormat"/>.</param>
    /// <returns>The <see cref="TextureFormatInfo"/>.</returns>
    /// <exception cref="KtxException">Thrown if the format is undefined or not supported by libktx.</exception>
    public TextureFormatInfo GetTextureFormatInfo(VkFormat format)
    {
        return TextureFormatInfo.FromVkFormat(format);
    }

    /// <summary>
    /// Gets the size in bytes of one image (a single layer, face or depth slice) at a mip level.
    /// Use <see cref="GetLevelSize"/> for the whole level. <c>mipLevel</c> must be less than <see cref="NumLevels"/>;
    /// the result is undefined otherwise.
    /// </summary>
    /// <param name="mipLevel">The mip level.</param>
    /// <returns>The size of one image in bytes.</returns>
    public ulong GetImageSize(uint mipLevel)
    {
        return ris_ktxTexture2_GetImageSize(TexturePtr, mipLevel);
    }

    /// <summary>
    /// Gets the size in bytes of a whole mip level (wraps <c>ris_ktxTexture2_GetLevelSize</c>): all layers of an array,
    /// all 6 faces of a cube map, or all depth slices of a 3D texture. <see cref="GetImageSize"/> is the size of one image.
    /// For supercompressed data it is the size after decompression. It reflects the current data, so it changes after
    /// transcoding, compression and deflate.
    /// </summary>
    /// <param name="level">The mip level, 0 for the base level.</param>
    /// <returns>The level size in bytes, or 0 if <paramref name="level"/> is out of range.</returns>
    public ulong GetLevelSize(uint level)
    {
        return ris_ktxTexture2_GetLevelSize(TexturePtr, level);
    }

    /// <summary>
    /// Gets the row pitch (the number of bytes between the start of one row of pixel data and the start of the next row) for a specific mip level.
    /// </summary>
    /// <param name="mipLevel">The mip level.</param>
    /// <returns>The row pitch in bytes. For block-compressed formats a row is one row of blocks.</returns>
    public uint GetRowPitch(uint mipLevel)
    {
        return ris_ktxTexture2_GetRowPitch(TexturePtr, mipLevel);
    }

    /// <inheritdoc/>
    public void TranscodeBasis(KtxTranscodeFormat transcodeFormat,
        KtxTranscodeFlags transcodeFlags = KtxTranscodeFlags.NONE)
    {
        var errorCode = ris_ktxTexture2_TranscodeBasis(TexturePtr, transcodeFormat, transcodeFlags);
        if (errorCode == KtxErrorCode.KTX_INVALID_OPERATION)
        {
            throw new InvalidOperationException(
                $"The specified transcode format '{transcodeFormat}' is not valid for transcoding the KTX texture.");
        }

        if (errorCode != KtxErrorCode.KTX_SUCCESS)
        {
            throw new KtxException(errorCode, $"Failed to transcode KTX texture.");
        }
    }

    /// <inheritdoc/>
    public void DeflateZLIB(uint compressionLevel)
    {
        if(compressionLevel < 1 || compressionLevel > 9)
        {
            throw new ArgumentOutOfRangeException(nameof(compressionLevel), "Compression level must be in the range 1-9.");
        }
        
        ris_ktxTexture2_DeflateZLIB(TexturePtr, compressionLevel)
            .ThrowIfFailed($"Failed to deflate KTX texture with ZLIB level {compressionLevel}.");
    }

    /// <inheritdoc/>
    public void DeflateZstd(uint compressionLevel)
    {
        if (compressionLevel < 1 || compressionLevel > 22)
        {
            throw new ArgumentOutOfRangeException(nameof(compressionLevel), "Compression level must be in the range 1-22.");
        }
        
        ris_ktxTexture2_DeflateZstd(TexturePtr, compressionLevel)
            .ThrowIfFailed($"Failed to deflate KTX texture with Zstd level {compressionLevel}.");
    }

    /// <summary>
    /// Sets the image data for a specific level, layer, and face/slice of the texture from a byte array in memory.
    /// </summary>
    /// <param name="level">
    /// The mipmap level of the texture to set the image data for. 
    /// Level 0 corresponds to the base level, and higher levels correspond to mipmap levels.
    /// </param>
    /// <param name="layer">
    /// The layer of the texture to set the image data for.
    /// Layer 0 corresponds to the first layer, and higher layers correspond to additional layers in array textures or 3D textures.
    /// </param>
    /// <param name="faceSlice">
    /// The face or slice of the texture to set the image data for.
    /// For cube maps this is the face index: 0 = +X, 1 = -X, 2 = +Y, 3 = -Y, 4 = +Z, 5 = -Z.
    /// </param>
    /// <param name="src">The source data.</param>
    /// <param name="srcSize">The source data size.</param>
    /// <exception cref="Exception">
    /// If the operation to set the image data fails, an exception is thrown with details about the error code returned by the native function.
    /// </exception>
    public void SetImageFromMemory(uint level, uint layer, uint faceSlice, byte[] src, uint srcSize)
    {
        unsafe
        {
            fixed (byte* srcPtr = src)
            {
                SetImageFromMemory(level, layer, faceSlice, (IntPtr)srcPtr, srcSize);
            }
        }
    }

    /// <summary>
    /// Sets the image data for a specific level, layer, and face/slice of the texture from a byte array in memory.
    /// </summary>
    /// <param name="level">
    /// The mipmap level of the texture to set the image data for. 
    /// Level 0 corresponds to the base level, and higher levels correspond to mipmap levels.
    /// </param>
    /// <param name="layer">
    /// The layer of the texture to set the image data for.
    /// Layer 0 corresponds to the first layer, and higher layers correspond to additional layers in array textures or 3D textures.
    /// </param>
    /// <param name="faceSlice">
    /// The face or slice of the texture to set the image data for.
    /// For cube maps this is the face index: 0 = +X, 1 = -X, 2 = +Y, 3 = -Y, 4 = +Z, 5 = -Z.
    /// </param>
    /// <param name="src">The source data pointer.</param>
    /// <param name="srcSize">The source data size.</param>
    /// <exception cref="Exception">
    /// If the operation to set the image data fails, an exception is thrown with details about the error code returned by the native function.
    /// </exception>
    public void SetImageFromMemory(uint level, uint layer, uint faceSlice, IntPtr src, ulong srcSize)
    {
        KtxErrorCode errorCode = ris_ktxTexture2_SetImageFromMemory(TexturePtr, level, layer, faceSlice, src, (nuint)srcSize);

        if (errorCode == KtxErrorCode.KTX_INVALID_OPERATION)
        {
            throw new InvalidOperationException(
                "KTX_INVALID_OPERATION\tNo storage was allocated when the texture was created. ");
        }
        
        if (errorCode != KtxErrorCode.KTX_SUCCESS)
        {
            throw new InvalidOperationException($"Failed to set image data for KTX texture. Error code: {errorCode}");
        }
    }

    /// <summary>
    /// Gets the offset of the image data for a specific level, layer, and face/slice of the texture.
    /// </summary>
    /// <param name="level">The mip level of the image.</param>
    /// <param name="layer">The array layer level of the image.</param>
    /// <param name="faceSlice">The cube map face or depth slice of the image. </param>
    /// <returns>The offset.</returns>
    public ulong GetImageOffset(uint level, uint layer, uint faceSlice)
    {
        KtxErrorCode errorCode = ris_ktxTexture2_GetImageOffset(TexturePtr, level, layer, faceSlice, out nuint offset);
        if (errorCode != KtxErrorCode.KTX_SUCCESS)
        {
            throw new KtxException(errorCode, $"Failed to get image offset for KTX texture.");
        }

        return offset;
    }

    /// <inheritdoc/>
    public IntPtr GetTextureData(ulong offset = 0)
    {
        return ris_ktxTexture2_GetData(TexturePtr) + (nint)offset;
    }

    /// <inheritdoc/>
    public byte[] GetTextureDataAsByteArray(uint level = 0, uint layer = 0, uint faceSlice = 0)
    {
        var offset = GetImageOffset(level, layer, faceSlice);
        var imageSize = GetImageSize(level);
        var bytes = new byte[imageSize];
        Marshal.Copy(GetTextureData(offset), bytes, 0, (int)imageSize);
        return bytes;
    }

    /// <summary>
    /// Writes the KTX texture to a file at the specified file path.
    /// </summary>
    /// <param name="filePath">The file path.</param>
    public void WriteToNamedFile(string filePath)
    {
        KtxErrorCode errorCode = ris_ktxTexture2_WriteToNamedFile(TexturePtr, filePath);
        if (errorCode != KtxErrorCode.KTX_SUCCESS)
        {
            throw new KtxException(errorCode, $"Failed to write KTX texture to file '{filePath}'.");
        }
    }

    /// <inheritdoc/>
    public void CompressBasis(IKtxBasisParams basisParams)
    {
        unsafe
        {
            ris_ktxBasisParams* basisParamsPtr = stackalloc ris_ktxBasisParams[1];
            *basisParamsPtr = KtxBasisParams.ToNative(basisParams);
            var result = ris_ktxTexture2_CompressBasisEx(TexturePtr, (nint)basisParamsPtr);

            if (result != KtxErrorCode.KTX_SUCCESS)
            {
                throw new KtxException(result, $"Failed to compress KTX texture with basis parameters.");
            }
        }
    }

    /// <inheritdoc/>
    public void CompressBasis(uint quality = 0)
    {
        if (quality > 255)
        {
            throw new ArgumentOutOfRangeException(nameof(quality), "Quality must be in the range 0-255.");
        }

        var result = ris_ktxTexture2_CompressBasis(TexturePtr, quality);

        if (result != KtxErrorCode.KTX_SUCCESS)
        {
            throw new KtxException(result, $"Failed to compress KTX texture with quality {quality}.");
        }
    }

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
    public void CompressAstc(uint quality)
    {
        if (quality > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(quality), "Quality must be in the range 0-100.");
        }

        var result = ris_ktxTexture2_CompressAstc(TexturePtr, quality);
        if (result != KtxErrorCode.KTX_SUCCESS)
        {
            throw new KtxException(result, $"Failed to compress KTX texture with quality {quality}.");
        }
    }

    /// <summary>
    /// Encode and compress a ktx texture with uncompressed images to astc.
    /// </summary>
    /// <param name="quality">The <see cref="KtxPackAstcQualityLevels"/>.</param>
    public void CompressAstc(KtxPackAstcQualityLevels quality = KtxPackAstcQualityLevels.MEDIUM)
    {
        CompressAstc((uint)quality);
    }

    /// <summary>
    /// Encode and compress a ktx texture with uncompressed images to astc.
    /// The images are encoded to ASTC block-compressed format.
    /// The encoded images replace the original images, and the texture's fields including the DFD are modified to reflect the new state.
    /// Such textures can be directly uploaded to a GPU via a graphics API.
    /// </summary>
    /// <param name="astcParams">The astc compression parameters.</param>
    public void CompressAstc(KtxAstcParams astcParams)
    {
        unsafe
        {
            ris_ktxAstcParams* astcParamsPtr = stackalloc ris_ktxAstcParams[1];
            *astcParamsPtr = astcParams.ToNative();
            var result = ris_ktxTexture2_CompressAstcEx(TexturePtr, (nint)astcParamsPtr);

            if (result != KtxErrorCode.KTX_SUCCESS)
            {
                throw new KtxException(result, $"Failed to compress KTX texture with astc parameters.");
            }
        }
    }

    /// <summary>
    /// Gets the number of mip levels stored in the texture (1 if it has no mipmaps).
    /// If <see cref="GenerateMipmaps"/> is true, the remaining levels are meant to be generated on upload.
    /// </summary>
    public uint NumLevels => ris_ktxTexture2_GetNumLevels(TexturePtr);

    /// <inheritdoc/>
    public VkFormat VkFormat => ris_ktxTexture2_GetVkFormat(TexturePtr);

    /// <inheritdoc/>
    public KhrDfModel ColorModel => ris_ktxTexture2_GetColorModel_e(TexturePtr);

    /// <inheritdoc/>
    public uint NumLayers => ris_ktxTexture2_GetNumLayers(TexturePtr);

    /// <inheritdoc/>
    public bool IsArray => ris_ktxTexture2_IsArray(TexturePtr);

    /// <inheritdoc/>
    public uint NumFaces => ris_ktxTexture2_GetNumFaces(TexturePtr);

    /// <inheritdoc/>
    public bool IsCubemap => ris_ktxTexture2_IsCubemap(TexturePtr);

    /// <inheritdoc/>
    public uint Depth => ris_ktxTexture2_GetDepth(TexturePtr);

    /// <inheritdoc/>
    public uint NumDimensions => ris_ktxTexture2_GetNumDimensions(TexturePtr);

    /// <inheritdoc/>
    public bool IsCompressed => ris_ktxTexture2_IsCompressed(TexturePtr);

    /// <inheritdoc/>
    public bool GenerateMipmaps => ris_ktxTexture2_GetGenerateMipmaps(TexturePtr);

    /// <inheritdoc/>
    public KtxOrientation Orientation
    {
        get
        {
            ris_ktxTexture2_GetOrientation(TexturePtr, out var x, out var y, out var z)
                .ThrowIfFailed("Failed to get the orientation of the KTX texture.");
            return new KtxOrientation(x, y, z);
        }
    }

    /// <inheritdoc/>
    public KhrDfPrimaries Primaries => ris_ktxTexture2_GetPrimaries_e(TexturePtr);

    /// <inheritdoc/>
    public bool PremultipliedAlpha => ris_ktxTexture2_GetPremultipliedAlpha(TexturePtr);

    /// <inheritdoc/>
    public uint NumComponents => ris_ktxTexture2_GetNumComponents(TexturePtr);

    /// <inheritdoc/>
    public void GetComponentInfo(out uint numComponents, out uint componentByteLength)
    {
        ris_ktxTexture2_GetComponentInfo(TexturePtr, out numComponents, out componentByteLength)
            .ThrowIfFailed("Failed to get the component info of the KTX texture.");
    }

    /// <inheritdoc/>
    public byte[] GetDfd()
    {
        IntPtr dfd = ris_ktxTexture2_GetDfd(TexturePtr);
        uint size = ris_ktxTexture2_GetDfdSize(TexturePtr);
        return dfd == IntPtr.Zero || size == 0 ? [] : CopyBytes(dfd, size);
    }

    /// <inheritdoc/>
    public uint KVPairCount => ris_ktxTexture2_GetKVPairCount(TexturePtr);

    /// <inheritdoc/>
    public IReadOnlyList<KtxKeyValuePair> GetKVPairs()
    {
        uint count = KVPairCount;
        var pairs = new List<KtxKeyValuePair>((int)count);
        for (uint i = 0; i < count; i++)
        {
            ris_ktxTexture2_GetKVPair(TexturePtr, i, out IntPtr key, out uint keyLen, out IntPtr value, out uint valueLen)
                .ThrowIfFailed($"Failed to get key-value pair {i} of the KTX texture.");

            // keyLen includes the trailing NUL.
            string keyString = Marshal.PtrToStringUTF8(key, (int)(keyLen > 0 ? keyLen - 1 : 0));
            pairs.Add(new KtxKeyValuePair(keyString, CopyBytes(value, valueLen)));
        }

        return pairs;
    }

    /// <inheritdoc/>
    public byte[]? FindValue(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        KtxErrorCode errorCode = ris_ktxTexture2_FindValue(TexturePtr, key, out uint valueLen, out IntPtr value);
        if (errorCode == KtxErrorCode.KTX_NOT_FOUND)
        {
            return null;
        }

        errorCode.ThrowIfFailed($"Failed to find the value of key '{key}'.");
        return CopyBytes(value, valueLen);
    }

    /// <inheritdoc/>
    public string? FindStringValue(string key)
    {
        byte[]? value = FindValue(key);
        return value is null ? null : new KtxKeyValuePair(key, value).ValueAsString;
    }

    /// <inheritdoc/>
    public unsafe void AddKVPair(string key, ReadOnlySpan<byte> value)
    {
        ThrowIfKeyEmpty(key);
        DeleteKVPair(key);
        fixed (byte* valuePtr = value)
        {
            ris_ktxTexture2_AddKVPair(TexturePtr, key, (uint)value.Length, (IntPtr)valuePtr)
                .ThrowIfFailed($"Failed to add the key-value pair '{key}'.");
        }
    }

    /// <inheritdoc/>
    public void AddKVPairString(string key, string value)
    {
        ThrowIfKeyEmpty(key);
        ArgumentNullException.ThrowIfNull(value);
        DeleteKVPair(key);
        ris_ktxTexture2_AddKVPairString(TexturePtr, key, value)
            .ThrowIfFailed($"Failed to add the key-value pair '{key}'.");
    }

    /// <inheritdoc/>
    public void DeleteKVPair(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        ris_ktxTexture2_DeleteKVPair(TexturePtr, key)
            .ThrowIfFailed($"Failed to delete the key-value pair '{key}'.");
    }

    /// <inheritdoc/>
    public byte[]? GetRawKVData()
    {
        IntPtr data = ris_ktxTexture2_GetKVData(TexturePtr);
        uint length = ris_ktxTexture2_GetKVDataLen(TexturePtr);
        return data == IntPtr.Zero ? null : CopyBytes(data, length);
    }

    private static void ThrowIfKeyEmpty(string key)
    {
        if (string.IsNullOrEmpty(key))
        {
            throw new ArgumentException("The key must not be null or empty.", nameof(key));
        }
    }

    private static byte[] CopyBytes(IntPtr source, uint length)
    {
        var bytes = new byte[length];
        if (length > 0)
        {
            Marshal.Copy(source, bytes, 0, (int)length);
        }

        return bytes;
    }

    /// <inheritdoc/>
    public KhrDfTransfer TransferFunction => ris_ktxTexture2_GetTransferFunction_e(TexturePtr);

    /// <inheritdoc/>
    public TextureFormatInfo? FormatInfo =>
        TextureFormatInfo.TryFromVkFormat(VkFormat, out TextureFormatInfo? info) ? info : null;

    /// <inheritdoc/>
    public byte[] WriteToMemory()
    {
        KtxErrorCode errorCode = ris_ktxTexture2_WriteToMemory(TexturePtr, out IntPtr bytes, out nuint size);
        try
        {
            errorCode.ThrowIfFailed("Failed to write KTX texture to memory.");
            if (size > int.MaxValue)
            {
                throw new InvalidOperationException($"The KTX2 data ({size} bytes) is too large for a byte array.");
            }

            var data = new byte[(int)size];
            Marshal.Copy(bytes, data, 0, (int)size);
            return data;
        }
        finally
        {
            ris_ktxTexture2_FreeMemory(bytes);
        }
    }

    /// <inheritdoc/>
    public void DecodeAstc()
    {
        ris_ktxTexture2_DecodeAstc(TexturePtr).ThrowIfFailed("Failed to decode ASTC texture.");
    }

    /// <summary>
    /// Creates an OpenGL {,ES} texture object and uploads all images of the texture (wraps <c>ris_ktxTexture2_GLUpload</c>).
    /// Requires a current OpenGL context and a prior <see cref="KtxOpenGL.Load(IntPtr)"/>.
    /// Does not transcode: call <see cref="TranscodeBasis"/> first if <see cref="NeedsTranscoding"/> is true.
    /// A texture with one level needs <c>GL_TEXTURE_MIN_FILTER</c> set to <c>GL_LINEAR</c> before it can be sampled.
    /// Cube maps use <c>GL_TEXTURE_CUBE_MAP</c> (0x8513); cube arrays use <c>GL_TEXTURE_CUBE_MAP_ARRAY</c> (0x9009).
    /// Face order is +X, -X, +Y, -Y, +Z, -Z.
    /// </summary>
    /// <param name="glTexture">Receives the GL texture name.</param>
    /// <param name="glTarget">Receives the GL target, e.g. <c>GL_TEXTURE_2D</c> (0x0DE1), <c>GL_TEXTURE_2D_ARRAY</c> (0x8C1A) or <c>GL_TEXTURE_CUBE_MAP</c> (0x8513).</param>
    /// <exception cref="KtxException">Thrown on failure; for <see cref="KtxErrorCode.KTX_GL_ERROR"/> the message contains the GL error.</exception>
    public void GLUpload(out uint glTexture, out uint glTarget)
    {
        glTexture = 0;
        GLUploadCore(ref glTexture, out glTarget);
    }

    /// <summary>
    /// Uploads all images of the texture to an OpenGL {,ES} texture object (wraps <c>ris_ktxTexture2_GLUpload</c>).
    /// </summary>
    /// <param name="existingTexture">An existing GL texture name to upload into.</param>
    /// <param name="glTarget">Receives the GL target.</param>
    /// <exception cref="KtxException">Thrown on failure; for <see cref="KtxErrorCode.KTX_GL_ERROR"/> the message contains the GL error.</exception>
    public void GLUpload(uint existingTexture, out uint glTarget)
    {
        if (existingTexture == 0)
        {
            throw new ArgumentOutOfRangeException(nameof(existingTexture), "Use GLUpload(out glTexture, out glTarget) to create a new texture.");
        }

        GLUploadCore(ref existingTexture, out glTarget);
    }

    private void GLUploadCore(ref uint glTexture, out uint glTarget)
    {
        KtxErrorCode errorCode = ris_ktxTexture2_GLUpload(TexturePtr, ref glTexture, out glTarget, out uint glError);
        if (errorCode == KtxErrorCode.KTX_GL_ERROR)
        {
            throw new KtxException(errorCode, $"Failed to upload KTX texture to OpenGL. GL error: 0x{glError:X4}.");
        }

        errorCode.ThrowIfFailed("Failed to upload KTX texture to OpenGL.");
    }

    /// <summary>
    /// Creates a Vulkan image and uploads all images of the texture (wraps <c>ris_ktxTexture2_VkUpload</c>),
    /// including cube maps and cube arrays (the image view type is in <see cref="KtxVulkanTexture.ViewType"/>):
    /// optimal tiling, sampled usage, final layout <see cref="VkImageLayout.SHADER_READ_ONLY_OPTIMAL"/>.
    /// Blocks until the upload finished. Does not transcode: call <see cref="TranscodeBasis"/> first if needed.
    /// </summary>
    /// <param name="deviceInfo">The device info.</param>
    /// <returns>The created image. Free it with <see cref="KtxVulkanTexture.Destruct"/>.</returns>
    /// <exception cref="KtxException">Thrown on failure, e.g. <see cref="KtxErrorCode.KTX_INVALID_OPERATION"/> if the device does not support the format.</exception>
    public KtxVulkanTexture VkUpload(KtxVulkanDeviceInfo deviceInfo)
    {
        ArgumentNullException.ThrowIfNull(deviceInfo);
        ris_ktxTexture2_VkUpload(TexturePtr, deviceInfo.Handle, out KtxVulkanTexture vkTexture)
            .ThrowIfFailed("Failed to upload KTX texture to Vulkan.");
        return vkTexture;
    }

    /// <summary>
    /// Creates a Vulkan image with the given tiling, usage and final layout and uploads all images of the texture
    /// (wraps <c>ris_ktxTexture2_VkUploadEx</c>). <see cref="VkImageUsageFlags.TRANSFER_DST"/> is added by libktx.
    /// </summary>
    /// <param name="deviceInfo">The device info.</param>
    /// <param name="tiling">The image tiling.</param>
    /// <param name="usageFlags">The image usage.</param>
    /// <param name="finalLayout">The layout the image is left in.</param>
    /// <returns>The created image. Free it with <see cref="KtxVulkanTexture.Destruct"/>.</returns>
    /// <exception cref="KtxException">Thrown on failure.</exception>
    public KtxVulkanTexture VkUpload(KtxVulkanDeviceInfo deviceInfo, VkImageTiling tiling,
        VkImageUsageFlags usageFlags, VkImageLayout finalLayout)
    {
        ArgumentNullException.ThrowIfNull(deviceInfo);
        ris_ktxTexture2_VkUploadEx(TexturePtr, deviceInfo.Handle, out KtxVulkanTexture vkTexture, tiling, usageFlags, finalLayout)
            .ThrowIfFailed("Failed to upload KTX texture to Vulkan.");
        return vkTexture;
    }

    /// <inheritdoc/>
    public ulong DataSizeUncompressed => ris_ktxTexture2_GetDataSizeUncompressed(TexturePtr);

    /// <inheritdoc/>
    public unsafe void LoadImageData()
    {
        ris_ktxTexture2_LoadImageData(TexturePtr, null, 0)
            .ThrowIfFailed("Failed to load KTX texture image data.");
    }

    /// <inheritdoc/>
    public unsafe void LoadImageData(Span<byte> destination)
    {
        if (destination.IsEmpty)
        {
            throw new ArgumentException("Destination buffer must not be empty.", nameof(destination));
        }

        fixed (byte* ptr = destination)
        {
            ris_ktxTexture2_LoadImageData(TexturePtr, ptr, (nuint)destination.Length)
                .ThrowIfFailed("Failed to load KTX texture image data into buffer.");
        }
    }

    /// <inheritdoc/>
    public unsafe void LoadDeflatedImageData()
    {
        ris_ktxTexture2_LoadDeflatedImageData(TexturePtr, null, 0)
            .ThrowIfFailed("Failed to load deflated KTX texture image data.");
    }

    /// <inheritdoc/>
    public unsafe void LoadDeflatedImageData(Span<byte> destination)
    {
        if (destination.IsEmpty)
        {
            throw new ArgumentException("Destination buffer must not be empty.", nameof(destination));
        }

        fixed (byte* ptr = destination)
        {
            ris_ktxTexture2_LoadDeflatedImageData(TexturePtr, ptr, (nuint)destination.Length)
                .ThrowIfFailed("Failed to load deflated KTX texture image data into buffer.");
        }
    }

    /// <inheritdoc/>
    public void SetTransferFunction(KhrDfTransfer transferFunction)
    {
        ris_ktxTexture2_SetTransferFunction(TexturePtr, transferFunction)
            .ThrowIfFailed("Failed to set KTX texture transfer function.");
    }

    /// <inheritdoc/>
    public void SetPrimaries(KhrDfPrimaries primaries)
    {
        ris_ktxTexture2_SetPrimaries(TexturePtr, primaries)
            .ThrowIfFailed("Failed to set KTX texture color primaries.");
    }

    /// <summary>
    /// Converts an uncompressed texture to a compact Vulkan format, returning a new texture
    /// (wraps <c>ris_ktxTexture2_ConvertCompact</c>).
    /// </summary>
    /// <param name="vkFormat">The target Vulkan format.</param>
    /// <returns>The newly created converted texture. The caller is responsible for disposing it.</returns>
    /// <exception cref="KtxException">Thrown if the conversion fails.</exception>
    public Ktx2Texture ConvertCompact(VkFormat vkFormat)
    {
        ris_ktxTexture2_ConvertCompact(TexturePtr, vkFormat, out IntPtr newTex)
            .ThrowIfFailed($"Failed to convert KTX texture to {vkFormat}.");
        return new Ktx2Texture(newTex);
    }

    /// <inheritdoc/>
    IKtx2Texture IKtx2Texture.ConvertCompact(VkFormat vkFormat) => ConvertCompact(vkFormat);

    /// <inheritdoc/>
    public void IterateLevels(KtxIterateCallback callback) =>
        IterateCore(callback, ris_ktxTexture2_IterateLevels, "Failed to iterate KTX texture levels.");

    /// <inheritdoc/>
    public void IterateLevelFaces(KtxIterateCallback callback) =>
        IterateCore(callback, ris_ktxTexture2_IterateLevelFaces, "Failed to iterate KTX texture level faces.");

    /// <inheritdoc/>
    public void IterateLoadLevelFaces(KtxIterateCallback callback) =>
        IterateCore(callback, ris_ktxTexture2_IterateLoadLevelFaces, "Failed to iterate and load KTX texture level faces.");

    private unsafe void IterateCore(
        KtxIterateCallback callback,
        Func<IntPtr, PfnKtxIterCb, IntPtr, KtxErrorCode> nativeIterate,
        string errorMessage)
    {
        ArgumentNullException.ThrowIfNull(callback);

        Exception? capturedException = null;
        PfnKtxIterCb trampoline = (mipLevel, face, width, height, depth, faceLodSize, pixels, _) =>
        {
            try
            {
                if (faceLodSize > int.MaxValue)
                {
                    throw new OverflowException($"Image size {faceLodSize} exceeds maximum Span<byte> length.");
                }

                ReadOnlySpan<byte> span = pixels == IntPtr.Zero || faceLodSize == 0
                    ? ReadOnlySpan<byte>.Empty
                    : new ReadOnlySpan<byte>((void*)pixels, (int)faceLodSize);
                return callback(mipLevel, face, width, height, depth, span);
            }
            catch (Exception ex)
            {
                capturedException = ex;
                return KtxErrorCode.KTX_INVALID_OPERATION;
            }
        };

        KtxErrorCode errorCode = nativeIterate(TexturePtr, trampoline, IntPtr.Zero);
        GC.KeepAlive(trampoline);

        if (capturedException is not null)
        {
            ExceptionDispatchInfo.Capture(capturedException).Throw();
        }

        errorCode.ThrowIfFailed(errorMessage);
    }

    /// <inheritdoc/>
    public bool IsVideo => ris_ktxTexture2_IsVideo(TexturePtr);

    /// <inheritdoc/>
    public uint Duration => ris_ktxTexture2_GetDuration(TexturePtr);

    /// <inheritdoc/>
    public uint Timescale => ris_ktxTexture2_GetTimescale(TexturePtr);

    /// <inheritdoc/>
    public uint Loopcount => ris_ktxTexture2_GetLoopcount(TexturePtr);

    /// <inheritdoc/>
    public void WriteToStream(Stream destination)
    {
        ArgumentNullException.ThrowIfNull(destination);
        if (!destination.CanWrite)
        {
            throw new ArgumentException("The destination stream must be writable.", nameof(destination));
        }

        byte[] bytes = WriteToMemory();
        destination.Write(bytes, 0, bytes.Length);
    }

    /// <inheritdoc/>
    public void SetImageFromStream(uint level, uint layer, uint faceSlice, Stream source, uint srcSize)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (!source.CanRead)
        {
            throw new ArgumentException("The source stream must be readable.", nameof(source));
        }

        byte[] buffer = new byte[srcSize];
        source.ReadExactly(buffer, 0, (int)srcSize);
        SetImageFromMemory(level, layer, faceSlice, buffer, srcSize);
    }

    /// <summary>
    /// Creates a WebGPU texture and uploads all images of the texture (wraps <c>ris_ktxTexture2_WGPUUpload</c>).
    /// Requires <see cref="KtxWebGPU.Load"/>. Does not transcode: call <see cref="TranscodeBasis"/> first if needed.
    /// Supports 1D, 2D, 2D array, 3D, cube map and cube array textures:
    /// a 1D texture uses <c>WGPUTextureDimension_1D</c>, a 2D texture uses <c>depthOrArrayLayers = 1</c>,
    /// a 2D array uses the layer count, a cube map uses <c>depthOrArrayLayers = 6</c> with Cube view dimension
    /// (faces in +X, -X, +Y, -Y, +Z, -Z order at <c>origin.z = face</c>), a cube array uses
    /// <c>depthOrArrayLayers = numLayers * 6</c> with CubeArray view dimension (<c>origin.z = layer * 6 + face</c>),
    /// and a 3D texture uses <c>WGPUTextureDimension_3D</c> with <c>depthOrArrayLayers = baseDepth</c>.
    /// WebGPU has no 1D arrays, 1D mipmaps or compressed 1D textures, so those are rejected.
    /// </summary>
    /// <param name="device">The <c>WGPUDevice</c>.</param>
    /// <param name="queue">The <c>WGPUQueue</c> of <paramref name="device"/>.</param>
    /// <param name="usage">Texture usage. <see cref="WGPUTextureUsage.None"/> selects CopyDst | TextureBinding; CopyDst is always added.</param>
    /// <returns>The created <c>WGPUTexture</c>. Release it with <c>wgpuTextureRelease</c>.</returns>
    /// <exception cref="KtxException">Thrown on failure, e.g. <see cref="KtxErrorCode.KTX_UNSUPPORTED_TEXTURE_TYPE"/> if the format has no WebGPU equivalent or the texture type is not supported by WebGPU (such as 1D arrays, 1D mipmaps or compressed 1D textures).</exception>
    public IntPtr WGPUUpload(IntPtr device, IntPtr queue, WGPUTextureUsage usage = WGPUTextureUsage.None)
    {
        ris_ktxTexture2_WGPUUpload(TexturePtr, device, queue, usage, out IntPtr texture)
            .ThrowIfFailed("Failed to upload KTX texture to WebGPU.");
        return texture;
    }

    /// <inheritdoc/>
    public unsafe void Dispose()
    {
        if (TexturePtr != IntPtr.Zero)
        {
            ris_ktxTexture2_Destroy(TexturePtr);
            TexturePtr = IntPtr.Zero;
        }

        if (_deferredMemoryBuffer != IntPtr.Zero)
        {
            NativeMemory.Free((void*)_deferredMemoryBuffer);
            _deferredMemoryBuffer = IntPtr.Zero;
        }
    }
}