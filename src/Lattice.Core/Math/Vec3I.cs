namespace Lattice.Core.Math;

public readonly record struct Vec3I(int x, int y, int z)
{
    public Vec3I() : this(0, 0, 0) { }
}
