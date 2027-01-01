using System.Runtime.InteropServices;

namespace RisKtx2.Native
{
    /// <summary>
    /// Provides P/Invoke signatures for interacting with the native KTX2 texture handling functions 
    /// in the Ris Texture Toolkit native library.
    /// </summary>
    internal static partial class RisKtx2
    {
        internal const string DLL_NAME = "ris_ktx2";

        #region Texture Creation and Loading

        /// <summary>
        /// Creates a KTX2 texture from the specified creation information.
        /// </summary>
        /// <param name="createInfo">The texture creation information.</param>
        /// <param name="storageAllocation">The storage allocation flag.</param>
        /// <param name="texture">The output texture pointer.</param>
        /// <returns>The error code indicating success or failure.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_Create(
            in ris_ktxTextureCreateInfo createInfo,
            uint storageAllocation,
            out IntPtr texture);

        /// <summary>
        /// Creates a KTX2 texture from a named file.
        /// </summary>
        /// <param name="fileName">The path to the KTX2 file.</param>
        /// <param name="flags">The texture creation flags.</param>
        /// <param name="outTexture">The output texture pointer.</param>
        /// <returns>The error code indicating success or failure.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_CreateFromNamedFile(
            [MarshalAs(UnmanagedType.LPUTF8Str)] string fileName,
            KtxTextureCreateFlags flags,
            out IntPtr outTexture);

        /// <summary>
        /// Creates a KTX2 texture from KTX2 file bytes in memory. The bytes are only read during the call.
        /// </summary>
        /// <param name="bytes">Pointer to the KTX2 file bytes.</param>
        /// <param name="size">Number of bytes.</param>
        /// <param name="flags">The texture creation flags.</param>
        /// <param name="outTexture">The output texture pointer.</param>
        /// <returns>The error code indicating success or failure.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern unsafe KtxErrorCode ris_ktxTexture2_CreateFromMemory(
            byte* bytes,
            nuint size,
            KtxTextureCreateFlags flags,
            out IntPtr outTexture);

        /// <summary>
        /// Creates a copy of the specified texture.
        /// </summary>
        /// <param name="srcTexture">The source texture.</param>
        /// <param name="dstTexture">The destination texture.</param>
        /// <returns>The KTX error code.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_CreateCopy(IntPtr srcTexture, out IntPtr dstTexture);

        #endregion

        #region Transcoding

        /// <summary>
        /// Transcodes a Basis Universal compressed texture to the specified output format.
        /// </summary>
        /// <param name="This">The texture pointer.</param>
        /// <param name="outputFormat">The desired output format.</param>
        /// <param name="transcodeFlags">The transcode flags.</param>
        /// <returns>The error code indicating success or failure.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_TranscodeBasis(
            IntPtr This,
            KtxTranscodeFormat outputFormat,
            KtxTranscodeFlags transcodeFlags);

        /// <summary>
        /// Checks if the texture needs transcoding (i.e., is Basis Universal compressed).
        /// </summary>
        /// <param name="This">The texture pointer.</param>
        /// <returns>True if the texture needs transcoding, false otherwise.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool ris_ktxTexture2_NeedsTranscoding(IntPtr This);

        #endregion

        #region Compression

        /// <summary>
        /// Compresses the texture using Basis Universal compression with the specified parameters.
        /// </summary>
        /// <param name="This">The texture pointer.</param>
        /// <param name="basisParams">Pointer to the Basis compression parameters.</param>
        /// <returns>The error code indicating success or failure.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_CompressBasisEx(
            IntPtr This,
            IntPtr basisParams);

        /// <summary>
        /// Compresses the texture using Basis Universal compression with the specified quality level.
        /// </summary>
        /// <param name="This">The texture pointer.</param>
        /// <param name="quality">Compression quality in the range 0–255. 0 uses the default quality.</param>
        /// <returns>The error code indicating success or failure.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_CompressBasis(IntPtr This, uint quality);

        /// <summary>
        /// Compresses the texture to ASTC with the specified quality level.
        /// </summary>
        /// <param name="This">The texture pointer.</param>
        /// <param name="quality">Compression quality in the range 0–100.</param>
        /// <returns>The error code indicating success or failure.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_CompressAstc(IntPtr This, uint quality);

        /// <summary>
        /// Compresses the texture to ASTC using extended parameters.
        /// </summary>
        /// <param name="This">The texture pointer.</param>
        /// <param name="astcParams">Pointer to the ASTC compression parameters.</param>
        /// <returns>The error code indicating success or failure.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_CompressAstcEx(IntPtr This, IntPtr astcParams);

        /// <summary>
        /// Decodes ASTC block-compressed image data back to uncompressed RGBA8, in place.
        /// </summary>
        /// <param name="This">The texture pointer.</param>
        /// <returns>The error code indicating success or failure.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_DecodeAstc(IntPtr This);

        /// <summary>
        /// Deflate the data in a ktxTexture2 object using miniz (ZLIB).
        /// The texture's levelIndex, dataSize, DFD, data pointer, and supercompressionScheme
        /// will all be updated after successful deflation to reflect the deflated data.
        /// </summary>
        /// <param name="This">The texture pointer.</param>
        /// <param name="compressionLevel">
        /// Set speed vs. compression ratio trade-off.
        /// Values between 1 and 9 are accepted.
        /// The lower the level, the faster.</param>
        /// <returns>The ktx error code.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_DeflateZLIB(IntPtr This, uint compressionLevel);

        /// <summary>
        /// Deflate the data in a ktxTexture2 object using Zstandard.
        /// The texture's levelIndex, dataSize, DFD, data pointer, and supercompressionScheme will
        /// all be updated after successful deflation to reflect the deflated data.
        /// </summary>
        /// <param name="This">The texture pointer.</param>
        /// <param name="compressionLevel">
        /// Set speed vs. compression ratio trade-off. Values between 1 and 22 are accepted.
        /// The lower the level, the faster.
        /// Values above 20 should be used with caution as they require more memory.
        /// </param>
        /// <returns>The ktx error code.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_DeflateZstd(IntPtr This, uint compressionLevel);

        #endregion

        #region Data Access

        /// <summary>
        /// Gets a pointer to the texture data.
        /// </summary>
        /// <param name="This">The texture pointer.</param>
        /// <returns>Pointer to the texture data.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern IntPtr ris_ktxTexture2_GetData(IntPtr This);


        /// <summary>
        /// Gets the size of the texture data in bytes.
        /// </summary>
        /// <param name="This">The texture pointer.</param>
        /// <returns>The data size.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern nuint ris_ktxTexture2_GetDataSize(IntPtr This);

        /// <summary>Gets a pointer to the image data (same as <see cref="ris_ktxTexture2_GetData"/>); owned by the texture.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern IntPtr ris_ktxTexture2_GetPData(IntPtr This);

        /// <summary>
        /// Sets the image data for a specific level, layer, and face/slice of the texture.
        /// </summary>
        /// <param name="This">The texture pointer.</param>
        /// <param name="level">The mipmap level.</param>
        /// <param name="layer">The array layer.</param>
        /// <param name="faceSlice">The face or slice index.</param>
        /// <param name="src">Pointer to the source data.</param>
        /// <param name="srcSize">Size of the source data in bytes.</param>
        /// <returns>The error code indicating success or failure.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_SetImageFromMemory(
            IntPtr This,
            uint level,
            uint layer,
            uint faceSlice,
            IntPtr src,
            nuint srcSize);

        /// <summary>
        /// Gets the offset of the image data for a specific level, layer, and face/slice.
        /// </summary>
        /// <param name="This">The texture pointer.</param>
        /// <param name="level">The mipmap level.</param>
        /// <param name="layer">The array layer.</param>
        /// <param name="faceSlice">The face or slice index.</param>
        /// <param name="offset">The output offset in bytes.</param>
        /// <returns>The error code indicating success or failure.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_GetImageOffset(
            IntPtr This,
            uint level,
            uint layer,
            uint faceSlice,
            out nuint offset);

        /// <summary>
        /// Gets the size of the image data for a specific mipmap level.
        /// </summary>
        /// <param name="This">The texture pointer.</param>
        /// <param name="level">The mipmap level.</param>
        /// <returns>The size of the image data in bytes.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern nuint ris_ktxTexture2_GetImageSize(IntPtr This, uint level);

        /// <summary>
        /// Gets the size in bytes of a whole mip level: all layers, faces or depth slices.
        /// </summary>
        /// <param name="This">The texture pointer.</param>
        /// <param name="level">The mipmap level.</param>
        /// <returns>The level size in bytes, or 0 if the texture is zero or the level is out of range.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern nuint ris_ktxTexture2_GetLevelSize(IntPtr This, uint level);

        /// <summary>Gets the pitch in bytes of one row of an image at a mip level (one row of blocks for compressed formats); 0 if the texture is zero.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern uint ris_ktxTexture2_GetRowPitch(IntPtr This, uint level);

        /// <summary>Gets the size in bytes of one element: a texel, or a block for compressed formats; 0 if the texture is zero.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern uint ris_ktxTexture2_GetElementSize(IntPtr This);

        #endregion

        #region Properties

        /// <summary>
        /// Gets the width of the base level of the texture.
        /// </summary>
        /// <param name="This">The texture pointer.</param>
        /// <returns>The width in pixels.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern uint ris_ktxTexture2_GetWidth(IntPtr This);

        /// <summary>
        /// Gets the height of the base level of the texture.
        /// </summary>
        /// <param name="This">The texture pointer.</param>
        /// <returns>The height in pixels.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern uint ris_ktxTexture2_GetHeight(IntPtr This);

        /// <summary>
        /// Gets the supercompression scheme used by the texture.
        /// </summary>
        /// <param name="This">The texture pointer.</param>
        /// <returns>The supercompression scheme.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern SupercompressionScheme ris_ktxTexture2_GetSupercompressionScheme(IntPtr This);

        /// <summary>
        /// Gets the KHR Data Format color model of the texture.
        /// </summary>
        /// <param name="This">The texture pointer.</param>
        /// <returns>The color model enum value.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KhrDfModel ris_ktxTexture2_GetColorModel_e(IntPtr This);

        #endregion

        #region File I/O

        /// <summary>
        /// Writes the texture to a file at the specified path.
        /// </summary>
        /// <param name="This">The texture pointer.</param>
        /// <param name="filename">The output file path.</param>
        /// <returns>The error code indicating success or failure.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_WriteToNamedFile(
            IntPtr This,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string filename);

        /// <summary>
        /// Serializes the texture to a newly allocated memory block holding a complete KTX2 file.
        /// The block must be released with <see cref="ris_ktxTexture2_FreeMemory"/>.
        /// </summary>
        /// <param name="This">The texture pointer.</param>
        /// <param name="outBytes">Receives the allocated bytes.</param>
        /// <param name="outSize">Receives the number of bytes.</param>
        /// <returns>The error code indicating success or failure.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_WriteToMemory(
            IntPtr This,
            out IntPtr outBytes,
            out nuint outSize);

        /// <summary>
        /// Frees a memory block returned by <see cref="ris_ktxTexture2_WriteToMemory"/>. Null is ignored.
        /// </summary>
        /// <param name="bytes">The block to free.</param>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void ris_ktxTexture2_FreeMemory(IntPtr bytes);

        #endregion

        #region Resource Management

        /// <summary>
        /// Destroys the texture and releases associated resources.
        /// </summary>
        /// <param name="This">The texture pointer to destroy.</param>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void ris_ktxTexture2_Destroy(IntPtr This);

        #endregion

        #region Querying

        /// <summary>
        /// Gets the number of mipmap levels in the texture.
        /// </summary>
        /// <param name="This">The texture pointer.</param>
        /// <returns>The number of mipmap levels.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern uint ris_ktxTexture2_GetNumLevels(IntPtr This);

        /// <summary>
        /// Gets the Vulkan format of the texture.
        /// </summary>
        /// <param name="This">The texture pointer.</param>
        /// <returns>The Vulkan format.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern VkFormat ris_ktxTexture2_GetVkFormat(IntPtr This);

        /// <summary>
        /// Gets the number of array layers (1 for a texture that is not an array).
        /// </summary>
        /// <param name="This">The texture pointer.</param>
        /// <returns>The number of array layers.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern uint ris_ktxTexture2_GetNumLayers(IntPtr This);

        /// <summary>
        /// Checks whether the texture is an array texture.
        /// </summary>
        /// <param name="This">The texture pointer.</param>
        /// <returns>True if the texture is an array texture.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool ris_ktxTexture2_IsArray(IntPtr This);

        /// <summary>
        /// Gets the number of faces (6 for a cube map, 1 otherwise; 0 if <paramref name="This"/> is zero).
        /// </summary>
        /// <param name="This">The texture pointer.</param>
        /// <returns>The number of faces.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern uint ris_ktxTexture2_GetNumFaces(IntPtr This);

        /// <summary>
        /// Checks whether the texture is a cube map.
        /// </summary>
        /// <param name="This">The texture pointer.</param>
        /// <returns>True if the texture is a cube map; false otherwise or if <paramref name="This"/> is zero.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool ris_ktxTexture2_IsCubemap(IntPtr This);

        /// <summary>
        /// Gets the transfer function (OETF) of the texture from its DFD.
        /// </summary>
        /// <param name="This">The texture pointer.</param>
        /// <returns>The transfer function.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KhrDfTransfer ris_ktxTexture2_GetTransferFunction_e(IntPtr This);

        /// <summary>
        /// Gets the block layout of a Vulkan format.
        /// </summary>
        /// <param name="vkFormat">The format.</param>
        /// <param name="outInfo">Receives the block layout.</param>
        /// <returns>The error code indicating success or failure.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxGetFormatInfo(VkFormat vkFormat, out ris_ktxFormatInfo outInfo);

        /// <summary>Gets the base depth in pixels (<c>baseDepth</c>); 0 if the texture is zero.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern uint ris_ktxTexture2_GetDepth(IntPtr This);

        /// <summary>Gets the number of dimensions (1, 2 or 3); 0 if the texture is zero.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern uint ris_ktxTexture2_GetNumDimensions(IntPtr This);

        /// <summary>Checks whether the format is block-compressed.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool ris_ktxTexture2_IsCompressed(IntPtr This);

        /// <summary>Checks whether mipmaps should be generated when the texture is uploaded.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool ris_ktxTexture2_GetGenerateMipmaps(IntPtr This);

        /// <summary>Gets the logical orientation of the images (filled from <c>KTXorientation</c> on load).</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_GetOrientation(
            IntPtr This,
            out KtxOrientationX x,
            out KtxOrientationY y,
            out KtxOrientationZ z);

        /// <summary>Gets the color primaries from the DFD.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KhrDfPrimaries ris_ktxTexture2_GetPrimaries_e(IntPtr This);

        /// <summary>Checks whether the DFD marks the alpha as premultiplied.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool ris_ktxTexture2_GetPremultipliedAlpha(IntPtr This);

        /// <summary>Gets the number of color components of the format.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern uint ris_ktxTexture2_GetNumComponents(IntPtr This);

        /// <summary>Gets the number of color components and the byte length of one component.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_GetComponentInfo(
            IntPtr This,
            out uint numComponents,
            out uint componentByteLength);

        /// <summary>Gets a pointer to the Khronos Data Format descriptor, owned by the texture. Null if there is none.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern IntPtr ris_ktxTexture2_GetDfd(IntPtr This);

        /// <summary>Gets the size in bytes of the Khronos Data Format descriptor.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern uint ris_ktxTexture2_GetDfdSize(IntPtr This);

        #endregion

        #region Key-Value Metadata

        /// <summary>Adds a key-value pair to the metadata (delete an existing key first).</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_AddKVPair(
            IntPtr This,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string key,
            uint valueLen,
            IntPtr value);

        /// <summary>Adds a string key-value pair; the stored value includes the trailing NUL.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_AddKVPairString(
            IntPtr This,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string key,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string value);

        /// <summary>Deletes a key-value pair; no effect if the key is absent.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_DeleteKVPair(
            IntPtr This,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string key);

        /// <summary>Finds a value by key. The value pointer is owned by the texture.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_FindValue(
            IntPtr This,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string key,
            out uint valueLen,
            out IntPtr value);

        /// <summary>Gets the number of key-value pairs.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern uint ris_ktxTexture2_GetKVPairCount(IntPtr This);

        /// <summary>Gets the key and value of a pair by index. The pointers are owned by the texture.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_GetKVPair(
            IntPtr This,
            uint index,
            out IntPtr key,
            out uint keyLen,
            out IntPtr value,
            out uint valueLen);

        /// <summary>Gets the raw key-value block (only set when loaded with <c>RAW_KVDATA_BIT</c>), owned by the texture.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern IntPtr ris_ktxTexture2_GetKVData(IntPtr This);

        /// <summary>Gets the length of the raw key-value block.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern uint ris_ktxTexture2_GetKVDataLen(IntPtr This);

        #endregion

        #region OpenGL Upload

        /// <summary>
        /// Loads the OpenGL function pointers needed by <see cref="ris_ktxTexture2_GLUpload"/>.
        /// </summary>
        /// <param name="pfnGLGetProcAddress">Native pointer to a <c>void* (*)(const char*)</c> proc-address function.</param>
        /// <returns>The error code indicating success or failure.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxLoadOpenGL(IntPtr pfnGLGetProcAddress);

        /// <summary>
        /// Creates (or reuses) an OpenGL texture object and uploads all images of the texture.
        /// </summary>
        /// <param name="This">The texture pointer.</param>
        /// <param name="glTexture">In: existing GL texture name or 0. Out: the GL texture name.</param>
        /// <param name="glTarget">Receives the GL target.</param>
        /// <param name="glError">Receives the GL error when the result is KTX_GL_ERROR.</param>
        /// <returns>The error code indicating success or failure.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_GLUpload(
            IntPtr This,
            ref uint glTexture,
            out uint glTarget,
            out uint glError);

        #endregion

        #region Errors and Logging

        /// <summary>
        /// Gets a static, human-readable string for a KTX error code. Do not free it.
        /// </summary>
        /// <param name="error">The error code.</param>
        /// <returns>Pointer to a null-terminated string.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern IntPtr ris_ktxErrorString(KtxErrorCode error);

        /// <summary>
        /// Enables debug logging to a file. Null selects the default file "ris_ktx2.log".
        /// </summary>
        /// <param name="logFilePath">The log file path, or null.</param>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void ris_ktxTexture2_EnableLogging([MarshalAs(UnmanagedType.LPUTF8Str)] string? logFilePath);

        /// <summary>
        /// Checks whether debug logging is enabled.
        /// </summary>
        /// <returns>True if logging is enabled.</returns>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool ris_ktxTexture2_IsLoggingEnabled();

        #endregion

        #region Deferred Loading, Conversion, Color, Video and Iteration

        /// <summary>
        /// Callback signature for <see cref="ris_ktxTexture2_IterateLevels"/>,
        /// <see cref="ris_ktxTexture2_IterateLevelFaces"/> and <see cref="ris_ktxTexture2_IterateLoadLevelFaces"/>.
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        internal delegate KtxErrorCode PfnKtxIterCb(
            int mipLevel,
            int face,
            int width,
            int height,
            int depth,
            ulong faceLodSize,
            IntPtr pixels,
            IntPtr userdata);

        /// <summary>Gets the uncompressed size in bytes of the texture's image data.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern nuint ris_ktxTexture2_GetDataSizeUncompressed(IntPtr This);

        /// <summary>Loads image data into the texture's internal buffer or a caller-supplied buffer.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern unsafe KtxErrorCode ris_ktxTexture2_LoadImageData(
            IntPtr This,
            byte* pBuffer,
            nuint bufSize);

        /// <summary>Loads deflated (supercompressed) image data into the texture's internal buffer or a caller-supplied buffer.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern unsafe KtxErrorCode ris_ktxTexture2_LoadDeflatedImageData(
            IntPtr This,
            byte* pBuffer,
            nuint bufSize);

        /// <summary>Sets the transfer function in the texture's DFD.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_SetTransferFunction(
            IntPtr This,
            KhrDfTransfer transferFunction);

        /// <summary>Sets the color primaries in the texture's DFD.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_SetPrimaries(
            IntPtr This,
            KhrDfPrimaries primaries);

        /// <summary>Converts an uncompressed texture to a compact Vulkan format, returning a new texture.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_ConvertCompact(
            IntPtr This,
            VkFormat vkFormat,
            out IntPtr newTex);

        /// <summary>Iterates over mip levels of a loaded texture.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_IterateLevels(
            IntPtr texture,
            PfnKtxIterCb iterCb,
            IntPtr userdata);

        /// <summary>Iterates over mip levels and faces of a loaded texture.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_IterateLevelFaces(
            IntPtr texture,
            PfnKtxIterCb iterCb,
            IntPtr userdata);

        /// <summary>Iterates over mip levels and faces, loading each image from the underlying stream.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_IterateLoadLevelFaces(
            IntPtr texture,
            PfnKtxIterCb iterCb,
            IntPtr userdata);

        /// <summary>Checks whether the texture contains video metadata.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool ris_ktxTexture2_IsVideo(IntPtr This);

        /// <summary>Gets the video duration in timescale units.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern uint ris_ktxTexture2_GetDuration(IntPtr This);

        /// <summary>Gets the video timescale (ticks per second).</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern uint ris_ktxTexture2_GetTimescale(IntPtr This);

        /// <summary>Gets the video loop count.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern uint ris_ktxTexture2_GetLoopcount(IntPtr This);

        /// <summary>Gets a static, human-readable string for a supercompression scheme. Do not free it.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern IntPtr ris_ktxSupercompressionSchemeString(SupercompressionScheme scheme);

        /// <summary>Gets a static, human-readable string for a transcode format. Do not free it.</summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern IntPtr ris_ktxTranscodeFormatString(KtxTranscodeFormat format);

        #endregion
    }
}