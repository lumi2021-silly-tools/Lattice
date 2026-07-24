using System;
using Silk.NET.Vulkan;
using VkBufferHandle = Silk.NET.Vulkan.Buffer; 

namespace Lattice.RenderServer_VkImpl.Resources;

internal unsafe class VkBuffer : IDisposable
{
    public VkBufferHandle Handle { get; private set; }
    public DeviceMemory Memory { get; private set; }

    private readonly VkDevice _device;
    private readonly ulong _size;
    private bool _disposed;
    
    public VkBuffer(VkDevice device, ulong size, BufferUsageFlags usage, MemoryPropertyFlags properties)
    {
        _device = device;
        _size = size;
        
        Vulkan.CreateBuffer(
            _device,
            _size,
            usage,
            properties,
            out var buffer,
            out var memory
        );
        
        Handle = buffer;
        Memory = memory;
        
        GC.AddMemoryPressure((long)_size);
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    ~VkBuffer() => Dispose(false);

    protected virtual void Dispose(bool disposing)
    {
        if (_disposed) return;
        
        if (Handle.Handle != 0) Vulkan.DeletionQueue.Push(() => Vulkan.DestroyBuffer(_device, Handle, Memory));
        GC.RemoveMemoryPressure((long)_size);
        
        Handle = default;
        Memory = default;

        _disposed = true;
    }
}