namespace Ravenscape.Shared.Items;

/// <param name="Level">Skill level needed to use the tool.</param>
/// <param name="AttemptTicks">Ticks between gathering attempts with this tool (lower is faster).</param>
public sealed record ToolInfo(ToolKind Kind, int Level, int AttemptTicks);
