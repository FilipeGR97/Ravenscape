using Godot;
using Ravenscape.Shared;
using Ravenscape.Shared.Protocol.Messages;

namespace Ravenscape.Client.UI;

/// <summary>Patch 0 debug overlay: proves the client is receiving ticks and save results from the simulation.</summary>
public partial class DebugHud : VBoxContainer
{
    private static readonly Color ErrorColor = new(0.95f, 0.45f, 0.4f);
    private static readonly Color OkColor = new(0.55f, 0.9f, 0.55f);

    private Label _tickLabel = null!;
    private Label _statusLabel = null!;
    private Button _saveButton = null!;

    public event Action? SaveRequested;

    public override void _Ready()
    {
        GetNode<Label>("TitleLabel").Text = GameInfo.Name;
        _tickLabel = GetNode<Label>("TickLabel");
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

    public void ShowSaveResult(SaveResultMessage result)
    {
        if (result.Success)
            ShowStatus($"Jogo salvo no tick {result.WorldTick}.", OkColor);
        else
            ShowStatus($"Falha ao salvar: {result.Error}", ErrorColor);
    }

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
