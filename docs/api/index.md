# API reference

Reference documentation for the public API of the `RisKtx2` package, generated from the XML documentation comments.

Start with these types:

| Type | Purpose |
| --- | --- |
| <xref:RisKtx2.Ktx2Texture> | Loads, creates, transcodes, compresses, writes and uploads a KTX2 texture. Implements <xref:RisKtx2.IKtx2Texture>. |
| <xref:RisKtx2.KtxTextureCreateInfo> | Describes a new texture: size, format, levels, layers, faces. |
| <xref:RisKtx2.KtxBasisParams>, <xref:RisKtx2.KtxAstcParams> | Parameters for Basis Universal and ASTC compression. |
| <xref:RisKtx2.KtxTranscodeFormat> | GPU formats a Basis Universal texture can be transcoded to. |
| <xref:RisKtx2.TextureFormatInfo> | Block layout of a texture format. |
| <xref:RisKtx2.KtxOpenGL>, <xref:RisKtx2.KtxWebGPU>, <xref:RisKtx2.Vulkan.KtxVulkanDeviceInfo> | Set-up for uploading to OpenGL, WebGPU and Vulkan. |
| <xref:RisKtx2.Native.NativeResolver> | Controls where the native `ris_ktx2` library is loaded from. |
| <xref:RisKtx2.KtxException> | Thrown when a native call fails; carries the <xref:RisKtx2.KtxErrorCode>. |

Vulkan types are in the `RisKtx2.Vulkan` namespace and `NativeResolver` is in `RisKtx2.Native`; everything else, including the OpenGL and WebGPU helpers, is in `RisKtx2`.
