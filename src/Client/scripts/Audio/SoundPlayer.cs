using Godot;

namespace Ravenscape.Client.Audio;

/// <summary>Small pool of players so overlapping sounds (a chop and an XP chime) do not cut each other off.</summary>
public partial class SoundPlayer : Node
{
    private const int PoolSize = 6;
    private readonly List<AudioStreamPlayer> _pool = new();

    public override void _Ready()
    {
        for (int i = 0; i < PoolSize; i++)
        {
            var player = new AudioStreamPlayer { VolumeDb = -6f };
            AddChild(player);
            _pool.Add(player);
        }
    }

    public void Play(AudioStream stream, float volumeDb = -6f)
    {
        var player = _pool.FirstOrDefault(p => !p.Playing) ?? _pool[0];
        player.Stream = stream;
        player.VolumeDb = volumeDb;
        player.Play();
    }
}
