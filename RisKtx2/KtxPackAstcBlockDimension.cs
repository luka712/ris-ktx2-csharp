namespace RisKtx2;

/// <summary>
/// The block dimension for the ASTC compression algorithm.
/// </summary>
/// <remarks>
/// ASTC always encodes a block into 128 bits, so a larger block means fewer bits per pixel
/// (or per voxel for the 3D block sizes) and lower quality. The bit rate is listed for each value.
/// The values match <c>ktx_pack_astc_block_dimension_e</c> in libktx.
/// </remarks>
public enum KtxPackAstcBlockDimension : uint 
{
    // 2D formats

    /// <summary>
    /// 4x4 texel block, 8.00 bits per pixel.
    /// </summary>
    KTX_PACK_ASTC_BLOCK_DIMENSION_4X4,

    /// <summary>
    /// 5x4 texel block, 6.40 bits per pixel.
    /// </summary>
    KTX_PACK_ASTC_BLOCK_DIMENSION_5X4,

    /// <summary>
    /// 5x5 texel block, 5.12 bits per pixel.
    /// </summary>
    KTX_PACK_ASTC_BLOCK_DIMENSION_5X5,

    /// <summary>
    /// 6x5 texel block, 4.27 bits per pixel.
    /// </summary>
    KTX_PACK_ASTC_BLOCK_DIMENSION_6X5,

    /// <summary>
    /// 6x6 texel block, 3.56 bits per pixel.
    /// </summary>
    KTX_PACK_ASTC_BLOCK_DIMENSION_6X6,

    /// <summary>
    /// 8x5 texel block, 3.20 bits per pixel.
    /// </summary>
    KTX_PACK_ASTC_BLOCK_DIMENSION_8X5,

    /// <summary>
    /// 8x6 texel block, 2.67 bits per pixel.
    /// </summary>
    KTX_PACK_ASTC_BLOCK_DIMENSION_8X6,

    /// <summary>
    /// 10x5 texel block, 2.56 bits per pixel.
    /// </summary>
    KTX_PACK_ASTC_BLOCK_DIMENSION_10X5,

    /// <summary>
    /// 10x6 texel block, 2.13 bits per pixel.
    /// </summary>
    KTX_PACK_ASTC_BLOCK_DIMENSION_10X6,

    /// <summary>
    /// 8x8 texel block, 2.00 bits per pixel.
    /// </summary>
    KTX_PACK_ASTC_BLOCK_DIMENSION_8X8,

    /// <summary>
    /// 10x8 texel block, 1.60 bits per pixel.
    /// </summary>
    KTX_PACK_ASTC_BLOCK_DIMENSION_10X8,

    /// <summary>
    /// 10x10 texel block, 1.28 bits per pixel.
    /// </summary>
    KTX_PACK_ASTC_BLOCK_DIMENSION_10X10,

    /// <summary>
    /// 12x10 texel block, 1.07 bits per pixel.
    /// </summary>
    KTX_PACK_ASTC_BLOCK_DIMENSION_12X10,

    /// <summary>
    /// 12x12 texel block, 0.89 bits per pixel.
    /// </summary>
    KTX_PACK_ASTC_BLOCK_DIMENSION_12X12,


    // 3D formats

    /// <summary>
    /// 3x3x3 texel block (3D), 4.74 bits per voxel.
    /// </summary>
    KTX_PACK_ASTC_BLOCK_DIMENSION_3X3X3,

    /// <summary>
    /// 4x3x3 texel block (3D), 3.56 bits per voxel.
    /// </summary>
    KTX_PACK_ASTC_BLOCK_DIMENSION_4X3X3,

    /// <summary>
    /// 4x4x3 texel block (3D), 2.67 bits per voxel.
    /// </summary>
    KTX_PACK_ASTC_BLOCK_DIMENSION_4X4X3,

    /// <summary>
    /// 4x4x4 texel block (3D), 2.00 bits per voxel.
    /// </summary>
    KTX_PACK_ASTC_BLOCK_DIMENSION_4X4X4,

    /// <summary>
    /// 5x4x4 texel block (3D), 1.60 bits per voxel.
    /// </summary>
    KTX_PACK_ASTC_BLOCK_DIMENSION_5X4X4,

    /// <summary>
    /// 5x5x4 texel block (3D), 1.28 bits per voxel.
    /// </summary>
    KTX_PACK_ASTC_BLOCK_DIMENSION_5X5X4,

    /// <summary>
    /// 5x5x5 texel block (3D), 1.02 bits per voxel.
    /// </summary>
    KTX_PACK_ASTC_BLOCK_DIMENSION_5X5X5,

    /// <summary>
    /// 6x5x5 texel block (3D), 0.85 bits per voxel.
    /// </summary>
    KTX_PACK_ASTC_BLOCK_DIMENSION_6X5X5,

    /// <summary>
    /// 6x6x5 texel block (3D), 0.71 bits per voxel.
    /// </summary>
    KTX_PACK_ASTC_BLOCK_DIMENSION_6X6X5,

    /// <summary>
    /// 6x6x6 texel block (3D), 0.59 bits per voxel.
    /// </summary>
    KTX_PACK_ASTC_BLOCK_DIMENSION_6X6X6
}