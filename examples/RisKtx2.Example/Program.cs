// RisKtx2 console example: inspect a .ktx2 file, load it from memory, transcode it,
// build a texture from a PNG and compress it (ASTC and Basis UASTC + Zstd), and build a small cube map, in memory.
//
// Usage:
//   dotnet run --project examples/RisKtx2.Example -- [file.ktx2] [--out <dir>]
//
// The native ris_ktx2 library is found in runtimes/<rid>/native/ (scripts/fetch-native.*) or through
// RIS_KTX2_NATIVE_PATH, e.g. a local ris-ktx2-cpp CMake build directory.

using RisKtx2;

string inputPath = Path.Combine(AppContext.BaseDirectory, "Data", "test_basis_uastc.ktx2");
string pngPath = Path.Combine(AppContext.BaseDirectory, "Data", "test.png");
string? outputDir = null;

for (int i = 0; i < args.Length; i++)
{
    if (args[i] == "--out" && i + 1 < args.Length)
    {
        outputDir = args[++i];
    }
    else if (args[i] is "-h" or "--help")
    {
        Console.WriteLine("Usage: RisKtx2.Example [file.ktx2] [--out <dir>]");
        return 0;
    }
    else
    {
        inputPath = args[i];
    }
}

try
{
    InspectFile(inputPath);
    CompressDemo(pngPath, outputDir);
    CubeDemo();
    return 0;
}
catch (DllNotFoundException ex)
{
    Console.Error.WriteLine(ex.Message);
    return 2;
}
catch (Exception ex) when (ex is KtxException or FileNotFoundException)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    return 1;
}

static void InspectFile(string path)
{
    Section($"Inspect {Path.GetFileName(path)}");

    using var texture = new Ktx2Texture(path);
    PrintInfo(texture, new FileInfo(path).Length);

    // The same file, loaded from bytes in memory.
    using var fromMemory = Ktx2Texture.FromMemory(File.ReadAllBytes(path));
    Console.WriteLine($"Loaded from memory     : {fromMemory.Width}x{fromMemory.Height}, {fromMemory.NumLevels} level(s) " +
                      $"({(fromMemory.DataSize == texture.DataSize ? "matches the file" : "DIFFERS from the file")})");

    if (texture.NeedsTranscoding)
    {
        Section("Transcode to RGBA32");
        texture.TranscodeBasis(KtxTranscodeFormat.RGBA32);
        PrintInfo(texture, fileSize: null);
    }

    for (uint level = 0; level < texture.NumLevels; level++)
    {
        Console.WriteLine($"  level {level}: {texture.GetImageSize(level),10:N0} bytes, row pitch {texture.GetRowPitch(level)}");
    }
}

static void CompressDemo(string pngPath, string? outputDir)
{
    Section($"Compress {Path.GetFileName(pngPath)}");

    var image = new StbImageLoader().Load(pngPath, 4);
    Console.WriteLine($"Source image           : {image.Width}x{image.Height}, {image.Bytes.Length:N0} bytes RGBA8");

    // ASTC 6x6, LDR, multithreaded.
    using (var astc = CreateRgba(image))
    {
        astc.CompressAstc(new KtxAstcParams
        {
            QualityLevel = KtxPackAstcQualityLevels.MEDIUM,
            BlockDimension = KtxPackAstcBlockDimension.KTX_PACK_ASTC_BLOCK_DIMENSION_6X6,
            Mode = KtxPackAstcEncoderMode.LDR,
            ThreadCount = (uint)Environment.ProcessorCount,
        });
        byte[] bytes = astc.WriteToMemory();
        Console.WriteLine($"ASTC 6x6               : {astc.VkFormat}, {FormatInfoText(astc.FormatInfo)}, " +
                          $"WebGPU {KtxWebGPU.GetTextureFormat(astc.VkFormat)}, {bytes.Length:N0} bytes as .ktx2");
        Save(outputDir, "test_astc_6x6.ktx2", bytes);

        astc.DecodeAstc();
        Console.WriteLine($"ASTC decoded back      : {astc.VkFormat}, {astc.DataSize:N0} bytes of image data");
    }

    // Basis Universal UASTC, then Zstd supercompression.
    using (var basis = CreateRgba(image))
    {
        basis.CompressBasis(new KtxBasisParams { Uastc = true, ThreadCount = (uint)Environment.ProcessorCount });
        basis.DeflateZstd(10);
        byte[] bytes = basis.WriteToMemory();
        Console.WriteLine($"Basis UASTC + Zstd     : {basis.ColorModel}, {basis.SupercompressionScheme}, {bytes.Length:N0} bytes as .ktx2");
        Save(outputDir, "test_uastc_zstd.ktx2", bytes);

        // Round trip through memory and transcode for a GPU.
        using var reloaded = new Ktx2Texture(bytes);
        reloaded.TranscodeBasis(KtxTranscodeFormat.BC7_RGBA);
        Console.WriteLine($"Reloaded + transcoded  : {reloaded.VkFormat}, {FormatInfoText(reloaded.FormatInfo)}, " +
                          $"WebGPU {KtxWebGPU.GetTextureFormat(reloaded.VkFormat)}");
    }
}

