using Ravenscape.Server.Core;
using Ravenscape.Server.World;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Rules;
using Ravenscape.Shared.World;

namespace Ravenscape.Server.Npcs;

/// <summary>
/// NPC phase: bots rest for a few ticks, then wander to a random reachable tile near
/// their spawn. Uses the same pathfinder and collision as the player, so they obey walls.
/// </summary>
public sealed class BotSystem : ITickSystem
{
    /// <summary>Random tiles tried per decision before the bot just waits again.</summary>
    public const int MaxWanderAttempts = 10;

    private readonly Random _random;
    private readonly List<BotBrain> _brains = new();

    public BotSystem(WorldState world, Random random)
    {
        ArgumentNullException.ThrowIfNull(world);
        _random = random ?? throw new ArgumentNullException(nameof(random));

        foreach (var spawn in world.Map.Bots)
        {
            var entity = world.AddEntity(EntityKind.Bot, spawn.Name, spawn.Position);
            _brains.Add(new BotBrain(entity, spawn, NextIdle(spawn)));
        }
    }

    public TickPhase Phase => TickPhase.Npcs;

    public void Process(TickContext context)
    {
        foreach (var brain in _brains)
        {
            if (brain.Entity.HasPath)
                continue;
            if (--brain.IdleTicksLeft > 0)
                continue;

            TryStartWander(context.World.Collision, brain);
            brain.IdleTicksLeft = NextIdle(brain.Spawn);
        }
    }

    private void TryStartWander(ITileWalkability collision, BotBrain brain)
    {
        var spawn = brain.Spawn;
        for (int attempt = 0; attempt < MaxWanderAttempts; attempt++)
        {
            var target = new TilePosition(
                spawn.Position.X + _random.Next(-spawn.WanderRadius, spawn.WanderRadius + 1),
                spawn.Position.Z + _random.Next(-spawn.WanderRadius, spawn.WanderRadius + 1));
            if (!collision.IsWalkable(target))
                continue;

            var path = Pathfinder.FindPath(collision, brain.Entity.Position, target, MovementRules.MaxSearchNodes);
            if (path.ReachedGoal && path.HasSteps)
            {
                brain.Entity.SetPath(path.Steps);
                return;
            }
        }
    }

    private int NextIdle(BotSpawn spawn) => _random.Next(spawn.MinIdleTicks, spawn.MaxIdleTicks + 1);

    private sealed class BotBrain
    {
        public BotBrain(WorldEntity entity, BotSpawn spawn, int idleTicks)
        {
            Entity = entity;
            Spawn = spawn;
            IdleTicksLeft = idleTicks;
        }

        public WorldEntity Entity { get; }

        public BotSpawn Spawn { get; }

        public int IdleTicksLeft { get; set; }
    }
}
