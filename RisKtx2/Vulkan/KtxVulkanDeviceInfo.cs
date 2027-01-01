using RisKtx2.Native;

namespace RisKtx2.Vulkan;

/// <summary>
/// Owns a native libktx <c>ktxVulkanDeviceInfo</c>: the device, queue and command pool used by
/// <see cref="Ktx2Texture.VkUpload(KtxVulkanDeviceInfo)"/>. It must outlive the uploads made with it.
/// </summary>
/// <remarks>
/// ris_ktx2 does not link the Vulkan loader. Use <see cref="Create(IntPtr, IntPtr, IntPtr, IntPtr, ulong, IntPtr, IntPtr)"/>
/// with your <c>vkGetInstanceProcAddr</c> (e.g. from Silk.NET <c>Vk.GetInstanceProcAddr</c> or
/// <c>NativeLibrary.GetExport(vulkanLoader, "vkGetInstanceProcAddr")</c>); libktx resolves every other Vulkan function through it.
/// <see cref="CreateFromLoadedLoader"/> only works when the Vulkan loader is already loaded into the process globally.
/// </remarks>
public sealed class KtxVulkanDeviceInfo : IDisposable
{
    private KtxVulkanDeviceInfo(IntPtr handle)
    {
        Handle = handle;
    }

    /// <summary>
    /// The native <c>ktxVulkanDeviceInfo*</c>.
    /// </summary>
    public IntPtr Handle { get; private set; }

    /// <summary>The <c>VkInstance</c>.</summary>
    public unsafe IntPtr Instance => Info->instance;

    /// <summary>The <c>VkPhysicalDevice</c>.</summary>
    public unsafe IntPtr PhysicalDevice => Info->physicalDevice;

    /// <summary>The <c>VkDevice</c> images are created on.</summary>
    public unsafe IntPtr Device => Info->device;

    /// <summary>The <c>VkQueue</c> upload commands are submitted to.</summary>
    public unsafe IntPtr Queue => Info->queue;

    /// <summary>The <c>VkCommandPool</c> the upload command buffer is allocated from.</summary>
    public unsafe ulong CommandPool => Info->cmdPool;

    /// <summary>The <c>VkAllocationCallbacks*</c> passed at creation, or <see cref="IntPtr.Zero"/>.</summary>
    public unsafe IntPtr Allocator => Info->pAllocator;

    private unsafe ktxVulkanDeviceInfo* Info
    {
        get
        {
            ObjectDisposedException.ThrowIf(Handle == IntPtr.Zero, this);
            return (ktxVulkanDeviceInfo*)Handle;
        }
    }

    /// <summary>
    /// Creates the device info, resolving the Vulkan functions through <paramref name="vkGetInstanceProcAddr"/>
    /// (wraps <c>ris_ktxVulkanDeviceInfo_CreateEx</c>).
    /// </summary>
    /// <param name="instance">The <c>VkInstance</c>.</param>
    /// <param name="physicalDevice">The <c>VkPhysicalDevice</c>.</param>
    /// <param name="device">The <c>VkDevice</c> images are created on.</param>
    /// <param name="queue">Queue the upload commands are submitted to (transfer, plus graphics for mipmap generation).</param>
    /// <param name="commandPool">Command pool (<c>VkCommandPool</c>) of <paramref name="queue"/>'s family.</param>
    /// <param name="vkGetInstanceProcAddr">Native pointer to <c>vkGetInstanceProcAddr</c>.</param>
    /// <param name="allocator"><c>VkAllocationCallbacks*</c>, or <see cref="IntPtr.Zero"/>.</param>
    /// <returns>The device info. Dispose it after the last upload.</returns>
    /// <exception cref="InvalidOperationException">Thrown if a handle is null or construction failed.</exception>
    public static KtxVulkanDeviceInfo Create(IntPtr instance, IntPtr physicalDevice, IntPtr device, IntPtr queue,
        ulong commandPool, IntPtr vkGetInstanceProcAddr, IntPtr allocator = default)
    {
        if (vkGetInstanceProcAddr == IntPtr.Zero)
        {
            throw new ArgumentNullException(nameof(vkGetInstanceProcAddr));
        }

        return Create(instance, physicalDevice, device, queue, commandPool,
            new KtxVulkanFunctions { vkGetInstanceProcAddr = vkGetInstanceProcAddr }, allocator);
    }

