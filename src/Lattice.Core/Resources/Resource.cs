namespace Lattice.Core.Resources;

public abstract class Resource
{
    public ResourceId Rid { get; init; } = ResourceAllocator.AllocateResource();
    public override string ToString() => $"{GetType().Name}@{Rid.Value}";
}
