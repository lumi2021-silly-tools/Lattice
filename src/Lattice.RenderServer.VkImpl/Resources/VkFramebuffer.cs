using System;
using Silk.NET.Vulkan;
using VkFrameBufferHandle = Silk.NET.Vulkan.Framebuffer; 

namespace Lattice.RenderServer_VkImpl.Resources;

internal unsafe class VkFramebuffer : IDisposable
{
    public readonly VkFrameBufferHandle Handle;
    public readonly DeviceMemory Memory;

    private readonly VkDevice _device;
    private readonly ulong _size;
    private bool _disposed;
    
    public VkFramebuffer(
        VkDevice device,
        RenderPass renderPass,
        ReadOnlySpan<ImageView> attachments,
        Extent2D extent
    )
    {
        _device = device;
        Handle = Vulkan.CreateFramebuffer(_device, renderPass, attachments, extent);
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    ~VkFramebuffer() => Dispose(false);

    protected virtual void Dispose(bool disposing)
    {
        if (_disposed) return;
        if (Handle.Handle != 0) Vulkan.DeletionQueue.Push(() => Vulkan.DestroyFramebuffer(_device, Handle));
        _disposed = true;
    }
}
