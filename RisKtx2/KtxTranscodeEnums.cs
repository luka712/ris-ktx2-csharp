namespace RisKtx2;

/// <summary>
/// The KtxTranscodeFlags enumeration defines flags that can be used to control the transcoding process when converting BasisU/ETC1S or UASTC compressed textures to other formats. These flags can specify options such as how to handle non-power-of-two textures, whether to transcode alpha data for opaque formats, and whether to request higher quality transcoding for certain formats.
/// </summary>
public enum KtxTranscodeFlags : uint
{
    /// <summary>
    /// No special transcoding options.
    /// </summary>   
    NONE = 0,

    /// <summary>
    /// PVRTC1: decode a non-power-of-two ETC1S texture level to the next larger power of two.
    /// Ignored if the slice's dimensions are already a power of two.
    /// Not implemented yet in libktx, but reserved for future support.
    /// </summary>
    KTX_TF_PVRTC_DECODE_TO_NEXT_POW2 = 2,

    /// <summary>
    /// When decoding to an opaque texture format, decode the alpha slice instead of the color slice
    /// to the output texture format if the Basis data has alpha. Has no effect if there is no alpha data.
    /// </summary>
    KTX_TF_TRANSCODE_ALPHA_DATA_TO_OPAQUE_FORMATS = 4,

    /// <summary>
    /// Request a higher quality transcode of UASTC to BC1, BC3, ETC2_EAC_R11 and ETC2_EAC_RG11.
    /// The flag is unused by the other UASTC transcoders.
    /// </summary>
    KTX_TF_HIGH_QUALITY = 32,
}

/// <summary>
/// Enumerators for specifying the transcoding target format.
/// </summary>
/// <remarks>
/// <para>
/// For BasisU/ETC1S data, <em>opaque</em> and <em>alpha</em> refer to two separate RGB images (slices) within
/// the BasisU compressed data. For UASTC data they refer to the RGB and the alpha components of the UASTC data.
/// If the original image had only two components, R is stored in the opaque portion and G in the alpha portion,
/// and the R value is replicated in the RGB components. For BasisU the G value is replicated in all three
/// components of the alpha slice. If the original image had only one component, its value is replicated
/// in all three components of the opaque portion and there is no alpha.
/// </para>
/// <para>
/// You should not transcode sRGB encoded data to <see cref="KTX_TTF_BC4_R"/>, <see cref="KTX_TTF_BC5_RG"/>,
/// <see cref="KTX_TTF_ETC2_EAC_R11"/>, <see cref="KTX_TTF_ETC2_EAC_RG11"/>, <see cref="KTX_TTF_RGB565"/>,
/// <see cref="KTX_TTF_BGR565"/> or <see cref="KTX_TTF_RGBA4444"/>, as neither OpenGL nor Vulkan support sRGB
/// variants of these formats. Doing sRGB decoding in the shader will not produce correct results if any texture
/// filtering is being used.
/// </para>
/// <para>
/// The values match <c>ktx_transcode_fmt_e</c> in libktx. The members without an <c>KTX_TTF_</c> prefix
/// (<see cref="ETC2_RGBA"/>, <see cref="BC3_RGBA"/>, <see cref="BC7_RGBA"/>, <see cref="ASTC_4X4_RGBA"/>,
/// <see cref="RGBA32"/>) are the same values as the <c>KTX_TTF_*</c> ones of the same name.
/// </para>
/// </remarks>
public enum KtxTranscodeFormat : uint
{
    // Compressed formats

    // ETC1-2

    /// <summary>
    /// ETC1 compressed RGB texture (opaque only; 4 bits per pixel). Returns the RGB data of the texture.
    /// </summary>
    KTX_TTF_ETC1_RGB = 0,

    /// <summary>
    /// Transcode to ETC2 compressed RGBA texture. 
    /// Opaque+alpha: an EAC_A8 block followed by an ETC1 block. The alpha channel will be opaque
    /// for textures without an alpha channel.
    /// </summary>
    ETC2_RGBA = 1,

    // BC1-5, BC7 (desktop, some mobile devices)

    /// <summary>
    /// BC1 (DXT1) compressed RGB texture (opaque only; 4 bits per pixel).
    /// </summary>
    KTX_TTF_BC1_RGB = 2,

    /// <summary>
    /// Transcode to BC3 compressed RGBA texture.
    /// Common on desktop devices.
    /// Oldest and most widely supported block compression format for color textures.
    /// Opaque+alpha: a BC4 block with alpha followed by a BC1 block. The alpha channel will be opaque
    /// for textures without an alpha channel.
    /// </summary>
    BC3_RGBA = 3,

    /// <summary>
    /// One BC4 block (single channel, R). R is taken from the opaque slice's G, or from the alpha slice's G
    /// if <see cref="KtxTranscodeFlags.KTX_TF_TRANSCODE_ALPHA_DATA_TO_OPAQUE_FORMATS"/> is specified.
    /// </summary>
    KTX_TTF_BC4_R = 4,

