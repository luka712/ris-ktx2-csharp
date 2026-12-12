using System.Runtime.InteropServices;
using RisKtx2.Vulkan;

namespace RisKtx2.Native
{
    /// <summary>
    /// P/Invoke signatures of the Vulkan upload functions (ris_ktxVulkan.hpp).
    /// Vulkan handles: dispatchable handles (VkInstance, VkPhysicalDevice, VkDevice, VkQueue) are <see cref="IntPtr"/>,
    /// non-dispatchable handles (VkCommandPool, VkImage, VkDeviceMemory) are <see cref="ulong"/>.
    /// </summary>
    internal static unsafe partial class RisKtx2
    {
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern IntPtr ris_ktxVulkanDeviceInfo_CreateEx(
            IntPtr instance,
            IntPtr physicalDevice,
            IntPtr device,
            IntPtr queue,
            ulong cmdPool,
            IntPtr pAllocator,
            KtxVulkanFunctions* pFunctions);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern IntPtr ris_ktxVulkanDeviceInfo_Create(
            IntPtr physicalDevice,
            IntPtr device,
            IntPtr queue,
            ulong cmdPool,
            IntPtr pAllocator);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxVulkanDeviceInfo_ConstructEx(
            ktxVulkanDeviceInfo* This,
            IntPtr instance,
            IntPtr physicalDevice,
            IntPtr device,
            IntPtr queue,
            ulong cmdPool,
            IntPtr pAllocator,
            KtxVulkanFunctions* pFunctions);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxVulkanDeviceInfo_Construct(
            ktxVulkanDeviceInfo* This,
            IntPtr physicalDevice,
            IntPtr device,
            IntPtr queue,
            ulong cmdPool,
            IntPtr pAllocator);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void ris_ktxVulkanDeviceInfo_Destruct(ktxVulkanDeviceInfo* This);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void ris_ktxVulkanDeviceInfo_Destroy(IntPtr This);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_VkUpload(
            IntPtr texture,
            IntPtr vdi,
            out KtxVulkanTexture vkTexture);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern KtxErrorCode ris_ktxTexture2_VkUploadEx(
            IntPtr texture,
            IntPtr vdi,
            out KtxVulkanTexture vkTexture,
            VkImageTiling tiling,
            VkImageUsageFlags usageFlags,
            VkImageLayout finalLayout);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void ris_ktxVulkanTexture_Destruct(
            ref KtxVulkanTexture vkTexture,
            IntPtr device,
            IntPtr pAllocator);
    }
}
