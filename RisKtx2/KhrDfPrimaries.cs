namespace RisKtx2;

/// <summary>
/// Color primaries of a texture's color data, from the KHR data format descriptor (<c>khr_df_primaries_e</c>).
/// </summary>
public enum KhrDfPrimaries : uint
{
    /// <summary>No color primaries defined.</summary>
    UNSPECIFIED = 0U,

    /// <summary>Color primaries of ITU-R BT.709 and sRGB.</summary>
    BT709 = 1U,

    /// <summary>Synonym for <see cref="BT709"/>.</summary>
    SRGB = 1U,

    /// <summary>Color primaries of ITU-R BT.601 (625-line EBU variant).</summary>
    BT601_EBU = 2U,

    /// <summary>Color primaries of ITU-R BT.601 (525-line SMPTE C variant).</summary>
    BT601_SMPTE = 3U,

    /// <summary>Color primaries of ITU-R BT.2020.</summary>
    BT2020 = 4U,

    /// <summary>ITU-R BT.2100 uses the same primaries as <see cref="BT2020"/>.</summary>
    BT2100 = 4U,

    /// <summary>CIE theoretical color coordinate space.</summary>
    CIEXYZ = 5U,

    /// <summary>Academy Color Encoding System primaries.</summary>
    ACES = 6U,

    /// <summary>Color primaries of ACEScc.</summary>
    ACESCC = 7U,

    /// <summary>Legacy NTSC 1953 primaries.</summary>
    NTSC1953 = 8U,

    /// <summary>Legacy PAL 525-line primaries.</summary>
    PAL525 = 9U,

    /// <summary>Color primaries of Display P3.</summary>
    DISPLAYP3 = 10U,

    /// <summary>Color primaries of Adobe RGB (1998).</summary>
    ADOBERGB = 11U,
}
