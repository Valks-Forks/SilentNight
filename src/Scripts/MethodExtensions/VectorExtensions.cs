using Godot;

namespace SilentNight.Scripts.MethodExtensions;

public static class VectorExtensions
{
    public static Vector2 Multiply(this Vector2 vector, float scalar)
    {
        return new Vector2(vector.X * scalar, vector.Y * scalar);
    }
}