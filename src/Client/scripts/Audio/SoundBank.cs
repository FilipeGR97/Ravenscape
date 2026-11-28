using Godot;

namespace Ravenscape.Client.Audio;

/// <summary>
/// Placeholder sound effects synthesised in code, so there is feedback now without any
/// third-party asset (and nothing to license). Replaced by real sounds in Patch 10.
/// </summary>
public static class SoundBank
{
    private const int MixRate = 22050;

    public static AudioStreamWav Chop { get; } = Thud(frequency: 140f, seconds: 0.12f, noise: 0.7f);

    public static AudioStreamWav Pick { get; } = Thud(frequency: 900f, seconds: 0.08f, noise: 0.35f);

    public static AudioStreamWav Gain { get; } = Notes(new[] { 660f, 880f }, noteSeconds: 0.07f);

    public static AudioStreamWav LevelUp { get; } = Notes(new[] { 523f, 659f, 784f, 1047f }, noteSeconds: 0.13f);

    public static AudioStreamWav FireLit { get; } = Thud(frequency: 70f, seconds: 0.35f, noise: 0.95f);

    /// <summary>A short percussive hit: a decaying tone mixed with noise.</summary>
    private static AudioStreamWav Thud(float frequency, float seconds, float noise)
    {
        var random = new Random(7); // Fixed seed: the sound is the same every run.
        int count = (int)(MixRate * seconds);
        var samples = new float[count];
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)MixRate;
            float envelope = Mathf.Exp(-t * 30f);
            float tone = Mathf.Sin(Mathf.Tau * frequency * t);
            float hiss = ((float)random.NextDouble() * 2f) - 1f;
            samples[i] = envelope * Mathf.Lerp(tone, hiss, noise) * 0.6f;
        }

        return ToWav(samples);
    }

    /// <summary>A rising sequence of soft notes.</summary>
    private static AudioStreamWav Notes(float[] frequencies, float noteSeconds)
    {
        int perNote = (int)(MixRate * noteSeconds);
        var samples = new float[perNote * frequencies.Length];
        for (int n = 0; n < frequencies.Length; n++)
        {
            for (int i = 0; i < perNote; i++)
            {
                float t = i / (float)MixRate;
                float envelope = Mathf.Min(1f, t * 200f) * Mathf.Exp(-t * 8f);
                samples[(n * perNote) + i] = Mathf.Sin(Mathf.Tau * frequencies[n] * t) * envelope * 0.35f;
            }
        }

        return ToWav(samples);
    }

    private static AudioStreamWav ToWav(float[] samples)
    {
        var bytes = new byte[samples.Length * 2];
        for (int i = 0; i < samples.Length; i++)
        {
            short value = (short)(Mathf.Clamp(samples[i], -1f, 1f) * short.MaxValue);
            bytes[i * 2] = (byte)(value & 0xFF);
            bytes[(i * 2) + 1] = (byte)((value >> 8) & 0xFF);
        }

        return new AudioStreamWav
        {
            Format = AudioStreamWav.FormatEnum.Format16Bits,
            MixRate = MixRate,
            Stereo = false,
            Data = bytes,
        };
    }
}
