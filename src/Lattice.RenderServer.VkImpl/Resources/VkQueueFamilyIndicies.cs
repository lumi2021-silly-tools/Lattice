namespace Lattice.RenderServer_VkImpl.Resources;

internal struct VkQueueFamilyIndices
{
    public uint? GraphicsFamily { get; set; }
    public uint? PresentFamily { get; set; }

    public bool IsComplete() => GraphicsFamily.HasValue && PresentFamily.HasValue;
}
