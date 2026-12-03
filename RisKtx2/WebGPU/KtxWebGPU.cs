using RisKtx2.Native;

namespace RisKtx2;

/// <summary>
/// WebGPU support (ris_ktxWebGPU.hpp): load the WebGPU functions and map Vulkan formats to WebGPU formats.
/// Upload 2D textures, 2D arrays and cube maps with <see cref="Ktx2Texture.WGPUUpload"/> (cube arrays are not supported).
/// </summary>
/// <remarks>
/// ris_ktx2 does not link any WebGPU implementation. Pass the native <c>wgpuGetProcAddress</c> export of your
/// implementation (wgpu-native, Dawn) to <see cref="Load"/>. The implementation must be built against the same
/// webgpu.h as ris-ktx2-cpp (the current webgpu-native/webgpu-headers, where <c>wgpuGetProcAddress</c> takes a
/// <c>WGPUStringView</c>). Older implementations, such as the wgpu-native bundled with Silk.NET.WebGPU 2.x, are
/// not compatible.
/// </remarks>
public static class KtxWebGPU
{
    /// <summary>
    /// Loads the WebGPU functions needed by <see cref="Ktx2Texture.WGPUUpload"/> (wraps <c>ris_ktxLoadWebGPU</c>).
    /// </summary>
    /// <param name="wgpuGetProcAddress">
    /// Native pointer to the implementation's <c>wgpuGetProcAddress</c>,
    /// e.g. <c>NativeLibrary.GetExport(NativeLibrary.Load("wgpu_native"), "wgpuGetProcAddress")</c>.
    /// </param>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="wgpuGetProcAddress"/> is zero.</exception>
    /// <exception cref="KtxException">Thrown if a required function could not be resolved.</exception>
    public static void Load(IntPtr wgpuGetProcAddress)
    {
        if (wgpuGetProcAddress == IntPtr.Zero)
        {
            throw new ArgumentNullException(nameof(wgpuGetProcAddress));
        }

        NativeResolver.Setup();
        Native.RisKtx2.ris_ktxLoadWebGPU(wgpuGetProcAddress).ThrowIfFailed("Failed to load the WebGPU functions.");
    }

    /// <summary>
    /// Gets the WebGPU texture format matching a Vulkan format (wraps <c>ris_ktxGetWGPUTextureFormat</c>).
    /// Mapped: R8G8B8A8 UNORM/SRGB, BC1-BC7, ETC2/EAC and the ASTC LDR block formats.
    /// BC1 RGB formats map to the BC1 RGBA formats.
    /// </summary>
    /// <param name="vkFormat">The Vulkan format.</param>
    /// <returns>The WebGPU format, or <see cref="WGPUTextureFormat.Undefined"/> if there is no equivalent.</returns>
    public static WGPUTextureFormat GetTextureFormat(VkFormat vkFormat)
    {
        NativeResolver.Setup();
        return Native.RisKtx2.ris_ktxGetWGPUTextureFormat(vkFormat);
    }
}
