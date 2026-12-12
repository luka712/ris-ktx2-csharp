using System.Runtime.InteropServices;
using Silk.NET.Core;
using Silk.NET.Core.Native;
using Silk.NET.Maths;
using Silk.NET.Vulkan;
using Silk.NET.Vulkan.Extensions.KHR;
using Silk.NET.Windowing;
using Buffer = Silk.NET.Vulkan.Buffer;
using Semaphore = Silk.NET.Vulkan.Semaphore;

namespace RisKtx2.Examples.SilkNet.Vulkan;

/// <summary>
/// Silk.NET Vulkan device / swapchain / textured-quad pipeline. Keeps rendering out of the KTX2 example.
/// </summary>
public unsafe sealed class VulkanRenderer : IDisposable
{
    private const int MaxFramesInFlight = 2;

    private readonly IWindow _window;
    private readonly Vk _vk;

    private Instance _instance;
    private KhrSurface _khrSurface = null!;
    private SurfaceKHR _surface;
    private PhysicalDevice _physicalDevice;
    private Device _device;
    private Queue _graphicsQueue;
    private Queue _presentQueue;
    private uint _graphicsFamily;
    private uint _presentFamily;

    private KhrSwapchain _khrSwapchain = null!;
    private SwapchainKHR _swapchain;
    private Image[] _swapchainImages = [];
    private ImageView[] _swapchainImageViews = [];
    private Framebuffer[] _framebuffers = [];
    private Format _swapchainFormat;
    private Extent2D _swapchainExtent;

    private RenderPass _renderPass;
    private DescriptorSetLayout _descriptorSetLayout;
    private PipelineLayout _pipelineLayout;
    private Pipeline _graphicsPipeline;
    private CommandPool _commandPool;
    private CommandBuffer[] _commandBuffers = [];
    private DescriptorPool _descriptorPool;
    private DescriptorSet _descriptorSet;

    private Buffer _vertexBuffer;
    private DeviceMemory _vertexBufferMemory;
    private Buffer _indexBuffer;
    private DeviceMemory _indexBufferMemory;

    private ImageView _textureImageView;
    private Sampler _textureSampler;
    private bool _ownsTextureViews;

    private Semaphore[] _imageAvailable = [];
    private Semaphore[] _renderFinished = [];
    private Fence[] _inFlightFences = [];
    private int _currentFrame;
    private bool _framebufferResized;

    private static readonly float[] Vertices =
    [
        -0.5f, -0.5f, 0f, 1f,
         0.5f, -0.5f, 1f, 1f,
         0.5f,  0.5f, 1f, 0f,
        -0.5f,  0.5f, 0f, 0f,
    ];

    private static readonly ushort[] Indices = [0, 1, 2, 2, 3, 0];

    public VulkanRenderer(IWindow window)
    {
        _window = window;
        _vk = Vk.GetApi();

        CreateInstance();
        CreateSurface();
        PickPhysicalDevice();
        CreateLogicalDevice();
        CreateCommandPool();
        CreateSwapchain();
        CreateImageViews();
        CreateRenderPass();
        CreateDescriptorSetLayout();
        CreateGraphicsPipeline();
        CreateFramebuffers();
        CreateVertexBuffer();
        CreateIndexBuffer();
        CreateCommandBuffers();
        CreateSyncObjects();
    }

    public Vk Vk => _vk;
    public Instance Instance => _instance;
    public PhysicalDevice PhysicalDevice => _physicalDevice;
    public Device Device => _device;
    public Queue GraphicsQueue => _graphicsQueue;
    public CommandPool CommandPool => _commandPool;

    public void NotifyResize() => _framebufferResized = true;

    public void DeviceWaitIdle() => _vk.DeviceWaitIdle(_device);

    public bool SupportsFormat(Format format)
    {
        _vk.GetPhysicalDeviceFormatProperties(_physicalDevice, format, out FormatProperties props);
        return (props.OptimalTilingFeatures & FormatFeatureFlags.SampledImageBit) != 0;
    }

    public void SetTexture(ImageView imageView, Sampler sampler)
    {
        _textureImageView = imageView;
        _textureSampler = sampler;
        _ownsTextureViews = true;
        CreateDescriptorPoolAndSet();
    }

    public void DisposeTextureResources()
    {
        if (!_ownsTextureViews)
        {
            return;
        }

        _vk.DeviceWaitIdle(_device);
        if (_descriptorPool.Handle != 0)
        {
            _vk.DestroyDescriptorPool(_device, _descriptorPool, null);
            _descriptorPool = default;
        }

        if (_textureSampler.Handle != 0)
        {
            _vk.DestroySampler(_device, _textureSampler, null);
            _textureSampler = default;
        }

        if (_textureImageView.Handle != 0)
        {
            _vk.DestroyImageView(_device, _textureImageView, null);
            _textureImageView = default;
        }

        _ownsTextureViews = false;
    }

