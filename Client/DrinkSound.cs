using System.Reflection;
using Comfort.Common;
using EFT.UI;
using NLayer;
using UnityEngine;

namespace Calcium.Client;

internal static class DrinkSound
{
    private const string FileName = "minecraft-drinking.mp3";

    // The carton is raised within a second of the drink starting. The file itself opens with 0.1 seconds of silence.
    private const float RaiseSeconds = 0.9f;

    // The carton stays in view this long after the drink ends
    private const float LowerSeconds = 0.4f;

    private static readonly Dictionary<int, AudioClip> Clips = [];

    private static float[] _samples;
    private static int _channels;
    private static int _sampleRate;
    private static AudioSource _source;

    /// <summary>Plays the sound once, right away.</summary>
    public static void Play() => Play(0f, 0f);

    /// <summary>Plays the sound for as long as the carton is raised.</summary>
    public static void PlayWithAnimation(float drinkSeconds) =>
        Play(RaiseSeconds, drinkSeconds - RaiseSeconds + LowerSeconds);

    public static void Stop()
    {
        if (_source != null)
        {
            _source.Stop();
        }
    }

    private static void Play(float delay, float duration)
    {
        try
        {
            if (_source == null)
            {
                var gameObject = new GameObject("Calcium_Drink");
                UnityEngine.Object.DontDestroyOnLoad(gameObject);
                _source = gameObject.AddComponent<AudioSource>();
            }

            _source.outputAudioMixerGroup = Singleton<GUISounds>.Instance._uiMixerGroup;
            _source.volume = Plugin.Volume.Value;
            _source.clip = GetClip(duration);
            _source.PlayDelayed(delay);
        }
        catch (Exception ex)
        {
            Plugin.LogSource.LogError($"Could not play {FileName}: {ex}");
        }
    }

    private static AudioClip GetClip(float duration)
    {
        if (_samples == null)
        {
            LoadSamples();
        }

        int extraGulps = GulpLoop.CountExtra((float)_samples.Length / _channels / _sampleRate, duration);
        if (!Clips.TryGetValue(extraGulps, out var clip) || clip == null)
        {
            var samples = GulpLoop.Extend(_samples, _channels, _sampleRate, extraGulps);
            clip = AudioClip.Create("Calcium_Drink", samples.Length / _channels, _channels, _sampleRate, false);
            clip.SetData(samples, 0);
            clip.hideFlags = HideFlags.DontUnloadUnusedAsset;
            Clips[extraGulps] = clip;
        }

        return clip;
    }

    // The game ships without Unity's audio downloader, so the MP3 is decoded here
    private static void LoadSamples()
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
        _channels = mp3.Channels;
        _sampleRate = mp3.SampleRate;
        _samples = samples.Select(s => s * gain).ToArray();
    }
}
