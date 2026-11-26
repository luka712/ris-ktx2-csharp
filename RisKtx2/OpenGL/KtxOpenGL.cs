using System.Runtime.InteropServices;
using RisKtx2.Native;

namespace RisKtx2;

/// <summary>
/// Loads the OpenGL {,ES} functions that <see cref="Ktx2Texture.GLUpload(out uint, out uint)"/> needs (wraps <c>ris_ktxLoadOpenGL</c>).
/// Call <see cref="Load(IntPtr)"/> or <see cref="Load(Func{string, IntPtr})"/> once with a current OpenGL context before the first upload.
/// </summary>
public static class KtxOpenGL
{
    /// <summary>
    /// Signature of a GL proc-address function: <c>void* (*)(const char* name)</c>.
    /// </summary>
    /// <param name="name">The OpenGL function name (null-terminated ASCII).</param>
    /// <returns>The function address, or null.</returns>
    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    public delegate IntPtr GetProcAddressDelegate([MarshalAs(UnmanagedType.LPUTF8Str)] string name);

    // libktx keeps the function pointer, so the delegate must never be collected.
    private static GetProcAddressDelegate? _getProcAddress;

    /// <summary>
    /// Loads the OpenGL functions through a native proc-address function pointer,
    /// e.g. the address of <c>glfwGetProcAddress</c> or <c>SDL_GL_GetProcAddress</c>.
    /// </summary>
    /// <param name="getProcAddress">Native pointer to a <c>void* (*)(const char*)</c> function.</param>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="getProcAddress"/> is zero.</exception>
    /// <exception cref="KtxException">Thrown if the functions could not be loaded.</exception>
    public static void Load(IntPtr getProcAddress)
    {
        if (getProcAddress == IntPtr.Zero)
        {
            throw new ArgumentNullException(nameof(getProcAddress));
        }

        NativeResolver.Setup();
        Native.RisKtx2.ris_ktxLoadOpenGL(getProcAddress).ThrowIfFailed("Failed to load the OpenGL functions.");
    }

    /// <summary>
    /// Loads the OpenGL functions through a managed proc-address function,
    /// e.g. <c>name =&gt; GLFW.GetProcAddress(name)</c> (OpenTK) or <c>window.GLContext.GetProcAddress</c> (Silk.NET).
    /// </summary>
    /// <param name="getProcAddress">Returns the address of an OpenGL function by name.</param>
    /// <exception cref="KtxException">Thrown if the functions could not be loaded.</exception>
    public static void Load(Func<string, IntPtr> getProcAddress)
    {
        ArgumentNullException.ThrowIfNull(getProcAddress);
        var callback = new GetProcAddressDelegate(name => getProcAddress(name));
        _getProcAddress = callback;
        Load(Marshal.GetFunctionPointerForDelegate(callback));
    }
}