    public void DrawFrame()
    {
        if (_descriptorSet.Handle == 0)
        {
            return;
        }

        _vk.WaitForFences(_device, 1, in _inFlightFences[_currentFrame], true, ulong.MaxValue);

        uint imageIndex = 0;
        Result result = _khrSwapchain.AcquireNextImage(
            _device, _swapchain, ulong.MaxValue, _imageAvailable[_currentFrame], default, ref imageIndex);

        if (result is Result.ErrorOutOfDateKhr or Result.SuboptimalKhr || _framebufferResized)
        {
            _framebufferResized = false;
            RecreateSwapchain();
            return;
        }

        if (result != Result.Success)
        {
            throw new InvalidOperationException($"AcquireNextImage failed: {result}");
        }

        _vk.ResetFences(_device, 1, in _inFlightFences[_currentFrame]);
        _vk.ResetCommandBuffer(_commandBuffers[_currentFrame], 0);
        RecordCommandBuffer(_commandBuffers[_currentFrame], imageIndex);

        Semaphore waitSemaphore = _imageAvailable[_currentFrame];
        PipelineStageFlags waitStage = PipelineStageFlags.ColorAttachmentOutputBit;
        Semaphore signalSemaphore = _renderFinished[_currentFrame];
        CommandBuffer commandBuffer = _commandBuffers[_currentFrame];

        var submitInfo = new SubmitInfo
        {
            SType = StructureType.SubmitInfo,
            WaitSemaphoreCount = 1,
            PWaitSemaphores = &waitSemaphore,
            PWaitDstStageMask = &waitStage,
            CommandBufferCount = 1,
            PCommandBuffers = &commandBuffer,
            SignalSemaphoreCount = 1,
            PSignalSemaphores = &signalSemaphore,
        };

        if (_vk.QueueSubmit(_graphicsQueue, 1, in submitInfo, _inFlightFences[_currentFrame]) != Result.Success)
        {
            throw new InvalidOperationException("QueueSubmit failed.");
        }

        SwapchainKHR swapchain = _swapchain;
        var presentInfo = new PresentInfoKHR
        {
            SType = StructureType.PresentInfoKhr,
            WaitSemaphoreCount = 1,
            PWaitSemaphores = &signalSemaphore,
            SwapchainCount = 1,
            PSwapchains = &swapchain,
            PImageIndices = &imageIndex,
        };

        result = _khrSwapchain.QueuePresent(_presentQueue, in presentInfo);
        if (result is Result.ErrorOutOfDateKhr or Result.SuboptimalKhr || _framebufferResized)
        {
            _framebufferResized = false;
            RecreateSwapchain();
        }
        else if (result != Result.Success)
        {
            throw new InvalidOperationException($"QueuePresent failed: {result}");
        }

        _currentFrame = (_currentFrame + 1) % MaxFramesInFlight;
    }

    public void Dispose()
    {
        _vk.DeviceWaitIdle(_device);
        DisposeTextureResources();
        CleanupSwapchain();

        _vk.DestroyBuffer(_device, _indexBuffer, null);
        _vk.FreeMemory(_device, _indexBufferMemory, null);
        _vk.DestroyBuffer(_device, _vertexBuffer, null);
        _vk.FreeMemory(_device, _vertexBufferMemory, null);

        for (int i = 0; i < MaxFramesInFlight; i++)
        {
            _vk.DestroySemaphore(_device, _renderFinished[i], null);
            _vk.DestroySemaphore(_device, _imageAvailable[i], null);
            _vk.DestroyFence(_device, _inFlightFences[i], null);
        }

        _vk.DestroyCommandPool(_device, _commandPool, null);
        _vk.DestroyDescriptorSetLayout(_device, _descriptorSetLayout, null);
        _vk.DestroyDevice(_device, null);
        _khrSurface.DestroySurface(_instance, _surface, null);
        _vk.DestroyInstance(_instance, null);
        _khrSwapchain.Dispose();
        _khrSurface.Dispose();
        _vk.Dispose();
    }

    #region Init

    private void CreateInstance()
    {
        var appInfo = new ApplicationInfo
        {
            SType = StructureType.ApplicationInfo,
            PApplicationName = (byte*)SilkMarshal.StringToPtr("RisKtx2 Vulkan Example"),
            ApplicationVersion = new Version32(1, 0, 0),
            PEngineName = (byte*)SilkMarshal.StringToPtr("RisKtx2"),
            EngineVersion = new Version32(1, 0, 0),
            ApiVersion = Vk.Version12,
        };

        string[] extensions = GetRequiredInstanceExtensions();
        nint extPtr = SilkMarshal.StringArrayToPtr(extensions);

        var createInfo = new InstanceCreateInfo
        {
            SType = StructureType.InstanceCreateInfo,
            PApplicationInfo = &appInfo,
            EnabledExtensionCount = (uint)extensions.Length,
            PpEnabledExtensionNames = (byte**)extPtr,
            Flags = OperatingSystem.IsMacOS()
                ? InstanceCreateFlags.EnumeratePortabilityBitKhr
                : 0,
        };

        if (_vk.CreateInstance(in createInfo, null, out _instance) != Result.Success)
        {
            throw new InvalidOperationException("Failed to create Vulkan instance.");
        }

        SilkMarshal.Free((nint)appInfo.PApplicationName);
        SilkMarshal.Free((nint)appInfo.PEngineName);
        SilkMarshal.Free(extPtr);

        if (!_vk.TryGetInstanceExtension(_instance, out _khrSurface))
        {
            throw new NotSupportedException("VK_KHR_surface is required.");
        }
    }

