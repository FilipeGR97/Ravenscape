using Godot;

namespace Ravenscape.Client.CameraControl;

/// <summary>
/// Third-person orbit that always keeps the player at the centre.
/// Rotate: hold the right (or middle) mouse button and drag, or use arrow keys / A-D.
/// Zoom: mouse wheel, or hold W (closer) / S (farther).
/// Pitch stays above ground level so the camera can never dip under the floor.
/// </summary>
public partial class OrbitCamera : Node3D
{
    [Export] public float MinDistance { get; set; } = 4f;
    [Export] public float MaxDistance { get; set; } = 30f;
    [Export] public float WheelZoomStep { get; set; } = 1.5f;
    [Export] public float KeyZoomPerSecond { get; set; } = 14f;
    [Export] public float MinPitchDegrees { get; set; } = 10f;
    [Export] public float MaxPitchDegrees { get; set; } = 85f;
    [Export] public float KeyYawDegreesPerSecond { get; set; } = 110f;
    [Export] public float KeyPitchDegreesPerSecond { get; set; } = 60f;
    [Export] public float MouseDegreesPerPixel { get; set; } = 0.3f;
    [Export] public float FollowSharpness { get; set; } = 10f;

    private const float LookHeight = 1.1f;

    /// <summary>How fast the compass click swings the view back to north.</summary>
    private const float FaceNorthSharpness = 8f;

    private Camera3D _camera = null!;
    private Node3D? _target;
    private Vector3 _focus;
    private float _yaw = 45f;
    private float _pitch = 50f;
    private float _distance = 14f;
    private bool _turningNorth;
    private bool _parked;

    public Camera3D Camera => _camera;

    public override void _Ready()
    {
        _camera = new Camera3D { Current = true, Fov = 50f, Far = 300f };
        AddChild(_camera);
        UpdateCamera();
    }

    public void Follow(Node3D target)
    {
        if (_parked)
            return;
        _target = target;
        _focus = target.GlobalPosition;
    }

    /// <summary>
    /// Fixes the view on a spot and stops following anyone (dev photo mode). The distance may go
    /// past the player's zoom limits both ways: wide establishing shots and close character portraits.
    /// </summary>
    public void Park(Vector3 focus, float yawDegrees, float pitchDegrees, float distance)
    {
        _parked = true;
        _target = null;
        _focus = focus;
        _yaw = yawDegrees;
        _pitch = ClampPitch(pitchDegrees);
        _distance = Mathf.Max(distance, PortraitDistance);
    }

    private const float PortraitDistance = 1.2f;

    public void FocusOn(Vector3 point) => _focus = point;

    /// <summary>
    /// Direction the view faces on the ground (x, z), unit length. North is -Z, so facing north
    /// gives (0, -1). The minimap turns with this.
    /// </summary>
    public Vector2 GroundForward
    {
        get
        {
            float yaw = Mathf.DegToRad(_yaw);
            return new Vector2(-Mathf.Sin(yaw), -Mathf.Cos(yaw));
        }
    }

    /// <summary>Swings the view smoothly until it faces north (the compass click).</summary>
    public void FaceNorth() => _turningNorth = true;

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        if (_turningNorth)
            TurnTowardsNorth(dt);

        // A / Left turns the view to the left (camera orbits clockwise seen from above).
        _yaw += KeyAxis(Key.Right, Key.D, Key.Left, Key.A) * KeyYawDegreesPerSecond * dt;
        _pitch = ClampPitch(_pitch + (KeyAxis(Key.Up, Key.Up, Key.Down, Key.Down) * KeyPitchDegreesPerSecond * dt));
        Zoom(-KeyAxis(Key.W, Key.W, Key.S, Key.S) * KeyZoomPerSecond * dt);

        if (_target is not null && IsInstanceValid(_target))
            _focus = _focus.Lerp(_target.GlobalPosition, 1f - Mathf.Exp(-FollowSharpness * dt));

        UpdateCamera();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        switch (@event)
        {
            case InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelUp }:
                Zoom(-WheelZoomStep);
                break;
            case InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelDown }:
                Zoom(WheelZoomStep);
                break;
            case InputEventMouseMotion motion when IsRotateDrag(motion):
                _turningNorth = false;
                _yaw -= motion.Relative.X * MouseDegreesPerPixel;
                _pitch = ClampPitch(_pitch + (motion.Relative.Y * MouseDegreesPerPixel));
                break;
        }
    }

    private static bool IsRotateDrag(InputEventMouseMotion motion) =>
        (motion.ButtonMask & (MouseButtonMask.Right | MouseButtonMask.Middle)) != 0;

    private static float KeyAxis(Key positiveA, Key positiveB, Key negativeA, Key negativeB)
    {
        float value = 0f;
        if (Input.IsKeyPressed(positiveA) || Input.IsKeyPressed(positiveB))
            value += 1f;
        if (Input.IsKeyPressed(negativeA) || Input.IsKeyPressed(negativeB))
            value -= 1f;
        return value;
    }

    private void TurnTowardsNorth(float dt)
    {
        // Turning by hand takes over from the compass.
        if (KeyAxis(Key.Right, Key.D, Key.Left, Key.A) != 0f)
        {
            _turningNorth = false;
            return;
        }

        float remaining = Mathf.Wrap(_yaw, -180f, 180f);
        if (Mathf.Abs(remaining) < 0.1f)
        {
            _yaw = 0f;
            _turningNorth = false;
            return;
        }

        _yaw = remaining * Mathf.Exp(-FaceNorthSharpness * dt);
    }

    private void Zoom(float amount)
    {
        if (amount != 0f) // Called every frame: no key held must not undo a photo-mode distance.
            _distance = Mathf.Clamp(_distance + amount, MinDistance, MaxDistance);
    }

    private float ClampPitch(float pitch) => Mathf.Clamp(pitch, MinPitchDegrees, MaxPitchDegrees);

    private void UpdateCamera()
    {
        float yaw = Mathf.DegToRad(_yaw);
        float pitch = Mathf.DegToRad(_pitch);
        var offset = new Vector3(
            _distance * Mathf.Cos(pitch) * Mathf.Sin(yaw),
            _distance * Mathf.Sin(pitch),
            _distance * Mathf.Cos(pitch) * Mathf.Cos(yaw));
        var lookAt = _focus + new Vector3(0f, LookHeight, 0f);
        _camera.GlobalPosition = lookAt + offset;
        _camera.LookAt(lookAt, Vector3.Up);
    }
}
