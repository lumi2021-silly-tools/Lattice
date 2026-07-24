namespace Lattice.Core;

public static class ResourceAllocator
{
    private static ulong _resourceCounter = 0;
    private static ulong _nodeCounter = 0;
    
    public static ResourceId AllocateResource() => new(++_resourceCounter);
    public static NodeId AllocateNode() => new(++_nodeCounter);
}

public readonly record struct ResourceId(ulong Value);
public readonly record struct NodeId(ulong Value);
