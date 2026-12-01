using Godot;
using Ravenscape.Client.Rendering;
using Ravenscape.Shared.Animation;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.Diagnostics;

/// <summary>
/// Look-dev page for animation (<c>-- --photo=X,Z,0,PITCH,DISTANCE --anim-sheet</c>): one figure per
/// animation in rows of five (each row 7 m further north, −Z), everyone facing +X so a
/// camera looking north sees them side on. The
/// ones that travel really move over the ground (and start again every few metres), so planted
/// feet can be checked against it. Dev only: it is not part of the game and the simulation knows
/// nothing of these figures.
/// </summary>
public partial class AnimationSheet : Node3D
{
    public const string Argument = "--anim-sheet";

    private const int Columns = 5;
    private const float ColumnWidth = 3.8f;
    private const float RowDepth = 7f;
    private const float TravelMetres = 3f;
    private static readonly float TurnRate = Mathf.DegToRad(120f);

    private readonly List<Figure> _figures = new();

    public static bool Requested => OS.GetCmdlineUserArgs().Contains(Argument);

    public static AnimationSheet Create(TilePosition center)
    {
        var sheet = new AnimationSheet { Name = "AnimationSheet", Position = TileSpace.Center(center) };
        var walk = MovementAnimationSelector.WalkSpeed;
        var run = walk * 2f;
        var entries = new (string Label, float Speed, float StepDegrees, float Turn, ActionClip? Action)[]
        {
            ("Idle", 0f, 0f, 0f, null),
            ("Turn", 0f, 0f, TurnRate, null),
            ("Walk", walk, 0f, 0f, null),
            ("Run", run, 0f, 0f, null),
            ("WalkBack", walk, 180f, 0f, null),
            ("WalkLeft", walk, 90f, 0f, null),
            ("WalkRight", walk, -90f, 0f, null),
            ("Chop", 0f, 0f, 0f, ActionClips.Chop),
            ("Mine", 0f, 0f, 0f, ActionClips.Mine),
            ("LightFire", 0f, 0f, 0f, ActionClips.LightFire),
            ("RunBack", run, 180f, 0f, null),
            ("RunLeft", run, 90f, 0f, null),
            ("RunRight", run, -90f, 0f, null),
        };

        for (int i = 0; i < entries.Length; i++)
        {
            var (label, speed, step, turn, action) = entries[i];
            var model = CharacterModel.Create(CharacterAppearance.Varied(i));
            var lane = new Vector3(((i % Columns) - ((Columns - 1) / 2f)) * ColumnWidth, 0f, -(i / Columns) * RowDepth);
            float travelYaw = FacingYaw + Mathf.DegToRad(step);
            model.Position = speed > 0f ? lane - (Direction(travelYaw) * (TravelMetres / 2f)) : lane;
            sheet.AddChild(model);
            model.AddChild(new Label3D
            {
                Text = label,
                Position = new Vector3(0f, 2.15f, 0f),
                Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
                FontSize = 40,
                PixelSize = 0.005f,
                OutlineSize = 10,
            });

            var animator = new CharacterAnimator();
            animator.SetAction(action);
            sheet._figures.Add(new Figure(model, animator, new HeldTools(model.RightForearm), speed, Mathf.DegToRad(step), turn));
        }

        return sheet;
    }

    /// <summary>Everyone faces +X, across the camera's view.</summary>
    private static readonly float FacingYaw = Mathf.Pi / 2f;

    private static Vector3 Direction(float yaw) => new(Mathf.Sin(yaw), 0f, Mathf.Cos(yaw));

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        foreach (var figure in _figures)
            figure.Step(dt);
    }

    private sealed class Figure(CharacterModel model, CharacterAnimator animator, HeldTools tools, float speed, float step, float turnRate)
    {
        private readonly Vector3 _start = model.Position;
        private float _yaw = FacingYaw;
        private float _travelled;

        public void Step(float dt)
        {
            _yaw = Angles.Wrap(_yaw + (turnRate * dt));
            model.Rotation = new Vector3(0f, _yaw, 0f);
            float? heading = speed > 0f ? _yaw + step : null;
            if (heading is { } h)
            {
                _travelled = (_travelled + (speed * dt)) % TravelMetres;
                model.Position = _start + (Direction(h) * _travelled);
            }

            animator.Update(dt, speed, heading, _yaw, turnRate, running: speed > MovementAnimationSelector.WalkSpeed);
            model.ApplyPose(animator.Pose, animator.HipsOffset);
            tools.Show(animator.HeldItem);
        }
    }
}
