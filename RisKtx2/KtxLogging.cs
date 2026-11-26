using RisKtx2.Native;

namespace RisKtx2;

/// <summary>
/// Optional debug logging of the native ris_ktx2 library to a file.
/// Logging is off by default. It can also be enabled by setting the environment variable
/// <c>RIS_KTX2_ENABLE_LOGGING=1</c> before the library is loaded.
/// </summary>
public static class KtxLogging
{
    /// <summary>
    /// Enables debug logging to a file. Call it before any other API call.
    /// </summary>
    /// <param name="logFilePath">Path to the log file, or null for the default <c>ris_ktx2.log</c>.</param>
    public static void Enable(string? logFilePath = null)
    {
        NativeResolver.Setup();
        Native.RisKtx2.ris_ktxTexture2_EnableLogging(logFilePath);
    }

    /// <summary>
    /// Gets whether debug logging is enabled.
    /// </summary>
    public static bool IsEnabled
    {
        get
        {
            NativeResolver.Setup();
            return Native.RisKtx2.ris_ktxTexture2_IsLoggingEnabled();
        }
    }
}
