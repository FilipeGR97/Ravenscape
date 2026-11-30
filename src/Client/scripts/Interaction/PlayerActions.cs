using Godot;
using Ravenscape.Client.Networking;
using Ravenscape.Client.Rendering;
using Ravenscape.Client.UI;
using Ravenscape.Shared.Data;
using Ravenscape.Shared.Items;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Protocol.Commands;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.Interaction;

/// <summary>
/// Turns the player's clicks (world, minimap, inventory) into requests to the simulation and keeps
/// the destination flag honest. Decides nothing: the simulation validates every request.
/// </summary>
public sealed class PlayerActions
{
    private const int StillTicksToHideMarker = 2;
    private static readonly Color ExamineColor = new(0.75f, 0.85f, 1f);

    private readonly GameConnectionNode _connection;
    private readonly GameContent _content;
    private readonly ObjectLayer _objects;
    private readonly DestinationMarker _marker;
    private readonly GameUi _ui;
    private TilePosition? _lastPlayerTile;
    private int _stillTicks;

    public PlayerActions(GameConnectionNode connection, GameContent content, ObjectLayer objects, DestinationMarker marker, GameUi ui)
    {
        _connection = connection;
        _content = content;
        _objects = objects;
        _marker = marker;
        _ui = ui;
    }

    public void ClickTile(TilePosition tile, bool examine)
    {
        if (examine)
        {
            Examine(tile);
            return;
        }

        // A snapshot from before this click must not count toward "player stopped".
        _stillTicks = 0;
        if (_objects.TryGet(tile, out var obj) && obj.Kind == WorldObjectKind.ResourceNode)
        {
            _marker.HideMarker();
            _connection.Send(new GatherCommand(tile));
        }
        else if (_content.Map.Collision.GetTile(tile) == TileKind.Door)
        {
            _marker.HideMarker();
            _connection.Send(new InteractDoorCommand(tile));
        }
        else
        {
            WalkTo(tile);
        }
    }

    public void WalkTo(TilePosition tile)
    {
        _stillTicks = 0;
        _marker.ShowAt(tile);
        _connection.Send(new MoveToCommand(tile));
    }

    public void ClickInventorySlot(int slot, bool examine, bool drop, ItemStack? stack)
    {
        if (stack is null || !_content.Items.TryGet(stack.ItemId, out var item))
            return;

        if (drop)
        {
            _connection.Send(new DropItemCommand(slot));
            return;
        }

        // Logs light a fire; anything else (for now) just shows its description.
        if (!examine && _content.Fires.Contains(item.Id))
            _connection.Send(new LightFireCommand(slot));
        else
            _ui.AddChatLine(item.Examine, ExamineColor);
    }

    /// <summary>Called every snapshot: arrived, or stopped short (wall target, blocked path), the walk is over.</summary>
    public void TrackPlayer(TilePosition tile)
    {
        _stillTicks = tile == _lastPlayerTile ? _stillTicks + 1 : 0;
        _lastPlayerTile = tile;
        if (_marker.Tile == tile || _stillTicks >= StillTicksToHideMarker)
            _marker.HideMarker();
    }

    private void Examine(TilePosition tile)
    {
        if (WorldDescriptions.ExamineText(_content, _objects, tile) is { } text)
            _ui.AddChatLine(text, ExamineColor);
    }
}
