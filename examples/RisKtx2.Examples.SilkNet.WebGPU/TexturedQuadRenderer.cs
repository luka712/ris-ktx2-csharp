using Silk.NET.Core.Native;
using Silk.NET.WebGPU;

namespace RisKtx2.Examples.SilkNet;

/// <summary>
/// Draws a textured quad. Keeps pipeline / geometry / present plumbing out of the KTX2 example.
/// </summary>
public unsafe sealed class TexturedQuadRenderer : IDisposable
{
    private readonly WebGPU _wgpu;
    private readonly Device* _device;
    private readonly Queue* _queue;
    private readonly Surface* _surface;

    private RenderPipeline* _pipeline;
    private BindGroup* _bindGroup;
    private Silk.NET.WebGPU.Buffer* _vertexBuffer;
    private Silk.NET.WebGPU.Buffer* _indexBuffer;
    private readonly uint _indexCount;
    private bool _disposed;

    public TexturedQuadRenderer(
        WebGPU wgpu,
        Device* device,
        Queue* queue,
        Surface* surface,
        Adapter* adapter,
        Sampler* sampler,
        TextureView* textureView)
    {
        _wgpu = wgpu;
        _device = device;
        _queue = queue;
        _surface = surface;

        _pipeline = CreatePipeline(adapter, sampler, textureView, out BindGroup* bindGroup);
        _bindGroup = bindGroup;
        _indexCount = CreateGeometry(out _vertexBuffer, out _indexBuffer);
    }

    public void Render()
    {
        SurfaceTexture nextTexture = new();
        _wgpu.SurfaceGetCurrentTexture(_surface, ref nextTexture);

        var nextTextureView = _wgpu.TextureCreateView(nextTexture.Texture, null);
        var commandEncoder = _wgpu.DeviceCreateCommandEncoder(_device, null);

        var colorAttachment = new RenderPassColorAttachment
        {
            View = nextTextureView,
            LoadOp = LoadOp.Clear,
            StoreOp = StoreOp.Store,
            ClearValue = new Color { R = 0.95, G = 0.5, B = 0.6, A = 1.0 }
        };

        var renderPassDescriptor = new RenderPassDescriptor
        {
            ColorAttachmentCount = 1,
            ColorAttachments = &colorAttachment
        };

        var renderPass = _wgpu.CommandEncoderBeginRenderPass(commandEncoder, &renderPassDescriptor);

        _wgpu.RenderPassEncoderSetPipeline(renderPass, _pipeline);
        _wgpu.RenderPassEncoderSetBindGroup(renderPass, 0, _bindGroup, 0, null);
        _wgpu.RenderPassEncoderSetVertexBuffer(renderPass, 0, _vertexBuffer, 0, ulong.MaxValue);
        _wgpu.RenderPassEncoderSetIndexBuffer(renderPass, _indexBuffer, IndexFormat.Uint16, 0, ulong.MaxValue);
        _wgpu.RenderPassEncoderDrawIndexed(renderPass, _indexCount, 1, 0, 0, 0);
        _wgpu.RenderPassEncoderEnd(renderPass);

        var commandBuffer = _wgpu.CommandEncoderFinish(commandEncoder, null);
        _wgpu.QueueSubmit(_queue, 1, &commandBuffer);
        _wgpu.SurfacePresent(_surface);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        if (_vertexBuffer != null) _wgpu.BufferRelease(_vertexBuffer);
        if (_indexBuffer != null) _wgpu.BufferRelease(_indexBuffer);
        if (_bindGroup != null) _wgpu.BindGroupRelease(_bindGroup);
        if (_pipeline != null) _wgpu.RenderPipelineRelease(_pipeline);

        _disposed = true;
    }

