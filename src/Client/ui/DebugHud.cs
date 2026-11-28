using Godot;
using Ravenscape.Shared;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Protocol.Messages;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.UI;

/// <summary>
/// Debug overlay: tick, position, save status and simulation feedback.
/// Texts live here only while this is a debug HUD; the real chat box (later patch) reads them from data.
/// </summary>
public partial class DebugHud : VBoxContainer
{
    private static readonly Color ErrorColor = new(0.95f, 0.45f, 0.4f);
    private static readonly Color OkColor = new(0.55f, 0.9f, 0.55f);
    private static readonly Color NoticeColor = new(1f, 0.85f, 0.4f);

    private Label _tickLabel = null!;
    private Label _positionLabel = null!;
    private Label _statusLabel = null!;
    private Button _saveButton = null!;

    public event Action? SaveRequested;

    public override void _Ready()
    {
        GetNode<Label>("TitleLabel").Text = GameInfo.Name;
        _tickLabel = GetNode<Label>("TickLabel");
        _positionLabel = GetNode<Label>("PositionLabel");
        _statusLabel = GetNode<Label>("StatusLabel");
        _saveButton = GetNode<Button>("SaveButton");
        _saveButton.Disabled = true;
        _saveButton.Pressed += OnSavePressed;
    }

    public override void _ExitTree() => _saveButton.Pressed -= OnSavePressed;

    public void ShowLoaded(GameLoadedMessage message)
    {
        ShowStatus(
            message.LoadedFromSave
                ? $"Save carregado no tick {message.WorldTick}."
                : "Nenhum save encontrado. Mundo novo criado.",
            OkColor);
        ShowTick(message.WorldTick);
        _saveButton.Disabled = false;
    }

    public void ShowTick(long tick) => _tickLabel.Text = $"Tick: {tick}";

    public void ShowPosition(TilePosition tile) => _positionLabel.Text = $"Posição: {tile.X}, {tile.Z}";

    public void ShowSaveResult(SaveResultMessage result)
    {
        if (result.Success)
            ShowStatus($"Jogo salvo no tick {result.WorldTick}.", OkColor);
        else
            ShowStatus($"Falha ao salvar: {result.Error}", ErrorColor);
    }

    public void ShowRejection(ActionRejection reason) => ShowStatus(reason switch
    {
        ActionRejection.TooFar => "Longe demais.",
        ActionRejection.Unreachable => "Não dá para chegar lá.",
        ActionRejection.NotADoor => "Isso não é uma porta.",
        ActionRejection.DoorwayOccupied => "Tem alguém na passagem.",
        _ => $"Ação recusada ({reason}).",
    }, NoticeColor);

    public void ShowError(string error)
    {
        ShowStatus($"Erro: {error}", ErrorColor);
        _saveButton.Disabled = true;
    }

    private void ShowStatus(string text, Color color)
    {
        _statusLabel.Text = text;
        _statusLabel.AddThemeColorOverride("font_color", color);
    }

    private void OnSavePressed() => SaveRequested?.Invoke();
}