static void CubeDemo()
{
    Section("Build a 4x4 cube map in memory");

    const uint size = 4;
    using var cube = new Ktx2Texture(new KtxTextureCreateInfo
    {
        BaseWidth = size,
        BaseHeight = size,
        VkFormat = VkFormat.R8G8B8A8_UNORM,
        NumFaces = 6,
    });

    // Face order is +X, -X, +Y, -Y, +Z, -Z.
    for (uint face = 0; face < 6; face++)
    {
        var pixels = new byte[size * size * 4];
        Array.Fill(pixels, (byte)(face + 1));
        cube.SetImageFromMemory(0, 0, face, pixels, (uint)pixels.Length);
    }

    // Key-value metadata is written with the texture; libktx adds KTXwriter itself.
    cube.AddKVPairString("Description", "Six flat-colored faces");

    byte[] bytes = cube.WriteToMemory();
    using var loaded = Ktx2Texture.FromMemory(bytes);
    Console.WriteLine($"Cube map               : {loaded.Width}x{loaded.Height}, {loaded.NumFaces} faces, " +
                      $"cubemap={loaded.IsCubemap}, {bytes.Length:N0} bytes as .ktx2");
    Console.WriteLine($"Metadata               : Description = {loaded.FindStringValue("Description")}, " +
                      $"{loaded.KVPairCount} pairs in total");
}

static Ktx2Texture CreateRgba(StbImage image)
{
    var texture = new Ktx2Texture(new KtxTextureCreateInfo
    {
        BaseWidth = (uint)image.Width,
        BaseHeight = (uint)image.Height,
        VkFormat = VkFormat.R8G8B8A8_SRGB,
    });
    texture.SetImageFromMemory(0, 0, 0, image.Bytes, (uint)image.Bytes.Length);
    return texture;
}

static void PrintInfo(Ktx2Texture texture, long? fileSize)
{
    if (fileSize is not null)
    {
        Console.WriteLine($"File size              : {fileSize:N0} bytes");
    }

    Console.WriteLine($"Dimensions             : {texture.Width}x{texture.Height}");
    Console.WriteLine($"Mip levels             : {texture.NumLevels}");
    Console.WriteLine($"Array layers           : {texture.NumLayers} (array: {texture.IsArray})");
    Console.WriteLine($"Faces                  : {texture.NumFaces} (cubemap: {texture.IsCubemap})");
    Console.WriteLine($"VkFormat               : {texture.VkFormat}");
    Console.WriteLine($"Format info            : {FormatInfoText(texture.FormatInfo)}");
    Console.WriteLine($"Color model            : {texture.ColorModel}");
    Console.WriteLine($"Transfer function      : {texture.TransferFunction}");
    Console.WriteLine($"Primaries              : {texture.Primaries} (premultiplied alpha: {texture.PremultipliedAlpha})");
    texture.GetComponentInfo(out uint numComponents, out uint componentByteLength);
    Console.WriteLine($"Components             : {numComponents} x {componentByteLength} byte(s), {texture.NumDimensions}D, depth {texture.Depth}, " +
                      $"compressed: {texture.IsCompressed}, generate mipmaps: {texture.GenerateMipmaps}");
    Console.WriteLine($"Orientation            : {texture.Orientation.X}, {texture.Orientation.Y}, {texture.Orientation.Z}");
    Console.WriteLine($"DFD size               : {texture.GetDfd().Length} bytes");
    Console.WriteLine($"Key-value pairs        : {texture.KVPairCount}");
    foreach (KtxKeyValuePair pair in texture.GetKVPairs())
    {
        Console.WriteLine($"  {pair.Key} = {pair.ValueAsString}");
    }
    Console.WriteLine($"Supercompression       : {texture.SupercompressionScheme}");
    Console.WriteLine($"Needs transcoding      : {texture.NeedsTranscoding}");
    Console.WriteLine($"Image data size        : {texture.DataSize:N0} bytes");
}

static string FormatInfoText(TextureFormatInfo? info) =>
    info is null ? "n/a (no VkFormat until transcoded)" : $"{info}, {info.PixelSize:0.##} bytes/texel";

static void Save(string? outputDir, string fileName, byte[] bytes)
{
    if (outputDir is null)
    {
        return;
    }

    Directory.CreateDirectory(outputDir);
    string path = Path.Combine(outputDir, fileName);
    File.WriteAllBytes(path, bytes);
    Console.WriteLine($"  written to {path}");
}

static void Section(string title)
{
    Console.WriteLine();
    Console.WriteLine($"== {title} ==");
}