    private string[] GetRequiredInstanceExtensions()
    {
        if (_window.VkSurface is null)
        {
            throw new InvalidOperationException("Window has no Vulkan surface (use DefaultVulkan + SDL).");
        }

        byte** windowExtensions = _window.VkSurface.GetRequiredExtensions(out uint count);
        string[] extensions = SilkMarshal.PtrToStringArray((nint)windowExtensions, (int)count);

        if (OperatingSystem.IsMacOS())
        {
            // MoltenVK needs the portability enumeration extension on recent SDKs.
            extensions = [.. extensions, "VK_KHR_portability_enumeration"];
        }

        return extensions;
    }

    private void CreateSurface()
    {
        _surface = _window.VkSurface!.Create<AllocationCallbacks>(_instance.ToHandle(), null).ToSurface();
    }

    private void PickPhysicalDevice()
    {
        uint count = 0;
        _vk.EnumeratePhysicalDevices(_instance, ref count, null);
        if (count == 0)
        {
            throw new InvalidOperationException("No Vulkan-capable GPU found.");
        }

        var devices = new PhysicalDevice[count];
        fixed (PhysicalDevice* ptr = devices)
        {
            _vk.EnumeratePhysicalDevices(_instance, ref count, ptr);
        }

        foreach (PhysicalDevice device in devices)
        {
            if (IsDeviceSuitable(device, out uint graphics, out uint present))
            {
                _physicalDevice = device;
                _graphicsFamily = graphics;
                _presentFamily = present;
                return;
            }
        }

        throw new InvalidOperationException("No suitable Vulkan device found.");
    }

    private bool IsDeviceSuitable(PhysicalDevice device, out uint graphicsFamily, out uint presentFamily)
    {
        graphicsFamily = presentFamily = uint.MaxValue;

        uint queueCount = 0;
        _vk.GetPhysicalDeviceQueueFamilyProperties(device, ref queueCount, null);
        var queues = new QueueFamilyProperties[queueCount];
        fixed (QueueFamilyProperties* ptr = queues)
        {
            _vk.GetPhysicalDeviceQueueFamilyProperties(device, ref queueCount, ptr);
        }

        for (uint i = 0; i < queueCount; i++)
        {
            if ((queues[i].QueueFlags & QueueFlags.GraphicsBit) != 0)
            {
                graphicsFamily = i;
            }

            _khrSurface.GetPhysicalDeviceSurfaceSupport(device, i, _surface, out Bool32 present);
            if (present)
            {
                presentFamily = i;
            }
        }

        if (graphicsFamily == uint.MaxValue || presentFamily == uint.MaxValue)
        {
            return false;
        }

        uint extCount = 0;
        _vk.EnumerateDeviceExtensionProperties(device, (byte*)null, ref extCount, null);
        var exts = new ExtensionProperties[extCount];
        fixed (ExtensionProperties* ptr = exts)
        {
            _vk.EnumerateDeviceExtensionProperties(device, (byte*)null, ref extCount, ptr);
        }

        bool hasSwapchain = false;
        for (int i = 0; i < extCount; i++)
        {
            fixed (byte* namePtr = exts[i].ExtensionName)
            {
                string name = Marshal.PtrToStringAnsi((nint)namePtr)!;
                if (name == KhrSwapchain.ExtensionName)
                {
                    hasSwapchain = true;
                    break;
                }
            }
        }

        return hasSwapchain;
    }

    private void CreateLogicalDevice()
    {
        float priority = 1f;
        var uniqueFamilies = new HashSet<uint> { _graphicsFamily, _presentFamily }.ToArray();
        var queueInfos = stackalloc DeviceQueueCreateInfo[uniqueFamilies.Length];
        for (int i = 0; i < uniqueFamilies.Length; i++)
        {
            queueInfos[i] = new DeviceQueueCreateInfo
            {
                SType = StructureType.DeviceQueueCreateInfo,
                QueueFamilyIndex = uniqueFamilies[i],
                QueueCount = 1,
                PQueuePriorities = &priority,
            };
        }

        string[] deviceExtensions = [KhrSwapchain.ExtensionName];
        if (OperatingSystem.IsMacOS())
        {
            deviceExtensions = [.. deviceExtensions, "VK_KHR_portability_subset"];
        }

        nint extPtr = SilkMarshal.StringArrayToPtr(deviceExtensions);
        var features = new PhysicalDeviceFeatures();

        var createInfo = new DeviceCreateInfo
        {
            SType = StructureType.DeviceCreateInfo,
            QueueCreateInfoCount = (uint)uniqueFamilies.Length,
            PQueueCreateInfos = queueInfos,
            EnabledExtensionCount = (uint)deviceExtensions.Length,
            PpEnabledExtensionNames = (byte**)extPtr,
            PEnabledFeatures = &features,
        };

        if (_vk.CreateDevice(_physicalDevice, in createInfo, null, out _device) != Result.Success)
        {
            throw new InvalidOperationException("Failed to create logical device.");
        }

        SilkMarshal.Free(extPtr);
        _vk.GetDeviceQueue(_device, _graphicsFamily, 0, out _graphicsQueue);
        _vk.GetDeviceQueue(_device, _presentFamily, 0, out _presentQueue);

        if (!_vk.TryGetDeviceExtension(_instance, _device, out _khrSwapchain))
        {
            throw new NotSupportedException("VK_KHR_swapchain is required.");
        }
    }

