using System.Runtime.InteropServices;
using RisKtx2.Native;

namespace RisKtx2;

/// <summary>
/// Static string helpers for KTX2 enums (wraps <c>ris_ktxSupercompressionSchemeString</c>
/// and <c>ris_ktxTranscodeFormatString</c>).
/// </summary>
public static class KtxStrings
{
    /// <summary>
    /// Gets the libktx name of a supercompression scheme (wraps <c>ris_ktxSupercompressionSchemeString</c>).
    /// </summary>
    /// <param name="scheme">The supercompression scheme.</param>
    /// <returns>The human-readable libktx name of <paramref name="scheme"/>.</returns>
    public static string GetSupercompressionSchemeString(SupercompressionScheme scheme)
    {
        NativeResolver.Setup();
        IntPtr str = Native.RisKtx2.ris_ktxSupercompressionSchemeString(scheme);
        return Marshal.PtrToStringUTF8(str) ?? scheme.ToString();
    }

    /// <summary>
    /// Gets the libktx name of this supercompression scheme.
    /// </summary>
    /// <param name="scheme">The supercompression scheme.</param>
    /// <returns>The human-readable libktx name of <paramref name="scheme"/>.</returns>
    public static string ToNativeString(this SupercompressionScheme scheme) =>
        GetSupercompressionSchemeString(scheme);

    /// <summary>
    /// Gets the libktx name of a transcode format (wraps <c>ris_ktxTranscodeFormatString</c>).
    /// </summary>
    /// <param name="format">The transcode format.</param>
    /// <returns>The human-readable libktx name of <paramref name="format"/>.</returns>
    public static string GetTranscodeFormatString(KtxTranscodeFormat format)
    {
        NativeResolver.Setup();
        IntPtr str = Native.RisKtx2.ris_ktxTranscodeFormatString(format);
        return Marshal.PtrToStringUTF8(str) ?? format.ToString();
    }

    /// <summary>
    /// Gets the libktx name of this transcode format.
    /// </summary>
    /// <param name="format">The transcode format.</param>
    /// <returns>The human-readable libktx name of <paramref name="format"/>.</returns>
    public static string ToNativeString(this KtxTranscodeFormat format) =>
        GetTranscodeFormatString(format);
}
