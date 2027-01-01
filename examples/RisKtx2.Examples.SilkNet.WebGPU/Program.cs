using Silk.NET.Core.Native;
using Silk.NET.Maths;
using Silk.NET.WebGPU;
using Silk.NET.WebGPU.Extensions.Dawn;
using Silk.NET.Windowing;

namespace RisKtx2.Examples.SilkNet;

/// <summary>
/// WebGPU example demonstrating KTX2 texture loading and upload via Silk.NET.
/// Rendering boilerplate lives in <see cref="TexturedQuadRenderer"/>.
/// </summary>
/// <remarks>
/// Silk.NET.WebGPU 2.x targets an older webgpu.h than ris-ktx2-cpp, so
/// <see cref="Ktx2Texture.WGPUUpload"/> cannot be used here. Upload is done with
/// Silk.NET <c>QueueWriteTexture</c> instead; <see cref="KtxWebGPU.GetTextureFormat"/>
/// is still used as a pure format lookup (converted by name).
/// </remarks>
public unsafe class Program
{
    #region Constants

    private const int WINDOW_WIDTH = 800;
    private const int WINDOW_HEIGHT = 600;
    private const string WINDOW_TITLE = "RisKtx2 WebGPU Example";
    private static readonly string TEST_TEXTURE_PATH = Path.Combine(AppContext.BaseDirectory, "test.ktx2");

    #endregion

    #region Fields

    private IWindow _window = null!;
    private WebGPU _wgpu = null!;

    private Instance* _instance;
    private Surface* _surface;
    private Adapter* _adapter;
    private Device* _device;
    private Queue* _queue;

    private Silk.NET.WebGPU.Texture* _texture;
    private TextureView* _textureView;
    private Sampler* _sampler;

    private TexturedQuadRenderer? _renderer;

    private PfnErrorCallback _errorCallback;
    private bool _bcFormatsSupported;
    private bool _astcFormatsSupported;
    private bool _etc2FormatsSupported;

    #endregion

    #region Entry Point

    public static void Main(string[] args)
    {
        var program = new Program();
        program.Run();
    }

    public void Run()
    {
        var options = WindowOptions.Default with
        {
            Size = new Vector2D<int>(WINDOW_WIDTH, WINDOW_HEIGHT),
            Title = WINDOW_TITLE,
            API = GraphicsAPI.None, // Using WebGPU manually
            VSync = true
        };

        _window = Window.Create(options);
        _window.Load += OnLoad;
        _window.Render += OnRender;
        _window.Closing += OnClosing;

        _window.Run();
    }

    #endregion

    #region Initialization

    private void OnLoad()
    {
        _wgpu = WebGPU.GetApi();

        var instanceDescriptor = new InstanceDescriptor();
        _instance = _wgpu.CreateInstance(&instanceDescriptor);

        if (_instance == null)
        {
            throw new Exception("Failed to create WebGPU instance");
        }

        _surface = _window.CreateWebGPUSurface(_wgpu, _instance);
        _adapter = RequestAdapter();
        _device = RequestDevice();

        // Print validation errors instead of failing silently (wgpu-native otherwise only panics later on the invalid object)
        // (kept in a field: wgpu-native holds on to the callback, so it must not be garbage collected)
        _errorCallback = new PfnErrorCallback((type, message, _) =>
            Console.Error.WriteLine($"WebGPU {type} error: {SilkMarshal.PtrToString((nint)message)}"));
        _wgpu.DeviceSetUncapturedErrorCallback(_device, _errorCallback, null);

        _queue = _wgpu.DeviceGetQueue(_device);
        ConfigureSurface();

        LoadTexture(TEST_TEXTURE_PATH);
        _renderer = new TexturedQuadRenderer(_wgpu, _device, _queue, _surface, _adapter, _sampler, _textureView);
    }

    private Adapter* RequestAdapter()
    {
        Adapter* adapter = null;
        var options = new RequestAdapterOptions
        {
            CompatibleSurface = _surface,
            PowerPreference = PowerPreference.HighPerformance,
        };

        _wgpu.InstanceRequestAdapter(_instance, &options, new PfnRequestAdapterCallback((status, adapterHandle, message, _) =>
        {
            if (status == RequestAdapterStatus.Success)
            {
                adapter = adapterHandle;
            }
            else
            {
                throw new Exception($"Failed to request adapter: {SilkMarshal.PtrToString((nint)message)}");
            }
        }), null);

        if (adapter == null)
        {
            throw new Exception("Failed to get adapter");
        }

        return adapter;
    }