    private void CreateCommandPool()
    {
        var poolInfo = new CommandPoolCreateInfo
        {
            SType = StructureType.CommandPoolCreateInfo,
            Flags = CommandPoolCreateFlags.ResetCommandBufferBit,
            QueueFamilyIndex = _graphicsFamily,
        };

        if (_vk.CreateCommandPool(_device, in poolInfo, null, out _commandPool) != Result.Success)
        {
            throw new InvalidOperationException("Failed to create command pool.");
        }
    }

    #endregion

    #region Swapchain

    private void CreateSwapchain()
    {
        _khrSurface.GetPhysicalDeviceSurfaceCapabilities(_physicalDevice, _surface, out SurfaceCapabilitiesKHR caps);

        uint formatCount = 0;
        _khrSurface.GetPhysicalDeviceSurfaceFormats(_physicalDevice, _surface, ref formatCount, null);
        var formats = new SurfaceFormatKHR[formatCount];
        fixed (SurfaceFormatKHR* ptr = formats)
        {
            _khrSurface.GetPhysicalDeviceSurfaceFormats(_physicalDevice, _surface, ref formatCount, ptr);
        }

        uint presentCount = 0;
        _khrSurface.GetPhysicalDeviceSurfacePresentModes(_physicalDevice, _surface, ref presentCount, null);
        var presentModes = new PresentModeKHR[presentCount];
        fixed (PresentModeKHR* ptr = presentModes)
        {
            _khrSurface.GetPhysicalDeviceSurfacePresentModes(_physicalDevice, _surface, ref presentCount, ptr);
        }

        SurfaceFormatKHR surfaceFormat = formats.FirstOrDefault(f =>
            f.Format == Format.B8G8R8A8Srgb && f.ColorSpace == ColorSpaceKHR.SpaceSrgbNonlinearKhr);
        if (surfaceFormat.Format == 0)
        {
            surfaceFormat = formats[0];
        }

        PresentModeKHR presentMode = presentModes.Contains(PresentModeKHR.MailboxKhr)
            ? PresentModeKHR.MailboxKhr
            : PresentModeKHR.FifoKhr;

        Extent2D extent = caps.CurrentExtent.Width != uint.MaxValue
            ? caps.CurrentExtent
            : new Extent2D(
                (uint)Math.Clamp(_window.FramebufferSize.X, (int)caps.MinImageExtent.Width, (int)caps.MaxImageExtent.Width),
                (uint)Math.Clamp(_window.FramebufferSize.Y, (int)caps.MinImageExtent.Height, (int)caps.MaxImageExtent.Height));

        uint imageCount = caps.MinImageCount + 1;
        if (caps.MaxImageCount > 0 && imageCount > caps.MaxImageCount)
        {
            imageCount = caps.MaxImageCount;
        }

        var createInfo = new SwapchainCreateInfoKHR
        {
            SType = StructureType.SwapchainCreateInfoKhr,
            Surface = _surface,
            MinImageCount = imageCount,
            ImageFormat = surfaceFormat.Format,
            ImageColorSpace = surfaceFormat.ColorSpace,
            ImageExtent = extent,
            ImageArrayLayers = 1,
            ImageUsage = ImageUsageFlags.ColorAttachmentBit,
            PreTransform = caps.CurrentTransform,
            CompositeAlpha = CompositeAlphaFlagsKHR.OpaqueBitKhr,
            PresentMode = presentMode,
            Clipped = true,
        };

        uint* queueFamilies = stackalloc uint[] { _graphicsFamily, _presentFamily };
        if (_graphicsFamily != _presentFamily)
        {
            createInfo.ImageSharingMode = SharingMode.Concurrent;
            createInfo.QueueFamilyIndexCount = 2;
            createInfo.PQueueFamilyIndices = queueFamilies;
        }
        else
        {
            createInfo.ImageSharingMode = SharingMode.Exclusive;
        }

        if (_khrSwapchain.CreateSwapchain(_device, in createInfo, null, out _swapchain) != Result.Success)
        {
            throw new InvalidOperationException("Failed to create swapchain.");
        }

        _khrSwapchain.GetSwapchainImages(_device, _swapchain, ref imageCount, null);
        _swapchainImages = new Image[imageCount];
        fixed (Image* ptr = _swapchainImages)
        {
            _khrSwapchain.GetSwapchainImages(_device, _swapchain, ref imageCount, ptr);
        }

        _swapchainFormat = surfaceFormat.Format;
        _swapchainExtent = extent;
    }

