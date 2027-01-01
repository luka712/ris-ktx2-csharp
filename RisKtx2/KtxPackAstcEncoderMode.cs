namespace RisKtx2;

/// <summary>
/// ASTC encoder mode (<c>ktx_pack_astc_encoder_mode_e</c>).
/// </summary>
public enum KtxPackAstcEncoderMode : uint
{
    /// <summary>
    /// Picks <see cref="LDR"/> for 8-bit textures and <see cref="HDR"/> otherwise.
    /// </summary>
    DEFAULT = 0,

    /// <summary>
    /// Low dynamic range encoding.
    /// </summary>
    LDR = 1,

    /// <summary>
    /// High dynamic range encoding, for floating-point textures.
    /// </summary>
    HDR = 2,
}
