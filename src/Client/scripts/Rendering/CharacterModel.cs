using Godot;
using Ravenscape.Shared.Protocol;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// A person on screen: the parts of <see cref="CharacterParts"/> hung on a simple rig (hips, two
/// shoulders, two legs) and animated in code. The walk cycle follows the distance actually moved,
/// so feet never slide whatever the speed, and running swings wider than walking. Five draw calls.
/// </summary>
public partial class CharacterModel : Node3D
{
    private const float Wobble = 0.006f;
    private const float WalkSpeed = 1.0f / 0.6f; // One tile per 600 ms tick.
    private const float StrideLength = 1.3f;     // Metres per full left-right cycle.
    private const float LegSwingDegrees = 28f;
    private const float ArmSwingDegrees = 20f;
    private const float Bob = 0.03f;
    private static readonly Vector2 ShadeSpan = new(0f, 1.8f);

    private static readonly Material SharedMaterial = new StandardMaterial3D
    {
        VertexColorUseAsAlbedo = true,
        VertexColorIsSrgb = true,
        Roughness = 0.85f,
    };

    private static readonly Dictionary<CharacterAppearance, Mesh[]> MeshCache = new();

    private Node3D _hips = null!;
    private Node3D _leftArm = null!;
    private Node3D _rightArm = null!;
    private Node3D _leftLeg = null!;
    private Node3D _rightLeg = null!;
    private float _phase;
    private float _stride;
    private float _time;
    private float? _workArmDegrees;

    /// <summary>The right arm's pivot (at the shoulder); tools held in the right hand hang from it.</summary>
    public Node3D ToolArm => _rightArm;

    /// <summary>Where the right hand sits in <see cref="ToolArm"/>'s space.</summary>
    public static Vector3 HandInArm => new(-0.027f, -0.6f, 0.07f);

    public static CharacterModel Create(CharacterAppearance look)
    {
        var meshes = MeshesFor(look);
        var model = new CharacterModel { Name = "Character" };
        model._hips = model.Joint(model, new Vector3(0f, CharacterParts.HipHeight, 0f), meshes[0]);
        var shoulder = new Vector3(CharacterParts.ShoulderOffset, CharacterParts.ShoulderHeight - CharacterParts.HipHeight, 0f);
        model._leftArm = model.Joint(model._hips, shoulder, meshes[1]);
        model._rightArm = model.Joint(model._hips, shoulder with { X = -shoulder.X }, meshes[2]);
        model._leftLeg = model.Joint(model, new Vector3(CharacterParts.HipOffset, CharacterParts.HipHeight, 0f), meshes[3]);
        model._rightLeg = model.Joint(model, new Vector3(-CharacterParts.HipOffset, CharacterParts.HipHeight, 0f), meshes[4]);
        return model;
    }

    /// <summary>Lifts the right arm to a working angle (negative raises it forward); null lets it swing again.</summary>
    public void HoldWorkArm(float? degrees) => _workArmDegrees = degrees;

    /// <param name="speed">How fast the person moved this frame, in metres per second.</param>
    public void Animate(float delta, float speed)
    {
        _time += delta;
        float target = Mathf.Clamp(speed / WalkSpeed, 0f, 1.6f);
        _stride = Mathf.Lerp(_stride, target, 1f - Mathf.Exp(-10f * delta));
        _phase = (_phase + (speed * delta / StrideLength * Mathf.Tau)) % Mathf.Tau;

        float swing = Mathf.Sin(_phase) * _stride;
        _leftLeg.Rotation = new Vector3(Mathf.DegToRad(LegSwingDegrees) * swing, 0f, 0f);
        _rightLeg.Rotation = new Vector3(-Mathf.DegToRad(LegSwingDegrees) * swing, 0f, 0f);
        _leftArm.Rotation = new Vector3(-Mathf.DegToRad(ArmSwingDegrees) * swing, 0f, Mathf.DegToRad(3f));
        _rightArm.Rotation = _workArmDegrees is { } work
            ? new Vector3(Mathf.DegToRad(work), 0f, 0f)
            : new Vector3(Mathf.DegToRad(ArmSwingDegrees) * swing, 0f, -Mathf.DegToRad(3f));

        // Bob twice per cycle while moving; breathe gently while standing.
        float idle = 1f - Mathf.Clamp(_stride, 0f, 1f);
        float lift = (Mathf.Abs(Mathf.Cos(_phase)) * Bob * _stride) + (Mathf.Sin(_time * 2.2f) * 0.006f * idle);
        _hips.Position = new Vector3(0f, CharacterParts.HipHeight + lift, 0f);
        _hips.Rotation = new Vector3(Mathf.DegToRad(4f) * Mathf.Max(_stride - 1f, 0f) * 2f, 0f, 0f);
    }

    private Node3D Joint(Node3D parent, Vector3 position, Mesh mesh)
    {
        var joint = new Node3D { Position = position };
        joint.AddChild(new MeshInstance3D { Mesh = mesh });
        parent.AddChild(joint);
        return joint;
    }

    /// <summary>Meshes in joint order (hips, left arm, right arm, left leg, right leg), shared per look.</summary>
    private static Mesh[] MeshesFor(CharacterAppearance look)
    {
        if (MeshCache.TryGetValue(look, out var cached))
            return cached;

        var hip = new Vector3(0f, CharacterParts.HipHeight, 0f);
        var shoulder = new Vector3(CharacterParts.ShoulderOffset, CharacterParts.ShoulderHeight, 0f);
        var legRoot = new Vector3(CharacterParts.HipOffset, CharacterParts.HipHeight, 0f);
        var meshes = new Mesh[]
        {
            Merge(CharacterParts.Body(look), hip),
            Merge(CharacterParts.Arm(look, 1), shoulder),
            Merge(CharacterParts.Arm(look, -1), shoulder with { X = -shoulder.X }),
            Merge(CharacterParts.Leg(look, 1), legRoot),
            Merge(CharacterParts.Leg(look, -1), legRoot with { X = -legRoot.X }),
        };
        MeshCache[look] = meshes;
        return meshes;
    }

    private static Mesh Merge(PartList parts, Vector3 pivot) =>
        MeshMerger.MergeFlat(parts.Parts, Wobble, SharedMaterial, ShadeSpan, pivot);
}