    /// <summary>
    /// Creates the device info with an explicit function table (wraps <c>ris_ktxVulkanDeviceInfo_CreateEx</c>).
    /// At least <see cref="KtxVulkanFunctions.vkGetInstanceProcAddr"/> must be set.
    /// </summary>
    /// <param name="instance">The <c>VkInstance</c>.</param>
    /// <param name="physicalDevice">The <c>VkPhysicalDevice</c>.</param>
    /// <param name="device">The <c>VkDevice</c> images are created on.</param>
    /// <param name="queue">Queue the upload commands are submitted to.</param>
    /// <param name="commandPool">Command pool (<c>VkCommandPool</c>) of <paramref name="queue"/>'s family.</param>
    /// <param name="functions">The Vulkan functions to use.</param>
    /// <param name="allocator"><c>VkAllocationCallbacks*</c>, or <see cref="IntPtr.Zero"/>.</param>
    /// <returns>The device info. Dispose it after the last upload.</returns>
    /// <exception cref="InvalidOperationException">Thrown if a handle is null or construction failed.</exception>
    public static unsafe KtxVulkanDeviceInfo Create(IntPtr instance, IntPtr physicalDevice, IntPtr device, IntPtr queue,
        ulong commandPool, KtxVulkanFunctions functions, IntPtr allocator = default)
    {
        NativeResolver.Setup();
        IntPtr handle = Native.RisKtx2.ris_ktxVulkanDeviceInfo_CreateEx(
            instance, physicalDevice, device, queue, commandPool, allocator, &functions);
        if (handle == IntPtr.Zero)
        {
            throw new InvalidOperationException(
                "Failed to create the KTX Vulkan device info. Check that all handles are valid and vkGetInstanceProcAddr resolves the device functions.");
        }

        return new KtxVulkanDeviceInfo(handle);
    }

    /// <summary>
    /// Creates the device info using the Vulkan loader already loaded in the process
    /// (wraps <c>ris_ktxVulkanDeviceInfo_Create</c>). Prefer
    /// <see cref="Create(IntPtr, IntPtr, IntPtr, IntPtr, ulong, IntPtr, IntPtr)"/>: from .NET the loader is usually
    /// loaded with <c>dlopen</c>/<c>LoadLibrary</c> and cannot be found this way.
    /// </summary>
    /// <param name="physicalDevice">The <c>VkPhysicalDevice</c>.</param>
    /// <param name="device">The <c>VkDevice</c>.</param>
    /// <param name="queue">Queue the upload commands are submitted to.</param>
    /// <param name="commandPool">Command pool of <paramref name="queue"/>'s family.</param>
    /// <param name="allocator"><c>VkAllocationCallbacks*</c>, or <see cref="IntPtr.Zero"/>.</param>
    /// <returns>The device info.</returns>
    /// <exception cref="InvalidOperationException">Thrown if construction failed.</exception>
    public static KtxVulkanDeviceInfo CreateFromLoadedLoader(IntPtr physicalDevice, IntPtr device, IntPtr queue,
        ulong commandPool, IntPtr allocator = default)
    {
        NativeResolver.Setup();
        IntPtr handle = Native.RisKtx2.ris_ktxVulkanDeviceInfo_Create(physicalDevice, device, queue, commandPool, allocator);
        if (handle == IntPtr.Zero)
        {
            throw new InvalidOperationException(
                "Failed to create the KTX Vulkan device info. The Vulkan loader may not be loaded globally in the process; use Create(..., vkGetInstanceProcAddr) instead.");
        }

        return new KtxVulkanDeviceInfo(handle);
    }

    /// <summary>
    /// Destroys the native device info (wraps <c>ris_ktxVulkanDeviceInfo_Destroy</c>).
    /// </summary>
    public void Dispose()
    {
        if (Handle != IntPtr.Zero)
        {
            Native.RisKtx2.ris_ktxVulkanDeviceInfo_Destroy(Handle);
            Handle = IntPtr.Zero;
        }
    }
}
