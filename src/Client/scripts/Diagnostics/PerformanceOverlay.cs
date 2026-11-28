using System.Globalization;
using Godot;

namespace Ravenscape.Client.Diagnostics;

/// <summary>
/// Debug overlay with the numbers the art budgets are written in: FPS, frame time,
/// draw calls, triangles and video memory. Toggle with F3.
/// Report mode (<c>-- --perf-report=SECONDS</c>): warms up, samples for SECONDS, prints a
/// "[Perf]" summary to the log and quits. Used to fill in docs/PERFORMANCE.md.
/// </summary>
public partial class PerformanceOverlay : CanvasLayer
{
    private const Key ToggleKey = Key.F3;
    private const string ReportArgument = "--perf-report=";
    private const double WarmupSeconds = 3.0;
    private const double RefreshSeconds = 0.25;
    private const double BytesPerMegabyte = 1024.0 * 1024.0;

    private readonly List<double> _frameMilliseconds = new();
    private readonly List<double> _drawCalls = new();
    private readonly List<double> _primitives = new();
    private Label _label = null!;
    private double _refreshTimer;
    private double _elapsed;
    private double? _reportSeconds;
    private double _maxVideoMemory;

    public override void _Ready()
    {
        Layer = 100;
        _label = new Label
        {
            Position = new Vector2(16, 240),
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        _label.AddThemeColorOverride("font_color", new Color(0.8f, 1f, 0.8f));
        _label.AddThemeColorOverride("font_outline_color", Colors.Black);
        _label.AddThemeConstantOverride("outline_size", 6);
        AddChild(_label);

        _reportSeconds = ParseReportSeconds();
        Visible = _reportSeconds is not null;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventKey { Pressed: true, Echo: false, Keycode: ToggleKey })
            Visible = !Visible;
    }

    public override void _Process(double delta)
    {
        double frameMs = delta * 1000.0;
        double drawCalls = Performance.GetMonitor(Performance.Monitor.RenderTotalDrawCallsInFrame);
        double primitives = Performance.GetMonitor(Performance.Monitor.RenderTotalPrimitivesInFrame);
        double videoMemory = Performance.GetMonitor(Performance.Monitor.RenderVideoMemUsed);

        _refreshTimer -= delta;
        if (Visible && _refreshTimer <= 0)
        {
            _refreshTimer = RefreshSeconds;
            _label.Text =
                $"FPS: {Engine.GetFramesPerSecond():0}  ({frameMs:0.0} ms)\n" +
                $"Draw calls: {drawCalls:0}\n" +
                $"Triângulos: {primitives:N0}\n" +
                $"VRAM: {videoMemory / BytesPerMegabyte:0} MB";
        }

        if (_reportSeconds is double seconds)
            CollectForReport(delta, frameMs, drawCalls, primitives, videoMemory, seconds);
    }

    private void CollectForReport(double delta, double frameMs, double drawCalls, double primitives, double videoMemory, double seconds)
    {
        _elapsed += delta;
        if (_elapsed < WarmupSeconds)
            return;

        _frameMilliseconds.Add(frameMs);
        _drawCalls.Add(drawCalls);
        _primitives.Add(primitives);
        _maxVideoMemory = Math.Max(_maxVideoMemory, videoMemory);

        if (_elapsed >= WarmupSeconds + seconds)
        {
            PrintReport();
            _reportSeconds = null;
            GetTree().Quit();
        }
    }

    private void PrintReport()
    {
        var sorted = _frameMilliseconds.Order().ToArray();
        double averageFps = 1000.0 / _frameMilliseconds.Average();
        double onePercentLowFps = 1000.0 / sorted[(int)Math.Floor(sorted.Length * 0.99)];
        var size = DisplayServer.WindowGetSize();

        GD.Print("[Perf] ===== Ravenscape performance report =====");
        GD.Print($"[Perf] GPU: {RenderingServer.GetVideoAdapterName()} ({RenderingServer.GetVideoAdapterVendor()})");
        GD.Print($"[Perf] CPU: {OS.GetProcessorName()}");
        GD.Print($"[Perf] Resolution: {size.X}x{size.Y}  VSync: {DisplayServer.WindowGetVsyncMode()}  Driver: {RenderingServer.GetCurrentRenderingDriverName()}");
        GD.Print($"[Perf] Frames sampled: {sorted.Length}");
        GD.Print(Invariant($"[Perf] FPS avg: {averageFps:0.0}  1% low: {onePercentLowFps:0.0}  frame avg: {_frameMilliseconds.Average():0.00} ms"));
        GD.Print(Invariant($"[Perf] Draw calls avg: {_drawCalls.Average():0}  max: {_drawCalls.Max():0}"));
        GD.Print(Invariant($"[Perf] Triangles avg: {_primitives.Average():0}  max: {_primitives.Max():0}"));
        GD.Print(Invariant($"[Perf] VRAM max: {_maxVideoMemory / BytesPerMegabyte:0} MB"));
    }

    private static string Invariant(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);

    private static double? ParseReportSeconds()
    {
        foreach (string argument in OS.GetCmdlineUserArgs())
        {
            if (!argument.StartsWith(ReportArgument, StringComparison.Ordinal))
                continue;
            if (double.TryParse(argument[ReportArgument.Length..], NumberStyles.Float, CultureInfo.InvariantCulture, out double seconds) && seconds > 0)
                return seconds;
            GD.PushWarning($"Ignoring invalid {argument}; expected a positive number of seconds.");
        }

        return null;
    }
}