    private RenderPipeline* CreatePipeline(
        Adapter* adapter,
        Sampler* sampler,
        TextureView* textureView,
        out BindGroup* bindGroup)
    {
        const string shaderCode = """
            struct VertexOutput {
                @builtin(position) position: vec4<f32>,
                @location(0) texCoord: vec2<f32>,
            }

            @vertex
            fn vs_main(@location(0) position: vec2<f32>, @location(1) texCoord: vec2<f32>) -> VertexOutput {
                var output: VertexOutput;
                output.position = vec4<f32>(position, 0.0, 1.0);
                output.texCoord = texCoord;
                return output;
            }

            @group(0) @binding(0) var texSampler: sampler;
            @group(0) @binding(1) var tex: texture_2d<f32>;

            @fragment
            fn fs_main(input: VertexOutput) -> @location(0) vec4<f32> {
                return textureSample(tex, texSampler, input.texCoord);
            }
            """;

        var shaderCodePtr = SilkMarshal.StringToPtr(shaderCode);
        var shaderModuleDescriptor = new ShaderModuleWGSLDescriptor
        {
            Chain = new ChainedStruct { SType = SType.ShaderModuleWgslDescriptor },
            Code = (byte*)shaderCodePtr
        };

        var shaderModuleDesc = new ShaderModuleDescriptor
        {
            NextInChain = (ChainedStruct*)&shaderModuleDescriptor
        };
        var shaderModule = _wgpu.DeviceCreateShaderModule(_device, in shaderModuleDesc);

        SilkMarshal.Free(shaderCodePtr);

        var bindGroupLayoutEntries = stackalloc BindGroupLayoutEntry[2];
        bindGroupLayoutEntries[0] = new BindGroupLayoutEntry
        {
            Binding = 0,
            Visibility = ShaderStage.Fragment,
            Sampler = new SamplerBindingLayout { Type = SamplerBindingType.Filtering }
        };
        bindGroupLayoutEntries[1] = new BindGroupLayoutEntry
        {
            Binding = 1,
            Visibility = ShaderStage.Fragment,
            Texture = new TextureBindingLayout
            {
                SampleType = TextureSampleType.Float,
                ViewDimension = TextureViewDimension.Dimension2D
            }
        };

        var bindGroupLayoutDescriptor = new BindGroupLayoutDescriptor
        {
            EntryCount = 2,
            Entries = bindGroupLayoutEntries
        };

        var bindGroupLayout = _wgpu.DeviceCreateBindGroupLayout(_device, in bindGroupLayoutDescriptor);

        var pipelineLayoutDescriptor = new PipelineLayoutDescriptor
        {
            BindGroupLayoutCount = 1,
            BindGroupLayouts = &bindGroupLayout
        };

        var pipelineLayout = _wgpu.DeviceCreatePipelineLayout(_device, in pipelineLayoutDescriptor);

        var vertexAttributes = stackalloc VertexAttribute[2];
        vertexAttributes[0] = new VertexAttribute
        {
            Format = VertexFormat.Float32x2,
            Offset = 0,
            ShaderLocation = 0
        };
        vertexAttributes[1] = new VertexAttribute
        {
            Format = VertexFormat.Float32x2,
            Offset = 8,
            ShaderLocation = 1
        };

        var vertexBufferLayout = new VertexBufferLayout
        {
            ArrayStride = 16,
            StepMode = VertexStepMode.Vertex,
            AttributeCount = 2,
            Attributes = vertexAttributes
        };

        var swapChainFormat = _wgpu.SurfaceGetPreferredFormat(_surface, adapter);

        var vsEntryPtr = SilkMarshal.StringToPtr("vs_main");
        var fsEntryPtr = SilkMarshal.StringToPtr("fs_main");

        var blendState = stackalloc BlendState[1];
        blendState[0] = new BlendState
        {
            Color = new BlendComponent
            {
                SrcFactor = BlendFactor.SrcAlpha,
                DstFactor = BlendFactor.OneMinusSrcAlpha,
                Operation = BlendOperation.Add
            },
            Alpha = new BlendComponent
            {
                SrcFactor = BlendFactor.One,
                DstFactor = BlendFactor.Zero,
                Operation = BlendOperation.Add
            }
        };

        var colorTargetState = stackalloc ColorTargetState[1];
        colorTargetState[0] = new ColorTargetState
        {
            Format = swapChainFormat,
            WriteMask = ColorWriteMask.All,
            Blend = blendState
        };

        var fragmentState = stackalloc FragmentState[1];
        fragmentState[0] = new FragmentState
        {
            Module = shaderModule,
            EntryPoint = (byte*)fsEntryPtr,
            TargetCount = 1,
            Targets = colorTargetState
        };

        var pipelineDescriptor = new RenderPipelineDescriptor
        {
            Layout = pipelineLayout,
            Vertex = new VertexState
            {
                Module = shaderModule,
                EntryPoint = (byte*)vsEntryPtr,
                BufferCount = 1,
                Buffers = &vertexBufferLayout
            },
            Primitive = new PrimitiveState
            {
                Topology = PrimitiveTopology.TriangleList,
                FrontFace = FrontFace.Ccw,
                CullMode = CullMode.None
            },
            Multisample = new MultisampleState
            {
                Count = 1,
                Mask = ~0u
            },
            Fragment = fragmentState
        };

        var pipeline = _wgpu.DeviceCreateRenderPipeline(_device, &pipelineDescriptor);

        SilkMarshal.Free(vsEntryPtr);
        SilkMarshal.Free(fsEntryPtr);

        var bindGroupEntries = stackalloc BindGroupEntry[2];
        bindGroupEntries[0] = new BindGroupEntry
        {
            Binding = 0,
            Sampler = sampler
        };
        bindGroupEntries[1] = new BindGroupEntry
        {
            Binding = 1,
            TextureView = textureView
        };

        var bindGroupDescriptor = new BindGroupDescriptor
        {
            Layout = bindGroupLayout,
            EntryCount = 2,
            Entries = bindGroupEntries
        };

        bindGroup = _wgpu.DeviceCreateBindGroup(_device, in bindGroupDescriptor);
        return pipeline;
    }

    private uint CreateGeometry(out Silk.NET.WebGPU.Buffer* vertexBuffer, out Silk.NET.WebGPU.Buffer* indexBuffer)
    {
        float[] vertices =
        [
            -0.5f, -0.5f,   0f, 1f,
             0.5f, -0.5f,   1f, 1f,
             0.5f,  0.5f,   1f, 0f,
            -0.5f,  0.5f,   0f, 0f
        ];

        ushort[] indices = [0, 1, 2, 2, 3, 0];

        fixed (float* verticesPtr = vertices)
        {
            var vertexBufferDescriptor = new BufferDescriptor
            {
                Size = (ulong)(vertices.Length * sizeof(float)),
                Usage = BufferUsage.Vertex | BufferUsage.CopyDst,
                MappedAtCreation = false
            };

            vertexBuffer = _wgpu.DeviceCreateBuffer(_device, &vertexBufferDescriptor);
            _wgpu.QueueWriteBuffer(_queue, vertexBuffer, 0, verticesPtr, (nuint)vertexBufferDescriptor.Size);
        }

        fixed (ushort* indicesPtr = indices)
        {
            var indexBufferDescriptor = new BufferDescriptor
            {
                Size = (ulong)(indices.Length * sizeof(ushort)),
                Usage = BufferUsage.Index | BufferUsage.CopyDst,
                MappedAtCreation = false
            };

            indexBuffer = _wgpu.DeviceCreateBuffer(_device, &indexBufferDescriptor);
            _wgpu.QueueWriteBuffer(_queue, indexBuffer, 0, indicesPtr, (nuint)indexBufferDescriptor.Size);
        }

        return (uint)indices.Length;
    }
}