    /// <summary>
    /// Two BC4 blocks (two channels, RG). R is taken from the opaque slice, G from the alpha slice.
    /// </summary>
    KTX_TTF_BC5_RG = 5,

    /// <summary>
    /// BC7 compressed RGBA texture.
    /// High quality block compression for color textures.
    /// Supports alpha channel and is suitable for diffuse/physically based textures.
    /// Uses RGB or RGBA mode 5 for ETC1S and modes 1, 2, 3, 4, 5, 6 and 7 for UASTC.
    /// </summary>
    BC7_RGBA = 6,

    // PVRTC1 4bpp (mobile, PowerVR devices)

    /// <summary>
    /// PVRTC1 4 bits per pixel, RGB (mobile, PowerVR devices). Opaque only.
    /// Returns RGB data, or the alpha data if
    /// <see cref="KtxTranscodeFlags.KTX_TF_TRANSCODE_ALPHA_DATA_TO_OPAQUE_FORMATS"/> is specified.
    /// </summary>
    KTX_TTF_PVRTC1_4_RGB = 8,

    /// <summary>
    /// PVRTC1 4 bits per pixel, RGBA. Opaque+alpha; most useful for simple opacity maps.
    /// If the texture doesn't have an alpha channel, <see cref="KTX_TTF_PVRTC1_4_RGB"/> is used instead.
    /// Lowest quality of any supported texture format.
    /// </summary>
    KTX_TTF_PVRTC1_4_RGBA = 9,

    /// <summary>
    /// Compressed ASTC 4x4 RGBA texture.
    /// Common on mobile devices, especially Apple. High quality block compression for color textures.
    /// Supports alpha channel and is suitable for diffuse/physically based textures.
    /// The alpha channel will be opaque for textures without an alpha channel. The transcoder uses
    /// RGB/RGBA/L/LA modes, void extent, and up to two ([0,47] and [0,255]) endpoint precisions.
    /// </summary>
    ASTC_4X4_RGBA = 10,

    // ATC and FXT1 formats are not supported by KTX2 as there
    // are no equivalent VkFormats.

    /// <summary>
    /// PVRTC2 4 bits per pixel, RGB. Opaque only. Almost BC1 quality, much faster to transcode,
    /// and supports arbitrary texture dimensions (unlike PVRTC1 RGB).
    /// </summary>
    KTX_TTF_PVRTC2_4_RGB = 18,

    /// <summary>
    /// PVRTC2 4 bits per pixel, RGBA. Opaque+alpha. Slower to transcode than <see cref="KTX_TTF_PVRTC2_4_RGB"/>.
    /// Premultiplied alpha is highly recommended, otherwise the color channel can leak into the alpha channel
    /// on transparent blocks.
    /// </summary>
    KTX_TTF_PVRTC2_4_RGBA = 19,

    /// <summary>
    /// ETC2 EAC R11 (unsigned), R only. R is taken from the opaque slice's G, or from the alpha slice's G
    /// if <see cref="KtxTranscodeFlags.KTX_TF_TRANSCODE_ALPHA_DATA_TO_OPAQUE_FORMATS"/> is specified.
    /// </summary>
    KTX_TTF_ETC2_EAC_R11 = 20,

    /// <summary>
    /// ETC2 EAC RG11 (unsigned), RG only: R is the opaque slice's G and G is the alpha slice's G.
    /// The texture should have an alpha channel (if not, G will be all 255's). For tangent space normal maps.
    /// </summary>
    KTX_TTF_ETC2_EAC_RG11 = 21,

    /// <summary>
    /// Uncompressed RGBA 32bpp image format.
    /// Not a block compressed format.
    /// Supported on all devices.
    /// Stored in raster (not block) order in memory, R is the first byte and A is the last byte.
    /// </summary>
    RGBA32 = 13,

    /// <summary>
    /// Uncompressed 16bpp RGB image stored in raster (not block) order in memory, with R at bit position 11.
    /// </summary>
    KTX_TTF_RGB565 = 14,

    /// <summary>
    /// Uncompressed 16bpp RGB image stored in raster (not block) order in memory, with R at bit position 0.
    /// </summary>
    KTX_TTF_BGR565 = 15,

    /// <summary>
    /// Uncompressed 16bpp RGBA image stored in raster (not block) order in memory,
    /// with R at bit position 12 and A at bit position 0.
    /// </summary>
    KTX_TTF_RGBA4444 = 16,

    // Values for automatic selection of RGB or RGBA depending if alpha
    // present.

    /// <summary>
    /// Automatically selects <see cref="KTX_TTF_ETC1_RGB"/> or <see cref="ETC2_RGBA"/> according to the presence of alpha.
    /// </summary>
    KTX_TTF_ETC = 22,

    /// <summary>
    /// Automatically selects <see cref="KTX_TTF_BC1_RGB"/> or <see cref="BC3_RGBA"/> according to the presence of alpha.
    /// </summary>
    KTX_TTF_BC1_OR_3 = 23,

    /// <summary>
    /// Transcode format is not specified.
    /// </summary>
    NO_SELECTION = 0x7fffffff,
}
