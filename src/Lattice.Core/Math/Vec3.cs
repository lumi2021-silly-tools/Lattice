namespace Lattice.Core.Math;

public readonly record struct Vec3(float x, float y, float z)
{
    public Vec3() : this(0, 0, 0) { }
}