    private Device* RequestDevice()
    {
        Device* device = null;
        var deviceDescriptor = new DeviceDescriptor();

        int featuresCount = 0;

        if (_wgpu.AdapterHasFeature(_adapter, FeatureName.TextureCompressionBC))
        {
            _bcFormatsSupported = true;
            featuresCount++;
        }

        if (_wgpu.AdapterHasFeature(_adapter, FeatureName.TextureCompressionAstc))
        {
            _astcFormatsSupported = true;
            featuresCount++;
        }

        if (_wgpu.AdapterHasFeature(_adapter, FeatureName.TextureCompressionEtc2))
        {
            _etc2FormatsSupported = true;
            featuresCount++;
        }

        var features = stackalloc FeatureName[featuresCount];
        var index = 0;
        if (_bcFormatsSupported)
        {
            features[index++] = FeatureName.TextureCompressionBC;
        }
        if (_astcFormatsSupported)
        {
            features[index++] = FeatureName.TextureCompressionAstc;
        }
        if (_etc2FormatsSupported)
        {
            features[index++] = FeatureName.TextureCompressionEtc2;
        }

        deviceDescriptor.RequiredFeatures = features;
        deviceDescriptor.RequiredFeatureCount = (nuint)featuresCount;

        _wgpu.AdapterRequestDevice(_adapter, &deviceDescriptor, new PfnRequestDeviceCallback((status, deviceHandle, message, _) =>
        {
            if (status == RequestDeviceStatus.Success)
            {
                device = deviceHandle;
            }
            else
            {
                throw new Exception($"Failed to request device: {SilkMarshal.PtrToString((nint)message)}");
            }
        }), null);

        if (device == null)
        {
            throw new Exception("Failed to get device");
        }

        return device;
    }

    private void ConfigureSurface()
    {
        var surfaceFormat = _wgpu.SurfaceGetPreferredFormat(_surface, _adapter);
        var surfaceConfiguration = new SurfaceConfiguration
        {
            Usage = TextureUsage.RenderAttachment,
            Format = surfaceFormat,
            Width = (uint)_window.Size.X,
            Height = (uint)_window.Size.Y,
            PresentMode = PresentMode.Fifo, // VSync enabled
            Device = _device
        };

        _wgpu.SurfaceConfigure(_surface, in surfaceConfiguration);
    }

    #endregion

    #region Texture Loading