    private void CreateImageViews()
    {
        _swapchainImageViews = new ImageView[_swapchainImages.Length];
        for (int i = 0; i < _swapchainImages.Length; i++)
        {
            var info = new ImageViewCreateInfo
            {
                SType = StructureType.ImageViewCreateInfo,
                Image = _swapchainImages[i],
                ViewType = ImageViewType.Type2D,
                Format = _swapchainFormat,
                SubresourceRange = new ImageSubresourceRange
                {
                    AspectMask = ImageAspectFlags.ColorBit,
                    BaseMipLevel = 0,
                    LevelCount = 1,
                    BaseArrayLayer = 0,
                    LayerCount = 1,
                },
            };

            if (_vk.CreateImageView(_device, in info, null, out _swapchainImageViews[i]) != Result.Success)
            {
                throw new InvalidOperationException("Failed to create swapchain image view.");
            }
        }
    }

    private void CreateRenderPass()
    {
        var colorAttachment = new AttachmentDescription
        {
            Format = _swapchainFormat,
            Samples = SampleCountFlags.Count1Bit,
            LoadOp = AttachmentLoadOp.Clear,
            StoreOp = AttachmentStoreOp.Store,
            StencilLoadOp = AttachmentLoadOp.DontCare,
            StencilStoreOp = AttachmentStoreOp.DontCare,
            InitialLayout = ImageLayout.Undefined,
            FinalLayout = ImageLayout.PresentSrcKhr,
        };

        var colorRef = new AttachmentReference
        {
            Attachment = 0,
            Layout = ImageLayout.ColorAttachmentOptimal,
        };

        var subpass = new SubpassDescription
        {
            PipelineBindPoint = PipelineBindPoint.Graphics,
            ColorAttachmentCount = 1,
            PColorAttachments = &colorRef,
        };

        var dependency = new SubpassDependency
        {
            SrcSubpass = Vk.SubpassExternal,
            DstSubpass = 0,
            SrcStageMask = PipelineStageFlags.ColorAttachmentOutputBit,
            SrcAccessMask = 0,
            DstStageMask = PipelineStageFlags.ColorAttachmentOutputBit,
            DstAccessMask = AccessFlags.ColorAttachmentWriteBit,
        };

        var info = new RenderPassCreateInfo
        {
            SType = StructureType.RenderPassCreateInfo,
            AttachmentCount = 1,
            PAttachments = &colorAttachment,
            SubpassCount = 1,
            PSubpasses = &subpass,
            DependencyCount = 1,
            PDependencies = &dependency,
        };

        if (_vk.CreateRenderPass(_device, in info, null, out _renderPass) != Result.Success)
        {
            throw new InvalidOperationException("Failed to create render pass.");
        }
    }

    private void CreateFramebuffers()
    {
        _framebuffers = new Framebuffer[_swapchainImageViews.Length];
        for (int i = 0; i < _swapchainImageViews.Length; i++)
        {
            ImageView attachment = _swapchainImageViews[i];
            var info = new FramebufferCreateInfo
            {
                SType = StructureType.FramebufferCreateInfo,
                RenderPass = _renderPass,
                AttachmentCount = 1,
                PAttachments = &attachment,
                Width = _swapchainExtent.Width,
                Height = _swapchainExtent.Height,
                Layers = 1,
            };

            if (_vk.CreateFramebuffer(_device, in info, null, out _framebuffers[i]) != Result.Success)
            {
                throw new InvalidOperationException("Failed to create framebuffer.");
            }
        }
    }

    private void CleanupSwapchain()
    {
        foreach (Framebuffer fb in _framebuffers)
        {
            _vk.DestroyFramebuffer(_device, fb, null);
        }

        foreach (ImageView view in _swapchainImageViews)
        {
            _vk.DestroyImageView(_device, view, null);
        }

        _khrSwapchain.DestroySwapchain(_device, _swapchain, null);
        _vk.DestroyPipeline(_device, _graphicsPipeline, null);
        _vk.DestroyPipelineLayout(_device, _pipelineLayout, null);
        _vk.DestroyRenderPass(_device, _renderPass, null);
    }

    private void RecreateSwapchain()
    {
        Vector2D<int> size = _window.FramebufferSize;
        while (size.X == 0 || size.Y == 0)
        {
            size = _window.FramebufferSize;
            _window.DoEvents();
        }

        _vk.DeviceWaitIdle(_device);
        CleanupSwapchain();
        CreateSwapchain();
        CreateImageViews();
        CreateRenderPass();
        CreateGraphicsPipeline();
        CreateFramebuffers();
    }

    #endregion

    #region Pipeline / geometry

    private void CreateDescriptorSetLayout()
    {
        var binding = new DescriptorSetLayoutBinding
        {
            Binding = 0,
            DescriptorType = DescriptorType.CombinedImageSampler,
            DescriptorCount = 1,
            StageFlags = ShaderStageFlags.FragmentBit,
        };

        var info = new DescriptorSetLayoutCreateInfo
        {
            SType = StructureType.DescriptorSetLayoutCreateInfo,
            BindingCount = 1,
            PBindings = &binding,
        };

        if (_vk.CreateDescriptorSetLayout(_device, in info, null, out _descriptorSetLayout) != Result.Success)
        {
            throw new InvalidOperationException("Failed to create descriptor set layout.");
        }
    }

