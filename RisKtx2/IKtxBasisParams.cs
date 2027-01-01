namespace RisKtx2;

/// <summary>
/// The parameters for the Basis Universal compression algorithm.
/// </summary>
public interface IKtxBasisParams
{
    /// <summary>
    /// Encoding speed vs. quality tradeoff.
    /// Range is [0,5].
    /// Higher values are slower but give higher quality.
    /// There is no default.
    /// Callers must explicitly set this value.
    /// Currently, this is 2.
    /// This setting is valid only for ETC1S compression.
    /// </summary>
    public uint CompressionLevel { get; set; }

    /// <summary>
    /// Gets or sets the quality level for compression.
    /// </summary>
    /// <remarks>
    /// QualityLevel must be in the range [1, 255].
    /// Lower values give better compression and faster processing but lower quality,
    /// while higher values give less compression, higher quality, and slower processing.
    /// This parameter automatically determines values for maxEndpoints, maxSelectors, endpointRDOThreshold,
    /// and selectorRDOThreshold for the target quality level.
    /// Setting these parameters overrides the values determined by QualityLevel,
    /// which defaults to 128 if neither it nor both of maxEndpoints and maxSelectors have been set.
    /// </remarks>
    public uint QualityLevel { get; set; }

    /// <summary>
    /// True to use UASTC base, false to use ETC1S base.
    /// </summary>
    public bool Uastc { get; set; }

    /// <summary>
    /// Specifies UASTC encoding options.
    /// </summary>
    public KtxUastcFlags UastcFlags { get; set; }

    /// <summary>
    /// Tunes codec parameters for better quality on normal maps (no selector RDO, no endpoint RDO) and sets the texture's DFD appropriately.
    /// Only valid for linear textures.
    /// </summary>
    public bool NormalMap { get; set; }

    /// <summary>
    /// Number of threads used for compression. Default is <c>1</c>.
    /// </summary>
    public uint ThreadCount { get; set; }

    /// <summary>
    /// A swizzle to apply before encoding.
    /// It must match the regular expression <c>/^[rgba01]{4}$/</c>.
    /// Cannot be combined with a non-default value when <see cref="PreSwizzle"/> is <c>true</c>.
    /// Usable with both ETC1S and UASTC.
    /// </summary>
    public char[] InputSwizzle { get; set; }

    /// <summary>
    /// Enable Rate Distortion Optimization (RDO) post-processing.
    /// </summary>
    public bool UastcRDO { get; set; }

    /// <summary>
    /// UASTC RDO quality scalar (lambda).
    /// Lower values yield higher quality/larger LZ compressed files, higher values yield lower quality/smaller LZ compressed files.
    /// A good range to try is [.2,4].
    /// The full range is [.001,50.0].
    /// Default is 1.0.
    /// </summary>
    public float UastcRDOQualityScalar { get; set; }

    /// <summary>
    /// If <c>true</c>, prints Basis Universal encoder operation details to output stream.
    /// Not recommended for GUI apps.
    /// </summary>
    public bool Verbose { get; set; }

    /// <summary>
    /// Manually set the max number of color endpoint clusters for ETC1S encoding.
    /// Range is [1, 16128]. 0 lets <see cref="QualityLevel"/> determine the value.
    /// </summary>
    public uint MaxEndpoints { get => 0; set { } }

    /// <summary>
    /// Set endpoint RDO quality threshold for ETC1S encoding.
    /// The default is 1.25. Lower is higher quality but less quality per output bit.
    /// 0 lets the encoder use its default or <see cref="QualityLevel"/>.
    /// </summary>
    public float EndpointRDOThreshold { get => 0f; set { } }

    /// <summary>
    /// Manually set the max number of color selector clusters for ETC1S encoding.
    /// Range is [1, 16128]. 0 lets <see cref="QualityLevel"/> determine the value.
    /// </summary>
    public uint MaxSelectors { get => 0; set { } }

    /// <summary>
    /// Set selector RDO quality threshold for ETC1S encoding.
    /// The default is 1.25. Lower is higher quality but less quality per output bit.
    /// 0 lets the encoder use its default or <see cref="QualityLevel"/>.
    /// </summary>
    public float SelectorRDOThreshold { get => 0f; set { } }

    /// <summary>
    /// Disable endpoint rate distortion optimizations for ETC1S encoding.
    /// Slightly faster, less noisy output, but lower quality per output bit.
    /// </summary>
    public bool NoEndpointRDO { get => false; set { } }

    /// <summary>
    /// Disable selector rate distortion optimizations for ETC1S encoding.
    /// Slightly faster, less noisy output, but lower quality per output bit.
    /// </summary>
    public bool NoSelectorRDO { get => false; set { } }

    /// <summary>
    /// If <c>true</c>, pre-swizzles the texture's channels according to its KTXswizzle metadata
    /// and removes the KTXswizzle metadata entry before encoding.
    /// Cannot be combined with a non-default <see cref="InputSwizzle"/>.
    /// </summary>
    public bool PreSwizzle { get => false; set { } }

    /// <summary>
    /// UASTC RDO dictionary size in bytes. Default (0) uses 4096. Range is [64, 65536].
    /// </summary>
    public uint UastcRDODictSize { get => 0; set { } }

    /// <summary>
    /// UASTC RDO max smooth block error scale. Default (0) uses 10.0. Range is [1.0, 300.0].
    /// </summary>
    public float UastcRDOMaxSmoothBlockErrorScale { get => 0f; set { } }

    /// <summary>
    /// UASTC RDO max smooth block standard deviation. Default (0) uses 18.0. Range is [.01, 65536.0].
    /// </summary>
    public float UastcRDOMaxSmoothBlockStdDev { get => 0f; set { } }

    /// <summary>
    /// Do not favor simpler UASTC modes in RDO mode.
    /// </summary>
    public bool UastcRDODontFavorSimplerModes { get => false; set { } }

    /// <summary>
    /// Disable multithreading in UASTC RDO post-processing.
    /// </summary>
    public bool UastcRDONoMultithreading { get => false; set { } }

    /// <summary>
    /// Forbid use of the SSE instruction set in the Basis Universal encoder. Ignored if CPU does not support SSE.
    /// </summary>
    public bool NoSSE { get => false; set { } }
}
