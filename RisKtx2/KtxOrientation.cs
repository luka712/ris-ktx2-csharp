namespace RisKtx2;

/// <summary>
/// Logical orientation of the images in the X dimension (<c>ktxOrientationX</c>). The values are the ASCII
/// characters libktx uses in the <c>KTXorientation</c> metadata.
/// </summary>
public enum KtxOrientationX
{
    /// <summary>The orientation is not specified.</summary>
    UNSPECIFIED = 0,

    /// <summary>The image's X axis runs right to left (<c>'l'</c>).</summary>
    LEFT = 'l',

    /// <summary>The image's X axis runs left to right (<c>'r'</c>).</summary>
    RIGHT = 'r',
}

/// <summary>
/// Logical orientation of the images in the Y dimension (<c>ktxOrientationY</c>).
/// </summary>
public enum KtxOrientationY
{
    /// <summary>The orientation is not specified.</summary>
    UNSPECIFIED = 0,

    /// <summary>The first row is at the bottom (<c>'u'</c>, the OpenGL convention).</summary>
    UP = 'u',

    /// <summary>The first row is at the top (<c>'d'</c>, the Vulkan, WebGPU and image-file convention).</summary>
    DOWN = 'd',
}

/// <summary>
/// Logical orientation of the images in the Z dimension (<c>ktxOrientationZ</c>).
/// </summary>
public enum KtxOrientationZ
{
    /// <summary>The orientation is not specified.</summary>
    UNSPECIFIED = 0,

    /// <summary>Slices run into the screen (<c>'i'</c>).</summary>
    IN = 'i',

    /// <summary>Slices run out of the screen (<c>'o'</c>).</summary>
    OUT = 'o',
}

/// <summary>
/// The logical orientation of a texture's images, read from the <c>KTXorientation</c> metadata when the texture is loaded.
/// </summary>
/// <param name="X">The X orientation.</param>
/// <param name="Y">The Y orientation.</param>
/// <param name="Z">The Z orientation.</param>
public readonly record struct KtxOrientation(KtxOrientationX X, KtxOrientationY Y, KtxOrientationZ Z);
