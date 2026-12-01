namespace Ravenscape.Shared.Animation;

/// <summary>A point on the ground plane, in metres (one tile is one metre).</summary>
public readonly record struct PlanarPoint(float X, float Z)
{
    public float DistanceTo(PlanarPoint other)
    {
        float dx = other.X - X, dz = other.Z - Z;
        return MathF.Sqrt((dx * dx) + (dz * dz));
    }

    public PlanarPoint MoveTowards(PlanarPoint target, float distance)
    {
        float total = DistanceTo(target);
        if (total <= distance || total <= 0f)
            return target;
        float t = distance / total;
        return new PlanarPoint(X + ((target.X - X) * t), Z + ((target.Z - Z) * t));
    }

    /// <summary>Yaw of the direction from here to <paramref name="target"/> (see <see cref="Angles"/>).</summary>
    public float YawTowards(PlanarPoint target) => MathF.Atan2(target.X - X, target.Z - Z);
}
