using Godot;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace Jianxia2.Client.World;

/// <summary>
/// Original scene AudioSources, with player-ground distance attenuation for the
/// flattened map projection. Presentation only; no network or simulation state.
/// </summary>
public partial class MapAmbientAudio : Node
{
    private readonly List<Voice> _voices = new();
    private bool _muted, _hasListener;
    private Vector3 _listener;
    public uint MapId { get; private set; }
    public int SourceCount { get; private set; }
    public int LoadedVoiceCount => _voices.Count;
    public int PlayingVoiceCount
    {
        get { int count = 0; foreach (var v in _voices) if (v.Player.Playing) count++; return count; }
    }
    public bool Muted => _muted;

    private readonly record struct Key(float Time, float Value, float InSlope, float OutSlope);
    private sealed class Voice
    {
        public required AudioStreamPlayer Player;
        public required AudioStreamOggVorbis Stream;
        public Vector3 Position;
        public float Volume, MinDistance, MaxDistance;
        public int RolloffMode;
        public bool SourceMuted;
        public Key[] Rolloff = Array.Empty<Key>(), SpatialBlend = Array.Empty<Key>();
    }

    /// <summary>Stops/releases the previous map before loading enabled, active, play-on-awake sources.</summary>
    public void LoadMap(uint mapId)
    {
        StopAudio();
        MapId = mapId;
        string manifest = $"res://assets/audio/maps/{mapId}.json";
        if (!Godot.FileAccess.FileExists(manifest)) return; // Source scenes without emitters are silent.
        if (!IsInsideTree()) throw new InvalidOperationException("Add MapAmbientAudio to the scene tree before LoadMap.");
        AudioStreamOggVorbis? pendingStream = null;
        AudioStreamPlayer? pendingPlayer = null;
        try
        {
            using var doc = JsonDocument.Parse(Godot.FileAccess.GetFileAsString(manifest));
            var root = doc.RootElement;
            if (root.GetProperty("schemaVersion").GetInt32() != 1 || root.GetProperty("mapId").GetUInt32() != mapId)
                throw new InvalidOperationException("Ambient-audio map identity/schema mismatch.");
            foreach (var source in root.GetProperty("sources").EnumerateArray())
            {
                SourceCount++;
                if (!source.GetProperty("enabled").GetBoolean() || !source.GetProperty("activeInHierarchy").GetBoolean()
                    || !source.GetProperty("playOnAwake").GetBoolean()) continue;
                var clip = source.GetProperty("clip");
                if (clip.ValueKind == JsonValueKind.Null) continue;
                string path = clip.GetProperty("path").GetString() ?? "";
                if (!path.StartsWith("res://assets/audio/", StringComparison.Ordinal) || !path.EndsWith(".ogg", StringComparison.OrdinalIgnoreCase)
                    || path.Contains("..", StringComparison.Ordinal)) throw new InvalidOperationException("Invalid ambient clip path.");
                // Raw OGG loading gives this voice its own stream: loop state never mutates a shared resource.
                var bytes = Godot.FileAccess.GetFileAsBytes(path);
                var stream = AudioStreamOggVorbis.LoadFromBuffer(bytes);
                pendingStream = stream;
                if (stream is null) throw new InvalidOperationException("Cannot decode original ambient OGG: " + path);
                stream.Loop = source.GetProperty("loop").GetBoolean();
                var spatial = source.GetProperty("spatial");
                var p = source.GetProperty("godotWorldPosition");
                var player = new AudioStreamPlayer();
                pendingPlayer = player;
                player.Name = "Ambient_" + source.GetProperty("sourceId").GetInt64();
                player.Stream = stream;
                player.VolumeLinear = 0;
                player.PitchScale = Mathf.Clamp(source.GetProperty("pitch").GetSingle(), .01f, 4f);
                player.MaxPolyphony = 1;
                var voice = new Voice
                {
                    Player = player, Stream = stream,
                    Position = new Vector3(p[0].GetSingle(), p[1].GetSingle(), p[2].GetSingle()),
                    Volume = Mathf.Clamp(source.GetProperty("volume").GetSingle(), 0, 1),
                    SourceMuted = source.GetProperty("mute").GetBoolean(),
                    MinDistance = Math.Max(.0001f, spatial.GetProperty("minDistance").GetSingle()),
                    MaxDistance = Math.Max(.0001f, spatial.GetProperty("maxDistance").GetSingle()),
                    RolloffMode = spatial.GetProperty("rolloffMode").GetInt32(),
                    Rolloff = ReadCurve(spatial.GetProperty("rolloffCurve")),
                    SpatialBlend = ReadCurve(spatial.GetProperty("spatialBlendCurve")),
                };
                _voices.Add(voice); // Registered before entering tree/play, so exceptional cleanup owns it too.
                pendingPlayer = null; pendingStream = null;
                AddChild(player);
                player.SetMeta("source_clip", path);
                player.SetMeta("source_position", voice.Position);
                player.Play(); // Original one-shots stay one-shots, even if initially outside audible range.
            }
            ApplyVolumes();
        }
        catch
        {
            if (pendingPlayer is not null && GodotObject.IsInstanceValid(pendingPlayer))
            {
                pendingPlayer.Stream = null;
                pendingPlayer.Free();
            }
            pendingStream?.Dispose();
            StopAudio();
            throw;
        }
    }

