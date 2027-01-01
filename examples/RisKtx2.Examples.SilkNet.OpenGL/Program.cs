using System.Runtime.InteropServices;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;

namespace RisKtx2.Examples.SilkNet.OpenGL;

/// <summary>
/// Silk.NET OpenGL example: load a KTX2 texture with <see cref="Ktx2Texture.GLUpload"/> and draw it.
/// Rendering boilerplate lives in <see cref="TexturedQuadRenderer"/>.
/// </summary>
public unsafe class Program
{
    private const int WindowWidth = 800;
    private const int WindowHeight = 600;
    private static readonly string TestTexturePath = Path.Combine(AppContext.BaseDirectory, "test.ktx2");

    private IWindow _window = null!;
    private GL _gl = null!;
    private TexturedQuadRenderer _renderer = null!;
    private uint _texture;
    private TextureTarget _textureTarget = TextureTarget.Texture2D;

    private bool _supportsBC7;
    private bool _supportsASTC;
    private bool _supportsS3TC;
    private bool _supportsETC2;

    public static void Main(string[] args) => new Program().Run();

    public void Run()
    {
        var options = WindowOptions.Default with
        {
            Size = new Vector2D<int>(WindowWidth, WindowHeight),
            Title = "RisKtx2 OpenGL Example",
            API = new GraphicsAPI(ContextAPI.OpenGL, ContextProfile.Core, ContextFlags.ForwardCompatible, new APIVersion(3, 3)),
            VSync = true,
        };

        _window = Window.Create(options);
        _window.Load += OnLoad;
        _window.Render += OnRender;
        _window.Closing += OnClosing;
        _window.FramebufferResize += size => _gl?.Viewport(size);
        _window.Run();
    }

    private void OnLoad()
    {
        _gl = _window.CreateOpenGL();
        _gl.ClearColor(0.3f, 0.6f, 0.95f, 1f);
        _gl.Viewport(_window.FramebufferSize);

        DetectCompressedFormats();
        _renderer = new TexturedQuadRenderer(_gl);
        _texture = LoadTexture(TestTexturePath);
    }

    private void OnRender(double _)
    {
        _gl.Clear(ClearBufferMask.ColorBufferBit);
        _renderer.Draw(_texture, _textureTarget);
    }

    private void OnClosing()
    {
        _renderer.Dispose();
        if (_texture != 0)
        {
            _gl.DeleteTexture(_texture);
            _texture = 0;
        }

        _gl.Dispose();
    }

    /// <summary>
    /// Loads a KTX2 file, transcodes if needed, and uploads with <see cref="Ktx2Texture.GLUpload"/>.
    /// </summary>
    private uint LoadTexture(string path)
    {
        // libktx uploads through its own OpenGL function pointers. Resolve them once through the window's GL context.
        KtxOpenGL.Load(name => _window.GLContext!.GetProcAddress(name));

        using var ktx2Texture = new Ktx2Texture(path);

        // GLUpload does not transcode: turn Basis Universal data into a format this GPU supports first.
        if (ktx2Texture.NeedsTranscoding)
        {
            KtxTranscodeFormat format =
                _supportsBC7 ? KtxTranscodeFormat.BC7_RGBA :
                _supportsASTC ? KtxTranscodeFormat.ASTC_4X4_RGBA :
                _supportsETC2 ? KtxTranscodeFormat.ETC2_RGBA :
                _supportsS3TC ? KtxTranscodeFormat.BC3_RGBA :
                KtxTranscodeFormat.RGBA32;
            ktx2Texture.TranscodeBasis(format);
        }

        Console.WriteLine(
            $"Uploading {path}: {ktx2Texture.Width}x{ktx2Texture.Height}, {ktx2Texture.NumLevels} level(s), " +
            $"{ktx2Texture.VkFormat} ({ktx2Texture.FormatInfo})");

        // Creates the GL texture, picks the internal format from the VkFormat and uploads every level / layer / face.
        ktx2Texture.GLUpload(out uint glTexture, out uint glTarget);
        _textureTarget = (TextureTarget)glTarget;

        // libktx leaves the default filters; a texture without mipmaps needs a non-mipmap min filter to be sampled.
        _gl.BindTexture(_textureTarget, glTexture);
        _gl.TexParameter(_textureTarget, TextureParameterName.TextureMinFilter,
            ktx2Texture.NumLevels > 1 ? (int)TextureMinFilter.LinearMipmapLinear : (int)TextureMinFilter.Linear);
        _gl.TexParameter(_textureTarget, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
        _gl.TexParameter(_textureTarget, TextureParameterName.TextureWrapS, (int)TextureWrapMode.Repeat);
        _gl.TexParameter(_textureTarget, TextureParameterName.TextureWrapT, (int)TextureWrapMode.Repeat);

        Console.WriteLine($"GLUpload => texture={glTexture}, target=0x{glTarget:X}");
        return glTexture;
    }

    private void DetectCompressedFormats()
    {
        _gl.GetInteger(GetPName.NumExtensions, out int numExt);
        var extensions = new HashSet<string>(StringComparer.Ordinal);
        for (uint i = 0; i < (uint)numExt; i++)
        {
            byte* ext = _gl.GetString(StringName.Extensions, i);
            if (ext != null)
            {
                extensions.Add(Marshal.PtrToStringUTF8((nint)ext) ?? string.Empty);
            }
        }

        _supportsASTC =
            extensions.Contains("GL_KHR_texture_compression_astc_ldr") ||
            extensions.Contains("GL_KHR_texture_compression_astc_hdr");
        _supportsBC7 = extensions.Contains("GL_ARB_texture_compression_bptc");
        _supportsS3TC =
            extensions.Contains("GL_EXT_texture_compression_s3tc") ||
            extensions.Contains("GL_S3_s3tc");
        _supportsETC2 =
            extensions.Contains("GL_ARB_ES3_compatibility") ||
            extensions.Contains("GL_OES_compressed_ETC2_RGB8_texture");
    }
}
