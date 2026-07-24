using System.Runtime.CompilerServices;

namespace Lattice.Core.Math;

public static class Trigonometry
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float Deg2Rad(float degrees) => MathF.PI / 180 * degrees;


    public static Vec3 DirectionFromRotation(Vec3 rotation)
    {
        var pitch = Deg2Rad(rotation.x);
        var yaw   = Deg2Rad(rotation.y);
        
        var cosP = MathF.Cos(pitch);
        var sinP = MathF.Sin(pitch);
        var cosY = MathF.Cos(yaw);
        var sinY = MathF.Sin(yaw);
        
        var x = cosP * sinY;
        var y = -sinP; 
        var z = cosP * cosY;

        return new Vec3(x, y, z);
    }

    public static Vec3 RotateVector(Vec3 vector, float pitch, float yaw)
    {
        var pRad = Deg2Rad(pitch);
        var yRad = Deg2Rad(yaw);
        
        var cosP = MathF.Cos(pRad);
        var sinP = MathF.Sin(pRad);
        var cosY = MathF.Cos(yRad);
        var sinY = MathF.Sin(yRad);
        
        var x = vector.x * cosY + (vector.y * sinP * sinY + vector.z * cosP * sinY);
        var y = vector.y * cosP - vector.z * sinP;
        var z = -vector.z * sinY + (vector.y * sinP * cosY + vector.z * cosP * cosY);

        return new Vec3(x, y, z);
    }
}
