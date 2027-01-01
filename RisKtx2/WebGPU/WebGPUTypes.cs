namespace RisKtx2;

/// <summary>
/// WebGPU texture usage flags (<c>WGPUTextureUsage</c>, a 64-bit <c>WGPUFlags</c>) as defined by the
/// webgpu-native/webgpu-headers <c>webgpu.h</c> that ris-ktx2-cpp is built against.
/// </summary>
[Flags]
public enum WGPUTextureUsage : ulong
{
    /// <summary>No usage. Passed to the upload it selects <see cref="CopyDst"/> | <see cref="TextureBinding"/>.</summary>
    None = 0x0,

    /// <summary>WGPUTextureUsage_CopySrc.</summary>
    CopySrc = 0x1,

    /// <summary>WGPUTextureUsage_CopyDst.</summary>
    CopyDst = 0x2,

    /// <summary>WGPUTextureUsage_TextureBinding.</summary>
    TextureBinding = 0x4,

    /// <summary>WGPUTextureUsage_StorageBinding.</summary>
    StorageBinding = 0x8,

    /// <summary>WGPUTextureUsage_RenderAttachment.</summary>
    RenderAttachment = 0x10,

    /// <summary>WGPUTextureUsage_TransientAttachment.</summary>
    TransientAttachment = 0x20,
}

/// <summary>
/// WebGPU texture formats (<c>WGPUTextureFormat</c>) as defined by the webgpu-native/webgpu-headers <c>webgpu.h</c>
/// that ris-ktx2-cpp is built against. Only the formats <see cref="KtxWebGPU.GetTextureFormat"/> can return are listed.
/// </summary>
/// <remarks>
/// The numeric values differ from older headers (e.g. the one used by Silk.NET.WebGPU 2.x), so convert by name,
/// not by casting the number, when talking to such a binding.
/// </remarks>
public enum WGPUTextureFormat : uint
{
#pragma warning disable CS1591 // Names match webgpu.h.
    Undefined = 0x00,
    R8Unorm = 0x01,
    R8Snorm = 0x02,
    R8Uint = 0x03,
    R8Sint = 0x04,
    RG8Unorm = 0x0A,
    RG8Snorm = 0x0B,
    RG8Uint = 0x0C,
    RG8Sint = 0x0D,
    RGBA8Unorm = 0x16,
    RGBA8UnormSrgb = 0x17,
    BGRA8Unorm = 0x1B,
    BGRA8UnormSrgb = 0x1C,
    BC1RGBAUnorm = 0x32,
    BC1RGBAUnormSrgb = 0x33,
    BC2RGBAUnorm = 0x34,
    BC2RGBAUnormSrgb = 0x35,
    BC3RGBAUnorm = 0x36,
    BC3RGBAUnormSrgb = 0x37,
    BC4RUnorm = 0x38,
    BC4RSnorm = 0x39,
    BC5RGUnorm = 0x3A,
    BC5RGSnorm = 0x3B,
    BC6HRGBUfloat = 0x3C,
    BC6HRGBFloat = 0x3D,
    BC7RGBAUnorm = 0x3E,
    BC7RGBAUnormSrgb = 0x3F,
    ETC2RGB8Unorm = 0x40,
    ETC2RGB8UnormSrgb = 0x41,
    ETC2RGB8A1Unorm = 0x42,
    ETC2RGB8A1UnormSrgb = 0x43,
    ETC2RGBA8Unorm = 0x44,
    ETC2RGBA8UnormSrgb = 0x45,
    EACR11Unorm = 0x46,
    EACR11Snorm = 0x47,
    EACRG11Unorm = 0x48,
    EACRG11Snorm = 0x49,
    ASTC4x4Unorm = 0x4A,
    ASTC4x4UnormSrgb = 0x4B,
    ASTC5x4Unorm = 0x4C,
    ASTC5x4UnormSrgb = 0x4D,
    ASTC5x5Unorm = 0x4E,
    ASTC5x5UnormSrgb = 0x4F,
    ASTC6x5Unorm = 0x50,
    ASTC6x5UnormSrgb = 0x51,
    ASTC6x6Unorm = 0x52,
    ASTC6x6UnormSrgb = 0x53,
    ASTC8x5Unorm = 0x54,
    ASTC8x5UnormSrgb = 0x55,
    ASTC8x6Unorm = 0x56,
    ASTC8x6UnormSrgb = 0x57,
    ASTC8x8Unorm = 0x58,
    ASTC8x8UnormSrgb = 0x59,
    ASTC10x5Unorm = 0x5A,
    ASTC10x5UnormSrgb = 0x5B,
    ASTC10x6Unorm = 0x5C,
    ASTC10x6UnormSrgb = 0x5D,
    ASTC10x8Unorm = 0x5E,
    ASTC10x8UnormSrgb = 0x5F,
    ASTC10x10Unorm = 0x60,
    ASTC10x10UnormSrgb = 0x61,
    ASTC12x10Unorm = 0x62,
    ASTC12x10UnormSrgb = 0x63,
    ASTC12x12Unorm = 0x64,
    ASTC12x12UnormSrgb = 0x65,
#pragma warning restore CS1591
}
