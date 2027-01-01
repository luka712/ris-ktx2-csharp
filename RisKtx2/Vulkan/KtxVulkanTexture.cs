using System.Runtime.InteropServices;
using RisKtx2.Native;

namespace RisKtx2.Vulkan;

/// <summary>
/// A Vulkan image created by <see cref="Ktx2Texture.VkUpload(KtxVulkanDeviceInfo)"/>.
/// Blittable mirror of libktx's <c>ktxVulkanTexture</c> (ktxvulkan.h); the layout must match exactly.
/// Create the image view yourself from <see cref="ViewType"/>, <see cref="ImageFormat"/>,
/// <see cref="LevelCount"/> and <see cref="LayerCount"/>, and free the image with <see cref="Destruct"/>.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct KtxVulkanTexture
{
    /// <summary>Pointer to the vkDestroyImage function used by <see cref="Destruct"/>.</summary>
    public IntPtr VkDestroyImage;

    /// <summary>Pointer to the vkFreeMemory function used by <see cref="Destruct"/>.</summary>
    public IntPtr VkFreeMemory;

    /// <summary>The <c>VkImage</c> handle.</summary>
    public ulong Image;

    /// <summary>Format of the image data.</summary>
    public VkFormat ImageFormat;

    /// <summary>Layout of the image, the final layout passed to the upload.</summary>
    public VkImageLayout ImageLayout;

    /// <summary>The <c>VkDeviceMemory</c> bound to <see cref="Image"/>.</summary>
    public ulong DeviceMemory;

    /// <summary>View type matching the dimensionality, cubeness and arrayness of the image.</summary>
    public VkImageViewType ViewType;

    /// <summary>Width of the image.</summary>
    public uint Width;

    /// <summary>Height of the image.</summary>
    public uint Height;

    /// <summary>Depth of the image.</summary>
    public uint Depth;

    /// <summary>Number of mip levels in the image.</summary>
    public uint LevelCount;

    /// <summary>Number of array layers in the image (6 per cube map).</summary>
    public uint LayerCount;

    /// <summary>Suballocation id (unused without a suballocator).</summary>
    public ulong AllocationId;

    /// <summary>
    /// Destroys the image and frees its memory (wraps <c>ris_ktxVulkanTexture_Destruct</c>).
    /// Destroy image views and samplers that use the image first.
    /// </summary>
    /// <param name="device">The <c>VkDevice</c> the image was created on.</param>
    /// <param name="allocator">The <c>VkAllocationCallbacks*</c> used for the upload, or <see cref="IntPtr.Zero"/>.</param>
    public void Destruct(IntPtr device, IntPtr allocator = default)
    {
        NativeResolver.Setup();
        Native.RisKtx2.ris_ktxVulkanTexture_Destruct(ref this, device, allocator);
    }
}

/// <summary>
/// Vulkan functions used by libktx's Vulkan loader. Blittable mirror of libktx's <c>ktxVulkanFunctions</c>.
/// Usually only <see cref="vkGetInstanceProcAddr"/> needs to be set; libktx resolves the rest through it.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct KtxVulkanFunctions
{
#pragma warning disable CS1591 // Field names match ktxvulkan.h.
    public IntPtr vkGetInstanceProcAddr;
    public IntPtr vkGetDeviceProcAddr;
    public IntPtr vkAllocateCommandBuffers;
    public IntPtr vkAllocateMemory;
    public IntPtr vkBeginCommandBuffer;
    public IntPtr vkBindBufferMemory;
    public IntPtr vkBindImageMemory;
    public IntPtr vkCmdBlitImage;
    public IntPtr vkCmdCopyBufferToImage;
    public IntPtr vkCmdPipelineBarrier;
    public IntPtr vkCreateImage;
    public IntPtr vkDestroyImage;
    public IntPtr vkCreateBuffer;
    public IntPtr vkDestroyBuffer;
    public IntPtr vkCreateFence;
    public IntPtr vkDestroyFence;
    public IntPtr vkEndCommandBuffer;
    public IntPtr vkFreeCommandBuffers;
    public IntPtr vkFreeMemory;
    public IntPtr vkGetBufferMemoryRequirements;
    public IntPtr vkGetImageMemoryRequirements;
    public IntPtr vkGetImageSubresourceLayout;
    public IntPtr vkGetPhysicalDeviceImageFormatProperties;
    public IntPtr vkGetPhysicalDeviceFormatProperties;
    public IntPtr vkGetPhysicalDeviceMemoryProperties;
    public IntPtr vkMapMemory;
    public IntPtr vkQueueSubmit;
    public IntPtr vkQueueWaitIdle;
    public IntPtr vkUnmapMemory;
    public IntPtr vkWaitForFences;
#pragma warning restore CS1591
}

/// <summary>
/// Native mirror of <c>VkPhysicalDeviceMemoryProperties</c> (520 bytes): 32 VkMemoryType (8 bytes each)
/// and 16 VkMemoryHeap (16 bytes each, VkDeviceSize size + flags + padding).
/// </summary>
[StructLayout(LayoutKind.Sequential)]
internal unsafe struct VkPhysicalDeviceMemoryProperties
{
    public uint memoryTypeCount;
    public fixed uint memoryTypes[32 * 2];
    public uint memoryHeapCount;
    public fixed ulong memoryHeaps[16 * 2];
}

/// <summary>
/// Native mirror of libktx's <c>ktxVulkanDeviceInfo</c> (816 bytes on 64-bit).
/// </summary>
[StructLayout(LayoutKind.Sequential)]
internal struct ktxVulkanDeviceInfo
{
    public IntPtr instance;
    public IntPtr physicalDevice;
    public IntPtr device;
    public IntPtr queue;
    public IntPtr cmdBuffer;
    public ulong cmdPool;
    public IntPtr pAllocator;
    public VkPhysicalDeviceMemoryProperties deviceMemoryProperties;
    public KtxVulkanFunctions vkFuncs;
}
