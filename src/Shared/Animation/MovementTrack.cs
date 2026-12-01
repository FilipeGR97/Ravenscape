namespace Ravenscape.Shared.Animation;

/// <summary>
/// Where a character is drawn between server ticks. Every snapshot adds its tiles (the run's middle
/// tile included) to a queue, and the character walks the queue at the speed that finishes it by
/// the next tick. It always passes through every tile, so it never cuts a wall corner. When it
/// lags (a late or doubled snapshot) the queue is longer and it speeds up to catch the server
/// instead of jumping (docs/REFERENCIA_ANIMACAO.md, A3).
/// </summary>
public sealed class MovementTrack
{
    /// <summary>A backlog longer than this (metres) means the client fell far behind: jump to the end.</summary>
    public const float MaxBacklogMetres = 8f;

    /// <summary>
    /// Aim to finish a step this many ticks after it arrives, not exactly one. Steady steps then
    /// settle a few hundredths of a second behind the server and the body never stops between two
    /// tiles, which would read as a stutter (the walk flicking to standing and back).
    /// </summary>
    public const float SmoothingTicks = 1.1f;

    private const float SamePointMetres = 0.0001f;

    private readonly List<PlanarPoint> _waypoints = new();
    private readonly List<bool> _running = new();
    private bool _lastRunning;
    private float _speed;

    public PlanarPoint Position { get; private set; }

    public bool HasPosition { get; private set; }

    public bool IsMoving => _waypoints.Count > 0;

    /// <summary>Whether the step being walked (or the last one) was run by the server.</summary>
    public bool IsRunning => _running.Count > 0 ? _running[0] : _lastRunning;

    /// <summary>Metres per second while moving, zero when standing.</summary>
    public float Speed => IsMoving ? _speed : 0f;

    /// <summary>Yaw of the current step, or null when standing.</summary>
    public float? Heading
    {
        get
        {
            foreach (var point in _waypoints)
            {
                if (Position.DistanceTo(point) > SamePointMetres)
                    return Position.YawTowards(point);
            }

            return null;
        }
    }

    public float RemainingDistance
    {
        get
        {
            float total = 0f;
            var from = Position;
            foreach (var point in _waypoints)
            {
                total += from.DistanceTo(point);
                from = point;
            }

            return total;
        }
    }

    /// <summary>Puts the character on <paramref name="point"/> at once (spawn, teleport).</summary>
    public void Snap(PlanarPoint point)
    {
        _waypoints.Clear();
        _running.Clear();
        _speed = 0f;
        Position = point;
        HasPosition = true;
    }

    /// <summary>Queues the points of one server step, to be reached in <paramref name="secondsToArrive"/>.</summary>
    /// <param name="running">The server ran this step (two tiles in one tick).</param>
    public void Follow(IReadOnlyList<PlanarPoint> points, float secondsToArrive, bool running = false)
    {
        ArgumentNullException.ThrowIfNull(points);
        if (points.Count == 0)
            return;
        if (!HasPosition)
        {
            Snap(points[^1]);
            return;
        }

        foreach (var point in points)
        {
            var last = _waypoints.Count > 0 ? _waypoints[^1] : Position;
            if (last.DistanceTo(point) > SamePointMetres)
            {
                _waypoints.Add(point);
                _running.Add(running);
            }
        }

        float remaining = RemainingDistance;
        if (remaining > MaxBacklogMetres)
        {
            Snap(points[^1]);
            return;
        }

        _speed = remaining / MathF.Max(secondsToArrive, 0.001f);
    }

    public void Advance(float seconds)
    {
        float budget = _speed * MathF.Max(seconds, 0f);
        while (budget > 0f && _waypoints.Count > 0)
        {
            var next = _waypoints[0];
            float distance = Position.DistanceTo(next);
            if (distance <= budget)
            {
                Position = next;
                budget -= distance;
                _lastRunning = _running[0];
                _waypoints.RemoveAt(0);
                _running.RemoveAt(0);
            }
            else
            {
                Position = Position.MoveTowards(next, budget);
                budget = 0f;
            }
        }
    }
}
