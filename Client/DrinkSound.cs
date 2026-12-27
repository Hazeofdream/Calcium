using System.Reflection;
using Comfort.Common;
using EFT.UI;
using NLayer;
using UnityEngine;

namespace Calcium.Client;

internal static class DrinkSound
{
    private const string FileName = "minecraft-drinking.mp3";

    private static AudioClip _clip;

    public static void Play()
    {
        try
        {
            if (_clip == null)
            {
                _clip = Load();
            }

            Singleton<GUISounds>.Instance.PlaySound(_clip, volumeScale: Plugin.Volume.Value);
        }
        catch (Exception ex)
        {
            Plugin.LogSource.LogError($"Could not play {FileName}: {ex}");
        }
    }

    // The game ships without Unity's audio downloader, so the MP3 is decoded here
    private static AudioClip Load()
    {
        string folder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        using var mp3 = new MpegFile(Path.Combine(folder, FileName));

        var samples = new List<float>();
        var buffer = new float[16384];
        int read;
        while ((read = mp3.ReadSamples(buffer, 0, buffer.Length)) > 0)
        {
            samples.AddRange(buffer.AsSpan(0, read));
        }

        // The file is quiet, so bring its loudest point up to full volume
        float gain = 1f / Math.Max(samples.Max(Math.Abs), 0.01f);
        var clip = AudioClip.Create("Calcium_Drink", samples.Count / mp3.Channels, mp3.Channels, mp3.SampleRate, false);
        clip.SetData(samples.Select(s => s * gain).ToArray(), 0);
        clip.hideFlags = HideFlags.DontUnloadUnusedAsset;
        return clip;
    }
}
