using Silk.NET.Vulkan;

namespace Lattice.RenderServer_VkImpl.Resources;

internal struct VkSwapChainSupportDetails
{
    public SurfaceCapabilitiesKHR Capabilities;
    public SurfaceFormatKHR[] Formats;
    public PresentModeKHR[] PresentModes;
}
