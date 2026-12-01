namespace Ravenscape.Shared.Animation;

/// <summary>
/// Plays a character's two animation layers (docs/REFERENCIA_ANIMACAO.md, A1): the movement layer
/// follows what the body is doing frame by frame, and the action layer (chop, mine, light a fire)
/// fades in over the parts its mask owns. Starts in the standing pose, never a stiff rest pose.
/// Pure maths: the client only puts <see cref="Pose"/> on the skeleton.
/// </summary>
public sealed class CharacterAnimator
{
    /// <summary>Seconds a change of movement animation blends over, so walk to run never pops.</summary>
    public const float CrossfadeSeconds = 0.18f;

    /// <summary>
    /// A pause this short between two steps is not a stop: the walk carries on instead of flicking to
    /// standing and back, which reads as sliding.
    /// </summary>
    public const float StopGraceSeconds = 0.15f;

    public const float ActionFadeInSeconds = 0.22f;
    public const float ActionFadeOutSeconds = 0.25f;

    private float _time;
    private float _phase;
    private BodyPose _movementFrom;
    private float _movementFade = 1f;
    private BodyPose _movementPose;
    private BodyPose _actionSwitchFrom;
    private float _actionSwitchFade = 1f;
    private ActionClip? _action;
    private ActionClip? _fadingAction;
    private float _actionTime;
    private float _actionWeight;
    private float _stillFor;
    private float? _direction;

    public CharacterAnimator()
    {
        _movementPose = LocomotionPoses.Idle(0f);
        _movementFrom = _movementPose;
        _actionSwitchFrom = _movementPose;
        Pose = _movementPose;
    }

    public MovementAnimation Movement { get; private set; } = MovementAnimation.Idle;

    /// <summary>The pose to draw this frame.</summary>
    public BodyPose Pose { get; private set; }

    /// <summary>Hips offset from rest that keeps <see cref="Pose"/> standing on the ground.</summary>
    public float HipsOffset => Grounding.HipsOffset(Pose);

    /// <summary>What the right hand holds: the action's tool while the action is mostly showing.</summary>
    public HeldItem HeldItem =>
        CurrentClip is { } clip && _actionWeight >= 0.5f ? clip.HeldItem : HeldItem.None;

    private ActionClip? CurrentClip => _action ?? _fadingAction;

    /// <summary>
    /// Starts (or stops, with null) the action. Asking again for the action already playing changes
    /// nothing, so a server repeating it every tick does not restart the swing.
    /// </summary>
    public void SetAction(ActionClip? clip)
    {
        if (ReferenceEquals(clip, _action))
            return;

        // The same action coming back while it fades out (a one-tick gap from the server) carries
        // on where it was instead of starting the swing over.
        if (clip is not null && ReferenceEquals(clip, _fadingAction))
        {
            _action = clip;
            _fadingAction = null;
            return;
        }

        if (clip is null)
        {
            _fadingAction = _action;
            _action = null;
            return;
        }

        // Another action while one shows: blend from the current pose instead of popping.
        if (_actionWeight > 0f)
        {
            _actionSwitchFrom = Pose;
            _actionSwitchFade = 0f;
        }

        _action = clip;
        _fadingAction = null;
        _actionTime = 0f;
        _actionWeight = 0f;
    }

    /// <summary>Advances both layers by one frame and returns how many impacts happened in it (for sound).</summary>
    /// <param name="speed">Metres per second the body moved.</param>
    /// <param name="heading">Yaw of the step, or null when standing.</param>
    /// <param name="bodyYaw">Where the body faces.</param>
    /// <param name="yawRate">How fast the body turns (radians per second, positive to the left).</param>
    /// <param name="running">The server ran the current step.</param>
    public int Update(float seconds, float speed, float? heading, float bodyYaw, float yawRate, bool running = false)
    {
        float dt = MathF.Max(seconds, 0f);
        // Wrapped on the idle's common period so breathing stays smooth after hours of play.
        _time = (_time + dt) % LocomotionPoses.IdleLoopSeconds;
        bool moving = heading is not null && speed > MovementAnimationSelector.StandingSpeed;
        _stillFor = moving ? 0f : _stillFor + dt;
        UpdateMovement(dt, speed, heading, bodyYaw, yawRate, moving, running);
        int impacts = UpdateAction(dt, moving);

        var pose = _movementPose;
        if (CurrentClip is { } clip && _actionWeight > 0f)
            pose = BodyPose.Blend(pose, clip.Sample(_actionTime), _actionWeight, clip.Mask);
        _actionSwitchFade = MathF.Min(1f, _actionSwitchFade + (dt / CrossfadeSeconds));
        if (_actionSwitchFade < 1f)
            pose = BodyPose.Lerp(_actionSwitchFrom, pose, SmoothStep(_actionSwitchFade));
        Pose = pose;
        return impacts;
    }

    private void UpdateMovement(float dt, float speed, float? heading, float bodyYaw, float yawRate, bool moving, bool running)
    {
        var next = MovementAnimationSelector.Select(bodyYaw, heading, speed, yawRate, running);
        if (!moving && LocomotionPoses.StrideOf(Movement) > 0f && _stillFor < StopGraceSeconds)
            next = Movement; // Feet stay where they are until the next step arrives.
        if (next != Movement)
        {
            // Only the movement layer blends: a swing playing over it keeps going untouched.
            _movementFrom = _movementPose;
            _movementFade = 0f;
            Movement = next;
        }

        _movementFade = MathF.Min(1f, _movementFade + (dt / CrossfadeSeconds));
        float stride = LocomotionPoses.StrideOf(Movement);
        if (stride > 0f)
            _phase += speed * dt / stride * MathF.Tau;
        else if (Movement is MovementAnimation.TurnLeft or MovementAnimation.TurnRight)
            _phase += dt * LocomotionPoses.TurnSteps * MathF.Tau;
        _phase %= MathF.Tau;
        if (moving && heading is { } step)
            _direction = Angles.Wrap(step - bodyYaw);
        else if (LocomotionPoses.StrideOf(Movement) == 0f)
            _direction = null;
        var sampled = LocomotionPoses.Sample(Movement, _phase, _time, _direction);
        _movementPose = _movementFade < 1f ? BodyPose.Lerp(_movementFrom, sampled, SmoothStep(_movementFade)) : sampled;
    }

    private int UpdateAction(float dt, bool moving)
    {
        // Moving interrupts an action (A4); the server stops it too, this only hides the delay.
        bool showing = _action is not null && !moving;
        float rate = showing ? dt / ActionFadeInSeconds : -dt / ActionFadeOutSeconds;
        _actionWeight = Math.Clamp(_actionWeight + rate, 0f, 1f);
        if (_actionWeight <= 0f)
            _fadingAction = null;

        if (CurrentClip is not { } clip)
            return 0;
        float before = _actionTime;
        _actionTime += dt;
        return showing ? clip.ImpactsBetween(before, _actionTime) : 0;
    }

    private static float SmoothStep(float t) => t * t * (3f - (2f * t));
}
