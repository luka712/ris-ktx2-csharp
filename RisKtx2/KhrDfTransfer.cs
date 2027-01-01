namespace RisKtx2;

/// <summary>
/// Transfer function (OETF) of a texture's color data, from the KHR data format descriptor (<c>khr_df_transfer_e</c>).
/// <see cref="SRGB"/> means sRGB-encoded color, <see cref="LINEAR"/> means linear.
/// </summary>
public enum KhrDfTransfer : uint
{
    /// <summary>No transfer function defined.</summary>
    UNSPECIFIED = 0U,

    /// <summary>Linear transfer function (value proportional to intensity).</summary>
    LINEAR = 1U,

    /// <summary>Perceptually-linear transfer function of sRGB (~2.4), also used for scRGB.</summary>
    SRGB = 2U,

    /// <summary>Perceptually-linear transfer function of ITU BT.601, BT.709 and BT.2020 (~1/.45).</summary>
    ITU = 3U,

    /// <summary>SMTPE170M (digital NTSC) defines an alias for the ITU transfer function (~1/.45) and a linear OOTF.</summary>
    NTSC = 4U,

    /// <summary>Sony S-log used by Sony video cameras.</summary>
    SLOG = 5U,

    /// <summary>Sony S-log 2 used by Sony video cameras.</summary>
    SLOG2 = 6U,

    /// <summary>ITU BT.1886 EOTF.</summary>
    BT1886 = 7U,

    /// <summary>ITU BT.2100 HLG OETF.</summary>
    HLG_OETF = 8U,

    /// <summary>ITU BT.2100 HLG EOTF.</summary>
    HLG_EOTF = 9U,

    /// <summary>ITU BT.2100 PQ EOTF.</summary>
    PQ_EOTF = 10U,

    /// <summary>ITU BT.2100 PQ OETF.</summary>
    PQ_OETF = 11U,

    /// <summary>DCI P3 transfer function.</summary>
    DCIP3 = 12U,

    /// <summary>Legacy PAL OETF.</summary>
    PAL_OETF = 13U,

    /// <summary>Legacy PAL 625-line EOTF.</summary>
    PAL625_EOTF = 14U,

    /// <summary>Legacy ST240 transfer function.</summary>
    ST240 = 15U,

    /// <summary>ACEScc transfer function.</summary>
    ACESCC = 16U,

    /// <summary>ACEScct transfer function.</summary>
    ACESCCT = 17U,

    /// <summary>Adobe RGB (1998) transfer function.</summary>
    ADOBERGB = 18U,

    /// <summary>Legacy ITU BT.2100 HLG OETF, unnormalized.</summary>
    HLG_UNNORMALIZED_OETF = 19U,
}
