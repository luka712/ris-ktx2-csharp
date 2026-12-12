using System.Runtime.InteropServices;
using RisKtx2.Vulkan;
using static RisKtx2.Tests.Constants;

namespace RisKtx2.Tests;

/// <summary>
/// Tests for the ris-ktx2-cpp 0.1.0 C API: memory I/O, ASTC decode, layer/face/transfer/format queries,
/// error strings, struct layouts and the graphics upload entry points (argument validation only, no GPU).
/// </summary>
[TestFixture]
internal class NativeApiTest
{
    private const string TEST_KTX_BASIS_UASTC = "Data/test_basis_uastc.ktx2";

    // KTX2 file identifier: «KTX 20»\r\n\x1A\n
    private static readonly byte[] KTX2_IDENTIFIER = [0xAB, 0x4B, 0x54, 0x58, 0x20, 0x32, 0x30, 0xBB, 0x0D, 0x0A, 0x1A, 0x0A];

    #region Struct layouts

    /// <summary>
    /// The native mirrors must have exactly the size of the C structs (64-bit, checked against the ris-ktx2-cpp headers).
    /// </summary>
    [Test]
    public void Test_Struct_Layouts_Match_Native()
    {
        Assert.That(Environment.Is64BitProcess, "Layouts are verified for 64-bit processes.");
        Assert.Multiple(() =>
        {
            Assert.That(Marshal.SizeOf<ris_ktxAstcParams>(), Is.EqualTo(28));
            Assert.That(Marshal.OffsetOf<ris_ktxAstcParams>(nameof(ris_ktxAstcParams.mode)).ToInt32(), Is.EqualTo(16));
            Assert.That(Marshal.OffsetOf<ris_ktxAstcParams>(nameof(ris_ktxAstcParams.threadCount)).ToInt32(), Is.EqualTo(24));
            Assert.That(Marshal.SizeOf<ris_ktxBasisParams>(), Is.EqualTo(40));
            Assert.That(Marshal.SizeOf<ris_ktxTextureCreateInfo>(), Is.EqualTo(40));
            Assert.That(Marshal.SizeOf<ris_ktxFormatInfo>(), Is.EqualTo(16));
            Assert.That(Marshal.SizeOf<KtxVulkanTexture>(), Is.EqualTo(72));
            Assert.That(Marshal.OffsetOf<KtxVulkanTexture>(nameof(KtxVulkanTexture.ViewType)).ToInt32(), Is.EqualTo(40));
            Assert.That(Marshal.OffsetOf<KtxVulkanTexture>(nameof(KtxVulkanTexture.AllocationId)).ToInt32(), Is.EqualTo(64));
            Assert.That(Marshal.SizeOf<KtxVulkanFunctions>(), Is.EqualTo(240));
            Assert.That(Marshal.SizeOf<VkPhysicalDeviceMemoryProperties>(), Is.EqualTo(520));
            Assert.That(Marshal.SizeOf<ktxVulkanDeviceInfo>(), Is.EqualTo(816));
            Assert.That(Marshal.OffsetOf<ktxVulkanDeviceInfo>(nameof(ktxVulkanDeviceInfo.vkFuncs)).ToInt32(), Is.EqualTo(576));
        });
    }

    #endregion

    #region Memory I/O

    [Test]
    public void Test_CreateFromMemory_Matches_File()
    {
        using var fromFile = new Ktx2Texture(TEST_KTX_BASIS_UASTC);
        using var fromMemory = Ktx2Texture.FromMemory(File.ReadAllBytes(TEST_KTX_BASIS_UASTC));

        Assert.Multiple(() =>
        {
            Assert.That(fromMemory.FilePath, Is.Null);
            Assert.That(fromMemory.Width, Is.EqualTo(fromFile.Width));
            Assert.That(fromMemory.Height, Is.EqualTo(fromFile.Height));
            Assert.That(fromMemory.NumLevels, Is.EqualTo(fromFile.NumLevels));
            Assert.That(fromMemory.DataSize, Is.EqualTo(fromFile.DataSize));
            Assert.That(fromMemory.NeedsTranscoding, Is.EqualTo(fromFile.NeedsTranscoding));
        });
    }

