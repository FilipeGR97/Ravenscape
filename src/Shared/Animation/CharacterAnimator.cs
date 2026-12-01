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

    private const float MovingSpeed = 0.05f;

    private float _time;
    private float _phase;
    private BodyPose _fadeFrom;
    private float _fade = 1f;
    private BodyPose _movementPose;
    private ActionClip? _action;
    private ActionClip? _fadingAction;
    private float _actionTime;
    private float _actionWeight;
    private float _stillFor;
    private float? _direction;

    public CharacterAnimator()
    {
        _movementPose = LocomotionPoses.Idle(0f);
        _fadeFrom = _movementPose;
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

        if (clip is null)
        {
            _fadingAction = _action;
            _action = null;
            return;
        }

        // Another action while one shows: blend from the current pose instead of popping.
        if (_actionWeight > 0f)
            StartCrossfade();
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
    public int Update(float seconds, float speed, float? heading, float bodyYaw, float yawRate)
    {
        float dt = MathF.Max(seconds, 0f);
        _time += dt;
        bool moving = heading is not null && speed > MovingSpeed;
        _stillFor = moving ? 0f : _stillFor + dt;
        UpdateMovement(dt, speed, heading, bodyYaw, yawRate, moving);
        int impacts = UpdateAction(dt, moving);

        var pose = _movementPose;
        if (CurrentClip is { } clip && _actionWeight > 0f)
            pose = BodyPose.Blend(pose, clip.Sample(_actionTime), _actionWeight, clip.Mask);
        if (_fade < 1f)
            pose = BodyPose.Lerp(_fadeFrom, pose, SmoothStep(_fade));
        Pose = pose;
        return impacts;
    }

    private void UpdateMovement(float dt, float speed, float? heading, float bodyYaw, float yawRate, bool moving)
    {
        var next = MovementAnimationSelector.Select(bodyYaw, heading, speed, yawRate);
        if (!moving && LocomotionPoses.StrideOf(Movement) > 0f && _stillFor < StopGraceSeconds)
            next = Movement; // Feet stay where they are until the next step arrives.
        if (next != Movement)
        {
            StartCrossfade();
            Movement = next;
        }

        _fade = MathF.Min(1f, _fade + (dt / CrossfadeSeconds));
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
        _movementPose = LocomotionPoses.Sample(Movement, _phase, _time, _direction);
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

    private void StartCrossfade()
    {
        _fadeFrom = Pose;
        _fade = 0f;
    }

    private static float SmoothStep(float t) => t * t * (3f - (2f * t));
}