    /// <summary>Call using the local player's Godot world position; Y is deliberately excluded from distance.</summary>
    public void UpdateListener(Vector3 position)
    {
        if (!position.IsFinite()) return;
        _listener = position;
        _hasListener = true;
        ApplyVolumes();
    }

    /// <summary>Mute gain without pausing or restarting source timelines, matching AudioSource mute semantics.</summary>
    public void SetMuted(bool muted)
    {
        _muted = muted;
        ApplyVolumes();
    }

    private void ApplyVolumes()
    {
        foreach (var voice in _voices)
        {
            float gain = 0;
            if (!_muted && !voice.SourceMuted && _hasListener)
            {
                float distance = new Vector2(voice.Position.X - _listener.X, voice.Position.Z - _listener.Z).Length();
                float normalizedDistance = distance / voice.MaxDistance;
                float spatialBlend = Mathf.Clamp(Evaluate(voice.SpatialBlend, normalizedDistance, 1), 0, 1);
                float attenuation = Attenuation(voice, distance);
                gain = voice.Volume * Mathf.Lerp(1, attenuation, spatialBlend);
            }
            voice.Player.VolumeLinear = Mathf.Clamp(gain, 0, 1);
        }
    }

    private static float Attenuation(Voice voice, float distance)
    {
        if (distance <= voice.MinDistance) return 1;
        if (voice.MaxDistance <= voice.MinDistance) return 0;
        return voice.RolloffMode switch
        {
            1 => Mathf.Clamp(1 - (distance - voice.MinDistance) / (voice.MaxDistance - voice.MinDistance), 0, 1),
            // This branch is documented as a Godot adaptation; the 75 supplied sources all use linear mode.
            0 => voice.MinDistance / Math.Max(voice.MinDistance, Math.Min(distance, voice.MaxDistance)),
            2 => Mathf.Clamp(Evaluate(voice.Rolloff, Mathf.Clamp(distance / voice.MaxDistance, 0, 1), 0), 0, 1),
            _ => 0,
        };
    }

    private static Key[] ReadCurve(JsonElement curve)
    {
        if (!curve.TryGetProperty("m_Curve", out var values)) return Array.Empty<Key>();
        var keys = new List<Key>();
        foreach (var key in values.EnumerateArray())
            keys.Add(new Key(key.GetProperty("time").GetSingle(), key.GetProperty("value").GetSingle(),
                key.GetProperty("inSlope").GetSingle(), key.GetProperty("outSlope").GetSingle()));
        keys.Sort((a, b) => a.Time.CompareTo(b.Time));
        return keys.ToArray();
    }

    private static float Evaluate(Key[] keys, float time, float fallback)
    {
        if (keys.Length == 0) return fallback;
        if (time <= keys[0].Time) return keys[0].Value;
        for (int i = 1; i < keys.Length; i++)
        {
            var a = keys[i - 1]; var b = keys[i];
            if (time > b.Time) continue;
            float duration = b.Time - a.Time;
            if (duration <= 0) return b.Value;
            if (!float.IsFinite(a.OutSlope) || !float.IsFinite(b.InSlope)) return a.Value;
            float t = (time - a.Time) / duration, t2 = t * t, t3 = t2 * t;
            return (2 * t3 - 3 * t2 + 1) * a.Value + (t3 - 2 * t2 + t) * duration * a.OutSlope
                + (-2 * t3 + 3 * t2) * b.Value + (t3 - t2) * duration * b.InSlope;
        }
        return keys[^1].Value;
    }

    /// <summary>Synchronously detaches players and disposes every owned OGG stream. Safe to call repeatedly.</summary>
    public void StopAudio()
    {
        foreach (var voice in _voices)
        {
            if (GodotObject.IsInstanceValid(voice.Player))
            {
                voice.Player.Stop();
                voice.Player.Stream = null;
                voice.Player.Free();
            }
            voice.Stream.Dispose();
        }
        _voices.Clear();
        SourceCount = 0;
        MapId = 0;
        _hasListener = false;
    }

    public override void _ExitTree() => StopAudio();
}
