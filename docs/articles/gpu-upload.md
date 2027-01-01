# GPU upload

The native library links no graphics API. For each API you first give it that API's function-loading entry point once, then
upload textures. Uploads do not transcode: call `TranscodeBasis` first when `NeedsTranscoding` is true.

## OpenGL

Requires a current OpenGL context.

```csharp
KtxOpenGL.Load(name => GLFW.GetProcAddress(name));   // any Func<string, IntPtr> proc-address loader

texture.GLUpload(out uint glTexture, out uint glTarget);
GL.BindTexture((TextureTarget)glTarget, glTexture);
```

`GLUpload(uint existingTexture, out uint glTarget)` uploads into a GL texture object you created. Cube maps are supported.
See <xref:RisKtx2.KtxOpenGL> and <xref:RisKtx2.Ktx2Texture.GLUpload*>. The OpenTK and Silk.NET OpenGL examples show it in a viewer.

## Vulkan

```csharp
using RisKtx2.Vulkan;

using var deviceInfo = KtxVulkanDeviceInfo.Create(
    instance, physicalDevice, device, queue, commandPool, vkGetInstanceProcAddr);

KtxVulkanTexture vkTexture = texture.VkUpload(deviceInfo);   // image is in SHADER_READ_ONLY_OPTIMAL
// Create the image view from vkTexture.ViewType, ImageFormat, LevelCount and LayerCount.

// when done:
vkTexture.Destruct(device);
```

`vkGetInstanceProcAddr` is used to resolve every other Vulkan function. The handles (`instance`, `device`, ...) are your API's
raw handles as `IntPtr`; `commandPool` is the 64-bit handle. Vulkan types live in the `RisKtx2.Vulkan` namespace.
There is a second `VkUpload` overload for choosing tiling and usage. See <xref:RisKtx2.Vulkan.KtxVulkanDeviceInfo>.

## WebGPU

```csharp
KtxWebGPU.Load(NativeLibrary.GetExport(NativeLibrary.Load("wgpu_native"), "wgpuGetProcAddress"));

IntPtr wgpuTexture = texture.WGPUUpload(device, queue);   // release with wgpuTextureRelease
WGPUTextureFormat format = KtxWebGPU.GetTextureFormat(texture.VkFormat);
```

`WGPUUpload` supports 1D, 2D, 2D arrays, 3D, cube maps and cube arrays (WebGPU has no 1D arrays, 1D mipmaps or compressed
1D textures, so those are rejected with `KTX_UNSUPPORTED_TEXTURE_TYPE`). The format mapping is also available on its own as
`KtxWebGPU.GetTextureFormat` (covering R8/RG8 UNORM/SNORM/UINT/SINT, RGBA8/BGRA8 UNORM/SRGB, BC1–BC7, ETC2/EAC and ASTC LDR).

> The native WebGPU functions use the current [webgpu-headers](https://github.com/webgpu-native/webgpu-headers) `webgpu.h`
> (wgpu-native or Dawn built against it). Its enum values differ from older headers such as the one in Silk.NET.WebGPU 2.x, so
> convert <xref:RisKtx2.WGPUTextureFormat> values by name, not by number.
