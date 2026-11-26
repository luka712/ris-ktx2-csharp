using System.Runtime.InteropServices;

namespace RisKtx2.Native
{
    /// <summary>
    /// P/Invoke signatures of the WebGPU upload functions (ris_ktxWebGPU.hpp).
    /// WebGPU objects (WGPUDevice, WGPUQueue, WGPUTexture) are opaque pointers.
    /// </summary>
    internal static partial class RisKtx2
    {
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxLoadWebGPU(IntPtr getProcAddress);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern WGPUTextureFormat ris_ktxGetWGPUTextureFormat(VkFormat vkFormat);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_WGPUUpload(
            IntPtr texture,
            IntPtr device,
            IntPtr queue,
            WGPUTextureUsage usage,
            out IntPtr outTexture);
    }
}
