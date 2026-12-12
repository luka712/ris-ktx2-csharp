namespace RisKtx2.Vulkan;

/// <summary>
/// Vulkan image tiling (<c>VkImageTiling</c>).
/// </summary>
public enum VkImageTiling : int
{
    /// <summary>VK_IMAGE_TILING_OPTIMAL.</summary>
    OPTIMAL = 0,

    /// <summary>VK_IMAGE_TILING_LINEAR.</summary>
    LINEAR = 1,
}

/// <summary>
/// Vulkan image layout (<c>VkImageLayout</c>), core 1.0 values.
/// </summary>
public enum VkImageLayout : int
{
    /// <summary>VK_IMAGE_LAYOUT_UNDEFINED.</summary>
    UNDEFINED = 0,

    /// <summary>VK_IMAGE_LAYOUT_GENERAL.</summary>
    GENERAL = 1,

    /// <summary>VK_IMAGE_LAYOUT_COLOR_ATTACHMENT_OPTIMAL.</summary>
    COLOR_ATTACHMENT_OPTIMAL = 2,

    /// <summary>VK_IMAGE_LAYOUT_DEPTH_STENCIL_ATTACHMENT_OPTIMAL.</summary>
    DEPTH_STENCIL_ATTACHMENT_OPTIMAL = 3,

    /// <summary>VK_IMAGE_LAYOUT_DEPTH_STENCIL_READ_ONLY_OPTIMAL.</summary>
    DEPTH_STENCIL_READ_ONLY_OPTIMAL = 4,

    /// <summary>VK_IMAGE_LAYOUT_SHADER_READ_ONLY_OPTIMAL.</summary>
    SHADER_READ_ONLY_OPTIMAL = 5,

    /// <summary>VK_IMAGE_LAYOUT_TRANSFER_SRC_OPTIMAL.</summary>
    TRANSFER_SRC_OPTIMAL = 6,

    /// <summary>VK_IMAGE_LAYOUT_TRANSFER_DST_OPTIMAL.</summary>
    TRANSFER_DST_OPTIMAL = 7,

    /// <summary>VK_IMAGE_LAYOUT_PREINITIALIZED.</summary>
    PREINITIALIZED = 8,
}

/// <summary>
/// Vulkan image usage flags (<c>VkImageUsageFlags</c>).
/// </summary>
[Flags]
public enum VkImageUsageFlags : uint
{
    /// <summary>No usage.</summary>
    NONE = 0,

    /// <summary>VK_IMAGE_USAGE_TRANSFER_SRC_BIT.</summary>
    TRANSFER_SRC = 0x00000001,

    /// <summary>VK_IMAGE_USAGE_TRANSFER_DST_BIT.</summary>
    TRANSFER_DST = 0x00000002,

    /// <summary>VK_IMAGE_USAGE_SAMPLED_BIT.</summary>
    SAMPLED = 0x00000004,

    /// <summary>VK_IMAGE_USAGE_STORAGE_BIT.</summary>
    STORAGE = 0x00000008,

    /// <summary>VK_IMAGE_USAGE_COLOR_ATTACHMENT_BIT.</summary>
    COLOR_ATTACHMENT = 0x00000010,

    /// <summary>VK_IMAGE_USAGE_DEPTH_STENCIL_ATTACHMENT_BIT.</summary>
    DEPTH_STENCIL_ATTACHMENT = 0x00000020,

    /// <summary>VK_IMAGE_USAGE_TRANSIENT_ATTACHMENT_BIT.</summary>
    TRANSIENT_ATTACHMENT = 0x00000040,

    /// <summary>VK_IMAGE_USAGE_INPUT_ATTACHMENT_BIT.</summary>
    INPUT_ATTACHMENT = 0x00000080,
}

/// <summary>
/// Vulkan image view type (<c>VkImageViewType</c>).
/// </summary>
public enum VkImageViewType : int
{
    /// <summary>VK_IMAGE_VIEW_TYPE_1D.</summary>
    TYPE_1D = 0,

    /// <summary>VK_IMAGE_VIEW_TYPE_2D.</summary>
    TYPE_2D = 1,

    /// <summary>VK_IMAGE_VIEW_TYPE_3D.</summary>
    TYPE_3D = 2,

    /// <summary>VK_IMAGE_VIEW_TYPE_CUBE.</summary>
    CUBE = 3,

    /// <summary>VK_IMAGE_VIEW_TYPE_1D_ARRAY.</summary>
    TYPE_1D_ARRAY = 4,

    /// <summary>VK_IMAGE_VIEW_TYPE_2D_ARRAY.</summary>
    TYPE_2D_ARRAY = 5,

    /// <summary>VK_IMAGE_VIEW_TYPE_CUBE_ARRAY.</summary>
    CUBE_ARRAY = 6,
}
