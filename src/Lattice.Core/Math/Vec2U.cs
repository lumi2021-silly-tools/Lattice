namespace Lattice.Core.Math;

public readonly record struct Vec2U(uint x, uint y)
{
    public Vec2U() : this(0, 0) { }
}
