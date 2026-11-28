using Godot;

namespace Ravenscape.Client.CameraControl;

/// <summary>
/// Elevated third-person orbit around the player. Pitch is clamped high on purpose: the
/// classic overhead view, never an over-the-shoulder action camera.
/// Rotate: arrow keys, A/D, or drag with the middle mouse button. Zoom: mouse wheel.
/// </summary>
public partial class OrbitCamera : Node3D
{
    [Export] public float MinDistance { get; set; } = 6f;
    [Export] public float MaxDistance { get; set; } = 28f;
    [Export] public float ZoomStep { get; set; } = 1.5f;
    [Export] public float MinPitchDegrees { get; set; } = 30f;
    [Export] public float MaxPitchDegrees { get; set; } = 72f;
    [Export] public float KeyYawDegreesPerSecond { get; set; } = 110f;
    [Export] public float KeyPitchDegreesPerSecond { get; set; } = 60f;
    [Export] public float MouseDegreesPerPixel { get; set; } = 0.3f;
    [Export] public float FollowSharpness { get; set; } = 10f;

    private const float LookHeight = 0.9f;

    private Camera3D _camera = null!;
    private Node3D? _target;
    private Vector3 _focus;
    private float _yaw = 45f;
    private float _pitch = 55f;
    private float _distance = 14f;

    public Camera3D Camera => _camera;

    public override void _Ready()
    {
        _camera = new Camera3D { Current = true, Fov = 50f, Far = 300f };
        AddChild(_camera);
        UpdateCamera();
    }

    public void Follow(Node3D target)
    {
        _target = target;
        _focus = target.GlobalPosition;
    }

    public void FocusOn(Vector3 point) => _focus = point;

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        _yaw += KeyAxis(Key.Left, Key.A, Key.Right, Key.D) * KeyYawDegreesPerSecond * dt;
        _pitch = ClampPitch(_pitch + (KeyAxis(Key.Up, Key.Up, Key.Down, Key.Down) * KeyPitchDegreesPerSecond * dt));

        if (_target is not null && IsInstanceValid(_target))
            _focus = _focus.Lerp(_target.GlobalPosition, 1f - Mathf.Exp(-FollowSharpness * dt));

        UpdateCamera();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        switch (@event)
        {
            case InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelUp }:
                _distance = Mathf.Clamp(_distance - ZoomStep, MinDistance, MaxDistance);
                break;
            case InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelDown }:
                _distance = Mathf.Clamp(_distance + ZoomStep, MinDistance, MaxDistance);
                break;
            case InputEventMouseMotion motion when (motion.ButtonMask & MouseButtonMask.Middle) != 0:
                _yaw -= motion.Relative.X * MouseDegreesPerPixel;
                _pitch = ClampPitch(_pitch + (motion.Relative.Y * MouseDegreesPerPixel));
                break;
        }
    }

    private static float KeyAxis(Key positiveA, Key positiveB, Key negativeA, Key negativeB)
    {
        float value = 0f;
        if (Input.IsKeyPressed(positiveA) || Input.IsKeyPressed(positiveB))
            value += 1f;
        if (Input.IsKeyPressed(negativeA) || Input.IsKeyPressed(negativeB))
            value -= 1f;
        return value;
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
