using Lattice.RenderServer_VkImpl.Resources;
using Silk.NET.Vulkan;
using Buffer = Silk.NET.Vulkan.Buffer;

namespace Lattice.RenderServer_VkImpl;

internal static unsafe partial class Vulkan
{
    private static uint FindMemoryType(VkDevice device, uint typeFilter, MemoryPropertyFlags properties)
    {
        Vk.GetPhysicalDeviceMemoryProperties(device.Physical, out var memProperties);
        for (uint i = 0; i < memProperties.MemoryTypeCount; i++)
        {
            if ((typeFilter & (1 << (int)i)) != 0 &&
                (memProperties.MemoryTypes[(int)i].PropertyFlags & properties) == properties) return i;
        }
        throw new Exception("Failed to find suitable memory type!");
    }

    internal static void CreateBuffer(
        VkDevice device,
        ulong size,
        BufferUsageFlags usage,
        MemoryPropertyFlags properties,
        out Buffer buffer,
        out DeviceMemory bufferMemory
    )
    {
        BufferCreateInfo bufferInfo = new()
        {
            SType       = StructureType.BufferCreateInfo,
            Size        = size,
            Usage       = usage,
            SharingMode = SharingMode.Exclusive
        };

        if (Vk.CreateBuffer(device.Logical, in bufferInfo, null, out buffer) != Result.Success)
            throw new Exception("Failed to create buffer");

        Vk.GetBufferMemoryRequirements(device.Logical, buffer, out var memRequirements);

        MemoryAllocateInfo allocInfo = new()
        {
            SType           = StructureType.MemoryAllocateInfo,
            AllocationSize  = memRequirements.Size,
            MemoryTypeIndex = FindMemoryType(device, memRequirements.MemoryTypeBits, properties)
        };

        if (Vk.AllocateMemory(device.Logical, in allocInfo, null, out bufferMemory) != Result.Success)
            throw new Exception("Failed to allocate buffer memory");

        Vk.BindBufferMemory(device.Logical, buffer, bufferMemory, 0);
    }
    internal static void DestroyBuffer(
        VkDevice device,
         Buffer buffer,
        DeviceMemory bufferMemory
    )
    {
        Vk.DestroyBuffer(device.Logical, buffer, null);
        Vk.FreeMemory(device.Logical, bufferMemory, null);
    }
    
    internal static void CreateImage(
        VkDevice device,
        uint width, uint height, 
        Format format, ImageTiling tiling,
        ImageUsageFlags usage,
        MemoryPropertyFlags properties,
        out Image image,
        out DeviceMemory imageMemory,
        out ulong bufferSize
    ) 
    {
        ImageCreateInfo imageInfo = new()
        {
            SType = StructureType.ImageCreateInfo,
            ImageType = ImageType.Type2D,
            Extent = new Extent3D { Width = width, Height = height, Depth = 1 },
            MipLevels = 1,
            ArrayLayers = 1,
            Format = format,
            Tiling = tiling,
            InitialLayout = ImageLayout.Undefined,
            Usage = usage,
            Samples = SampleCountFlags.Count1Bit,
            SharingMode = SharingMode.Exclusive
        };

        if (Vk.CreateImage(device.Logical, in imageInfo, null, out image) != Result.Success)
            throw new Exception("failed to create depth image!");

        Vk.GetImageMemoryRequirements(device.Logical, image, out var memRequirements);
        bufferSize = memRequirements.Size;

        MemoryAllocateInfo allocInfo = new()
        {
            SType = StructureType.MemoryAllocateInfo,
            AllocationSize = memRequirements.Size,
            MemoryTypeIndex = FindMemoryType(device, memRequirements.MemoryTypeBits, properties)
        };

        if (Vk.AllocateMemory(device.Logical, in allocInfo, null, out imageMemory) != Result.Success)
            throw new Exception("Failed to allocate depth image memory!");

        Vk.BindImageMemory(device.Logical, image, imageMemory, 0);
    }
    internal static void DestroyImage(
        VkDevice device,
        Image image,
        DeviceMemory bufferMemory
    )
    {
        Vk.DestroyImage(device.Logical, image, null);
        Vk.FreeMemory(device.Logical, bufferMemory, null);
    }
    
    internal static ImageView CreateImageView(
        VkDevice device,
        Image image,
        Format format,
        ImageAspectFlags aspectFlags
    )
    {
        ImageViewCreateInfo viewInfo = new()
        {
            SType = StructureType.ImageViewCreateInfo,
            Image = image,
            ViewType = ImageViewType.Type2D,
            Format = format,
            SubresourceRange = new ImageSubresourceRange
            {
                AspectMask = aspectFlags,
                BaseMipLevel = 0,
                LevelCount = 1,
                BaseArrayLayer = 0,
                LayerCount = 1
            }
        };

        if (Vk.CreateImageView(device.Logical, in viewInfo, null, out var imageView) != Result.Success)
            throw new Exception("Failed to create image view!");

        return imageView;
    }
    internal static void DestroyImageView(VkDevice device, ImageView imageView)
    {
        Vk.DestroyImageView(device.Logical, imageView, null);
    }
    
    internal static Framebuffer CreateFramebuffer(VkDevice device, RenderPass renderPass, ReadOnlySpan<ImageView> attachments, Extent2D extent)
    {
        fixed (ImageView* attachmentsPtr = attachments)
        {
            FramebufferCreateInfo framebufferInfo = new()
            {
                SType           = StructureType.FramebufferCreateInfo,
                RenderPass      = renderPass,
                AttachmentCount = (uint)attachments.Length,
                PAttachments    = attachmentsPtr,
                Width           = extent.Width,
                Height          = extent.Height,
                Layers          = 1,
            };

            if (Vk.CreateFramebuffer(device.Logical, in framebufferInfo, null, out var framebuffer) != Result.Success)
                throw new Exception("Failed to create framebuffer!");

            return framebuffer;
        }
    }
    internal static void DestroyFramebuffer(VkDevice device, Framebuffer framebuffer)
    {
        Vk.DestroyFramebuffer(device.Logical, framebuffer, null);
    }
}
