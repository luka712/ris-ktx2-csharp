namespace RisKtx2;
 /// <summary>
    /// The <see cref="VkFormat"/> enumeration defines the various pixel formats that can be used in Vulkan textures.
    /// </summary>
    public enum VkFormat : uint
    {
        /// <summary>
        /// The format is not specified.
        /// </summary>
        UNDEFINED = 0,
        /// <summary>
        /// Two-component, 8-bit packed format. Components from the most to the least significant bits: R (4 bits), G (4 bits). Each is unsigned normalized.
        /// </summary>
        R4G4_UNORM_PACK8 = 1,
        /// <summary>
        /// Four-component, 16-bit packed format. Components from the most to the least significant bits: R (4 bits), G (4 bits), B (4 bits), A (4 bits). Each is unsigned normalized.
        /// </summary>
        R4G4B4A4_UNORM_PACK16 = 2,
        /// <summary>
        /// Four-component, 16-bit packed format. Components from the most to the least significant bits: B (4 bits), G (4 bits), R (4 bits), A (4 bits). Each is unsigned normalized.
        /// </summary>
        B4G4R4A4_UNORM_PACK16 = 3,
        /// <summary>
        /// Three-component, 16-bit packed format. Components from the most to the least significant bits: R (5 bits), G (6 bits), B (5 bits). Each is unsigned normalized.
        /// </summary>
        R5G6B5_UNORM_PACK16 = 4,
        /// <summary>
        /// Three-component, 16-bit packed format. Components from the most to the least significant bits: B (5 bits), G (6 bits), R (5 bits). Each is unsigned normalized.
        /// </summary>
        B5G6R5_UNORM_PACK16 = 5,
        /// <summary>
        /// Four-component, 16-bit packed format. Components from the most to the least significant bits: R (5 bits), G (5 bits), B (5 bits), A (1 bit). Each is unsigned normalized.
        /// </summary>
        R5G5B5A1_UNORM_PACK16 = 6,
        /// <summary>
        /// Four-component, 16-bit packed format. Components from the most to the least significant bits: B (5 bits), G (5 bits), R (5 bits), A (1 bit). Each is unsigned normalized.
        /// </summary>
        B5G5R5A1_UNORM_PACK16 = 7,
        /// <summary>
        /// Four-component, 16-bit packed format. Components from the most to the least significant bits: A (1 bit), R (5 bits), G (5 bits), B (5 bits). Each is unsigned normalized.
        /// </summary>
        A1R5G5B5_UNORM_PACK16 = 8,
        /// <summary>
        /// One-component, 8-bit format: R, unsigned normalized.
        /// </summary>
        R8_UNORM = 9,
        /// <summary>
        /// One-component, 8-bit format: R, signed normalized.
        /// </summary>
        R8_SNORM = 10,
        /// <summary>
        /// One-component, 8-bit format: R, unsigned scaled (integer converted to float, not normalized).
        /// </summary>
        R8_USCALED = 11,
        /// <summary>
        /// One-component, 8-bit format: R, signed scaled (integer converted to float, not normalized).
        /// </summary>
        R8_SSCALED = 12,
        /// <summary>
        /// One-component, 8-bit format: R, unsigned integer.
        /// </summary>
        R8_UINT = 13,
        /// <summary>
        /// One-component, 8-bit format: R, signed integer.
        /// </summary>
        R8_SINT = 14,
        /// <summary>
        /// One-component, 8-bit format: R, unsigned normalized with sRGB nonlinear encoding.
        /// </summary>
        R8_SRGB = 15,
        /// <summary>
        /// Two-component, 16-bit format: R, G stored in that memory order, 8 bits each. Each is unsigned normalized.
        /// </summary>
        R8G8_UNORM = 16,
        /// <summary>
        /// Two-component, 16-bit format: R, G stored in that memory order, 8 bits each. Each is signed normalized.
        /// </summary>
        R8G8_SNORM = 17,
        /// <summary>
        /// Two-component, 16-bit format: R, G stored in that memory order, 8 bits each. Each is unsigned scaled (integer converted to float, not normalized).
        /// </summary>
        R8G8_USCALED = 18,
        /// <summary>
        /// Two-component, 16-bit format: R, G stored in that memory order, 8 bits each. Each is signed scaled (integer converted to float, not normalized).
        /// </summary>
        R8G8_SSCALED = 19,
        /// <summary>
        /// Two-component, 16-bit format: R, G stored in that memory order, 8 bits each. Each is unsigned integer.
        /// </summary>
        R8G8_UINT = 20,
        /// <summary>
        /// Two-component, 16-bit format: R, G stored in that memory order, 8 bits each. Each is signed integer.
        /// </summary>
        R8G8_SINT = 21,
        /// <summary>
        /// Two-component, 16-bit format: R, G stored in that memory order, 8 bits each. Unsigned normalized; the R, G and B components use the sRGB nonlinear encoding.
        /// </summary>
        R8G8_SRGB = 22,
        /// <summary>
        /// Three-component, 24-bit format: R, G, B stored in that memory order, 8 bits each. Each is unsigned normalized.
        /// </summary>
        R8G8B8_UNORM = 23,
        /// <summary>
        /// Three-component, 24-bit format: R, G, B stored in that memory order, 8 bits each. Each is signed normalized.
        /// </summary>
        R8G8B8_SNORM = 24,
        /// <summary>
        /// Three-component, 24-bit format: R, G, B stored in that memory order, 8 bits each. Each is unsigned scaled (integer converted to float, not normalized).
        /// </summary>
        R8G8B8_USCALED = 25,
        /// <summary>
        /// Three-component, 24-bit format: R, G, B stored in that memory order, 8 bits each. Each is signed scaled (integer converted to float, not normalized).
        /// </summary>
        R8G8B8_SSCALED = 26,
        /// <summary>
        /// Three-component, 24-bit format: R, G, B stored in that memory order, 8 bits each. Each is unsigned integer.
        /// </summary>
        R8G8B8_UINT = 27,
        /// <summary>
        /// Three-component, 24-bit format: R, G, B stored in that memory order, 8 bits each. Each is signed integer.
        /// </summary>
        R8G8B8_SINT = 28,
        /// <summary>
        /// Three-component, 24-bit format: R, G, B stored in that memory order, 8 bits each. Unsigned normalized; the R, G and B components use the sRGB nonlinear encoding.
        /// </summary>
        R8G8B8_SRGB = 29,
        /// <summary>
        /// Three-component, 24-bit format: B, G, R stored in that memory order, 8 bits each. Each is unsigned normalized.
        /// </summary>
        B8G8R8_UNORM = 30,
        /// <summary>
        /// Three-component, 24-bit format: B, G, R stored in that memory order, 8 bits each. Each is signed normalized.
        /// </summary>
        B8G8R8_SNORM = 31,
        /// <summary>
        /// Three-component, 24-bit format: B, G, R stored in that memory order, 8 bits each. Each is unsigned scaled (integer converted to float, not normalized).
        /// </summary>
        B8G8R8_USCALED = 32,
        /// <summary>
        /// Three-component, 24-bit format: B, G, R stored in that memory order, 8 bits each. Each is signed scaled (integer converted to float, not normalized).
        /// </summary>
        B8G8R8_SSCALED = 33,
        /// <summary>
        /// Three-component, 24-bit format: B, G, R stored in that memory order, 8 bits each. Each is unsigned integer.
        /// </summary>
        B8G8R8_UINT = 34,
        /// <summary>
        /// Three-component, 24-bit format: B, G, R stored in that memory order, 8 bits each. Each is signed integer.
        /// </summary>
        B8G8R8_SINT = 35,
        /// <summary>
        /// Three-component, 24-bit format: B, G, R stored in that memory order, 8 bits each. Unsigned normalized; the R, G and B components use the sRGB nonlinear encoding.
        /// </summary>
        B8G8R8_SRGB = 36,
        /// <summary>
        /// Four-component, 32-bit format: R, G, B, A stored in that memory order, 8 bits each. Each is unsigned normalized.
        /// </summary>
        R8G8B8A8_UNORM = 37,
        /// <summary>
        /// Four-component, 32-bit format: R, G, B, A stored in that memory order, 8 bits each. Each is signed normalized.
        /// </summary>
        R8G8B8A8_SNORM = 38,
        /// <summary>
        /// Four-component, 32-bit format: R, G, B, A stored in that memory order, 8 bits each. Each is unsigned scaled (integer converted to float, not normalized).
        /// </summary>
        R8G8B8A8_USCALED = 39,
        /// <summary>
        /// Four-component, 32-bit format: R, G, B, A stored in that memory order, 8 bits each. Each is signed scaled (integer converted to float, not normalized).
        /// </summary>
        R8G8B8A8_SSCALED = 40,
        /// <summary>
        /// Four-component, 32-bit format: R, G, B, A stored in that memory order, 8 bits each. Each is unsigned integer.
        /// </summary>
        R8G8B8A8_UINT = 41,
        /// <summary>
        /// Four-component, 32-bit format: R, G, B, A stored in that memory order, 8 bits each. Each is signed integer.
        /// </summary>
        R8G8B8A8_SINT = 42,
        /// <summary>
        /// Four-component, 32-bit format: R, G, B, A stored in that memory order, 8 bits each. Unsigned normalized; the R, G and B components use the sRGB nonlinear encoding and alpha is linear.
        /// </summary>
        R8G8B8A8_SRGB = 43,
        /// <summary>
        /// Four-component, 32-bit format: B, G, R, A stored in that memory order, 8 bits each. Each is unsigned normalized.
        /// </summary>
        B8G8R8A8_UNORM = 44,
        /// <summary>
        /// Four-component, 32-bit format: B, G, R, A stored in that memory order, 8 bits each. Each is signed normalized.
        /// </summary>
        B8G8R8A8_SNORM = 45,
        /// <summary>
        /// Four-component, 32-bit format: B, G, R, A stored in that memory order, 8 bits each. Each is unsigned scaled (integer converted to float, not normalized).
        /// </summary>
        B8G8R8A8_USCALED = 46,
        /// <summary>
        /// Four-component, 32-bit format: B, G, R, A stored in that memory order, 8 bits each. Each is signed scaled (integer converted to float, not normalized).
        /// </summary>
        B8G8R8A8_SSCALED = 47,
        /// <summary>
        /// Four-component, 32-bit format: B, G, R, A stored in that memory order, 8 bits each. Each is unsigned integer.
        /// </summary>
        B8G8R8A8_UINT = 48,
        /// <summary>
        /// Four-component, 32-bit format: B, G, R, A stored in that memory order, 8 bits each. Each is signed integer.
        /// </summary>
        B8G8R8A8_SINT = 49,
        /// <summary>
        /// Four-component, 32-bit format: B, G, R, A stored in that memory order, 8 bits each. Unsigned normalized; the R, G and B components use the sRGB nonlinear encoding and alpha is linear.
        /// </summary>
        B8G8R8A8_SRGB = 50,
        /// <summary>
        /// Four-component, 32-bit packed format. Components from the most to the least significant bits: A (8 bits), B (8 bits), G (8 bits), R (8 bits). Each is unsigned normalized.
        /// </summary>
        A8B8G8R8_UNORM_PACK32 = 51,
        /// <summary>
        /// Four-component, 32-bit packed format. Components from the most to the least significant bits: A (8 bits), B (8 bits), G (8 bits), R (8 bits). Each is signed normalized.
        /// </summary>
        A8B8G8R8_SNORM_PACK32 = 52,
        /// <summary>
        /// Four-component, 32-bit packed format. Components from the most to the least significant bits: A (8 bits), B (8 bits), G (8 bits), R (8 bits). Each is unsigned scaled (integer converted to float, not normalized).
        /// </summary>
        A8B8G8R8_USCALED_PACK32 = 53,
        /// <summary>
        /// Four-component, 32-bit packed format. Components from the most to the least significant bits: A (8 bits), B (8 bits), G (8 bits), R (8 bits). Each is signed scaled (integer converted to float, not normalized).
        /// </summary>
        A8B8G8R8_SSCALED_PACK32 = 54,
        /// <summary>
        /// Four-component, 32-bit packed format. Components from the most to the least significant bits: A (8 bits), B (8 bits), G (8 bits), R (8 bits). Each is unsigned integer.
        /// </summary>
        A8B8G8R8_UINT_PACK32 = 55,
        /// <summary>
        /// Four-component, 32-bit packed format. Components from the most to the least significant bits: A (8 bits), B (8 bits), G (8 bits), R (8 bits). Each is signed integer.
        /// </summary>
        A8B8G8R8_SINT_PACK32 = 56,
        /// <summary>
        /// Four-component, 32-bit packed format. Components from the most to the least significant bits: A (8 bits), B (8 bits), G (8 bits), R (8 bits). Unsigned normalized; the R, G and B components use the sRGB nonlinear encoding and alpha is linear.
        /// </summary>
        A8B8G8R8_SRGB_PACK32 = 57,
        /// <summary>
        /// Four-component, 32-bit packed format. Components from the most to the least significant bits: A (2 bits), R (10 bits), G (10 bits), B (10 bits). Each is unsigned normalized.
        /// </summary>
        A2R10G10B10_UNORM_PACK32 = 58,
        /// <summary>
        /// Four-component, 32-bit packed format. Components from the most to the least significant bits: A (2 bits), R (10 bits), G (10 bits), B (10 bits). Each is signed normalized.
        /// </summary>
        A2R10G10B10_SNORM_PACK32 = 59,
        /// <summary>
        /// Four-component, 32-bit packed format. Components from the most to the least significant bits: A (2 bits), R (10 bits), G (10 bits), B (10 bits). Each is unsigned scaled (integer converted to float, not normalized).
        /// </summary>
        A2R10G10B10_USCALED_PACK32 = 60,
        /// <summary>
        /// Four-component, 32-bit packed format. Components from the most to the least significant bits: A (2 bits), R (10 bits), G (10 bits), B (10 bits). Each is signed scaled (integer converted to float, not normalized).
        /// </summary>
        A2R10G10B10_SSCALED_PACK32 = 61,
        /// <summary>
        /// Four-component, 32-bit packed format. Components from the most to the least significant bits: A (2 bits), R (10 bits), G (10 bits), B (10 bits). Each is unsigned integer.
        /// </summary>
        A2R10G10B10_UINT_PACK32 = 62,
        /// <summary>
        /// Four-component, 32-bit packed format. Components from the most to the least significant bits: A (2 bits), R (10 bits), G (10 bits), B (10 bits). Each is signed integer.
        /// </summary>
        A2R10G10B10_SINT_PACK32 = 63,
        /// <summary>
        /// Four-component, 32-bit packed format. Components from the most to the least significant bits: A (2 bits), B (10 bits), G (10 bits), R (10 bits). Each is unsigned normalized.
        /// </summary>
        A2B10G10R10_UNORM_PACK32 = 64,
        /// <summary>
        /// Four-component, 32-bit packed format. Components from the most to the least significant bits: A (2 bits), B (10 bits), G (10 bits), R (10 bits). Each is signed normalized.
        /// </summary>
        A2B10G10R10_SNORM_PACK32 = 65,
        /// <summary>
        /// Four-component, 32-bit packed format. Components from the most to the least significant bits: A (2 bits), B (10 bits), G (10 bits), R (10 bits). Each is unsigned scaled (integer converted to float, not normalized).
        /// </summary>
        A2B10G10R10_USCALED_PACK32 = 66,
        /// <summary>
        /// Four-component, 32-bit packed format. Components from the most to the least significant bits: A (2 bits), B (10 bits), G (10 bits), R (10 bits). Each is signed scaled (integer converted to float, not normalized).
        /// </summary>
        A2B10G10R10_SSCALED_PACK32 = 67,
        /// <summary>
        /// Four-component, 32-bit packed format. Components from the most to the least significant bits: A (2 bits), B (10 bits), G (10 bits), R (10 bits). Each is unsigned integer.
        /// </summary>
        A2B10G10R10_UINT_PACK32 = 68,
        /// <summary>
        /// Four-component, 32-bit packed format. Components from the most to the least significant bits: A (2 bits), B (10 bits), G (10 bits), R (10 bits). Each is signed integer.
        /// </summary>
        A2B10G10R10_SINT_PACK32 = 69,
        /// <summary>
        /// One-component, 16-bit format: R, unsigned normalized.
        /// </summary>
        R16_UNORM = 70,
        /// <summary>
        /// One-component, 16-bit format: R, signed normalized.
        /// </summary>
        R16_SNORM = 71,
        /// <summary>
        /// One-component, 16-bit format: R, unsigned scaled (integer converted to float, not normalized).
        /// </summary>
        R16_USCALED = 72,
        /// <summary>
        /// One-component, 16-bit format: R, signed scaled (integer converted to float, not normalized).
        /// </summary>
        R16_SSCALED = 73,
        /// <summary>
        /// One-component, 16-bit format: R, unsigned integer.
        /// </summary>
        R16_UINT = 74,
        /// <summary>
        /// One-component, 16-bit format: R, signed integer.
        /// </summary>
        R16_SINT = 75,
        /// <summary>
        /// One-component, 16-bit format: R, signed floating point.
        /// </summary>
        R16_SFLOAT = 76,
        /// <summary>
        /// Two-component, 32-bit format: R, G stored in that memory order, 16 bits each. Each is unsigned normalized.
        /// </summary>
        R16G16_UNORM = 77,
        /// <summary>
        /// Two-component, 32-bit format: R, G stored in that memory order, 16 bits each. Each is signed normalized.
        /// </summary>
        R16G16_SNORM = 78,
        /// <summary>
        /// Two-component, 32-bit format: R, G stored in that memory order, 16 bits each. Each is unsigned scaled (integer converted to float, not normalized).
        /// </summary>
        R16G16_USCALED = 79,
        /// <summary>
        /// Two-component, 32-bit format: R, G stored in that memory order, 16 bits each. Each is signed scaled (integer converted to float, not normalized).
        /// </summary>
        R16G16_SSCALED = 80,
        /// <summary>
        /// Two-component, 32-bit format: R, G stored in that memory order, 16 bits each. Each is unsigned integer.
        /// </summary>
        R16G16_UINT = 81,
        /// <summary>
        /// Two-component, 32-bit format: R, G stored in that memory order, 16 bits each. Each is signed integer.
        /// </summary>
        R16G16_SINT = 82,
        /// <summary>
        /// Two-component, 32-bit format: R, G stored in that memory order, 16 bits each. Each is signed floating point.
        /// </summary>
        R16G16_SFLOAT = 83,
        /// <summary>
        /// Three-component, 48-bit format: R, G, B stored in that memory order, 16 bits each. Each is unsigned normalized.
        /// </summary>
        R16G16B16_UNORM = 84,
        /// <summary>
        /// Three-component, 48-bit format: R, G, B stored in that memory order, 16 bits each. Each is signed normalized.
        /// </summary>
        R16G16B16_SNORM = 85,
        /// <summary>
        /// Three-component, 48-bit format: R, G, B stored in that memory order, 16 bits each. Each is unsigned scaled (integer converted to float, not normalized).
        /// </summary>
        R16G16B16_USCALED = 86,
        /// <summary>
        /// Three-component, 48-bit format: R, G, B stored in that memory order, 16 bits each. Each is signed scaled (integer converted to float, not normalized).
        /// </summary>
        R16G16B16_SSCALED = 87,
        /// <summary>
        /// Three-component, 48-bit format: R, G, B stored in that memory order, 16 bits each. Each is unsigned integer.
        /// </summary>
        R16G16B16_UINT = 88,
        /// <summary>
        /// Three-component, 48-bit format: R, G, B stored in that memory order, 16 bits each. Each is signed integer.
        /// </summary>
        R16G16B16_SINT = 89,
        /// <summary>
        /// Three-component, 48-bit format: R, G, B stored in that memory order, 16 bits each. Each is signed floating point.
        /// </summary>
        R16G16B16_SFLOAT = 90,
        /// <summary>
        /// Four-component, 64-bit format: R, G, B, A stored in that memory order, 16 bits each. Each is unsigned normalized.
        /// </summary>
        R16G16B16A16_UNORM = 91,
        /// <summary>
        /// Four-component, 64-bit format: R, G, B, A stored in that memory order, 16 bits each. Each is signed normalized.
        /// </summary>
        R16G16B16A16_SNORM = 92,
        /// <summary>
        /// Four-component, 64-bit format: R, G, B, A stored in that memory order, 16 bits each. Each is unsigned scaled (integer converted to float, not normalized).
        /// </summary>
        R16G16B16A16_USCALED = 93,
        /// <summary>
        /// Four-component, 64-bit format: R, G, B, A stored in that memory order, 16 bits each. Each is signed scaled (integer converted to float, not normalized).
        /// </summary>
        R16G16B16A16_SSCALED = 94,
        /// <summary>
        /// Four-component, 64-bit format: R, G, B, A stored in that memory order, 16 bits each. Each is unsigned integer.
        /// </summary>
        R16G16B16A16_UINT = 95,
        /// <summary>
        /// Four-component, 64-bit format: R, G, B, A stored in that memory order, 16 bits each. Each is signed integer.
        /// </summary>
        R16G16B16A16_SINT = 96,
        /// <summary>
        /// Four-component, 64-bit format: R, G, B, A stored in that memory order, 16 bits each. Each is signed floating point.
        /// </summary>
        R16G16B16A16_SFLOAT = 97,
        /// <summary>
        /// One-component, 32-bit format: R, unsigned integer.
        /// </summary>
        R32_UINT = 98,
        /// <summary>
        /// One-component, 32-bit format: R, signed integer.
        /// </summary>
        R32_SINT = 99,
        /// <summary>
        /// One-component, 32-bit format: R, signed floating point.
        /// </summary>
        R32_SFLOAT = 100,
        /// <summary>
        /// Two-component, 64-bit format: R, G stored in that memory order, 32 bits each. Each is unsigned integer.
        /// </summary>
        R32G32_UINT = 101,
        /// <summary>
        /// Two-component, 64-bit format: R, G stored in that memory order, 32 bits each. Each is signed integer.
        /// </summary>
        R32G32_SINT = 102,
        /// <summary>
        /// Two-component, 64-bit format: R, G stored in that memory order, 32 bits each. Each is signed floating point.
        /// </summary>
        R32G32_SFLOAT = 103,
        /// <summary>
        /// Three-component, 96-bit format: R, G, B stored in that memory order, 32 bits each. Each is unsigned integer.
        /// </summary>
        R32G32B32_UINT = 104,
        /// <summary>
        /// Three-component, 96-bit format: R, G, B stored in that memory order, 32 bits each. Each is signed integer.
        /// </summary>
        R32G32B32_SINT = 105,
        /// <summary>
        /// Three-component, 96-bit format: R, G, B stored in that memory order, 32 bits each. Each is signed floating point.
        /// </summary>
        R32G32B32_SFLOAT = 106,
        /// <summary>
        /// Four-component, 128-bit format: R, G, B, A stored in that memory order, 32 bits each. Each is unsigned integer.
        /// </summary>
        R32G32B32A32_UINT = 107,
        /// <summary>
        /// Four-component, 128-bit format: R, G, B, A stored in that memory order, 32 bits each. Each is signed integer.
        /// </summary>
        R32G32B32A32_SINT = 108,
        /// <summary>
        /// Four-component, 128-bit format: R, G, B, A stored in that memory order, 32 bits each. Each is signed floating point.
        /// </summary>
        R32G32B32A32_SFLOAT = 109,
        /// <summary>
        /// One-component, 64-bit format: R, unsigned integer.
        /// </summary>
        R64_UINT = 110,
        /// <summary>
        /// One-component, 64-bit format: R, signed integer.
        /// </summary>
        R64_SINT = 111,
        /// <summary>
        /// One-component, 64-bit format: R, signed floating point.
        /// </summary>
        R64_SFLOAT = 112,
        /// <summary>
        /// Two-component, 128-bit format: R, G stored in that memory order, 64 bits each. Each is unsigned integer.
        /// </summary>
        R64G64_UINT = 113,
        /// <summary>
        /// Two-component, 128-bit format: R, G stored in that memory order, 64 bits each. Each is signed integer.
        /// </summary>
        R64G64_SINT = 114,
        /// <summary>
        /// Two-component, 128-bit format: R, G stored in that memory order, 64 bits each. Each is signed floating point.
        /// </summary>
        R64G64_SFLOAT = 115,
        /// <summary>
        /// Three-component, 192-bit format: R, G, B stored in that memory order, 64 bits each. Each is unsigned integer.
        /// </summary>
        R64G64B64_UINT = 116,
        /// <summary>
        /// Three-component, 192-bit format: R, G, B stored in that memory order, 64 bits each. Each is signed integer.
        /// </summary>
        R64G64B64_SINT = 117,
        /// <summary>
        /// Three-component, 192-bit format: R, G, B stored in that memory order, 64 bits each. Each is signed floating point.
        /// </summary>
        R64G64B64_SFLOAT = 118,
        /// <summary>
        /// Four-component, 256-bit format: R, G, B, A stored in that memory order, 64 bits each. Each is unsigned integer.
        /// </summary>
        R64G64B64A64_UINT = 119,
        /// <summary>
        /// Four-component, 256-bit format: R, G, B, A stored in that memory order, 64 bits each. Each is signed integer.
        /// </summary>
        R64G64B64A64_SINT = 120,
        /// <summary>
        /// Four-component, 256-bit format: R, G, B, A stored in that memory order, 64 bits each. Each is signed floating point.
        /// </summary>
        R64G64B64A64_SFLOAT = 121,
        /// <summary>
        /// Three-component, 32-bit packed format of unsigned floating-point values: 10-bit B (5-bit exponent, 5-bit mantissa), 11-bit G and 11-bit R (5-bit exponent, 6-bit mantissa), from the most to the least significant bits.
        /// </summary>
        B10G11R11_UFLOAT_PACK32 = 122,
        /// <summary>
        /// Three-component, 32-bit packed format with a shared exponent: 5-bit shared exponent E and 9-bit mantissas for B, G and R, from the most to the least significant bits. Unsigned floating point (RGB9E5).
        /// </summary>
        E5B9G9R9_UFLOAT_PACK32 = 123,
        /// <summary>
        /// Depth-only format: one 16-bit unsigned normalized depth component.
        /// </summary>
        D16_UNORM = 124,
        /// <summary>
        /// Depth-only 32-bit packed format: 24-bit unsigned normalized depth in the lower bits and 8 unused bits.
        /// </summary>
        X8_D24_UNORM_PACK32 = 125,
        /// <summary>
        /// Depth-only format: one 32-bit signed floating-point depth component.
        /// </summary>
        D32_SFLOAT = 126,
        /// <summary>
        /// Stencil-only format: one 8-bit unsigned integer stencil component.
        /// </summary>
        S8_UINT = 127,
        /// <summary>
        /// Depth/stencil format: 16-bit unsigned normalized depth and 8-bit unsigned integer stencil (24 bits; the memory layout is implementation dependent).
        /// </summary>
        D16_UNORM_S8_UINT = 128,
        /// <summary>
        /// Depth/stencil format: 24-bit unsigned normalized depth and 8-bit unsigned integer stencil (32 bits; the memory layout is implementation dependent).
        /// </summary>
        D24_UNORM_S8_UINT = 129,
        /// <summary>
        /// Depth/stencil format: 32-bit signed floating-point depth and 8-bit unsigned integer stencil (the memory layout is implementation dependent).
        /// </summary>
        D32_SFLOAT_S8_UINT = 130,
        /// <summary>
        /// BC1 (DXT1) block-compressed RGB: 64-bit blocks of 4x4 texels, unsigned normalized. Alpha is treated as 1.0.
        /// </summary>
        BC1_RGB_UNORM_BLOCK = 131,
        /// <summary>
        /// BC1 (DXT1) block-compressed RGB: 64-bit blocks of 4x4 texels, sRGB nonlinear encoding. Alpha is treated as 1.0.
        /// </summary>
        BC1_RGB_SRGB_BLOCK = 132,
        /// <summary>
        /// BC1 (DXT1) block-compressed RGBA: 64-bit blocks of 4x4 texels with 1-bit alpha, unsigned normalized.
        /// </summary>
        BC1_RGBA_UNORM_BLOCK = 133,
        /// <summary>
        /// BC1 (DXT1) block-compressed RGBA: 64-bit blocks of 4x4 texels with 1-bit alpha; the RGB components use sRGB nonlinear encoding, alpha is linear.
        /// </summary>
        BC1_RGBA_SRGB_BLOCK = 134,
        /// <summary>
        /// BC2 (DXT3) block-compressed RGBA: 128-bit blocks of 4x4 texels with explicit 4-bit alpha, unsigned normalized.
        /// </summary>
        BC2_UNORM_BLOCK = 135,
        /// <summary>
        /// BC2 (DXT3) block-compressed RGBA: 128-bit blocks of 4x4 texels with explicit 4-bit alpha; the RGB components use sRGB nonlinear encoding, alpha is linear.
        /// </summary>
        BC2_SRGB_BLOCK = 136,
        /// <summary>
        /// BC3 (DXT5) block-compressed RGBA: 128-bit blocks of 4x4 texels with interpolated alpha, unsigned normalized.
        /// </summary>
        BC3_UNORM_BLOCK = 137,
        /// <summary>
        /// BC3 (DXT5) block-compressed RGBA: 128-bit blocks of 4x4 texels with interpolated alpha; the RGB components use sRGB nonlinear encoding, alpha is linear.
        /// </summary>
        BC3_SRGB_BLOCK = 138,
        /// <summary>
        /// BC4 (RGTC1) block-compressed single channel (R): 64-bit blocks of 4x4 texels, unsigned normalized.
        /// </summary>
        BC4_UNORM_BLOCK = 139,
        /// <summary>
        /// BC4 (RGTC1) block-compressed single channel (R): 64-bit blocks of 4x4 texels, signed normalized.
        /// </summary>
        BC4_SNORM_BLOCK = 140,
        /// <summary>
        /// BC5 (RGTC2) block-compressed two channels (RG): 128-bit blocks of 4x4 texels, unsigned normalized.
        /// </summary>
        BC5_UNORM_BLOCK = 141,
        /// <summary>
        /// BC5 (RGTC2) block-compressed two channels (RG): 128-bit blocks of 4x4 texels, signed normalized.
        /// </summary>
        BC5_SNORM_BLOCK = 142,
        /// <summary>
        /// BC6H block-compressed HDR RGB: 128-bit blocks of 4x4 texels, unsigned floating point.
        /// </summary>
        BC6H_UFLOAT_BLOCK = 143,
        /// <summary>
        /// BC6H block-compressed HDR RGB: 128-bit blocks of 4x4 texels, signed floating point.
        /// </summary>
        BC6H_SFLOAT_BLOCK = 144,
        /// <summary>
        /// BC7 (BPTC) block-compressed RGBA: 128-bit blocks of 4x4 texels, unsigned normalized.
        /// </summary>
        BC7_UNORM_BLOCK = 145,
        /// <summary>
        /// BC7 (BPTC) block-compressed RGBA: 128-bit blocks of 4x4 texels; the RGB components use sRGB nonlinear encoding, alpha is linear.
        /// </summary>
        BC7_SRGB_BLOCK = 146,
        /// <summary>
        /// ETC2 block-compressed RGB: 64-bit blocks of 4x4 texels, unsigned normalized. Alpha is treated as 1.0.
        /// </summary>
        ETC2_R8G8B8_UNORM_BLOCK = 147,
        /// <summary>
        /// ETC2 block-compressed RGB: 64-bit blocks of 4x4 texels, sRGB nonlinear encoding. Alpha is treated as 1.0.
        /// </summary>
        ETC2_R8G8B8_SRGB_BLOCK = 148,
        /// <summary>
        /// ETC2 block-compressed RGB with 1-bit punch-through alpha: 64-bit blocks of 4x4 texels, unsigned normalized.
        /// </summary>
        ETC2_R8G8B8A1_UNORM_BLOCK = 149,
        /// <summary>
        /// ETC2 block-compressed RGB with 1-bit punch-through alpha: 64-bit blocks of 4x4 texels; RGB uses sRGB nonlinear encoding, alpha is linear.
        /// </summary>
        ETC2_R8G8B8A1_SRGB_BLOCK = 150,
        /// <summary>
        /// ETC2 block-compressed RGBA (ETC2 RGB plus EAC alpha): 128-bit blocks of 4x4 texels, unsigned normalized.
        /// </summary>
        ETC2_R8G8B8A8_UNORM_BLOCK = 151,
        /// <summary>
        /// ETC2 block-compressed RGBA (ETC2 RGB plus EAC alpha): 128-bit blocks of 4x4 texels; RGB uses sRGB nonlinear encoding, alpha is linear.
        /// </summary>
        ETC2_R8G8B8A8_SRGB_BLOCK = 152,
        /// <summary>
        /// EAC block-compressed single 11-bit channel (R): 64-bit blocks of 4x4 texels, unsigned normalized.
        /// </summary>
        EAC_R11_UNORM_BLOCK = 153,
        /// <summary>
        /// EAC block-compressed single 11-bit channel (R): 64-bit blocks of 4x4 texels, signed normalized.
        /// </summary>
        EAC_R11_SNORM_BLOCK = 154,
        /// <summary>
        /// EAC block-compressed two 11-bit channels (RG): 128-bit blocks of 4x4 texels, unsigned normalized.
        /// </summary>
        EAC_R11G11_UNORM_BLOCK = 155,
        /// <summary>
        /// EAC block-compressed two 11-bit channels (RG): 128-bit blocks of 4x4 texels, signed normalized.
        /// </summary>
        EAC_R11G11_SNORM_BLOCK = 156,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 4x4 texels, LDR, unsigned normalized.
        /// </summary>
        ASTC_4x4_UNORM_BLOCK = 157,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 4x4 texels, LDR; the RGB components use sRGB nonlinear encoding, alpha is linear.
        /// </summary>
        ASTC_4x4_SRGB_BLOCK = 158,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 5x4 texels, LDR, unsigned normalized.
        /// </summary>
        ASTC_5x4_UNORM_BLOCK = 159,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 5x4 texels, LDR; the RGB components use sRGB nonlinear encoding, alpha is linear.
        /// </summary>
        ASTC_5x4_SRGB_BLOCK = 160,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 5x5 texels, LDR, unsigned normalized.
        /// </summary>
        ASTC_5x5_UNORM_BLOCK = 161,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 5x5 texels, LDR; the RGB components use sRGB nonlinear encoding, alpha is linear.
        /// </summary>
        ASTC_5x5_SRGB_BLOCK = 162,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 6x5 texels, LDR, unsigned normalized.
        /// </summary>
        ASTC_6x5_UNORM_BLOCK = 163,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 6x5 texels, LDR; the RGB components use sRGB nonlinear encoding, alpha is linear.
        /// </summary>
        ASTC_6x5_SRGB_BLOCK = 164,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 6x6 texels, LDR, unsigned normalized.
        /// </summary>
        ASTC_6x6_UNORM_BLOCK = 165,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 6x6 texels, LDR; the RGB components use sRGB nonlinear encoding, alpha is linear.
        /// </summary>
        ASTC_6x6_SRGB_BLOCK = 166,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 8x5 texels, LDR, unsigned normalized.
        /// </summary>
        ASTC_8x5_UNORM_BLOCK = 167,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 8x5 texels, LDR; the RGB components use sRGB nonlinear encoding, alpha is linear.
        /// </summary>
        ASTC_8x5_SRGB_BLOCK = 168,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 8x6 texels, LDR, unsigned normalized.
        /// </summary>
        ASTC_8x6_UNORM_BLOCK = 169,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 8x6 texels, LDR; the RGB components use sRGB nonlinear encoding, alpha is linear.
        /// </summary>
        ASTC_8x6_SRGB_BLOCK = 170,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 8x8 texels, LDR, unsigned normalized.
        /// </summary>
        ASTC_8x8_UNORM_BLOCK = 171,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 8x8 texels, LDR; the RGB components use sRGB nonlinear encoding, alpha is linear.
        /// </summary>
        ASTC_8x8_SRGB_BLOCK = 172,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 10x5 texels, LDR, unsigned normalized.
        /// </summary>
        ASTC_10x5_UNORM_BLOCK = 173,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 10x5 texels, LDR; the RGB components use sRGB nonlinear encoding, alpha is linear.
        /// </summary>
        ASTC_10x5_SRGB_BLOCK = 174,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 10x6 texels, LDR, unsigned normalized.
        /// </summary>
        ASTC_10x6_UNORM_BLOCK = 175,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 10x6 texels, LDR; the RGB components use sRGB nonlinear encoding, alpha is linear.
        /// </summary>
        ASTC_10x6_SRGB_BLOCK = 176,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 10x8 texels, LDR, unsigned normalized.
        /// </summary>
        ASTC_10x8_UNORM_BLOCK = 177,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 10x8 texels, LDR; the RGB components use sRGB nonlinear encoding, alpha is linear.
        /// </summary>
        ASTC_10x8_SRGB_BLOCK = 178,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 10x10 texels, LDR, unsigned normalized.
        /// </summary>
        ASTC_10x10_UNORM_BLOCK = 179,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 10x10 texels, LDR; the RGB components use sRGB nonlinear encoding, alpha is linear.
        /// </summary>
        ASTC_10x10_SRGB_BLOCK = 180,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 12x10 texels, LDR, unsigned normalized.
        /// </summary>
        ASTC_12x10_UNORM_BLOCK = 181,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 12x10 texels, LDR; the RGB components use sRGB nonlinear encoding, alpha is linear.
        /// </summary>
        ASTC_12x10_SRGB_BLOCK = 182,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 12x12 texels, LDR, unsigned normalized.
        /// </summary>
        ASTC_12x12_UNORM_BLOCK = 183,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 12x12 texels, LDR; the RGB components use sRGB nonlinear encoding, alpha is linear.
        /// </summary>
        ASTC_12x12_SRGB_BLOCK = 184,
        /// <summary>
        /// Single-plane interleaved YCbCr format, 4:2:2 (chroma at half the horizontal resolution): components in the order G, B, G, R encode a 2x1 texel pair that shares one B and R sample; 8-bit unsigned normalized components.
        /// </summary>
        G8B8G8R8_422_UNORM = 1000156000,
        /// <summary>
        /// Single-plane interleaved YCbCr format, 4:2:2 (chroma at half the horizontal resolution): components in the order B, G, R, G encode a 2x1 texel pair that shares one B and R sample; 8-bit unsigned normalized components.
        /// </summary>
        B8G8R8G8_422_UNORM = 1000156001,
        /// <summary>
        /// Multi-planar YCbCr format with three separate planes (G, B, R), 4:2:0 (chroma at half the horizontal and half the vertical resolution), 8-bit unsigned normalized components.
        /// </summary>
        G8_B8_R8_3PLANE_420_UNORM = 1000156002,
        /// <summary>
        /// Multi-planar YCbCr format with two planes (G, and interleaved B and R), 4:2:0 (chroma at half the horizontal and half the vertical resolution), 8-bit unsigned normalized components.
        /// </summary>
        G8_B8R8_2PLANE_420_UNORM = 1000156003,
        /// <summary>
        /// Multi-planar YCbCr format with three separate planes (G, B, R), 4:2:2 (chroma at half the horizontal resolution), 8-bit unsigned normalized components.
        /// </summary>
        G8_B8_R8_3PLANE_422_UNORM = 1000156004,
        /// <summary>
        /// Multi-planar YCbCr format with two planes (G, and interleaved B and R), 4:2:2 (chroma at half the horizontal resolution), 8-bit unsigned normalized components.
        /// </summary>
        G8_B8R8_2PLANE_422_UNORM = 1000156005,
        /// <summary>
        /// Multi-planar YCbCr format with three separate planes (G, B, R), 4:4:4 (chroma at full resolution), 8-bit unsigned normalized components.
        /// </summary>
        G8_B8_R8_3PLANE_444_UNORM = 1000156006,
        /// <summary>
        /// One-component, 16-bit format: R unsigned normalized, with the 10-bit value in the high bits of the 16-bit word (6 low bits unused).
        /// </summary>
        R10X6_UNORM_PACK16 = 1000156007,
        /// <summary>
        /// Two-component, 32-bit format: R, G unsigned normalized, each a 10-bit value in the high bits of its own 16-bit word (6 low bits unused).
        /// </summary>
        R10X6G10X6_UNORM_2PACK16 = 1000156008,
        /// <summary>
        /// Four-component, 64-bit format: R, G, B, A unsigned normalized, each a 10-bit value in the high bits of its own 16-bit word (6 low bits unused).
        /// </summary>
        R10X6G10X6B10X6A10X6_UNORM_4PACK16 = 1000156009,
        /// <summary>
        /// Single-plane interleaved YCbCr format, 4:2:2 (chroma at half the horizontal resolution): components in the order G, B, G, R encode a 2x1 texel pair that shares one B and R sample; 10-bit unsigned normalized components. The 10-bit values are stored in the high bits of 16-bit words.
        /// </summary>
        G10X6B10X6G10X6R10X6_422_UNORM_4PACK16 = 1000156010,
        /// <summary>
        /// Single-plane interleaved YCbCr format, 4:2:2 (chroma at half the horizontal resolution): components in the order B, G, R, G encode a 2x1 texel pair that shares one B and R sample; 10-bit unsigned normalized components. The 10-bit values are stored in the high bits of 16-bit words.
        /// </summary>
        B10X6G10X6R10X6G10X6_422_UNORM_4PACK16 = 1000156011,
        /// <summary>
        /// Multi-planar YCbCr format with three separate planes (G, B, R), 4:2:0 (chroma at half the horizontal and half the vertical resolution), 10-bit unsigned normalized components. The 10-bit values are stored in the high bits of 16-bit words.
        /// </summary>
        G10X6_B10X6_R10X6_3PLANE_420_UNORM_3PACK16 = 1000156012,
        /// <summary>
        /// Multi-planar YCbCr format with two planes (G, and interleaved B and R), 4:2:0 (chroma at half the horizontal and half the vertical resolution), 10-bit unsigned normalized components. The 10-bit values are stored in the high bits of 16-bit words.
        /// </summary>
        G10X6_B10X6R10X6_2PLANE_420_UNORM_3PACK16 = 1000156013,
        /// <summary>
        /// Multi-planar YCbCr format with three separate planes (G, B, R), 4:2:2 (chroma at half the horizontal resolution), 10-bit unsigned normalized components. The 10-bit values are stored in the high bits of 16-bit words.
        /// </summary>
        G10X6_B10X6_R10X6_3PLANE_422_UNORM_3PACK16 = 1000156014,
        /// <summary>
        /// Multi-planar YCbCr format with two planes (G, and interleaved B and R), 4:2:2 (chroma at half the horizontal resolution), 10-bit unsigned normalized components. The 10-bit values are stored in the high bits of 16-bit words.
        /// </summary>
        G10X6_B10X6R10X6_2PLANE_422_UNORM_3PACK16 = 1000156015,
        /// <summary>
        /// Multi-planar YCbCr format with three separate planes (G, B, R), 4:4:4 (chroma at full resolution), 10-bit unsigned normalized components. The 10-bit values are stored in the high bits of 16-bit words.
        /// </summary>
        G10X6_B10X6_R10X6_3PLANE_444_UNORM_3PACK16 = 1000156016,
        /// <summary>
        /// One-component, 16-bit format: R unsigned normalized, with the 12-bit value in the high bits of the 16-bit word (4 low bits unused).
        /// </summary>
        R12X4_UNORM_PACK16 = 1000156017,
        /// <summary>
        /// Two-component, 32-bit format: R, G unsigned normalized, each a 12-bit value in the high bits of its own 16-bit word (4 low bits unused).
        /// </summary>
        R12X4G12X4_UNORM_2PACK16 = 1000156018,
        /// <summary>
        /// Four-component, 64-bit format: R, G, B, A unsigned normalized, each a 12-bit value in the high bits of its own 16-bit word (4 low bits unused).
        /// </summary>
        R12X4G12X4B12X4A12X4_UNORM_4PACK16 = 1000156019,
        /// <summary>
        /// Single-plane interleaved YCbCr format, 4:2:2 (chroma at half the horizontal resolution): components in the order G, B, G, R encode a 2x1 texel pair that shares one B and R sample; 12-bit unsigned normalized components. The 12-bit values are stored in the high bits of 16-bit words.
        /// </summary>
        G12X4B12X4G12X4R12X4_422_UNORM_4PACK16 = 1000156020,
        /// <summary>
        /// Single-plane interleaved YCbCr format, 4:2:2 (chroma at half the horizontal resolution): components in the order B, G, R, G encode a 2x1 texel pair that shares one B and R sample; 12-bit unsigned normalized components. The 12-bit values are stored in the high bits of 16-bit words.
        /// </summary>
        B12X4G12X4R12X4G12X4_422_UNORM_4PACK16 = 1000156021,
        /// <summary>
        /// Multi-planar YCbCr format with three separate planes (G, B, R), 4:2:0 (chroma at half the horizontal and half the vertical resolution), 12-bit unsigned normalized components. The 12-bit values are stored in the high bits of 16-bit words.
        /// </summary>
        G12X4_B12X4_R12X4_3PLANE_420_UNORM_3PACK16 = 1000156022,
        /// <summary>
        /// Multi-planar YCbCr format with two planes (G, and interleaved B and R), 4:2:0 (chroma at half the horizontal and half the vertical resolution), 12-bit unsigned normalized components. The 12-bit values are stored in the high bits of 16-bit words.
        /// </summary>
        G12X4_B12X4R12X4_2PLANE_420_UNORM_3PACK16 = 1000156023,
        /// <summary>
        /// Multi-planar YCbCr format with three separate planes (G, B, R), 4:2:2 (chroma at half the horizontal resolution), 12-bit unsigned normalized components. The 12-bit values are stored in the high bits of 16-bit words.
        /// </summary>
        G12X4_B12X4_R12X4_3PLANE_422_UNORM_3PACK16 = 1000156024,
        /// <summary>
        /// Multi-planar YCbCr format with two planes (G, and interleaved B and R), 4:2:2 (chroma at half the horizontal resolution), 12-bit unsigned normalized components. The 12-bit values are stored in the high bits of 16-bit words.
        /// </summary>
        G12X4_B12X4R12X4_2PLANE_422_UNORM_3PACK16 = 1000156025,
        /// <summary>
        /// Multi-planar YCbCr format with three separate planes (G, B, R), 4:4:4 (chroma at full resolution), 12-bit unsigned normalized components. The 12-bit values are stored in the high bits of 16-bit words.
        /// </summary>
        G12X4_B12X4_R12X4_3PLANE_444_UNORM_3PACK16 = 1000156026,
        /// <summary>
        /// Single-plane interleaved YCbCr format, 4:2:2 (chroma at half the horizontal resolution): components in the order G, B, G, R encode a 2x1 texel pair that shares one B and R sample; 16-bit unsigned normalized components.
        /// </summary>
        G16B16G16R16_422_UNORM = 1000156027,
        /// <summary>
        /// Single-plane interleaved YCbCr format, 4:2:2 (chroma at half the horizontal resolution): components in the order B, G, R, G encode a 2x1 texel pair that shares one B and R sample; 16-bit unsigned normalized components.
        /// </summary>
        B16G16R16G16_422_UNORM = 1000156028,
        /// <summary>
        /// Multi-planar YCbCr format with three separate planes (G, B, R), 4:2:0 (chroma at half the horizontal and half the vertical resolution), 16-bit unsigned normalized components.
        /// </summary>
        G16_B16_R16_3PLANE_420_UNORM = 1000156029,
        /// <summary>
        /// Multi-planar YCbCr format with two planes (G, and interleaved B and R), 4:2:0 (chroma at half the horizontal and half the vertical resolution), 16-bit unsigned normalized components.
        /// </summary>
        G16_B16R16_2PLANE_420_UNORM = 1000156030,
        /// <summary>
        /// Multi-planar YCbCr format with three separate planes (G, B, R), 4:2:2 (chroma at half the horizontal resolution), 16-bit unsigned normalized components.
        /// </summary>
        G16_B16_R16_3PLANE_422_UNORM = 1000156031,
        /// <summary>
        /// Multi-planar YCbCr format with two planes (G, and interleaved B and R), 4:2:2 (chroma at half the horizontal resolution), 16-bit unsigned normalized components.
        /// </summary>
        G16_B16R16_2PLANE_422_UNORM = 1000156032,
        /// <summary>
        /// Multi-planar YCbCr format with three separate planes (G, B, R), 4:4:4 (chroma at full resolution), 16-bit unsigned normalized components.
        /// </summary>
        G16_B16_R16_3PLANE_444_UNORM = 1000156033,
        /// <summary>
        /// Multi-planar YCbCr format with two planes (G, and interleaved B and R), 4:4:4 (chroma at full resolution), 8-bit unsigned normalized components.
        /// </summary>
        G8_B8R8_2PLANE_444_UNORM = 1000330000,
        /// <summary>
        /// Multi-planar YCbCr format with two planes (G, and interleaved B and R), 4:4:4 (chroma at full resolution), 10-bit unsigned normalized components. The 10-bit values are stored in the high bits of 16-bit words.
        /// </summary>
        G10X6_B10X6R10X6_2PLANE_444_UNORM_3PACK16 = 1000330001,
        /// <summary>
        /// Multi-planar YCbCr format with two planes (G, and interleaved B and R), 4:4:4 (chroma at full resolution), 12-bit unsigned normalized components. The 12-bit values are stored in the high bits of 16-bit words.
        /// </summary>
        G12X4_B12X4R12X4_2PLANE_444_UNORM_3PACK16 = 1000330002,
        /// <summary>
        /// Multi-planar YCbCr format with two planes (G, and interleaved B and R), 4:4:4 (chroma at full resolution), 16-bit unsigned normalized components.
        /// </summary>
        G16_B16R16_2PLANE_444_UNORM = 1000330003,
        /// <summary>
        /// Four-component, 16-bit packed format. Components from the most to the least significant bits: A (4 bits), R (4 bits), G (4 bits), B (4 bits). Each is unsigned normalized.
        /// </summary>
        A4R4G4B4_UNORM_PACK16 = 1000340000,
        /// <summary>
        /// Four-component, 16-bit packed format. Components from the most to the least significant bits: A (4 bits), B (4 bits), G (4 bits), R (4 bits). Each is unsigned normalized.
        /// </summary>
        A4B4G4R4_UNORM_PACK16 = 1000340001,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 4x4 texels, HDR, signed floating point.
        /// </summary>
        ASTC_4x4_SFLOAT_BLOCK = 1000066000,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 5x4 texels, HDR, signed floating point.
        /// </summary>
        ASTC_5x4_SFLOAT_BLOCK = 1000066001,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 5x5 texels, HDR, signed floating point.
        /// </summary>
        ASTC_5x5_SFLOAT_BLOCK = 1000066002,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 6x5 texels, HDR, signed floating point.
        /// </summary>
        ASTC_6x5_SFLOAT_BLOCK = 1000066003,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 6x6 texels, HDR, signed floating point.
        /// </summary>
        ASTC_6x6_SFLOAT_BLOCK = 1000066004,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 8x5 texels, HDR, signed floating point.
        /// </summary>
        ASTC_8x5_SFLOAT_BLOCK = 1000066005,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 8x6 texels, HDR, signed floating point.
        /// </summary>
        ASTC_8x6_SFLOAT_BLOCK = 1000066006,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 8x8 texels, HDR, signed floating point.
        /// </summary>
        ASTC_8x8_SFLOAT_BLOCK = 1000066007,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 10x5 texels, HDR, signed floating point.
        /// </summary>
        ASTC_10x5_SFLOAT_BLOCK = 1000066008,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 10x6 texels, HDR, signed floating point.
        /// </summary>
        ASTC_10x6_SFLOAT_BLOCK = 1000066009,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 10x8 texels, HDR, signed floating point.
        /// </summary>
        ASTC_10x8_SFLOAT_BLOCK = 1000066010,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 10x10 texels, HDR, signed floating point.
        /// </summary>
        ASTC_10x10_SFLOAT_BLOCK = 1000066011,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 12x10 texels, HDR, signed floating point.
        /// </summary>
        ASTC_12x10_SFLOAT_BLOCK = 1000066012,
        /// <summary>
        /// ASTC block-compressed RGBA: 128-bit blocks of 12x12 texels, HDR, signed floating point.
        /// </summary>
        ASTC_12x12_SFLOAT_BLOCK = 1000066013,
        /// <summary>
        /// Four-component, 16-bit packed format. Components from the most to the least significant bits: A (1 bit), B (5 bits), G (5 bits), R (5 bits). Each is unsigned normalized.
        /// </summary>
        A1B5G5R5_UNORM_PACK16 = 1000470000,
        /// <summary>
        /// One-component, 8-bit format with only an alpha component, unsigned normalized.
        /// </summary>
        A8_UNORM = 1000470001,
        /// <summary>
        /// PVRTC1 block-compressed RGBA at 2 bits per texel (IMG extension): 64-bit blocks of 8x4 texels, unsigned normalized.
        /// </summary>
        PVRTC1_2BPP_UNORM_BLOCK_IMG = 1000054000,
        /// <summary>
        /// PVRTC1 block-compressed RGBA at 4 bits per texel (IMG extension): 64-bit blocks of 4x4 texels, unsigned normalized.
        /// </summary>
        PVRTC1_4BPP_UNORM_BLOCK_IMG = 1000054001,
        /// <summary>
        /// PVRTC2 block-compressed RGBA at 2 bits per texel (IMG extension): 64-bit blocks of 8x4 texels, unsigned normalized.
        /// </summary>
        PVRTC2_2BPP_UNORM_BLOCK_IMG = 1000054002,
        /// <summary>
        /// PVRTC2 block-compressed RGBA at 4 bits per texel (IMG extension): 64-bit blocks of 4x4 texels, unsigned normalized.
        /// </summary>
        PVRTC2_4BPP_UNORM_BLOCK_IMG = 1000054003,
        /// <summary>
        /// PVRTC1 block-compressed RGBA at 2 bits per texel (IMG extension): 64-bit blocks of 8x4 texels, RGB components use sRGB nonlinear encoding, alpha is linear.
        /// </summary>
        PVRTC1_2BPP_SRGB_BLOCK_IMG = 1000054004,
        /// <summary>
        /// PVRTC1 block-compressed RGBA at 4 bits per texel (IMG extension): 64-bit blocks of 4x4 texels, RGB components use sRGB nonlinear encoding, alpha is linear.
        /// </summary>
        PVRTC1_4BPP_SRGB_BLOCK_IMG = 1000054005,
        /// <summary>
        /// PVRTC2 block-compressed RGBA at 2 bits per texel (IMG extension): 64-bit blocks of 8x4 texels, RGB components use sRGB nonlinear encoding, alpha is linear.
        /// </summary>
        PVRTC2_2BPP_SRGB_BLOCK_IMG = 1000054006,
        /// <summary>
        /// PVRTC2 block-compressed RGBA at 4 bits per texel (IMG extension): 64-bit blocks of 4x4 texels, RGB components use sRGB nonlinear encoding, alpha is linear.
        /// </summary>
        PVRTC2_4BPP_SRGB_BLOCK_IMG = 1000054007,
        /// <summary>
        /// Two-component, 32-bit format: R and G as 16-bit signed fixed-point values with 5 fractional bits (10.5 fixed point).
        /// </summary>
        R16G16_SFIXED5_NV = 1000464000,
        /// <summary>
        /// Alias of <see cref="ASTC_4x4_SFLOAT_BLOCK"/>, the name used by the EXT extension.
        /// </summary>
        ASTC_4x4_SFLOAT_BLOCK_EXT = ASTC_4x4_SFLOAT_BLOCK,
        /// <summary>
        /// Alias of <see cref="ASTC_5x4_SFLOAT_BLOCK"/>, the name used by the EXT extension.
        /// </summary>
        ASTC_5x4_SFLOAT_BLOCK_EXT = ASTC_5x4_SFLOAT_BLOCK,
        /// <summary>
        /// Alias of <see cref="ASTC_5x5_SFLOAT_BLOCK"/>, the name used by the EXT extension.
        /// </summary>
        ASTC_5x5_SFLOAT_BLOCK_EXT = ASTC_5x5_SFLOAT_BLOCK,
        /// <summary>
        /// Alias of <see cref="ASTC_6x5_SFLOAT_BLOCK"/>, the name used by the EXT extension.
        /// </summary>
        ASTC_6x5_SFLOAT_BLOCK_EXT = ASTC_6x5_SFLOAT_BLOCK,
        /// <summary>
        /// Alias of <see cref="ASTC_6x6_SFLOAT_BLOCK"/>, the name used by the EXT extension.
        /// </summary>
        ASTC_6x6_SFLOAT_BLOCK_EXT = ASTC_6x6_SFLOAT_BLOCK,
        /// <summary>
        /// Alias of <see cref="ASTC_8x5_SFLOAT_BLOCK"/>, the name used by the EXT extension.
        /// </summary>
        ASTC_8x5_SFLOAT_BLOCK_EXT = ASTC_8x5_SFLOAT_BLOCK,
        /// <summary>
        /// Alias of <see cref="ASTC_8x6_SFLOAT_BLOCK"/>, the name used by the EXT extension.
        /// </summary>
        ASTC_8x6_SFLOAT_BLOCK_EXT = ASTC_8x6_SFLOAT_BLOCK,
        /// <summary>
        /// Alias of <see cref="ASTC_8x8_SFLOAT_BLOCK"/>, the name used by the EXT extension.
        /// </summary>
        ASTC_8x8_SFLOAT_BLOCK_EXT = ASTC_8x8_SFLOAT_BLOCK,
        /// <summary>
        /// Alias of <see cref="ASTC_10x5_SFLOAT_BLOCK"/>, the name used by the EXT extension.
        /// </summary>
        ASTC_10x5_SFLOAT_BLOCK_EXT = ASTC_10x5_SFLOAT_BLOCK,
        /// <summary>
        /// Alias of <see cref="ASTC_10x6_SFLOAT_BLOCK"/>, the name used by the EXT extension.
        /// </summary>
        ASTC_10x6_SFLOAT_BLOCK_EXT = ASTC_10x6_SFLOAT_BLOCK,
        /// <summary>
        /// Alias of <see cref="ASTC_10x8_SFLOAT_BLOCK"/>, the name used by the EXT extension.
        /// </summary>
        ASTC_10x8_SFLOAT_BLOCK_EXT = ASTC_10x8_SFLOAT_BLOCK,
        /// <summary>
        /// Alias of <see cref="ASTC_10x10_SFLOAT_BLOCK"/>, the name used by the EXT extension.
        /// </summary>
        ASTC_10x10_SFLOAT_BLOCK_EXT = ASTC_10x10_SFLOAT_BLOCK,
        /// <summary>
        /// Alias of <see cref="ASTC_12x10_SFLOAT_BLOCK"/>, the name used by the EXT extension.
        /// </summary>
        ASTC_12x10_SFLOAT_BLOCK_EXT = ASTC_12x10_SFLOAT_BLOCK,
        /// <summary>
        /// Alias of <see cref="ASTC_12x12_SFLOAT_BLOCK"/>, the name used by the EXT extension.
        /// </summary>
        ASTC_12x12_SFLOAT_BLOCK_EXT = ASTC_12x12_SFLOAT_BLOCK,
        /// <summary>
        /// Alias of <see cref="G8B8G8R8_422_UNORM"/>, the name used by the KHR extension.
        /// </summary>
        G8B8G8R8_422_UNORM_KHR = G8B8G8R8_422_UNORM,
        /// <summary>
        /// Alias of <see cref="B8G8R8G8_422_UNORM"/>, the name used by the KHR extension.
        /// </summary>
        B8G8R8G8_422_UNORM_KHR = B8G8R8G8_422_UNORM,
        /// <summary>
        /// Alias of <see cref="G8_B8_R8_3PLANE_420_UNORM"/>, the name used by the KHR extension.
        /// </summary>
        G8_B8_R8_3PLANE_420_UNORM_KHR = G8_B8_R8_3PLANE_420_UNORM,
        /// <summary>
        /// Alias of <see cref="G8_B8R8_2PLANE_420_UNORM"/>, the name used by the KHR extension.
        /// </summary>
        G8_B8R8_2PLANE_420_UNORM_KHR = G8_B8R8_2PLANE_420_UNORM,
        /// <summary>
        /// Alias of <see cref="G8_B8_R8_3PLANE_422_UNORM"/>, the name used by the KHR extension.
        /// </summary>
        G8_B8_R8_3PLANE_422_UNORM_KHR = G8_B8_R8_3PLANE_422_UNORM,
        /// <summary>
        /// Alias of <see cref="G8_B8R8_2PLANE_422_UNORM"/>, the name used by the KHR extension.
        /// </summary>
        G8_B8R8_2PLANE_422_UNORM_KHR = G8_B8R8_2PLANE_422_UNORM,
        /// <summary>
        /// Alias of <see cref="G8_B8_R8_3PLANE_444_UNORM"/>, the name used by the KHR extension.
        /// </summary>
        G8_B8_R8_3PLANE_444_UNORM_KHR = G8_B8_R8_3PLANE_444_UNORM,
        /// <summary>
        /// Alias of <see cref="R10X6_UNORM_PACK16"/>, the name used by the KHR extension.
        /// </summary>
        R10X6_UNORM_PACK16_KHR = R10X6_UNORM_PACK16,
        /// <summary>
        /// Alias of <see cref="R10X6G10X6_UNORM_2PACK16"/>, the name used by the KHR extension.
        /// </summary>
        R10X6G10X6_UNORM_2PACK16_KHR = R10X6G10X6_UNORM_2PACK16,
        /// <summary>
        /// Alias of <see cref="R10X6G10X6B10X6A10X6_UNORM_4PACK16"/>, the name used by the KHR extension.
        /// </summary>
        R10X6G10X6B10X6A10X6_UNORM_4PACK16_KHR = R10X6G10X6B10X6A10X6_UNORM_4PACK16,
        /// <summary>
        /// Alias of <see cref="G10X6B10X6G10X6R10X6_422_UNORM_4PACK16"/>, the name used by the KHR extension.
        /// </summary>
        G10X6B10X6G10X6R10X6_422_UNORM_4PACK16_KHR = G10X6B10X6G10X6R10X6_422_UNORM_4PACK16,
        /// <summary>
        /// Alias of <see cref="B10X6G10X6R10X6G10X6_422_UNORM_4PACK16"/>, the name used by the KHR extension.
        /// </summary>
        B10X6G10X6R10X6G10X6_422_UNORM_4PACK16_KHR = B10X6G10X6R10X6G10X6_422_UNORM_4PACK16,
        /// <summary>
        /// Alias of <see cref="G10X6_B10X6_R10X6_3PLANE_420_UNORM_3PACK16"/>, the name used by the KHR extension.
        /// </summary>
        G10X6_B10X6_R10X6_3PLANE_420_UNORM_3PACK16_KHR = G10X6_B10X6_R10X6_3PLANE_420_UNORM_3PACK16,
        /// <summary>
        /// Alias of <see cref="G10X6_B10X6R10X6_2PLANE_420_UNORM_3PACK16"/>, the name used by the KHR extension.
        /// </summary>
        G10X6_B10X6R10X6_2PLANE_420_UNORM_3PACK16_KHR = G10X6_B10X6R10X6_2PLANE_420_UNORM_3PACK16,
        /// <summary>
        /// Alias of <see cref="G10X6_B10X6_R10X6_3PLANE_422_UNORM_3PACK16"/>, the name used by the KHR extension.
        /// </summary>
        G10X6_B10X6_R10X6_3PLANE_422_UNORM_3PACK16_KHR = G10X6_B10X6_R10X6_3PLANE_422_UNORM_3PACK16,
        /// <summary>
        /// Alias of <see cref="G10X6_B10X6R10X6_2PLANE_422_UNORM_3PACK16"/>, the name used by the KHR extension.
        /// </summary>
        G10X6_B10X6R10X6_2PLANE_422_UNORM_3PACK16_KHR = G10X6_B10X6R10X6_2PLANE_422_UNORM_3PACK16,
        /// <summary>
        /// Alias of <see cref="G10X6_B10X6_R10X6_3PLANE_444_UNORM_3PACK16"/>, the name used by the KHR extension.
        /// </summary>
        G10X6_B10X6_R10X6_3PLANE_444_UNORM_3PACK16_KHR = G10X6_B10X6_R10X6_3PLANE_444_UNORM_3PACK16,
        /// <summary>
        /// Alias of <see cref="R12X4_UNORM_PACK16"/>, the name used by the KHR extension.
        /// </summary>
        R12X4_UNORM_PACK16_KHR = R12X4_UNORM_PACK16,
        /// <summary>
        /// Alias of <see cref="R12X4G12X4_UNORM_2PACK16"/>, the name used by the KHR extension.
        /// </summary>
        R12X4G12X4_UNORM_2PACK16_KHR = R12X4G12X4_UNORM_2PACK16,
        /// <summary>
        /// Alias of <see cref="R12X4G12X4B12X4A12X4_UNORM_4PACK16"/>, the name used by the KHR extension.
        /// </summary>
        R12X4G12X4B12X4A12X4_UNORM_4PACK16_KHR = R12X4G12X4B12X4A12X4_UNORM_4PACK16,
        /// <summary>
        /// Alias of <see cref="G12X4B12X4G12X4R12X4_422_UNORM_4PACK16"/>, the name used by the KHR extension.
        /// </summary>
        G12X4B12X4G12X4R12X4_422_UNORM_4PACK16_KHR = G12X4B12X4G12X4R12X4_422_UNORM_4PACK16,
        /// <summary>
        /// Alias of <see cref="B12X4G12X4R12X4G12X4_422_UNORM_4PACK16"/>, the name used by the KHR extension.
        /// </summary>
        B12X4G12X4R12X4G12X4_422_UNORM_4PACK16_KHR = B12X4G12X4R12X4G12X4_422_UNORM_4PACK16,
        /// <summary>
        /// Alias of <see cref="G12X4_B12X4_R12X4_3PLANE_420_UNORM_3PACK16"/>, the name used by the KHR extension.
        /// </summary>
        G12X4_B12X4_R12X4_3PLANE_420_UNORM_3PACK16_KHR = G12X4_B12X4_R12X4_3PLANE_420_UNORM_3PACK16,
        /// <summary>
        /// Alias of <see cref="G12X4_B12X4R12X4_2PLANE_420_UNORM_3PACK16"/>, the name used by the KHR extension.
        /// </summary>
        G12X4_B12X4R12X4_2PLANE_420_UNORM_3PACK16_KHR = G12X4_B12X4R12X4_2PLANE_420_UNORM_3PACK16,
        /// <summary>
        /// Alias of <see cref="G12X4_B12X4_R12X4_3PLANE_422_UNORM_3PACK16"/>, the name used by the KHR extension.
        /// </summary>
        G12X4_B12X4_R12X4_3PLANE_422_UNORM_3PACK16_KHR = G12X4_B12X4_R12X4_3PLANE_422_UNORM_3PACK16,
        /// <summary>
        /// Alias of <see cref="G12X4_B12X4R12X4_2PLANE_422_UNORM_3PACK16"/>, the name used by the KHR extension.
        /// </summary>
        G12X4_B12X4R12X4_2PLANE_422_UNORM_3PACK16_KHR = G12X4_B12X4R12X4_2PLANE_422_UNORM_3PACK16,
        /// <summary>
        /// Alias of <see cref="G12X4_B12X4_R12X4_3PLANE_444_UNORM_3PACK16"/>, the name used by the KHR extension.
        /// </summary>
        G12X4_B12X4_R12X4_3PLANE_444_UNORM_3PACK16_KHR = G12X4_B12X4_R12X4_3PLANE_444_UNORM_3PACK16,
        /// <summary>
        /// Alias of <see cref="G16B16G16R16_422_UNORM"/>, the name used by the KHR extension.
        /// </summary>
        G16B16G16R16_422_UNORM_KHR = G16B16G16R16_422_UNORM,
        /// <summary>
        /// Alias of <see cref="B16G16R16G16_422_UNORM"/>, the name used by the KHR extension.
        /// </summary>
        B16G16R16G16_422_UNORM_KHR = B16G16R16G16_422_UNORM,
        /// <summary>
        /// Alias of <see cref="G16_B16_R16_3PLANE_420_UNORM"/>, the name used by the KHR extension.
        /// </summary>
        G16_B16_R16_3PLANE_420_UNORM_KHR = G16_B16_R16_3PLANE_420_UNORM,
        /// <summary>
        /// Alias of <see cref="G16_B16R16_2PLANE_420_UNORM"/>, the name used by the KHR extension.
        /// </summary>
        G16_B16R16_2PLANE_420_UNORM_KHR = G16_B16R16_2PLANE_420_UNORM,
        /// <summary>
        /// Alias of <see cref="G16_B16_R16_3PLANE_422_UNORM"/>, the name used by the KHR extension.
        /// </summary>
        G16_B16_R16_3PLANE_422_UNORM_KHR = G16_B16_R16_3PLANE_422_UNORM,
        /// <summary>
        /// Alias of <see cref="G16_B16R16_2PLANE_422_UNORM"/>, the name used by the KHR extension.
        /// </summary>
        G16_B16R16_2PLANE_422_UNORM_KHR = G16_B16R16_2PLANE_422_UNORM,
        /// <summary>
        /// Alias of <see cref="G16_B16_R16_3PLANE_444_UNORM"/>, the name used by the KHR extension.
        /// </summary>
        G16_B16_R16_3PLANE_444_UNORM_KHR = G16_B16_R16_3PLANE_444_UNORM,
        /// <summary>
        /// Alias of <see cref="G8_B8R8_2PLANE_444_UNORM"/>, the name used by the EXT extension.
        /// </summary>
        G8_B8R8_2PLANE_444_UNORM_EXT = G8_B8R8_2PLANE_444_UNORM,
        /// <summary>
        /// Alias of <see cref="G10X6_B10X6R10X6_2PLANE_444_UNORM_3PACK16"/>, the name used by the EXT extension.
        /// </summary>
        G10X6_B10X6R10X6_2PLANE_444_UNORM_3PACK16_EXT = G10X6_B10X6R10X6_2PLANE_444_UNORM_3PACK16,
        /// <summary>
        /// Alias of <see cref="G12X4_B12X4R12X4_2PLANE_444_UNORM_3PACK16"/>, the name used by the EXT extension.
        /// </summary>
        G12X4_B12X4R12X4_2PLANE_444_UNORM_3PACK16_EXT = G12X4_B12X4R12X4_2PLANE_444_UNORM_3PACK16,
        /// <summary>
        /// Alias of <see cref="G16_B16R16_2PLANE_444_UNORM"/>, the name used by the EXT extension.
        /// </summary>
        G16_B16R16_2PLANE_444_UNORM_EXT = G16_B16R16_2PLANE_444_UNORM,
        /// <summary>
        /// Alias of <see cref="A4R4G4B4_UNORM_PACK16"/>, the name used by the EXT extension.
        /// </summary>
        A4R4G4B4_UNORM_PACK16_EXT = A4R4G4B4_UNORM_PACK16,
        /// <summary>
        /// Alias of <see cref="A4B4G4R4_UNORM_PACK16"/>, the name used by the EXT extension.
        /// </summary>
        A4B4G4R4_UNORM_PACK16_EXT = A4B4G4R4_UNORM_PACK16,
        // R16G16_S10_5_NV is a deprecated alias
        /// <summary>
        /// Deprecated alias of <see cref="R16G16_SFIXED5_NV"/>.
        /// </summary>
        R16G16_S10_5_NV = R16G16_SFIXED5_NV,
        /// <summary>
        /// Alias of <see cref="A1B5G5R5_UNORM_PACK16"/>, the name used by the KHR extension.
        /// </summary>
        A1B5G5R5_UNORM_PACK16_KHR = A1B5G5R5_UNORM_PACK16,
        /// <summary>
        /// Alias of <see cref="A8_UNORM"/>, the name used by the KHR extension.
        /// </summary>
        A8_UNORM_KHR = A8_UNORM,
        /// <summary>
        /// Sentinel value (0x7FFFFFFF) that forces the enum to 32 bits. It is not a valid format.
        /// </summary>
        MAX_ENUM = 0x7FFFFFFF
    }