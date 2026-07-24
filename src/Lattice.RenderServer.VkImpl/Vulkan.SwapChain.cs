using Lattice.RenderServer_VkImpl.Resources;
using Silk.NET.Vulkan;
using Silk.NET.Vulkan.Extensions.KHR;

namespace Lattice.RenderServer_VkImpl;

internal static unsafe partial class Vulkan
{
    internal static VkSwapChainSupportDetails QuerySwapChainSupport(VkDevice device, VkSurface surface) => QuerySwapChainSupport(device.Physical, surface);
    private static VkSwapChainSupportDetails QuerySwapChainSupport(PhysicalDevice device, VkSurface surface)
    {
        var details = new VkSwapChainSupportDetails();

        surface.KhrSurface.GetPhysicalDeviceSurfaceCapabilities(device, surface.Handle, out details.Capabilities);

        uint formatCount = 0;
        surface.KhrSurface.GetPhysicalDeviceSurfaceFormats(device, surface.Handle, ref formatCount, null);

        if (formatCount != 0)
        {
            details.Formats = new SurfaceFormatKHR[formatCount];
            fixed (SurfaceFormatKHR* formatsPtr = details.Formats)
            {
                surface.KhrSurface.GetPhysicalDeviceSurfaceFormats(device, surface.Handle, ref formatCount, formatsPtr);
            }
        }
        else
        {
            details.Formats = [];
        }

        uint presentModeCount = 0;
        surface.KhrSurface.GetPhysicalDeviceSurfacePresentModes(device, surface.Handle, ref presentModeCount, null);

        if (presentModeCount != 0)
        {
            details.PresentModes = new PresentModeKHR[presentModeCount];
            fixed (PresentModeKHR* formatsPtr = details.PresentModes)
            {
                surface.KhrSurface.GetPhysicalDeviceSurfacePresentModes(device, surface.Handle, ref presentModeCount, formatsPtr);
            }
        }
        else
        {
            details.PresentModes = [];
        }

        return details;
    }

    internal static VkQueueFamilyIndices FindQueueFamilies(VkDevice device, VkSurface surface) => FindQueueFamilies(device.Physical, surface);
    private static VkQueueFamilyIndices FindQueueFamilies(PhysicalDevice device, VkSurface surface)
    {
        var indices = new VkQueueFamilyIndices();

        uint queueFamilityCount = 0;
        Vk.GetPhysicalDeviceQueueFamilyProperties(device, ref queueFamilityCount, null);

        var queueFamilies = new QueueFamilyProperties[queueFamilityCount];
        fixed (QueueFamilyProperties* queueFamiliesPtr = queueFamilies)
        {
            Vk.GetPhysicalDeviceQueueFamilyProperties(device, ref queueFamilityCount, queueFamiliesPtr);
        }


        uint i = 0;
        foreach (var queueFamily in queueFamilies)
        {
            if (queueFamily.QueueFlags.HasFlag(QueueFlags.GraphicsBit)) indices.GraphicsFamily = i;

            surface.KhrSurface.GetPhysicalDeviceSurfaceSupport(device, i, surface.Handle, out var presentSupport);

            if (presentSupport) indices.PresentFamily = i;
            if (indices.IsComplete()) break;
            i++;
        }

        return indices;
    }
}
