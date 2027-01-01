using OpenTK.Graphics.OpenGL;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace RisKtx2.Examples.OpenTK
{
    public class Game : GameWindow
    {
        private SpriteRenderer _renderer = null!;
        private int _texture;
        private TextureTarget _textureTarget = TextureTarget.Texture2D;

        private bool _supportsBC7;
        private bool _supportsASTC;
        private bool _supportsS3TC;
        private bool _supportsETC2;

        public Game(NativeWindowSettings settings)
            : base(GameWindowSettings.Default, settings) { }

        protected override void OnLoad()
        {
            base.OnLoad();

            SupportedTextureFormats();

            GL.ClearColor(0.3f, 0.6f, 0.95f, 1f);

            _renderer = new SpriteRenderer();
            _texture = LoadTexture(Path.Combine(AppContext.BaseDirectory, "test.ktx2"));
        }

        protected override void OnUnload()
        {
            _renderer.Dispose();
            GL.DeleteTexture(_texture);
            base.OnUnload();
        }

        private void SupportedTextureFormats()
        {
            int numExt = GL.GetInteger(GetPName.NumExtensions);

            var extensions = new HashSet<string>();
            for (int i = 0; i < numExt; i++)
            {
                extensions.Add(GL.GetString(StringNameIndexed.Extensions, i));
            }

            _supportsASTC =
              extensions.Contains("GL_KHR_texture_compression_astc_ldr") ||
              extensions.Contains("GL_KHR_texture_compression_astc_hdr");

            _supportsBC7 =
                extensions.Contains("GL_ARB_texture_compression_bptc");

            _supportsS3TC =
                extensions.Contains("GL_EXT_texture_compression_s3tc") ||
                extensions.Contains("GL_S3_s3tc");

            _supportsETC2 =
                extensions.Contains("GL_ARB_ES3_compatibility") ||  // desktop GL 4.x
                extensions.Contains("GL_OES_compressed_ETC2_RGB8_texture");
        }

        protected override void OnRenderFrame(FrameEventArgs args)
        {
            base.OnRenderFrame(args);

            GL.Clear(ClearBufferMask.ColorBufferBit);
            _renderer.Draw(_texture, _textureTarget);
            SwapBuffers();
        }

        private int LoadTexture(string path)
        {
            // libktx uploads through its own OpenGL function pointers. Resolve them once through GLFW;
            // the window's GL context is current here (OnLoad).
            KtxOpenGL.Load(GLFW.GetProcAddress);

            using var ktx2Texture = new Ktx2Texture(path, KtxTextureCreateFlags.TEXTURE_CREATE_LOAD_IMAGE_DATA_BIT);

            // GLUpload does not transcode: turn Basis Universal data into a format this GPU supports first.
            if (ktx2Texture.NeedsTranscoding)
            {
                KtxTranscodeFormat transcodeFormat =
                    _supportsBC7 ? KtxTranscodeFormat.BC7_RGBA :
                    _supportsASTC ? KtxTranscodeFormat.ASTC_4X4_RGBA :
                    _supportsETC2 ? KtxTranscodeFormat.ETC2_RGBA :
                    _supportsS3TC ? KtxTranscodeFormat.BC3_RGBA : // fallback for older desktop GPUs
                    KtxTranscodeFormat.RGBA32;                    // uncompressed fallback, always works
                ktx2Texture.TranscodeBasis(transcodeFormat);
            }

            Console.WriteLine($"Uploading {path}: {ktx2Texture.Width}x{ktx2Texture.Height}, {ktx2Texture.NumLevels} level(s), " +
                              $"{ktx2Texture.VkFormat} ({ktx2Texture.FormatInfo})");

            // Creates the GL texture, picks the internal format from the VkFormat and uploads every level, layer and face.
            ktx2Texture.GLUpload(out uint glTexture, out uint glTarget);
            _textureTarget = (TextureTarget)glTarget;

            // libktx leaves the default filters; a texture without mipmaps needs a non-mipmap min filter to be sampled.
            GL.BindTexture(_textureTarget, glTexture);
            GL.TexParameter(_textureTarget, TextureParameterName.TextureMinFilter,
                ktx2Texture.NumLevels > 1 ? (int)TextureMinFilter.LinearMipmapLinear : (int)TextureMinFilter.Linear);
            GL.TexParameter(_textureTarget, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
            GL.TexParameter(_textureTarget, TextureParameterName.TextureWrapS, (int)TextureWrapMode.Repeat);
            GL.TexParameter(_textureTarget, TextureParameterName.TextureWrapT, (int)TextureWrapMode.Repeat);

            return (int)glTexture;
        }
    }
}
