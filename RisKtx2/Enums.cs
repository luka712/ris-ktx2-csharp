namespace RisKtx2
{
    /// <summary>
    /// The KtxErrorCode enumeration defines the various error codes that can be returned by functions in the KTX library.
    /// These error codes provide information about the type of error that occurred during operations such as loading, transcoding, or uploading textures. By using these error codes, developers can handle errors more effectively and provide better feedback to users when issues arise with KTX texture processing.
    /// </summary>
    /// <remarks>
    /// The values match <c>KTX_error_code</c> in libktx's <c>ktx.h</c>. Most methods of <see cref="Ktx2Texture"/>
    /// report a failure by throwing a <see cref="KtxException"/> that carries the code.
    /// </remarks>
    public enum KtxErrorCode : int
    {
        /// <summary>
        /// The operation was successful.
        /// </summary>
        KTX_SUCCESS = 0,

        /// <summary>
        /// The data in the file is inconsistent with the KTX specification.
        /// </summary>
        KTX_FILE_DATA_ERROR,

        /// <summary>
        /// The file is a pipe or named pipe, which cannot be used here.
        /// </summary>
        KTX_FILE_ISPIPE,

        /// <summary>
        /// The target file could not be opened.
        /// </summary>
        KTX_FILE_OPEN_FAILED,

        /// <summary>
        /// The operation would exceed the maximum file size.
        /// </summary>
        KTX_FILE_OVERFLOW,

        /// <summary>
        /// An error occurred while reading from the file.
        /// </summary>
        KTX_FILE_READ_ERROR,

        /// <summary>
        /// An error occurred while seeking in the file.
        /// </summary>
        KTX_FILE_SEEK_ERROR,

        /// <summary>
        /// The file does not have enough data to satisfy the request (it is truncated).
        /// </summary>
        KTX_FILE_UNEXPECTED_EOF,

        /// <summary>
        /// An error occurred while writing to the file.
        /// </summary>
        KTX_FILE_WRITE_ERROR,

        /// <summary>
        /// An OpenGL operation resulted in an error. The GL error code is reported separately by the upload call.
        /// </summary>
        KTX_GL_ERROR,

        /// <summary>
        /// The operation is not allowed in the current state.
        /// </summary>
        KTX_INVALID_OPERATION,

        /// <summary>
        /// A parameter value was not valid.
        /// </summary>
        KTX_INVALID_VALUE,

        /// <summary>
        /// The requested metadata key, or a required dynamically loaded GPU function, was not found.
        /// </summary>
        KTX_NOT_FOUND,

        /// <summary>
        /// There was not enough memory to complete the operation.
        /// </summary>
        KTX_OUT_OF_MEMORY,

        /// <summary>
        /// Transcoding of the block-compressed texture failed.
        /// </summary>
        KTX_TRANSCODE_FAILED,

        /// <summary>
        /// The data is not a KTX file.
        /// </summary>
        KTX_UNKNOWN_FILE_FORMAT,

        /// <summary>
        /// The KTX file specifies a texture type that is not supported.
        /// </summary>
        KTX_UNSUPPORTED_TEXTURE_TYPE,

        /// <summary>
        /// The feature is not included in the library in use, or is not implemented yet.
        /// </summary>
        KTX_UNSUPPORTED_FEATURE,

        /// <summary>
        /// A library dependency (OpenGL or Vulkan) is not linked into the application.
        /// </summary>
        KTX_LIBRARY_NOT_LINKED,

        /// <summary>
        /// The decompressed byte count does not match the expected size.
        /// </summary>
        KTX_DECOMPRESS_LENGTH_ERROR,

        /// <summary>
        /// A checksum mismatch occurred while decompressing.
        /// </summary>
        KTX_DECOMPRESS_CHECKSUM_ERROR,

        /// <summary>
        /// The highest valid error code; used for range checks.
        /// </summary>
        KTX_ERROR_MAX_ENUM = KTX_DECOMPRESS_CHECKSUM_ERROR
    }

    /// <summary>
    /// The <see cref="KtxTextureCreateStorage"/> enum defines options for allocating image storage when creating a KTX texture.
    /// </summary>
    public enum KtxTextureCreateStorage : uint
    {
        /// <summary>
        /// Don't allocate any image storage.
        /// </summary>
        NO_STORAGE = 0,

        /// <summary>
        /// Allocate image storage.
        /// </summary>
        ALLOC_STORAGE = 1
    }

    /// <summary>
    /// The KtxTextureCreateFlags enumeration defines flags that can be used to control the behavior of texture creation when loading KTX files.
    /// </summary>
    [Flags]
    public enum KtxTextureCreateFlags : uint
    {
        /// <summary>
        /// No special handling. The texture will be created with the default behavior, which includes loading image data and key-value data from the KTX source.
        /// </summary>
        NO_FLAGS = 0x00,

        /// <summary>
        /// Load the image data from the KTX source.
        /// If this flag is not set, the texture will be created without loading the image data, which can be useful for scenarios where
        /// you only need to access metadata or key-value data without needing the actual texture data in memory.
        /// </summary>
        TEXTURE_CREATE_LOAD_IMAGE_DATA_BIT = 0x01,

        /// <summary>
        /// Load the raw key-value data block instead of parsing it into individual key-value pairs.
        /// </summary>
        TEXTURE_CREATE_RAW_KVDATA_BIT = 0x02,

        /// <summary>
        /// Skip any key-value data. This overrides <see cref="TEXTURE_CREATE_RAW_KVDATA_BIT"/>.
        /// </summary>
        TEXTURE_CREATE_SKIP_KVDATA_BIT = 0x04,

        /// <summary>
        /// Load a texture that is compatible with the rules of the <c>KHR_texture_basisu</c> glTF extension.
        /// </summary>
        TEXTURE_CREATE_CHECK_GLTF_BASISU_BIT = 0x08
    }

}