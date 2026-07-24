using Silk.NET.Vulkan;
using ImageHandle = Silk.NET.Vulkan.Image;

namespace Lattice.RenderServer_VkImpl.Resources;

internal unsafe class VkImage : IDisposable
{
    public ImageHandle Handle { get; private set; }
    public DeviceMemory Memory { get; private set; }

    public uint Width { get; }
    public uint Height { get; }
    public Format Format { get; }

    private readonly VkDevice _device;
    private readonly ulong _allocatedSizeBytes;
    private bool _disposed;

    public VkImage(
        VkDevice device,
        uint width, 
        uint height, 
        Format format, 
        ImageTiling tiling,
        ImageUsageFlags usage,
        MemoryPropertyFlags properties
    )
    {
        _device = device;
        Width = width;
        Height = height;
        Format = format;

        ImageHandle _handle;
        DeviceMemory _memory;
        
        Vulkan.CreateImage(
            device,
            width, height,
            format, tiling,
            usage, properties,
            out _handle,
            out _memory,
            out _allocatedSizeBytes
        );
        
        Handle = _handle;
        Memory = _memory;
        
        GC.AddMemoryPressure((long)_allocatedSizeBytes);
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    
    ~VkImage() => Dispose(false);

    protected virtual void Dispose(bool disposing)
    {
        if (_disposed) return;
        
        if (Handle.Handle != 0) Vulkan.DeletionQueue.Push(() => Vulkan.DestroyImage(_device, Handle, Memory));
        GC.RemoveMemoryPressure((long)_allocatedSizeBytes);

        Handle = default;
        Memory = default;

        _disposed = true;
    }
}