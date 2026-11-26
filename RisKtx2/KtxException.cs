using System.Runtime.InteropServices;
using RisKtx2.Native;

namespace RisKtx2;

/// <summary>
/// Exception thrown when a native ris_ktx2 / libktx call fails.
/// The message includes the libktx error string (<c>ktxErrorString</c>).
/// </summary>
public class KtxException : Exception
{
    /// <summary>
    /// Creates a new <see cref="KtxException"/>.
    /// </summary>
    /// <param name="errorCode">The error code returned by the native call.</param>
    /// <param name="message">What failed.</param>
    public KtxException(KtxErrorCode errorCode, string message)
        : base($"{message} Error code: {errorCode} ({KtxError.GetString(errorCode)}).")
    {
        ErrorCode = errorCode;
    }

    /// <summary>
    /// The error code returned by the native call.
    /// </summary>
    public KtxErrorCode ErrorCode { get; }
}

/// <summary>
/// Helpers for <see cref="KtxErrorCode"/>.
/// </summary>
public static class KtxError
{
    /// <summary>
    /// Gets the human-readable libktx description of an error code (wraps <c>ris_ktxErrorString</c>).
    /// </summary>
    /// <param name="errorCode">The error code.</param>
    /// <returns>The description, e.g. "Operation succeeded." for <see cref="KtxErrorCode.KTX_SUCCESS"/>.</returns>
    public static string GetString(KtxErrorCode errorCode)
    {
        NativeResolver.Setup();
        IntPtr str = Native.RisKtx2.ris_ktxErrorString(errorCode);
        return Marshal.PtrToStringUTF8(str) ?? errorCode.ToString();
    }

    /// <summary>
    /// Gets the human-readable libktx description of this error code.
    /// </summary>
    /// <param name="errorCode">The error code.</param>
    /// <returns>The description.</returns>
    public static string ToMessage(this KtxErrorCode errorCode) => GetString(errorCode);

    /// <summary>
    /// Throws a <see cref="KtxException"/> if <paramref name="errorCode"/> is not <see cref="KtxErrorCode.KTX_SUCCESS"/>.
    /// </summary>
    internal static void ThrowIfFailed(this KtxErrorCode errorCode, string message)
    {
        if (errorCode != KtxErrorCode.KTX_SUCCESS)
        {
            throw new KtxException(errorCode, message);
        }
    }
}
