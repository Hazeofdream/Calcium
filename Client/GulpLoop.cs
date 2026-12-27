namespace Calcium.Client;

/// <summary>Lengthens the drinking sound by repeating its gulps, which are 0.2 seconds apart.</summary>
internal static class GulpLoop
{
    private const int GulpsPerSecond = 5;

    // The quiet moment between two gulps, shortly before the sound fades out
    private const float LoopEndSeconds = 1.26f;

    public static int CountExtra(float soundSeconds, float wantedSeconds) =>
        Math.Max(0, (int)MathF.Round((wantedSeconds - soundSeconds) * GulpsPerSecond));

    public static float[] Extend(float[] sound, int channels, int sampleRate, int extraGulps)
    {
        int gulp = sampleRate / GulpsPerSecond * channels;
        int loopEnd = (int)(sampleRate * LoopEndSeconds) * channels;
        int fade = sampleRate / 100 * channels;
        if (extraGulps == 0 || sound.Length < loopEnd + fade)
        {
            return sound;
        }

        var result = new List<float>(sound.Length + extraGulps * gulp);
        result.AddRange(sound.AsSpan(0, loopEnd));
        while (extraGulps > 0)
        {
            int gulps = Math.Min(extraGulps, GulpsPerSecond);
            int start = loopEnd - gulps * gulp;

            // Crossfade into the repeat so it doesn't click
            for (int i = 0; i < fade; i++)
            {
                float blend = (float)i / fade;
                result.Add(sound[loopEnd + i] * (1f - blend) + sound[start + i] * blend);
            }

            result.AddRange(sound.AsSpan(start + fade, gulps * gulp - fade));
            extraGulps -= gulps;
        }

        result.AddRange(sound.AsSpan(loopEnd));
        return result.ToArray();
    }
}
