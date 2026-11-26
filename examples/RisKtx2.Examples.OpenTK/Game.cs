using OpenTK.Graphics.OpenGL;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace RisKtx2.Examples.OpenTK
{
    public class Game : GameWindow
    {
        private int _vao;
        private int _vbo;
        private int _shaderProgram;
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

            SetupQuad();
            _shaderProgram = CreateShader();
            _texture = LoadTexture(Path.Combine(AppContext.BaseDirectory, "test.ktx2"));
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

        private void SetupQuad()
        {
            float[] vertices =
            {
                // pos        // uv
                -0.5f, -0.5f, 0f, 1f,
                 0.5f, -0.5f, 1f, 1f,
                 0.5f,  0.5f, 1f, 0f,
                -0.5f,  0.5f, 0f, 0f
            };

            uint[] indices = [
             0, 1, 2,
            2, 3, 0];

            _vao = GL.GenVertexArray();
            _vbo = GL.GenBuffer();
            int ebo = GL.GenBuffer();

            GL.BindVertexArray(_vao);

            GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
            GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.StaticDraw);

            GL.BindBuffer(BufferTarget.ElementArrayBuffer, ebo);
            GL.BufferData(BufferTarget.ElementArrayBuffer, indices.Length * sizeof(uint), indices, BufferUsageHint.StaticDraw);

            // position
            GL.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 0);
            GL.EnableVertexAttribArray(0);

            // uv
            GL.VertexAttribPointer(1, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 2 * sizeof(float));
            GL.EnableVertexAttribArray(1);
        }

        protected override void OnRenderFrame(FrameEventArgs args)
        {
            base.OnRenderFrame(args);

            GL.Clear(ClearBufferMask.ColorBufferBit);

            GL.Enable(EnableCap.Blend);
            GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

            GL.UseProgram(_shaderProgram);
            GL.BindVertexArray(_vao);

            GL.ActiveTexture(TextureUnit.Texture0);
            GL.BindTexture(_textureTarget, _texture);

            GL.DrawElements(PrimitiveType.Triangles, 6, DrawElementsType.UnsignedInt, 0);

            SwapBuffers();
        }

        private int CreateShader()
        {
            string vertexShaderSource = @"
#version 330 core
layout(location = 0) in vec2 aPosition;
layout(location = 1) in vec2 aTexCoord;

out vec2 vTexCoord;

void main()
{
    gl_Position = vec4(aPosition, 0.0, 1.0);
    vTexCoord = aTexCoord;
}
";

            string fragmentShaderSource = @"
#version 330 core
in vec2 vTexCoord;
out vec4 FragColor;

uniform sampler2D texture0;

void main()
{
    FragColor = texture(texture0, vTexCoord);
}
";

            int vertexShader = GL.CreateShader(ShaderType.VertexShader);
            GL.ShaderSource(vertexShader, vertexShaderSource);
            GL.CompileShader(vertexShader);

            int fragmentShader = GL.CreateShader(ShaderType.FragmentShader);
            GL.ShaderSource(fragmentShader, fragmentShaderSource);
            GL.CompileShader(fragmentShader);

            int program = GL.CreateProgram();
            GL.AttachShader(program, vertexShader);
            GL.AttachShader(program, fragmentShader);
            GL.LinkProgram(program);

            GL.DeleteShader(vertexShader);
            GL.DeleteShader(fragmentShader);

            return program;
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
