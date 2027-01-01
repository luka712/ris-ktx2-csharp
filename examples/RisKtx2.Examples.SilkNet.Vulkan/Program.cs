using System.Runtime.InteropServices;
using RisKtx2.Vulkan;
using Silk.NET.Maths;
using Silk.NET.Windowing;

namespace RisKtx2.Examples.SilkNet.Vulkan;

/// <summary>
/// Silk.NET Vulkan example: load a KTX2 texture with <see cref="Ktx2Texture.VkUpload"/> and draw it.
/// Device / swapchain / pipeline boilerplate lives in <see cref="VulkanRenderer"/>.
/// </summary>
public unsafe class Program
{
    private const int WindowWidth = 800;
    private const int WindowHeight = 600;
    private static readonly string TestTexturePath = Path.Combine(AppContext.BaseDirectory, "test.ktx2");

    private IWindow _window = null!;
    private VulkanRenderer _renderer = null!;
    private KtxVulkanDeviceInfo? _ktxDeviceInfo;
    private KtxVulkanTexture _ktxTexture;
    private bool _hasKtxTexture;

    public static void Main(string[] args)
    {
        // SDL provides a Vulkan surface on every platform Silk.NET supports (GLFW is macOS-limited).
        Window.PrioritizeSdl();
        new Program().Run();
    }

    public void Run()
    {
        var options = WindowOptions.DefaultVulkan with
        {
            Size = new Vector2D<int>(WindowWidth, WindowHeight),
            Title = "RisKtx2 Vulkan Example",
        };

        _window = Window.Create(options);
        _window.Load += OnLoad;
        _window.Render += OnRender;
        _window.FramebufferResize += OnResize;
        _window.Closing += OnClosing;
        _window.Run();
    }

    private void OnLoad()
    {
        _renderer = new VulkanRenderer(_window);
        LoadTexture(TestTexturePath);
        _renderer.SetTexture(CreateImageView(), CreateSampler());
    }

    private void OnRender(double _) => _renderer.DrawFrame();

    private void OnResize(Vector2D<int> size)
    {
        if (size.X == 0 || size.Y == 0)
        {
            return;
        }

        _renderer.NotifyResize();
    }

    private void OnClosing()
    {
        _renderer.DeviceWaitIdle();
        _renderer.DisposeTextureResources();
        if (_hasKtxTexture)
        {
            _ktxTexture.Destruct((IntPtr)_renderer.Device.Handle);
            _hasKtxTexture = false;
        }

        _ktxDeviceInfo?.Dispose();
        _renderer.Dispose();
    }

    /// <summary>
    /// Loads a KTX2 file, transcodes if needed, and uploads with <see cref="Ktx2Texture.VkUpload"/>.
    /// </summary>
    private void LoadTexture(string path)
    {
        // libktx resolves every other Vulkan entry point through vkGetInstanceProcAddr.
        nint getInstanceProcAddr = NativeLibrary.GetExport(LoadVulkanLibrary(), "vkGetInstanceProcAddr");

        _ktxDeviceInfo = KtxVulkanDeviceInfo.Create(
            (IntPtr)_renderer.Instance.Handle,
            (IntPtr)_renderer.PhysicalDevice.Handle,
            (IntPtr)_renderer.Device.Handle,
            (IntPtr)_renderer.GraphicsQueue.Handle,
            _renderer.CommandPool.Handle,
            getInstanceProcAddr);

        using var ktx2Texture = new Ktx2Texture(path);

        if (ktx2Texture.NeedsTranscoding)
        {
            KtxTranscodeFormat format = ChooseTranscodeFormat();
            ktx2Texture.TranscodeBasis(format);
        }

        Console.WriteLine(
            $"Uploading {path}: {ktx2Texture.Width}x{ktx2Texture.Height}, {ktx2Texture.NumLevels} level(s), " +
            $"{ktx2Texture.VkFormat} ({ktx2Texture.FormatInfo})");

        // Creates the VkImage (SHADER_READ_ONLY_OPTIMAL), picks the format from the VkFormat,
        // and uploads every level / layer / face.
        _ktxTexture = ktx2Texture.VkUpload(_ktxDeviceInfo);
        _hasKtxTexture = true;

        Console.WriteLine(
            $"VkUpload => image=0x{_ktxTexture.Image:X}, viewType={_ktxTexture.ViewType}, " +
            $"levels={_ktxTexture.LevelCount}, layers={_ktxTexture.LayerCount}, layout={_ktxTexture.ImageLayout}");
    }