    /// <summary>
    /// Loads a KTX2 texture file, transcodes if needed, and uploads mip levels with Silk.NET.
    /// </summary>
    private void LoadTexture(string path)
    {
        using var ktx2Texture = new Ktx2Texture(path);

        if (ktx2Texture.NeedsTranscoding)
        {
            if (_bcFormatsSupported)
            {
                ktx2Texture.TranscodeBasis(KtxTranscodeFormat.BC7_RGBA);
            }
            else if (_astcFormatsSupported)
            {
                ktx2Texture.TranscodeBasis(KtxTranscodeFormat.ASTC_4X4_RGBA);
            }
            else if (_etc2FormatsSupported)
            {
                ktx2Texture.TranscodeBasis(KtxTranscodeFormat.ETC2_RGBA);
            }
            else
            {
                throw new Exception("No supported compressed texture format available for transcoding");
            }
        }

        TextureFormatInfo formatInfo = ktx2Texture.FormatInfo
            ?? throw new NotSupportedException($"Texture has no usable VkFormat: {ktx2Texture.VkFormat}");

        Console.WriteLine($"Uploading {path}: {ktx2Texture.Width}x{ktx2Texture.Height}, {ktx2Texture.NumLevels} level(s), " +
                          $"{ktx2Texture.VkFormat} ({formatInfo}), WebGPU {KtxWebGPU.GetTextureFormat(ktx2Texture.VkFormat)}");

        var textureDescriptor = new TextureDescriptor
        {
            Size = new Extent3D
            {
                Width = ktx2Texture.Width,
                Height = ktx2Texture.Height,
                DepthOrArrayLayers = 1
            },
            MipLevelCount = ktx2Texture.NumLevels,
            SampleCount = 1,
            Dimension = TextureDimension.Dimension2D,
            Format = ToSilkTextureFormat(ktx2Texture.VkFormat),
            Usage = TextureUsage.TextureBinding | TextureUsage.CopyDst
        };

        _texture = _wgpu.DeviceCreateTexture(_device, &textureDescriptor);

        for (uint level = 0; level < ktx2Texture.NumLevels; level++)
        {
            var data = ktx2Texture.GetTextureData(ktx2Texture.GetImageOffset(level, 0, 0));
            var size = ktx2Texture.GetImageSize(level);

            uint logicalWidth = Math.Max(1, ktx2Texture.Width >> (int)level);
            uint logicalHeight = Math.Max(1, ktx2Texture.Height >> (int)level);

            uint blocksY = formatInfo.GetBlocksPerColumn(logicalHeight);
            uint physicalWidth = formatInfo.GetBlocksPerRow(logicalWidth) * formatInfo.BlockWidth;
            uint physicalHeight = blocksY * formatInfo.BlockHeight;
            uint bytesPerRow = (uint)formatInfo.GetBytesPerRow(logicalWidth);

            var imageCopyTexture = new ImageCopyTexture
            {
                Texture = _texture,
                MipLevel = level,
                Origin = new Origin3D { X = 0, Y = 0, Z = 0 },
                Aspect = TextureAspect.All
            };

            var textureDataLayout = new TextureDataLayout
            {
                Offset = 0,
                BytesPerRow = bytesPerRow,
                RowsPerImage = blocksY,
            };

            var extent = new Extent3D
            {
                Width = physicalWidth,
                Height = physicalHeight,
                DepthOrArrayLayers = 1
            };

            _wgpu.QueueWriteTexture(_queue, &imageCopyTexture, (void*)data, (nuint)size, &textureDataLayout, &extent);
        }

        var viewDescriptor = new TextureViewDescriptor
        {
            Format = textureDescriptor.Format,
            Dimension = TextureViewDimension.Dimension2D,
            BaseMipLevel = 0,
            MipLevelCount = ktx2Texture.NumLevels,
            BaseArrayLayer = 0,
            ArrayLayerCount = 1,
            Aspect = TextureAspect.All
        };

        _textureView = _wgpu.TextureCreateView(_texture, &viewDescriptor);

        var samplerDescriptor = new SamplerDescriptor
        {
            AddressModeU = AddressMode.ClampToEdge,
            AddressModeV = AddressMode.ClampToEdge,
            AddressModeW = AddressMode.ClampToEdge,
            MagFilter = FilterMode.Linear,
            MinFilter = FilterMode.Linear,
            MipmapFilter = MipmapFilterMode.Linear,
            MaxAnisotropy = 1
        };

        _sampler = _wgpu.DeviceCreateSampler(_device, &samplerDescriptor);
    }

    #endregion

    #region Rendering / Cleanup

    private void OnRender(double deltaTime) => _renderer?.Render();

    private void OnClosing()
    {
        _renderer?.Dispose();

        if (_sampler != null) _wgpu.SamplerRelease(_sampler);
        if (_textureView != null) _wgpu.TextureViewRelease(_textureView);
        if (_texture != null) _wgpu.TextureRelease(_texture);
        if (_queue != null) _wgpu.QueueRelease(_queue);
        if (_device != null) _wgpu.DeviceRelease(_device);
        if (_adapter != null) _wgpu.AdapterRelease(_adapter);
        if (_surface != null) _wgpu.SurfaceRelease(_surface);
        if (_instance != null) _wgpu.InstanceRelease(_instance);
    }

    #endregion

    #region Utility Methods

    /// <summary>
    /// Maps a VkFormat to the Silk.NET.WebGPU texture format via KtxWebGPU.GetTextureFormat.
    /// </summary>
    private static TextureFormat ToSilkTextureFormat(VkFormat vkFormat)
    {
        // ris_ktxGetWGPUTextureFormat returns values of the current webgpu.h. Silk.NET.WebGPU 2.23 numbers its
        // TextureFormat enum after an older header, so convert by name rather than casting the value.
        WGPUTextureFormat format = KtxWebGPU.GetTextureFormat(vkFormat);
        if (format == WGPUTextureFormat.Undefined ||
            !Enum.TryParse(format.ToString(), ignoreCase: true, out TextureFormat silkFormat))
        {
            throw new NotSupportedException($"No WebGPU texture format for VkFormat {vkFormat}");
        }

        return silkFormat;
    }

    #endregion
}
