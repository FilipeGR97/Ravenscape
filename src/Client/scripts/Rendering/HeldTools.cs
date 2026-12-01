using Godot;
using Ravenscape.Shared.Animation;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// Placeholder tools gripped in the right hand, shown only while the action that uses them plays
/// (docs/REFERENCIA_ANIMACAO.md, A4). The handle continues the forearm's line, so the swing reads
/// from far away. Real tool models come with equipment in Patch 4.
/// </summary>
public sealed class HeldTools
{
    // Shared by every tool in the world: one material each, not one per person.
    private static readonly Material Handle = new StandardMaterial3D { AlbedoColor = new Color(0.72f, 0.62f, 0.45f) };
    private static readonly Material Iron = new StandardMaterial3D { AlbedoColor = new Color(0.25f, 0.25f, 0.28f) };
    private static readonly Material Flint = new StandardMaterial3D { AlbedoColor = new Color(0.30f, 0.29f, 0.27f) };

    private readonly Dictionary<HeldItem, Node3D> _tools = new();
    private HeldItem _shown = HeldItem.None;

    public HeldTools(Node3D forearm)
    {
        _tools[HeldItem.Hatchet] = Create(forearm, new BoxMesh { Size = new Vector3(0.03f, 0.14f, 0.18f) }, new Vector3(0f, -0.47f, 0.08f), 0.6f);
        _tools[HeldItem.Pickaxe] = Create(forearm, new BoxMesh { Size = new Vector3(0.05f, 0.06f, 0.46f) }, new Vector3(0f, -0.5f, 0f), 0.6f);
        _tools[HeldItem.Flint] = Create(forearm, new BoxMesh { Size = new Vector3(0.05f, 0.04f, 0.07f) }, new Vector3(0f, -0.05f, 0.03f), 0f);
    }

    public void Show(HeldItem item)
    {
        if (item == _shown)
            return;
        foreach (var (kind, tool) in _tools)
            tool.Visible = kind == item;
        _shown = item;
    }

    private static Node3D Create(Node3D forearm, Mesh head, Vector3 headPosition, float handleLength)
    {
        var grip = new Node3D { Position = CharacterModel.GripInForearm, Visible = false };
        if (handleLength > 0f)
        {
            grip.AddChild(new MeshInstance3D
            {
                Mesh = new BoxMesh { Size = new Vector3(0.045f, handleLength, 0.045f) },
                Position = new Vector3(0f, (-handleLength / 2f) + 0.06f, 0f),
                MaterialOverride = Handle,
            });
        }

        grip.AddChild(new MeshInstance3D
        {
            Mesh = head,
            Position = headPosition,
            MaterialOverride = handleLength > 0f ? Iron : Flint,
        });
        forearm.AddChild(grip);
        return grip;
    }
}
