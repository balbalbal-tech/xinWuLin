using Godot;
using Jianxia2.Client.World;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

public partial class Harness : Node
{
    private int _assertions;
    private void Check(bool condition, string description)
    {
        _assertions++;
        if (!condition) throw new InvalidOperationException(description);
    }

    public override async void _Ready()
    {
        var audio = new MapAmbientAudio();
        AddChild(audio);
        int exitCode = 1;
        object report;
        try
        {
            Check(AudioServer.GetDriverName() == "Dummy", "Dummy audio driver required; never use an output device");
            int verified = VerifySuppliedMaps(audio);
            VerifyEdges(audio);
            var children = audio.GetChildren().OfType<AudioStreamPlayer>().ToArray();
            audio.Free();
            Check(children.All(x => !GodotObject.IsInstanceValid(x)), "exit-tree ownership cleanup");
            report = new
            {
                result = "pass", nativeSourcesVerified = verified, assertions = _assertions,
                maps = new uint[] { 10009, 10027, 10039, 10041, 10086 }, audioDriver = AudioServer.GetDriverName(),
                shutdownFlushSeconds = .25,
                checks = new[] { "native OGG decode/length", "source pitch/loops", "source position",
                    "near/mid/far attenuation", "ignored render Y", "mute/unmute timeline", "map-switch cleanup",
                    "no-emitter map", "mute survives switch", "repeated StopAudio", "inactive/disabled/playOnAwake gates",
                    "source mute", "malformed partial-load cleanup", "exit-tree cleanup" }
            };
            exitCode = 0;
        }
        catch (Exception exception)
        {
            GD.PushError(exception.ToString());
            report = new { result = "fail", assertions = _assertions, error = exception.ToString() };
        }
        finally
        {
            if (GodotObject.IsInstanceValid(audio)) { audio.StopAudio(); audio.Free(); }
        }
        // Godot's audio thread owns deferred playback references after player/stream release.
        await ToSignal(GetTree().CreateTimer(.25), SceneTreeTimer.SignalName.Timeout);
        using (var result = Godot.FileAccess.Open("user://result.json", Godot.FileAccess.ModeFlags.Write))
            result.StoreString(JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
        if (exitCode == 0) GD.Print($"AMBIENT_PROBE_OK native_sources=75 assertions={_assertions} driver=Dummy");
        GetTree().Quit(exitCode);
    }

    private int VerifySuppliedMaps(MapAmbientAudio audio)
    {
        int verified = 0;
        var expected = new Dictionary<uint, int> { [10009] = 11, [10027] = 12, [10039] = 15, [10041] = 17, [10086] = 20 };
        foreach (var (mapId, count) in expected)
        {
            var previous = audio.GetChildren().OfType<AudioStreamPlayer>().ToArray();
            audio.LoadMap(mapId);
            Check(previous.All(x => !GodotObject.IsInstanceValid(x)), "previous players freed on map switch");
            using var doc = JsonDocument.Parse(Godot.FileAccess.GetFileAsString($"res://assets/audio/maps/{mapId}.json"));
            var sources = doc.RootElement.GetProperty("sources").EnumerateArray().ToArray();
            Check(sources.Length == count && audio.SourceCount == count && audio.LoadedVoiceCount == count, "source/voice counts");
            foreach (var source in sources)
            {
                var player = audio.GetNode<AudioStreamPlayer>("Ambient_" + source.GetProperty("sourceId").GetInt64());
                var stream = (AudioStreamOggVorbis)player.Stream;
                Check(stream.GetLength() > 0, "native OGG duration");
                Check(stream.Loop == source.GetProperty("loop").GetBoolean(), "original loop flag");
                Check(player.PitchScale == source.GetProperty("pitch").GetSingle(), "original pitch");
                var p = source.GetProperty("godotWorldPosition");
                var position = new Vector3(p[0].GetSingle(), p[1].GetSingle(), p[2].GetSingle());
                Check(player.GetMeta("source_position").AsVector3().IsEqualApprox(position), "world-position conversion retained");
                audio.UpdateListener(position + new Vector3(0, 1000, 0));
                Check(Mathf.IsEqualApprox(player.VolumeLinear, 1), "near gain and ignored artificial Y");
                var spatial = source.GetProperty("spatial");
                float min = spatial.GetProperty("minDistance").GetSingle(), max = spatial.GetProperty("maxDistance").GetSingle();
                audio.UpdateListener(position + new Vector3((min + max) / 2, 0, 0));
                Check(Math.Abs(player.VolumeLinear - .5f) < .0002, "linear midrange attenuation");
                audio.UpdateListener(position + new Vector3(max + 1, 0, 0));
                Check(player.VolumeLinear < .00001, "out-of-range gain");
                audio.UpdateListener(position);
                audio.SetMuted(true);
                Check(player.VolumeLinear < .00001 && !player.StreamPaused, "mute gain preserves timeline");
                audio.SetMuted(false);
                Check(Mathf.IsEqualApprox(player.VolumeLinear, 1), "unmute gain");
                verified++;
            }
        }
        Check(verified == 75, "all source emitters visited");
        var old = audio.GetChildren().OfType<AudioStreamPlayer>().ToArray();
        audio.LoadMap(10001);
        Check(audio.GetChildCount() == 0 && audio.LoadedVoiceCount == 0 && old.All(x => !GodotObject.IsInstanceValid(x)), "no-emitter map clears previous");
        audio.LoadMap(10086);
        audio.SetMuted(true);
        audio.LoadMap(10009);
        audio.UpdateListener(Vector3.Zero);
        Check(audio.Muted && audio.GetChildren().OfType<AudioStreamPlayer>().All(x => x.VolumeLinear < .00001), "mute survives map switch");
        audio.StopAudio();
        audio.StopAudio();
        Check(audio.LoadedVoiceCount == 0 && audio.GetChildCount() == 0, "repeated StopAudio cleanup");
        audio.SetMuted(false);
        return verified;
    }

    private void VerifyEdges(MapAmbientAudio audio)
    {
        audio.LoadMap(99999);
        Check(audio.SourceCount == 4 && audio.LoadedVoiceCount == 1, "inactive/disabled/playOnAwake gates");
        var player = audio.GetChildren().OfType<AudioStreamPlayer>().Single();
        audio.UpdateListener(player.GetMeta("source_position").AsVector3());
        Check(player.VolumeLinear < .00001 && !player.StreamPaused, "source mute without timeline pause");
        bool rejected = false;
        try { audio.LoadMap(99998); }
        catch (KeyNotFoundException) { rejected = true; }
        Check(rejected && audio.LoadedVoiceCount == 0 && audio.GetChildCount() == 0, "malformed partial-load cleanup");
        audio.LoadMap(10009); // Exit-tree cleanup is tested with live native voices.
    }
}