    private void CreateGraphicsPipeline()
    {
        byte[] vertSpv = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "Shaders", "quad.vert.spv"));
        byte[] fragSpv = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "Shaders", "quad.frag.spv"));
        ShaderModule vertModule = CreateShaderModule(vertSpv);
        ShaderModule fragModule = CreateShaderModule(fragSpv);

        var vertStage = new PipelineShaderStageCreateInfo
        {
            SType = StructureType.PipelineShaderStageCreateInfo,
            Stage = ShaderStageFlags.VertexBit,
            Module = vertModule,
            PName = (byte*)SilkMarshal.StringToPtr("main"),
        };
        var fragStage = new PipelineShaderStageCreateInfo
        {
            SType = StructureType.PipelineShaderStageCreateInfo,
            Stage = ShaderStageFlags.FragmentBit,
            Module = fragModule,
            PName = (byte*)SilkMarshal.StringToPtr("main"),
        };
        var stages = stackalloc PipelineShaderStageCreateInfo[] { vertStage, fragStage };

        var binding = new VertexInputBindingDescription
        {
            Binding = 0,
            Stride = sizeof(float) * 4,
            InputRate = VertexInputRate.Vertex,
        };
        var attrs = stackalloc VertexInputAttributeDescription[]
        {
            new() { Binding = 0, Location = 0, Format = Format.R32G32Sfloat, Offset = 0 },
            new() { Binding = 0, Location = 1, Format = Format.R32G32Sfloat, Offset = sizeof(float) * 2 },
        };
        var vertexInput = new PipelineVertexInputStateCreateInfo
        {
            SType = StructureType.PipelineVertexInputStateCreateInfo,
            VertexBindingDescriptionCount = 1,
            PVertexBindingDescriptions = &binding,
            VertexAttributeDescriptionCount = 2,
            PVertexAttributeDescriptions = attrs,
        };

        var inputAssembly = new PipelineInputAssemblyStateCreateInfo
        {
            SType = StructureType.PipelineInputAssemblyStateCreateInfo,
            Topology = PrimitiveTopology.TriangleList,
        };

        var viewport = new Viewport
        {
            Width = _swapchainExtent.Width,
            Height = _swapchainExtent.Height,
            MaxDepth = 1,
        };
        var scissor = new Rect2D { Extent = _swapchainExtent };
        var viewportState = new PipelineViewportStateCreateInfo
        {
            SType = StructureType.PipelineViewportStateCreateInfo,
            ViewportCount = 1,
            PViewports = &viewport,
            ScissorCount = 1,
            PScissors = &scissor,
        };

        var rasterizer = new PipelineRasterizationStateCreateInfo
        {
            SType = StructureType.PipelineRasterizationStateCreateInfo,
            PolygonMode = PolygonMode.Fill,
            LineWidth = 1,
            CullMode = CullModeFlags.None,
            FrontFace = FrontFace.CounterClockwise,
        };

        var multisampling = new PipelineMultisampleStateCreateInfo
        {
            SType = StructureType.PipelineMultisampleStateCreateInfo,
            RasterizationSamples = SampleCountFlags.Count1Bit,
        };

        var colorBlendAttachment = new PipelineColorBlendAttachmentState
        {
            ColorWriteMask = ColorComponentFlags.RBit | ColorComponentFlags.GBit |
                             ColorComponentFlags.BBit | ColorComponentFlags.ABit,
            BlendEnable = true,
            SrcColorBlendFactor = BlendFactor.SrcAlpha,
            DstColorBlendFactor = BlendFactor.OneMinusSrcAlpha,
            ColorBlendOp = BlendOp.Add,
            SrcAlphaBlendFactor = BlendFactor.One,
            DstAlphaBlendFactor = BlendFactor.Zero,
            AlphaBlendOp = BlendOp.Add,
        };
        var colorBlending = new PipelineColorBlendStateCreateInfo
        {
            SType = StructureType.PipelineColorBlendStateCreateInfo,
            AttachmentCount = 1,
            PAttachments = &colorBlendAttachment,
        };

        DescriptorSetLayout setLayout = _descriptorSetLayout;
        var layoutInfo = new PipelineLayoutCreateInfo
        {
            SType = StructureType.PipelineLayoutCreateInfo,
            SetLayoutCount = 1,
            PSetLayouts = &setLayout,
        };
        if (_vk.CreatePipelineLayout(_device, in layoutInfo, null, out _pipelineLayout) != Result.Success)
        {
            throw new InvalidOperationException("Failed to create pipeline layout.");
        }

        var pipelineInfo = new GraphicsPipelineCreateInfo
        {
            SType = StructureType.GraphicsPipelineCreateInfo,
            StageCount = 2,
            PStages = stages,
            PVertexInputState = &vertexInput,
            PInputAssemblyState = &inputAssembly,
            PViewportState = &viewportState,
            PRasterizationState = &rasterizer,
            PMultisampleState = &multisampling,
            PColorBlendState = &colorBlending,
            Layout = _pipelineLayout,
            RenderPass = _renderPass,
            Subpass = 0,
        };

        if (_vk.CreateGraphicsPipelines(_device, default, 1, in pipelineInfo, null, out _graphicsPipeline) != Result.Success)
        {
            throw new InvalidOperationException("Failed to create graphics pipeline.");
        }

        SilkMarshal.Free((nint)vertStage.PName);
        SilkMarshal.Free((nint)fragStage.PName);
        _vk.DestroyShaderModule(_device, fragModule, null);
        _vk.DestroyShaderModule(_device, vertModule, null);
    }

    private ShaderModule CreateShaderModule(byte[] code)
    {
        fixed (byte* codePtr = code)
        {
            var info = new ShaderModuleCreateInfo
            {
                SType = StructureType.ShaderModuleCreateInfo,
                CodeSize = (nuint)code.Length,
                PCode = (uint*)codePtr,
            };

            if (_vk.CreateShaderModule(_device, in info, null, out ShaderModule module) != Result.Success)
            {
                throw new InvalidOperationException("Failed to create shader module.");
            }

            return module;
        }
    }

    private void CreateVertexBuffer()
    {
        ulong size = (ulong)(Vertices.Length * sizeof(float));
        CreateBuffer(size, BufferUsageFlags.VertexBufferBit | BufferUsageFlags.TransferDstBit,
            MemoryPropertyFlags.HostVisibleBit | MemoryPropertyFlags.HostCoherentBit,
            out _vertexBuffer, out _vertexBufferMemory);

        void* data;
        _vk.MapMemory(_device, _vertexBufferMemory, 0, size, 0, &data);
        fixed (float* src = Vertices)
        {
            System.Buffer.MemoryCopy(src, data, (long)size, (long)size);
        }
        _vk.UnmapMemory(_device, _vertexBufferMemory);
    }

    private void CreateIndexBuffer()
    {
        ulong size = (ulong)(Indices.Length * sizeof(ushort));
        CreateBuffer(size, BufferUsageFlags.IndexBufferBit | BufferUsageFlags.TransferDstBit,
            MemoryPropertyFlags.HostVisibleBit | MemoryPropertyFlags.HostCoherentBit,
            out _indexBuffer, out _indexBufferMemory);

        void* data;
        _vk.MapMemory(_device, _indexBufferMemory, 0, size, 0, &data);
        fixed (ushort* src = Indices)
        {
            System.Buffer.MemoryCopy(src, data, (long)size, (long)size);
        }
        _vk.UnmapMemory(_device, _indexBufferMemory);
    }

    private void CreateBuffer(ulong size, BufferUsageFlags usage, MemoryPropertyFlags properties,
        out Buffer buffer, out DeviceMemory memory)
    {
        var bufferInfo = new BufferCreateInfo
        {
            SType = StructureType.BufferCreateInfo,
            Size = size,
            Usage = usage,
            SharingMode = SharingMode.Exclusive,
        };

        if (_vk.CreateBuffer(_device, in bufferInfo, null, out buffer) != Result.Success)
        {
            throw new InvalidOperationException("Failed to create buffer.");
        }

        _vk.GetBufferMemoryRequirements(_device, buffer, out MemoryRequirements requirements);
        var allocInfo = new MemoryAllocateInfo
        {
            SType = StructureType.MemoryAllocateInfo,
            AllocationSize = requirements.Size,
            MemoryTypeIndex = FindMemoryType(requirements.MemoryTypeBits, properties),
        };

        if (_vk.AllocateMemory(_device, in allocInfo, null, out memory) != Result.Success)
        {
            throw new InvalidOperationException("Failed to allocate buffer memory.");
        }

        _vk.BindBufferMemory(_device, buffer, memory, 0);
    }

    private uint FindMemoryType(uint typeFilter, MemoryPropertyFlags properties)
    {
        _vk.GetPhysicalDeviceMemoryProperties(_physicalDevice, out PhysicalDeviceMemoryProperties memProperties);
        for (uint i = 0; i < memProperties.MemoryTypeCount; i++)
        {
            if ((typeFilter & (1u << (int)i)) != 0 &&
                (memProperties.MemoryTypes[(int)i].PropertyFlags & properties) == properties)
            {
                return i;
            }
        }

        throw new InvalidOperationException("Failed to find suitable memory type.");
    }

    private void CreateDescriptorPoolAndSet()
    {
        if (_descriptorPool.Handle != 0)
        {
            _vk.DestroyDescriptorPool(_device, _descriptorPool, null);
        }

        var poolSize = new DescriptorPoolSize
        {
            Type = DescriptorType.CombinedImageSampler,
            DescriptorCount = 1,
        };
        var poolInfo = new DescriptorPoolCreateInfo
        {
            SType = StructureType.DescriptorPoolCreateInfo,
            PoolSizeCount = 1,
            PPoolSizes = &poolSize,
            MaxSets = 1,
        };
        if (_vk.CreateDescriptorPool(_device, in poolInfo, null, out _descriptorPool) != Result.Success)
        {
            throw new InvalidOperationException("Failed to create descriptor pool.");
        }

        DescriptorSetLayout layout = _descriptorSetLayout;
        var allocInfo = new DescriptorSetAllocateInfo
        {
            SType = StructureType.DescriptorSetAllocateInfo,
            DescriptorPool = _descriptorPool,
            DescriptorSetCount = 1,
            PSetLayouts = &layout,
        };
        if (_vk.AllocateDescriptorSets(_device, in allocInfo, out _descriptorSet) != Result.Success)
        {
            throw new InvalidOperationException("Failed to allocate descriptor set.");
        }

        var imageInfo = new DescriptorImageInfo
        {
            ImageLayout = ImageLayout.ShaderReadOnlyOptimal,
            ImageView = _textureImageView,
            Sampler = _textureSampler,
        };
        var write = new WriteDescriptorSet
        {
            SType = StructureType.WriteDescriptorSet,
            DstSet = _descriptorSet,
            DstBinding = 0,
            DescriptorType = DescriptorType.CombinedImageSampler,
            DescriptorCount = 1,
            PImageInfo = &imageInfo,
        };
        _vk.UpdateDescriptorSets(_device, 1, in write, 0, null);
    }

    private void CreateCommandBuffers()
    {
        _commandBuffers = new CommandBuffer[MaxFramesInFlight];
        var allocInfo = new CommandBufferAllocateInfo
        {
            SType = StructureType.CommandBufferAllocateInfo,
            CommandPool = _commandPool,
            Level = CommandBufferLevel.Primary,
            CommandBufferCount = (uint)_commandBuffers.Length,
        };

        fixed (CommandBuffer* ptr = _commandBuffers)
        {
            if (_vk.AllocateCommandBuffers(_device, in allocInfo, ptr) != Result.Success)
            {
                throw new InvalidOperationException("Failed to allocate command buffers.");
            }
        }
    }

    private void CreateSyncObjects()
    {
        _imageAvailable = new Semaphore[MaxFramesInFlight];
        _renderFinished = new Semaphore[MaxFramesInFlight];
        _inFlightFences = new Fence[MaxFramesInFlight];

        var semaphoreInfo = new SemaphoreCreateInfo { SType = StructureType.SemaphoreCreateInfo };
        var fenceInfo = new FenceCreateInfo
        {
            SType = StructureType.FenceCreateInfo,
            Flags = FenceCreateFlags.SignaledBit,
        };

        for (int i = 0; i < MaxFramesInFlight; i++)
        {
            if (_vk.CreateSemaphore(_device, in semaphoreInfo, null, out _imageAvailable[i]) != Result.Success ||
                _vk.CreateSemaphore(_device, in semaphoreInfo, null, out _renderFinished[i]) != Result.Success ||
                _vk.CreateFence(_device, in fenceInfo, null, out _inFlightFences[i]) != Result.Success)
            {
                throw new InvalidOperationException("Failed to create sync objects.");
            }
        }
    }

    private void RecordCommandBuffer(CommandBuffer commandBuffer, uint imageIndex)
    {
        var beginInfo = new CommandBufferBeginInfo { SType = StructureType.CommandBufferBeginInfo };
        if (_vk.BeginCommandBuffer(commandBuffer, in beginInfo) != Result.Success)
        {
            throw new InvalidOperationException("Failed to begin command buffer.");
        }

        var clear = new ClearValue { Color = new ClearColorValue(0.3f, 0.6f, 0.95f, 1f) };
        var passBegin = new RenderPassBeginInfo
        {
            SType = StructureType.RenderPassBeginInfo,
            RenderPass = _renderPass,
            Framebuffer = _framebuffers[imageIndex],
            RenderArea = new Rect2D { Extent = _swapchainExtent },
            ClearValueCount = 1,
            PClearValues = &clear,
        };

        _vk.CmdBeginRenderPass(commandBuffer, in passBegin, SubpassContents.Inline);
        _vk.CmdBindPipeline(commandBuffer, PipelineBindPoint.Graphics, _graphicsPipeline);

        Buffer vertexBuffer = _vertexBuffer;
        ulong offset = 0;
        _vk.CmdBindVertexBuffers(commandBuffer, 0, 1, in vertexBuffer, in offset);
        _vk.CmdBindIndexBuffer(commandBuffer, _indexBuffer, 0, IndexType.Uint16);

        DescriptorSet set = _descriptorSet;
        _vk.CmdBindDescriptorSets(commandBuffer, PipelineBindPoint.Graphics, _pipelineLayout, 0, 1, in set, 0, null);
        _vk.CmdDrawIndexed(commandBuffer, (uint)Indices.Length, 1, 0, 0, 0);
        _vk.CmdEndRenderPass(commandBuffer);

        if (_vk.EndCommandBuffer(commandBuffer) != Result.Success)
        {
            throw new InvalidOperationException("Failed to end command buffer.");
        }
    }

    #endregion
}
