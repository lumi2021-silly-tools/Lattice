namespace Lattice.Core.Math;

public readonly record struct Vec3U(uint x, uint y, uint z)
{
    public Vec3U() : this(0, 0, 0) { }
}
