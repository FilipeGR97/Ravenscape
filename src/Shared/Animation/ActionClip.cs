namespace Ravenscape.Shared.Animation;

/// <summary>
/// A looping action animation made of keys, each with its own length, so a swing can rise slowly
/// and strike fast (docs/REFERENCIA_ANIMACAO.md, A4). One key is the impact: the moment the tool
/// hits, when the sound plays.
/// </summary>
public sealed class ActionClip
{
    private readonly PoseKey[] _keys;
    private readonly float _impactTime;

    public ActionClip(string name, IReadOnlyList<PoseKey> keys, BodyMask mask, int impactKey, HeldItem heldItem)
    {
        ArgumentNullException.ThrowIfNull(keys);
        if (keys.Count < 2)
            throw new ArgumentException($"Action '{name}' needs at least two keys.", nameof(keys));
        if (keys.Any(k => k.Seconds <= 0f))
            throw new ArgumentException($"Action '{name}' has a key with no duration.", nameof(keys));
        if (impactKey < 0 || impactKey >= keys.Count)
            throw new ArgumentOutOfRangeException(nameof(impactKey), $"Action '{name}' has no key {impactKey}.");

        Name = name;
        _keys = keys.ToArray();
        Mask = mask;
        HeldItem = heldItem;
        Duration = _keys.Sum(k => k.Seconds);
        _impactTime = _keys.Take(impactKey).Sum(k => k.Seconds);
    }

    public string Name { get; }

    public BodyMask Mask { get; }

    public HeldItem HeldItem { get; }

    /// <summary>Seconds of one full loop.</summary>
    public float Duration { get; }

    public BodyPose Sample(float time)
    {
        float t = PositiveModulo(time, Duration);
        for (int i = 0; i < _keys.Length; i++)
        {
            if (t <= _keys[i].Seconds || i == _keys.Length - 1)
            {
                float progress = Math.Clamp(t / _keys[i].Seconds, 0f, 1f);
                var next = _keys[(i + 1) % _keys.Length].Pose;
                return BodyPose.Lerp(_keys[i].Pose, next, SmoothStep(progress));
            }

            t -= _keys[i].Seconds;
        }

        return _keys[0].Pose;
    }

    /// <summary>How many impacts happen after <paramref name="before"/> and up to <paramref name="after"/> (seconds into the clip).</summary>
    public int ImpactsBetween(float before, float after)
    {
        if (after <= before)
            return 0;
        int Passed(float time) => (int)MathF.Floor((time - _impactTime) / Duration);
        return Passed(after) - Passed(before);
    }

    private static float PositiveModulo(float value, float period)
    {
        float result = value % period;
        return result < 0f ? result + period : result;
    }

    private static float SmoothStep(float t) => t * t * (3f - (2f * t));
}