    [Test]
    public void Test_CreateFromMemory_Invalid_Data_Throws()
    {
        Assert.Throws<ArgumentException>(() => Ktx2Texture.FromMemory(ReadOnlySpan<byte>.Empty));
        var ex = Assert.Throws<KtxException>(() => _ = new Ktx2Texture(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 }));
        Assert.That(ex!.ErrorCode, Is.Not.EqualTo(KtxErrorCode.KTX_SUCCESS));
    }

    [Test]
    public void Test_WriteToMemory_RoundTrip()
    {
        using var texture = CreateRgbaTexture(VkFormat.R8G8B8A8_UNORM);
        byte[] bytes = texture.WriteToMemory();

        Assert.That(bytes.Take(KTX2_IDENTIFIER.Length), Is.EqualTo(KTX2_IDENTIFIER), "Output should start with the KTX2 identifier.");

        using var reloaded = new Ktx2Texture(bytes);
        Assert.Multiple(() =>
        {
            Assert.That(reloaded.Width, Is.EqualTo(texture.Width));
            Assert.That(reloaded.Height, Is.EqualTo(texture.Height));
            Assert.That(reloaded.VkFormat, Is.EqualTo(VkFormat.R8G8B8A8_UNORM));
            Assert.That(reloaded.GetTextureDataAsByteArray(), Is.EqualTo(texture.GetTextureDataAsByteArray()));
        });
    }

    #endregion

    #region Queries

    [Test]
    public void Test_NumLayers_And_IsArray()
    {
        using var texture = CreateRgbaTexture(VkFormat.R8G8B8A8_UNORM);
        Assert.That(texture.NumLayers, Is.EqualTo(1));
        Assert.That(texture.IsArray, Is.False);

        var createInfo = new KtxTextureCreateInfo
        {
            BaseWidth = 4,
            BaseHeight = 4,
            VkFormat = VkFormat.R8G8B8A8_UNORM,
            NumLayers = 3,
            IsArray = true,
        };
        using var array = new Ktx2Texture(createInfo);
        Assert.That(array.NumLayers, Is.EqualTo(3));
        Assert.That(array.IsArray, Is.True);
    }

    [Test]
    public void Test_NumFaces_And_IsCubemap_RoundTrip()
    {
        using var flat = CreateSmallRgbaTexture();
        Assert.That(flat.NumFaces, Is.EqualTo(1));
        Assert.That(flat.IsCubemap, Is.False);

        // Face order is +X, -X, +Y, -Y, +Z, -Z (indices 0..5).
        const uint size = 4;
        using var cube = new Ktx2Texture(new KtxTextureCreateInfo
        {
            BaseWidth = size,
            BaseHeight = size,
            VkFormat = VkFormat.R8G8B8A8_UNORM,
            NumFaces = 6,
        });
        Assert.That(cube.NumFaces, Is.EqualTo(6));
        Assert.That(cube.IsCubemap, Is.True);
        Assert.That(cube.IsArray, Is.False);
        Assert.That(cube.NumLayers, Is.EqualTo(1));

        for (uint face = 0; face < 6; face++)
        {
            var pixels = new byte[size * size * 4];
            Array.Fill(pixels, (byte)(face + 1));
            cube.SetImageFromMemory(0, 0, face, pixels, (uint)pixels.Length);
        }

        byte[] bytes = cube.WriteToMemory();
        using var loaded = Ktx2Texture.FromMemory(bytes);
        Assert.Multiple(() =>
        {
            Assert.That(loaded.NumFaces, Is.EqualTo(6));
            Assert.That(loaded.IsCubemap, Is.True);
            Assert.That(loaded.Width, Is.EqualTo(size));
            Assert.That(loaded.Height, Is.EqualTo(size));
            Assert.That(loaded.IsArray, Is.False);
        });

        for (uint face = 0; face < 6; face++)
        {
            byte[] data = loaded.GetTextureDataAsByteArray(0, 0, face);
            Assert.That(data.Length, Is.EqualTo(size * size * 4));
            Assert.That(data[0], Is.EqualTo((byte)(face + 1)), $"face {face} first byte");
            Assert.That(data[^1], Is.EqualTo((byte)(face + 1)), $"face {face} last byte");
        }
    }

    [Test]
    public void Test_Cubemap_CompressBasis_Then_Transcode()
    {
        const uint size = 4;
        using var cube = new Ktx2Texture(new KtxTextureCreateInfo
        {
            BaseWidth = size,
            BaseHeight = size,
            VkFormat = VkFormat.R8G8B8A8_UNORM,
            NumFaces = 6,
        });
        for (uint face = 0; face < 6; face++)
        {
            var pixels = new byte[size * size * 4];
            Array.Fill(pixels, (byte)(face + 1));
            cube.SetImageFromMemory(0, 0, face, pixels, (uint)pixels.Length);
        }

        cube.CompressBasis(new KtxBasisParams { Uastc = true, ThreadCount = 2 });
        Assert.That(cube.NeedsTranscoding, Is.True);
        Assert.That(cube.NumFaces, Is.EqualTo(6));
        Assert.That(cube.IsCubemap, Is.True);

        cube.TranscodeBasis(KtxTranscodeFormat.RGBA32);
        Assert.Multiple(() =>
        {
            Assert.That(cube.NeedsTranscoding, Is.False);
            Assert.That(cube.NumFaces, Is.EqualTo(6));
            Assert.That(cube.IsCubemap, Is.True);
            Assert.That(cube.VkFormat, Is.EqualTo(VkFormat.R8G8B8A8_UNORM));
            Assert.That(cube.Width, Is.EqualTo(size));
            Assert.That(cube.Height, Is.EqualTo(size));
        });
    }

    [Test]
    public void Test_CubeArray_Is_Created_And_RoundTripped()
    {
        // Cube arrays are valid KTX2 / libktx / Vulkan textures. WGPUUpload rejects them
        // with KTX_UNSUPPORTED_TEXTURE_TYPE once KtxWebGPU.Load has been called; that path
        // is not exercised here because it needs a WebGPU implementation.
        const uint size = 4;
        const uint layers = 2;
        using var cubeArray = new Ktx2Texture(new KtxTextureCreateInfo
        {
            BaseWidth = size,
            BaseHeight = size,
            VkFormat = VkFormat.R8G8B8A8_UNORM,
            NumFaces = 6,
            NumLayers = layers,
            IsArray = true,
        });
        Assert.Multiple(() =>
        {
            Assert.That(cubeArray.NumFaces, Is.EqualTo(6));
            Assert.That(cubeArray.IsCubemap, Is.True);
            Assert.That(cubeArray.IsArray, Is.True);
            Assert.That(cubeArray.NumLayers, Is.EqualTo(layers));
        });

        for (uint layer = 0; layer < layers; layer++)
        {
            for (uint face = 0; face < 6; face++)
            {
                var pixels = new byte[size * size * 4];
                Array.Fill(pixels, (byte)(layer * 16 + face + 1));
                cubeArray.SetImageFromMemory(0, layer, face, pixels, (uint)pixels.Length);
            }
        }

        using var loaded = Ktx2Texture.FromMemory(cubeArray.WriteToMemory());
        Assert.Multiple(() =>
        {
            Assert.That(loaded.NumFaces, Is.EqualTo(6));
            Assert.That(loaded.IsCubemap, Is.True);
            Assert.That(loaded.IsArray, Is.True);
            Assert.That(loaded.NumLayers, Is.EqualTo(layers));
            Assert.That(loaded.GetTextureDataAsByteArray(0, 1, 5)[0], Is.EqualTo((byte)(1 * 16 + 5 + 1)));
        });
    }

    [Test]
    public void Test_TransferFunction()
    {
        using var linear = CreateRgbaTexture(VkFormat.R8G8B8A8_UNORM);
        using var srgb = CreateRgbaTexture(VkFormat.R8G8B8A8_SRGB);
        Assert.That(linear.TransferFunction, Is.EqualTo(KhrDfTransfer.LINEAR));
        Assert.That(srgb.TransferFunction, Is.EqualTo(KhrDfTransfer.SRGB));
    }

    [Test]
    public void Test_FormatInfo_From_Native()
    {
        var rgba = TextureFormatInfo.FromVkFormat(VkFormat.R8G8B8A8_UNORM);
        var bc7 = TextureFormatInfo.FromVkFormat(VkFormat.BC7_UNORM_BLOCK);
        var astc6 = TextureFormatInfo.FromVkFormat(VkFormat.ASTC_6x6_UNORM_BLOCK);

        Assert.Multiple(() =>
        {
            Assert.That((rgba.BlockWidth, rgba.BlockHeight, rgba.BlockDepth, rgba.BytesPerBlock), Is.EqualTo((1u, 1u, 1u, 4u)));
            Assert.That((bc7.BlockWidth, bc7.BlockHeight, bc7.BlockDepth, bc7.BytesPerBlock), Is.EqualTo((4u, 4u, 1u, 16u)));
            Assert.That((astc6.BlockWidth, astc6.BlockHeight, astc6.BlockDepth, astc6.BytesPerBlock), Is.EqualTo((6u, 6u, 1u, 16u)));
            Assert.That(TextureFormatInfo.TryFromVkFormat(VkFormat.UNDEFINED, out var undefined), Is.False);
            Assert.That(undefined, Is.Null);
        });
        Assert.Throws<KtxException>(() => TextureFormatInfo.FromVkFormat(VkFormat.UNDEFINED));

        using var texture = CreateRgbaTexture(VkFormat.R8G8B8A8_UNORM);
        Assert.That(texture.FormatInfo?.BytesPerBlock, Is.EqualTo(4));
        Assert.That(texture.GetTextureFormatInfo(texture.VkFormat).BytesPerBlock, Is.EqualTo(4));

        using var basis = CreateSmallRgbaTexture();
        basis.CompressBasis(new KtxBasisParams { Uastc = true });
        Assert.That(basis.VkFormat, Is.EqualTo(VkFormat.UNDEFINED));
        Assert.That(basis.FormatInfo, Is.Null, "A Basis texture that needs transcoding has no VkFormat yet.");
    }

    [Test]
    public void Test_ErrorString()
    {
        Assert.That(KtxError.GetString(KtxErrorCode.KTX_SUCCESS), Is.Not.Empty);
        Assert.That(KtxErrorCode.KTX_FILE_OPEN_FAILED.ToMessage(), Is.Not.EqualTo(KtxError.GetString(KtxErrorCode.KTX_SUCCESS)));
    }

    #endregion

    #region Properties, data format descriptor and key-value metadata

    [Test]
    public void Test_Properties_Of_Uncompressed_Texture()
    {
        using var texture = CreateRgbaTexture(VkFormat.R8G8B8A8_SRGB);
        texture.GetComponentInfo(out uint numComponents, out uint componentByteLength);
        byte[] dfd = texture.GetDfd();

        Assert.Multiple(() =>
        {
            Assert.That(texture.Depth, Is.EqualTo(1));
            Assert.That(texture.NumDimensions, Is.EqualTo(2));
            Assert.That(texture.IsCompressed, Is.False);
            Assert.That(texture.GenerateMipmaps, Is.False);
            Assert.That(texture.Primaries, Is.EqualTo(KhrDfPrimaries.BT709));
            Assert.That(texture.PremultipliedAlpha, Is.False);
            Assert.That(texture.NumComponents, Is.EqualTo(4));
            Assert.That((numComponents, componentByteLength), Is.EqualTo((4u, 1u)));
            Assert.That(dfd, Is.Not.Empty);
            Assert.That(BitConverter.ToUInt32(dfd, 0), Is.EqualTo((uint)dfd.Length), "The first word of a DFD is its total size.");
            // libktx defaults to right, down, out (the Vulkan/WebGPU/image-file convention) when there is no KTXorientation metadata.
            Assert.That(texture.Orientation, Is.EqualTo(new KtxOrientation(KtxOrientationX.RIGHT, KtxOrientationY.DOWN, KtxOrientationZ.OUT)));
        });
    }

    [Test]
    public void Test_IsCompressed_And_GenerateMipmaps()
    {
        using var texture = CreateSmallRgbaTexture();
        texture.CompressAstc(new KtxAstcParams
        {
            QualityLevel = KtxPackAstcQualityLevels.FASTEST,
            BlockDimension = KtxPackAstcBlockDimension.KTX_PACK_ASTC_BLOCK_DIMENSION_6X6,
            Mode = KtxPackAstcEncoderMode.LDR,
            ThreadCount = 2,
        });
        Assert.That(texture.IsCompressed, Is.True);

        using var withMipmaps = new Ktx2Texture(new KtxTextureCreateInfo
        {
            BaseWidth = 4,
            BaseHeight = 4,
            VkFormat = VkFormat.R8G8B8A8_UNORM,
            GenerateMipmaps = true,
        });
        Assert.That(withMipmaps.GenerateMipmaps, Is.True);
    }

    [Test]
    public void Test_KeyValue_Add_Find_Replace_Delete()
    {
        using var texture = CreateSmallRgbaTexture();
        Assert.That(texture.KVPairCount, Is.EqualTo(0));
        Assert.That(texture.FindValue("MyKey"), Is.Null);

        texture.AddKVPairString("MyKey", "first");
        texture.AddKVPair("MyBinary", [1, 2, 3, 0, 255]);
        Assert.Multiple(() =>
        {
            Assert.That(texture.KVPairCount, Is.EqualTo(2));
            Assert.That(texture.FindStringValue("MyKey"), Is.EqualTo("first"));
            Assert.That(texture.FindValue("MyKey"), Is.EqualTo("first\0"u8.ToArray()), "String values include the trailing NUL.");
            Assert.That(texture.FindValue("MyBinary"), Is.EqualTo(new byte[] { 1, 2, 3, 0, 255 }));
        });

        // KTX2 keys are unique: adding again replaces the value.
        texture.AddKVPairString("MyKey", "second");
        Assert.That(texture.KVPairCount, Is.EqualTo(2));
        Assert.That(texture.FindStringValue("MyKey"), Is.EqualTo("second"));

        var pairs = texture.GetKVPairs();
        Assert.That(pairs.Select(pair => pair.Key), Is.EquivalentTo(new[] { "MyKey", "MyBinary" }));
        Assert.That(pairs.Single(pair => pair.Key == "MyKey").ValueAsString, Is.EqualTo("second"));

        texture.DeleteKVPair("MyKey");
        texture.DeleteKVPair("DoesNotExist"); // no effect
        Assert.That(texture.KVPairCount, Is.EqualTo(1));
        Assert.That(texture.FindValue("MyKey"), Is.Null);
        Assert.That(texture.GetKVPairs().Single().Key, Is.EqualTo("MyBinary"));
    }

    [Test]
    public void Test_KeyValue_Invalid_Arguments_Throw()
    {
        using var texture = CreateSmallRgbaTexture();
        Assert.Throws<ArgumentException>(() => texture.AddKVPairString("", "value"));
        Assert.Throws<ArgumentException>(() => texture.AddKVPair("", [1]));
        Assert.Throws<ArgumentNullException>(() => texture.AddKVPairString("key", null!));
        Assert.Throws<ArgumentNullException>(() => texture.FindValue(null!));
        Assert.Throws<ArgumentNullException>(() => texture.DeleteKVPair(null!));
    }

    [Test]
    public void Test_KeyValue_Round_Trip_Through_Memory()
    {
        using var texture = CreateSmallRgbaTexture();
        texture.AddKVPairString("Author", "Ünïcode ✓");
        texture.AddKVPair("Blob", [9, 8, 7]);
        texture.AddKVPairString("KTXorientation", "ru");

        using var loaded = Ktx2Texture.FromMemory(texture.WriteToMemory());
        Assert.Multiple(() =>
        {
            Assert.That(loaded.FindStringValue("Author"), Is.EqualTo("Ünïcode ✓"));
            Assert.That(loaded.FindValue("Blob"), Is.EqualTo(new byte[] { 9, 8, 7 }));
            Assert.That(loaded.FindStringValue("KTXorientation"), Is.EqualTo("ru"));
            Assert.That(loaded.FindStringValue("KTXwriter"), Is.Not.Null.And.Not.Empty, "libktx adds KTXwriter when writing.");
            // libktx fills Orientation from KTXorientation when loading; the Z axis keeps its default (out).
            Assert.That(loaded.Orientation, Is.EqualTo(new KtxOrientation(KtxOrientationX.RIGHT, KtxOrientationY.UP, KtxOrientationZ.OUT)));
        });
    }

    [Test]
    public void Test_RawKVData_Only_With_Flag()
    {
        using var texture = CreateSmallRgbaTexture();
        texture.AddKVPairString("Key", "Value");
        byte[] bytes = texture.WriteToMemory();

        using var normal = Ktx2Texture.FromMemory(bytes);
        Assert.That(normal.GetRawKVData(), Is.Null);

        using var raw = Ktx2Texture.FromMemory(bytes,
            KtxTextureCreateFlags.TEXTURE_CREATE_LOAD_IMAGE_DATA_BIT | KtxTextureCreateFlags.TEXTURE_CREATE_RAW_KVDATA_BIT);
        byte[]? rawKv = raw.GetRawKVData();
        Assert.That(rawKv, Is.Not.Null.And.Not.Empty);
        Assert.That(System.Text.Encoding.UTF8.GetString(rawKv!), Does.Contain("Key"));
    }

    [Test]
    public void Test_Properties_Of_Loaded_File()
    {
        using var texture = new Ktx2Texture(TEST_KTX_BASIS_UASTC);
        Assert.Multiple(() =>
        {
            Assert.That(texture.NumDimensions, Is.EqualTo(2));
            Assert.That(texture.NumComponents, Is.EqualTo(4));
            Assert.That(texture.GetDfd(), Is.Not.Empty);
            Assert.That(texture.KVPairCount, Is.GreaterThanOrEqualTo(0));
        });
    }

    #endregion

    #region Level size

    private static Ktx2Texture CreateMipmapped(uint size, uint levels, uint layers = 1, bool isArray = false, uint faces = 1)
    {
        return new Ktx2Texture(new KtxTextureCreateInfo
        {
            BaseWidth = size,
            BaseHeight = size,
            VkFormat = VkFormat.R8G8B8A8_UNORM,
            NumLevels = levels,
            NumLayers = layers,
            IsArray = isArray,
            NumFaces = faces,
        });
    }

    [Test]
    public void Test_GetLevelSize_MipChain()
    {
        using var texture = CreateMipmapped(8, 4);
        Assert.Multiple(() =>
        {
            Assert.That(texture.NumLevels, Is.EqualTo(4));
            Assert.That(texture.GetLevelSize(0), Is.EqualTo(8u * 8u * 4u));
            Assert.That(texture.GetLevelSize(1), Is.EqualTo(4u * 4u * 4u));
            Assert.That(texture.GetLevelSize(2), Is.EqualTo(2u * 2u * 4u));
            Assert.That(texture.GetLevelSize(3), Is.EqualTo(1u * 1u * 4u));
            Assert.That(texture.GetLevelSize(0), Is.EqualTo(texture.GetImageSize(0)));
            // Out of range.
            Assert.That(texture.GetLevelSize(4), Is.EqualTo(0));
            Assert.That(texture.GetLevelSize(100), Is.EqualTo(0));
        });
    }

    [Test]
    public void Test_GetLevelSize_Cube_And_Array()
    {
        using var cube = CreateMipmapped(8, 2, faces: 6);
        using var array = CreateMipmapped(8, 2, layers: 3, isArray: true);
        using var cubeArray = CreateMipmapped(8, 1, layers: 2, isArray: true, faces: 6);
        Assert.Multiple(() =>
        {
            Assert.That(cube.IsCubemap, Is.True);
            Assert.That(cube.GetLevelSize(0), Is.EqualTo(6u * 8u * 8u * 4u));
            Assert.That(cube.GetLevelSize(1), Is.EqualTo(6u * 4u * 4u * 4u));
            Assert.That(cube.GetImageSize(0), Is.EqualTo(8u * 8u * 4u), "GetImageSize is one face.");

            Assert.That(array.IsArray, Is.True);
            Assert.That(array.GetLevelSize(0), Is.EqualTo(3u * 8u * 8u * 4u));
            Assert.That(array.GetLevelSize(1), Is.EqualTo(3u * 4u * 4u * 4u));

            Assert.That(cubeArray.GetLevelSize(0), Is.EqualTo(2u * 6u * 8u * 8u * 4u));
        });
    }

    [Test]
    public void Test_GetLevelSize_Follows_Transcoding()
    {
        using var texture = CreateMipmapped(8, 1);
        texture.CompressBasis(new KtxBasisParams { Uastc = true, ThreadCount = 2 });
        texture.TranscodeBasis(KtxTranscodeFormat.BC7_RGBA);
        // BC7: one 4x4 block of 16 bytes per 4x4 texels -> 4 blocks.
        Assert.That(texture.GetLevelSize(0), Is.EqualTo(4u * 16u));
    }

    [Test]
    public void Test_GetWGPUTextureFormat_Bgra_And_Packed_Rgba()
    {
        Assert.Multiple(() =>
        {
            Assert.That(KtxWebGPU.GetTextureFormat(VkFormat.B8G8R8A8_UNORM), Is.EqualTo(WGPUTextureFormat.BGRA8Unorm));
            Assert.That(KtxWebGPU.GetTextureFormat(VkFormat.B8G8R8A8_SRGB), Is.EqualTo(WGPUTextureFormat.BGRA8UnormSrgb));
            Assert.That(KtxWebGPU.GetTextureFormat(VkFormat.A8B8G8R8_UNORM_PACK32), Is.EqualTo(WGPUTextureFormat.RGBA8Unorm));
            Assert.That(KtxWebGPU.GetTextureFormat(VkFormat.A8B8G8R8_SRGB_PACK32), Is.EqualTo(WGPUTextureFormat.RGBA8UnormSrgb));
            Assert.That((uint)WGPUTextureFormat.BGRA8Unorm, Is.EqualTo(0x1B));
            Assert.That((uint)WGPUTextureFormat.BGRA8UnormSrgb, Is.EqualTo(0x1C));
        });
    }

    #endregion

    #region ASTC

    [Test]
    public void Test_CompressAstc_With_Mode_And_Threads_Then_Decode()
    {
        using var texture = CreateSmallRgbaTexture();
        uint width = texture.Width;
        uint height = texture.Height;

        texture.CompressAstc(new KtxAstcParams
        {
            QualityLevel = KtxPackAstcQualityLevels.FASTEST,
            BlockDimension = KtxPackAstcBlockDimension.KTX_PACK_ASTC_BLOCK_DIMENSION_6X6,
            Mode = KtxPackAstcEncoderMode.LDR,
            ThreadCount = 2,
        });
        Assert.That(texture.VkFormat, Is.EqualTo(VkFormat.ASTC_6x6_UNORM_BLOCK));

        texture.DecodeAstc();
        Assert.Multiple(() =>
        {
            Assert.That(texture.VkFormat, Is.EqualTo(VkFormat.R8G8B8A8_UNORM));
            Assert.That(texture.Width, Is.EqualTo(width));
            Assert.That(texture.Height, Is.EqualTo(height));
        });
    }


    [Test]
    public void Test_DecodeAstc_On_Uncompressed_Throws()
    {
        using var texture = CreateRgbaTexture(VkFormat.R8G8B8A8_UNORM);
        var ex = Assert.Throws<KtxException>(() => texture.DecodeAstc());
        Assert.That(ex!.ErrorCode, Is.EqualTo(KtxErrorCode.KTX_INVALID_OPERATION));
    }

    #endregion

    #region Graphics uploads (no GPU: argument validation only)

    [Test]
    public void Test_WebGPU_Format_Mapping()
    {
        Assert.Multiple(() =>
        {
            Assert.That(KtxWebGPU.GetTextureFormat(VkFormat.R8G8B8A8_UNORM), Is.EqualTo(WGPUTextureFormat.RGBA8Unorm));
            Assert.That(KtxWebGPU.GetTextureFormat(VkFormat.R8G8B8A8_SRGB), Is.EqualTo(WGPUTextureFormat.RGBA8UnormSrgb));
            Assert.That(KtxWebGPU.GetTextureFormat(VkFormat.BC7_UNORM_BLOCK), Is.EqualTo(WGPUTextureFormat.BC7RGBAUnorm));
            Assert.That(KtxWebGPU.GetTextureFormat(VkFormat.ASTC_6x6_SRGB_BLOCK), Is.EqualTo(WGPUTextureFormat.ASTC6x6UnormSrgb));
            Assert.That(KtxWebGPU.GetTextureFormat(VkFormat.UNDEFINED), Is.EqualTo(WGPUTextureFormat.Undefined));
        });
    }

    [Test]
    public void Test_WGPUUpload_Without_Device_Throws()
    {
        using var texture = CreateRgbaTexture(VkFormat.R8G8B8A8_UNORM);
        var ex = Assert.Throws<KtxException>(() => texture.WGPUUpload(IntPtr.Zero, IntPtr.Zero));
        Assert.That(ex!.ErrorCode, Is.EqualTo(KtxErrorCode.KTX_INVALID_VALUE));
        Assert.Throws<ArgumentNullException>(() => KtxWebGPU.Load(IntPtr.Zero));
    }

    [Test]
    public void Test_Vulkan_Invalid_Arguments()
    {
        Assert.Throws<InvalidOperationException>(() =>
            KtxVulkanDeviceInfo.Create(IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, 0, new KtxVulkanFunctions()));
        Assert.Throws<ArgumentNullException>(() =>
            KtxVulkanDeviceInfo.Create(IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, 0, IntPtr.Zero));

        using var texture = CreateRgbaTexture(VkFormat.R8G8B8A8_UNORM);
        Assert.Throws<ArgumentNullException>(() => texture.VkUpload(null!));
    }

    [Test]
    public void Test_OpenGL_Load_Null_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => KtxOpenGL.Load(IntPtr.Zero));
    }

    #endregion

    /// <summary>
    /// Creates a small 8x8 RGBA8 gradient texture (fast to compress in tests).
    /// </summary>
    private static Ktx2Texture CreateSmallRgbaTexture()
    {
        const int size = 8;
        var bytes = new byte[size * size * 4];
        for (int i = 0; i < size * size; i++)
        {
            bytes[i * 4 + 0] = (byte)(i * 4);
            bytes[i * 4 + 1] = (byte)(255 - i * 4);
            bytes[i * 4 + 2] = (byte)(i % size * 32);
            bytes[i * 4 + 3] = 255;
        }

        var texture = new Ktx2Texture(new KtxTextureCreateInfo
        {
            BaseWidth = size,
            BaseHeight = size,
            VkFormat = VkFormat.R8G8B8A8_UNORM,
        });
        texture.SetImageFromMemory(0, 0, 0, bytes, (uint)bytes.Length);
        return texture;
    }

    /// <summary>
    /// Creates an uncompressed 4-channel texture from <see cref="Constants.TEST_PNG"/> without swizzling.
    /// </summary>
    private static Ktx2Texture CreateRgbaTexture(VkFormat format)
    {
        var image = new StbImageLoader().Load(TEST_PNG, 4);
        var texture = new Ktx2Texture(new KtxTextureCreateInfo
        {
            BaseWidth = (uint)image.Width,
            BaseHeight = (uint)image.Height,
            VkFormat = format,
        });
        texture.SetImageFromMemory(0, 0, 0, image.Bytes, (uint)image.Bytes.Length);
        return texture;
    }
}
