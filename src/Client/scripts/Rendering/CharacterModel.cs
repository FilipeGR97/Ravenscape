using Godot;
using Ravenscape.Shared.Animation;
using Ravenscape.Shared.Protocol;
using static Ravenscape.Shared.Animation.BodyProportions;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// A person on screen: a 13-bone skeleton (hips, spine, head, two-part arms, three-part legs) and
/// one rigidly skinned mesh of <see cref="CharacterParts"/>, so the whole body is a single draw
/// call that bends at the elbows and knees. It only shows a <see cref="BodyPose"/>; the animation
/// itself is worked out in Shared (<see cref="CharacterAnimator"/>).
/// </summary>
public partial class CharacterModel : Node3D
{
    private const float Wobble = 0.006f;
    private static readonly Vector2 ShadeSpan = new(0f, 1.8f);

    private static readonly Material SharedMaterial = new StandardMaterial3D
    {
        VertexColorUseAsAlbedo = true,
        VertexColorIsSrgb = true,
        Roughness = 0.85f,
    };

    private static readonly Dictionary<CharacterAppearance, Mesh> MeshCache = new();

    /// <summary>Everyone shares the same rest skeleton, so one skin binds every body.</summary>
    private static Skin? _sharedSkin;

    private Skeleton3D _skeleton = null!;
    private Vector3 _hipsRest;

    /// <summary>Follows the right forearm; held tools hang from it, gripped at the hand.</summary>
    public BoneAttachment3D RightForearm { get; private set; } = null!;

    /// <summary>Where the right hand grips, in <see cref="RightForearm"/>'s space.</summary>
    public static Vector3 GripInForearm => new(0f, WristHeight - ElbowHeight - 0.05f, 0.015f);

    public static CharacterModel Create(CharacterAppearance look)
    {
        var model = new CharacterModel { Name = "Character" };
        model._skeleton = BuildSkeleton();
        model._hipsRest = model._skeleton.GetBoneRest((int)CharacterBone.Hips).Origin;
        model.AddChild(model._skeleton);

        model._skeleton.AddChild(new MeshInstance3D
        {
            Name = "Body",
            Mesh = MeshFor(look),
            Skin = _sharedSkin ??= model._skeleton.CreateSkinFromRestTransforms(),
            Skeleton = new NodePath(".."),
        });
        model.RightForearm = new BoneAttachment3D { BoneName = nameof(CharacterBone.ForearmRight) };
        model._skeleton.AddChild(model.RightForearm);
        var standing = new CharacterAnimator();
        model.ApplyPose(standing.Pose, standing.HipsOffset); // Never show the stiff rest pose, not even for one frame.
        return model;
    }

    /// <summary>Puts the skeleton in <paramref name="pose"/>, the hips raised or lowered by <paramref name="hipsOffset"/>.</summary>
    public void ApplyPose(BodyPose pose, float hipsOffset)
    {
        Rotate(CharacterBone.Hips, Yaw(pose.HipsTwist) * Roll(pose.HipsSway));
        _skeleton.SetBonePosePosition((int)CharacterBone.Hips, _hipsRest + new Vector3(0f, hipsOffset, 0f));
        Rotate(CharacterBone.Spine, Yaw(pose.SpineTwist) * Pitch(pose.SpineLean) * Roll(pose.SpineSide));
        Rotate(CharacterBone.Head, Yaw(pose.HeadTurn) * Pitch(pose.HeadNod));
        PoseArm(CharacterBone.UpperArmLeft, CharacterBone.ForearmLeft, pose.LeftArm, 1f);
        PoseArm(CharacterBone.UpperArmRight, CharacterBone.ForearmRight, pose.RightArm, -1f);
        PoseLeg(CharacterBone.ThighLeft, pose.LeftLeg, 1f);
        PoseLeg(CharacterBone.ThighRight, pose.RightLeg, -1f);
    }

    // Limbs hang down, so swinging one forward is a negative turn about X; a knee folds the other way.
    private void PoseArm(CharacterBone upper, CharacterBone fore, ArmPose arm, float side)
    {
        Rotate(upper, Roll(side * arm.Out) * Pitch(-arm.Forward));
        Rotate(fore, Pitch(-arm.Elbow));
    }

    private void PoseLeg(CharacterBone thigh, LegPose leg, float side)
    {
        Rotate(thigh, Roll(side * leg.Out) * Pitch(-leg.Forward));
        Rotate(thigh + 1, Pitch(leg.Knee));
        Rotate(thigh + 2, Pitch(-leg.Foot));
    }

    private void Rotate(CharacterBone bone, Basis basis) =>
        _skeleton.SetBonePoseRotation((int)bone, basis.GetRotationQuaternion());

    private static Basis Yaw(float radians) => new(Vector3.Up, radians);

    private static Basis Pitch(float radians) => new(Vector3.Right, radians);

    // Positive roll swings a hanging limb towards +X: outwards for the left side.
    private static Basis Roll(float radians) => new(Vector3.Back, radians);

    private static Skeleton3D BuildSkeleton()
    {
        var skeleton = new Skeleton3D { Name = "Skeleton" };
        void Add(CharacterBone bone, CharacterBone? parent, Vector3 offset)
        {
            int index = skeleton.GetBoneCount();
            if (index != (int)bone)
                throw new InvalidOperationException($"Bone {bone} must be added in enum order.");
            skeleton.AddBone(bone.ToString());
            if (parent is { } p)
                skeleton.SetBoneParent(index, (int)p);
            skeleton.SetBoneRest(index, new Transform3D(Basis.Identity, offset));
        }

        Add(CharacterBone.Hips, null, new Vector3(0f, HipHeight, 0f));
        Add(CharacterBone.Spine, CharacterBone.Hips, new Vector3(0f, WaistHeight - HipHeight, 0f));
        Add(CharacterBone.Head, CharacterBone.Spine, new Vector3(0f, NeckHeight - WaistHeight, 0f));
        Add(CharacterBone.UpperArmLeft, CharacterBone.Spine, new Vector3(ShoulderOffset, ShoulderHeight - WaistHeight, 0f));
        Add(CharacterBone.ForearmLeft, CharacterBone.UpperArmLeft, new Vector3(0f, ElbowHeight - ShoulderHeight, 0f));
        Add(CharacterBone.UpperArmRight, CharacterBone.Spine, new Vector3(-ShoulderOffset, ShoulderHeight - WaistHeight, 0f));
        Add(CharacterBone.ForearmRight, CharacterBone.UpperArmRight, new Vector3(0f, ElbowHeight - ShoulderHeight, 0f));
        foreach (var (thigh, side) in new[] { (CharacterBone.ThighLeft, 1f), (CharacterBone.ThighRight, -1f) })
        {
            Add(thigh, CharacterBone.Hips, new Vector3(side * HipOffset, 0f, 0f));
            Add(thigh + 1, thigh, new Vector3(0f, KneeHeight - HipHeight, 0f));
            Add(thigh + 2, thigh + 1, new Vector3(0f, AnkleHeight - KneeHeight, 0f));
        }

        skeleton.ResetBonePoses();
        return skeleton;
    }

    /// <summary>One skinned mesh per look, shared by everyone who looks the same.</summary>
    private static Mesh MeshFor(CharacterAppearance look)
    {
        if (MeshCache.TryGetValue(look, out var cached))
            return cached;

        var groups = CharacterParts.Build(look).Select(g => ((int)g.Bone, g.Parts.Parts));
        var mesh = MeshMerger.MergeSkinned(groups, Wobble, SharedMaterial, ShadeSpan);
        MeshCache[look] = mesh;
        return mesh;
    }
}
