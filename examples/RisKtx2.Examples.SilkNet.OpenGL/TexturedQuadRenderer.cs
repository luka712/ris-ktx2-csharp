using Silk.NET.OpenGL;

namespace RisKtx2.Examples.SilkNet.OpenGL;

/// <summary>
/// Draws a textured quad. Keeps GL setup out of the KTX2 example.
/// </summary>
public unsafe sealed class TexturedQuadRenderer : IDisposable
{
    private readonly GL _gl;
    private readonly uint _vao;
    private readonly uint _vbo;
    private readonly uint _ebo;
    private readonly uint _shaderProgram;
    private bool _disposed;

    public TexturedQuadRenderer(GL gl)
    {
        _gl = gl;

        float[] vertices =
        [
            -0.5f, -0.5f, 0f, 1f,
             0.5f, -0.5f, 1f, 1f,
             0.5f,  0.5f, 1f, 0f,
            -0.5f,  0.5f, 0f, 0f,
        ];

        uint[] indices = [0, 1, 2, 2, 3, 0];

        _vao = _gl.GenVertexArray();
        _vbo = _gl.GenBuffer();
        _ebo = _gl.GenBuffer();

        _gl.BindVertexArray(_vao);

        _gl.BindBuffer(BufferTargetARB.ArrayBuffer, _vbo);
        fixed (float* verticesPtr = vertices)
        {
            _gl.BufferData(BufferTargetARB.ArrayBuffer, (nuint)(vertices.Length * sizeof(float)), verticesPtr, BufferUsageARB.StaticDraw);
        }

        _gl.BindBuffer(BufferTargetARB.ElementArrayBuffer, _ebo);
        fixed (uint* indicesPtr = indices)
        {
            _gl.BufferData(BufferTargetARB.ElementArrayBuffer, (nuint)(indices.Length * sizeof(uint)), indicesPtr, BufferUsageARB.StaticDraw);
        }

        _gl.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), null);
        _gl.EnableVertexAttribArray(0);
        _gl.VertexAttribPointer(1, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), (void*)(2 * sizeof(float)));
        _gl.EnableVertexAttribArray(1);

        _shaderProgram = CreateShader();
    }

    public unsafe void Draw(uint texture, TextureTarget textureTarget)
    {
        _gl.Enable(EnableCap.Blend);
        _gl.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

        _gl.UseProgram(_shaderProgram);
        _gl.BindVertexArray(_vao);

        _gl.ActiveTexture(TextureUnit.Texture0);
        _gl.BindTexture(textureTarget, texture);

        _gl.DrawElements(PrimitiveType.Triangles, 6, DrawElementsType.UnsignedInt, null);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _gl.DeleteProgram(_shaderProgram);
        _gl.DeleteBuffer(_ebo);
        _gl.DeleteBuffer(_vbo);
        _gl.DeleteVertexArray(_vao);
        _disposed = true;
    }

    private uint CreateShader()
    {
        const string vertexShaderSource = """
            #version 330 core
            layout(location = 0) in vec2 aPosition;
            layout(location = 1) in vec2 aTexCoord;

            out vec2 vTexCoord;

            void main()
            {
                gl_Position = vec4(aPosition, 0.0, 1.0);
                vTexCoord = aTexCoord;
            }
            """;

        const string fragmentShaderSource = """
            #version 330 core
            in vec2 vTexCoord;
            out vec4 FragColor;

            uniform sampler2D texture0;

            void main()
            {
                FragColor = texture(texture0, vTexCoord);
            }
            """;

        uint vertexShader = Compile(ShaderType.VertexShader, vertexShaderSource);
        uint fragmentShader = Compile(ShaderType.FragmentShader, fragmentShaderSource);

        uint program = _gl.CreateProgram();
        _gl.AttachShader(program, vertexShader);
        _gl.AttachShader(program, fragmentShader);
        _gl.LinkProgram(program);

        _gl.GetProgram(program, ProgramPropertyARB.LinkStatus, out int linked);
        if (linked == 0)
        {
            throw new InvalidOperationException($"Shader link failed: {_gl.GetProgramInfoLog(program)}");
        }

        _gl.DeleteShader(vertexShader);
        _gl.DeleteShader(fragmentShader);
        return program;
    }

    private uint Compile(ShaderType type, string source)
    {
        uint shader = _gl.CreateShader(type);
        _gl.ShaderSource(shader, source);
        _gl.CompileShader(shader);
        _gl.GetShader(shader, ShaderParameterName.CompileStatus, out int compiled);
        if (compiled == 0)
        {
            throw new InvalidOperationException($"Shader compile failed: {_gl.GetShaderInfoLog(shader)}");
        }

        return shader;
    }
}