    private KtxTranscodeFormat ChooseTranscodeFormat()
    {
        if (_renderer.SupportsFormat(Silk.NET.Vulkan.Format.BC7UnormBlock))
        {
            return KtxTranscodeFormat.BC7_RGBA;
        }

        if (_renderer.SupportsFormat(Silk.NET.Vulkan.Format.Astc4x4UnormBlock))
        {
            return KtxTranscodeFormat.ASTC_4X4_RGBA;
        }

        if (_renderer.SupportsFormat(Silk.NET.Vulkan.Format.Etc2R8G8B8A8UnormBlock))
        {
            return KtxTranscodeFormat.ETC2_RGBA;
        }

        if (_renderer.SupportsFormat(Silk.NET.Vulkan.Format.BC3UnormBlock))
        {
            return KtxTranscodeFormat.BC3_RGBA;
        }

        return KtxTranscodeFormat.RGBA32;
    }

    private Silk.NET.Vulkan.ImageView CreateImageView()
    {
        var createInfo = new Silk.NET.Vulkan.ImageViewCreateInfo
        {
            SType = Silk.NET.Vulkan.StructureType.ImageViewCreateInfo,
            Image = new Silk.NET.Vulkan.Image(_ktxTexture.Image),
            ViewType = (Silk.NET.Vulkan.ImageViewType)(int)_ktxTexture.ViewType,
            Format = (Silk.NET.Vulkan.Format)(uint)_ktxTexture.ImageFormat,
            SubresourceRange = new Silk.NET.Vulkan.ImageSubresourceRange
            {
                AspectMask = Silk.NET.Vulkan.ImageAspectFlags.ColorBit,
                BaseMipLevel = 0,
                LevelCount = _ktxTexture.LevelCount,
                BaseArrayLayer = 0,
                LayerCount = _ktxTexture.LayerCount,
            },
        };

        Silk.NET.Vulkan.ImageView view;
        if (_renderer.Vk.CreateImageView(_renderer.Device, in createInfo, null, out view) != Silk.NET.Vulkan.Result.Success)
        {
            throw new InvalidOperationException("Failed to create image view for the uploaded KTX texture.");
        }

        return view;
    }

    private Silk.NET.Vulkan.Sampler CreateSampler()
    {
        var createInfo = new Silk.NET.Vulkan.SamplerCreateInfo
        {
            SType = Silk.NET.Vulkan.StructureType.SamplerCreateInfo,
            MagFilter = Silk.NET.Vulkan.Filter.Linear,
            MinFilter = Silk.NET.Vulkan.Filter.Linear,
            AddressModeU = Silk.NET.Vulkan.SamplerAddressMode.Repeat,
            AddressModeV = Silk.NET.Vulkan.SamplerAddressMode.Repeat,
            AddressModeW = Silk.NET.Vulkan.SamplerAddressMode.Repeat,
            AnisotropyEnable = false,
            MaxAnisotropy = 1,
            BorderColor = Silk.NET.Vulkan.BorderColor.IntOpaqueBlack,
            UnnormalizedCoordinates = false,
            CompareEnable = false,
            MipmapMode = _ktxTexture.LevelCount > 1
                ? Silk.NET.Vulkan.SamplerMipmapMode.Linear
                : Silk.NET.Vulkan.SamplerMipmapMode.Nearest,
            MinLod = 0,
            MaxLod = _ktxTexture.LevelCount,
        };

        Silk.NET.Vulkan.Sampler sampler;
        if (_renderer.Vk.CreateSampler(_renderer.Device, in createInfo, null, out sampler) != Silk.NET.Vulkan.Result.Success)
        {
            throw new InvalidOperationException("Failed to create sampler.");
        }

        return sampler;
    }

    private static nint LoadVulkanLibrary()
    {
        string[] candidates = OperatingSystem.IsWindows()
            ? ["vulkan-1.dll"]
            : OperatingSystem.IsMacOS()
                ? ["libvulkan.1.dylib", "libvulkan.dylib"]
                : ["libvulkan.so.1", "libvulkan.so"];

        foreach (string name in candidates)
        {
            if (NativeLibrary.TryLoad(name, out nint handle))
            {
                return handle;
            }
        }

        throw new DllNotFoundException("Could not load the Vulkan loader (vulkan-1 / libvulkan).");
    }
}
