using System.Runtime.InteropServices;

namespace RisKtx2;


/// <summary>
/// The parameters for the ASTC compression algorithm (<c>ris_ktxAstcParams</c>).
/// </summary>
public class KtxAstcParams
{
    /// <summary>
    /// A swizzle to apply before encoding.
    /// It must match the regular expression <c>/^[rgba01]{4}$/</c>.
    /// Null (the default) applies no swizzle.
    /// </summary>
    public char[]? InputSwizzle { get; set; }

    /// <summary>
    /// If true, the compressor prints progress and diagnostic messages to stdout.
    /// </summary>
    public bool Verbose { get; set; }

    /// <summary>
    /// The quality level of the ASTC compression algorithm.
    /// </summary>
    public KtxPackAstcQualityLevels QualityLevel { get; set; }

    /// <summary>
    /// The block dimension of the ASTC compression algorithm.
    /// </summary>
    public KtxPackAstcBlockDimension BlockDimension { get; set; } = KtxPackAstcBlockDimension.KTX_PACK_ASTC_BLOCK_DIMENSION_4X4;

    /// <summary>
    /// The encoder mode. <see cref="KtxPackAstcEncoderMode.DEFAULT"/> picks LDR for 8-bit textures and HDR otherwise.
    /// Use <see cref="KtxPackAstcEncoderMode.HDR"/> only for floating-point textures.
    /// </summary>
    public KtxPackAstcEncoderMode Mode { get; set; } = KtxPackAstcEncoderMode.DEFAULT;

    /// <summary>
    /// Tunes the encoder for normal maps. Use only with linear (non-sRGB) textures.
    /// </summary>
    public bool NormalMap { get; set; }

    /// <summary>
    /// Number of threads used for compression. 0 is treated as 1.
    /// </summary>
    public uint ThreadCount { get; set; }

    /// <summary>
    /// Tunes the codec to optimize for perceptual quality instead of peak signal-to-noise ratio (PSNR).
    /// </summary>
    public bool Perceptual { get; set; }

    /// <summary>
    /// Converts this managed instance to its native representation (<see cref="ris_ktxAstcParams"/>) for use in interop calls.
    /// </summary>
    /// <returns>The <see cref="ris_ktxAstcParams"/>.</returns>
    internal ris_ktxAstcParams ToNative()
    {
        ris_ktxAstcParams native = new()
        {
            qualityLevel = QualityLevel,
            verbose = Verbose ? 1u : 0,
            blockDimension = BlockDimension,
            mode = Mode,
            normalMap = NormalMap ? 1u : 0,
            threadCount = ThreadCount,
            perceptual = Perceptual ? 1u : 0,
        };

        if (InputSwizzle != null)
        {
            if (InputSwizzle.Length != 4)
            {
                throw new ArgumentException("InputSwizzle must be an array of 4 characters.", nameof(InputSwizzle));
            }

            native.inputSwizzleR = (byte) InputSwizzle[0];
            native.inputSwizzleG = (byte) InputSwizzle[1];
            native.inputSwizzleB = (byte) InputSwizzle[2];
            native.inputSwizzleA = (byte) InputSwizzle[3];
        }

        return native;
    }
}

/// <summary>
/// Native mirror of <c>ris_ktxAstcParams</c> (ris_ktxAstcParams.hpp). Layout must match exactly (32 bytes).
/// </summary>
[StructLayout(LayoutKind.Sequential)]
internal struct ris_ktxAstcParams
{
    public KtxPackAstcQualityLevels qualityLevel;
    public uint verbose;
    public KtxPackAstcBlockDimension blockDimension;
    public byte inputSwizzleR;
    public byte inputSwizzleG;
    public byte inputSwizzleB;
    public byte inputSwizzleA;
    public KtxPackAstcEncoderMode mode;
    public uint normalMap;
    public uint threadCount;
    public uint perceptual;
}
