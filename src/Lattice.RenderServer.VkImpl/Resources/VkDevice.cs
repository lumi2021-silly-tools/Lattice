using Silk.NET.Vulkan;

namespace Lattice.RenderServer_VkImpl.Resources;

public readonly record struct VkDevice(
    Device Logical,
    PhysicalDevice Physical,
    Queue GraphicsQueue,
    Queue presentationQueue
)
{
    public void WaitIdle() => Vulkan.Vk.DeviceWaitIdle(Logical);
};
