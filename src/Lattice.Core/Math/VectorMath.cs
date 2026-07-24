namespace Lattice.Core.Math;

public static class VectorMath
{
    extension(Vec3 vec)
    {
        public Vec3 RotateBy(float pitch, float yal) => Trigonometry.RotateVector(vec, pitch, yal);
        public Vec3 MultiplyScalar(float value) => new(vec.x * value, vec.y * value, vec.z * value);
        public Vec3 MultiplyScalar(double value) => new((float)(vec.x * value), (float)(vec.y * value), (float)(vec.z * value));
    }
    extension(Vec2 vec)
    {
        public Vec2 MultiplyScalar(float value) => new(vec.x * value, vec.y * value);
        public Vec2 MultiplyScalar(double value) => new((float)(vec.x * value), (float)(vec.y * value));
    }
}
