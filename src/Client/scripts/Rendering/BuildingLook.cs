using Godot;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// Colours and build rules of each building style, after the modular kit studied in
/// docs/art/references/MODELOS_REFERENCIA.md: stone base, cream plaster between dark beams,
/// green window frames, steep roofs in rows. Provisional look-dev values (ADR 0005).
/// </summary>
public sealed record BuildingLook(
    Color Base,
    Color Wall,
    Color Beam,
    Color Roof,
    Color Ridge,
    Color Gable,
    Color Frame,
    Color Chimney,
    bool TimberFrame,
    bool MasonryWalls,
    bool UpperStorey,
    bool Thatched,
    bool Shutters,
    float PitchDegrees)
{
    private static readonly Color Stone = new(0.56f, 0.53f, 0.49f);
    private static readonly Color Plaster = new(0.90f, 0.84f, 0.70f);
    private static readonly Color DarkTimber = new(0.25f, 0.17f, 0.12f);
    private static readonly Color GreenFrame = new(0.22f, 0.40f, 0.27f);
    private static readonly Color Brick = new(0.58f, 0.31f, 0.23f);

    public static BuildingLook For(string style) => style switch
    {
        BuildingStyles.StoneHouse => new(
            Base: Stone.Darkened(0.12f), Wall: new Color(0.63f, 0.61f, 0.57f), Beam: new Color(0.33f, 0.27f, 0.22f),
            Roof: new Color(0.30f, 0.34f, 0.42f), Ridge: new Color(0.22f, 0.24f, 0.29f), Gable: new Color(0.63f, 0.61f, 0.57f),
            Frame: GreenFrame, Chimney: Stone, TimberFrame: false, MasonryWalls: true, UpperStorey: false,
            Thatched: false, Shutters: false, PitchDegrees: 50f),
        BuildingStyles.ThatchedCottage => new(
            Base: Stone, Wall: new Color(0.88f, 0.81f, 0.66f), Beam: DarkTimber,
            Roof: new Color(0.58f, 0.47f, 0.30f), Ridge: new Color(0.44f, 0.34f, 0.21f), Gable: Plaster,
            Frame: GreenFrame, Chimney: Stone, TimberFrame: true, MasonryWalls: false, UpperStorey: false,
            Thatched: true, Shutters: true, PitchDegrees: 42f),
        _ => new(
            Base: Stone, Wall: Plaster, Beam: DarkTimber,
            Roof: new Color(0.68f, 0.33f, 0.22f), Ridge: new Color(0.48f, 0.22f, 0.15f), Gable: Plaster,
            Frame: GreenFrame, Chimney: Brick, TimberFrame: true, MasonryWalls: false, UpperStorey: true,
            Thatched: false, Shutters: true, PitchDegrees: 45f),
    };
}
