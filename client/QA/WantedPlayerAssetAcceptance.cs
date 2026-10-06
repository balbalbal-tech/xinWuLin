using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using System.Security.Cryptography;
using System.Text.Json;

namespace Jianxia2.Client.QA;

// Recovery QA only: the accepted original player model on a neutral canvas.
// This is not a wanted NPC, game map, combat simulation, or UI substitute.
// It intentionally needs no fonts or missing original UI atlas resources.
public partial class WantedPlayerAssetAcceptance : Node3D
{
    public override async void _Ready()
    {
        int assertions = 0;
        string output = OS.GetEnvironment("WANTED_PLAYER_ASSET_QA_OUTPUT");
        var clips = new Dictionary<string, double>();
        var captures = new List<object>();
        ActorView? actor = null;
        void Check(bool value, string name)
        {
            assertions++;
            if (!value) throw new InvalidOperationException(name);
            GD.Print("PASS PLAYER_ASSET_RECOVERY " + name);
        }
        async Task Frame() => await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        async Task Hold(double seconds)
        {
            double elapsed = 0;
            while (elapsed < seconds) { await Frame(); elapsed += GetProcessDeltaTime(); }
        }
        try
        {
            Check(output.Length > 0, "output_directory_explicit");
            output = Path.GetFullPath(output); Directory.CreateDirectory(output);
            Check(DisplayServer.GetName() != "headless", "real_rendering_required");
            TrainingAssets.Verify(ProjectSettings.GlobalizePath("res://"), CancellationToken.None);
            Check(true, "six_original_player_files_hash_verified");
            AddChild(new WorldEnvironment { Environment = new Godot.Environment
            {
                BackgroundMode = Godot.Environment.BGMode.Color,
                BackgroundColor = new Color("15252b"),
                AmbientLightSource = Godot.Environment.AmbientSource.Color,
                AmbientLightColor = Colors.White, AmbientLightEnergy = 1
            }});
            AddChild(new SourceRenderOrder());
            AddChild(new Camera3D { Projection = Camera3D.ProjectionType.Orthogonal,
                Size = 3.5f, Near = .001f, Far = 30,
                RotationDegrees = new(-90, 0, 0), Position = new(0, 14, -.55f), Current = true });
            actor = new ActorView(); AddChild(actor);
            actor.Initialize(1, "", TrainingAssets.Model, Colors.White, nativePresentation: true);
            actor.UpdateState(new(0, 0, 0), false, false, snap: true);
            actor.SetSourceScale(1.5f); actor.SetSourceHeading(270);
            Check(actor.SourceMeshCount == 4, "original_four_part_avatar_loaded");
            Check(actor.ModelPath == TrainingAssets.Model && actor.NativePresentation, "no_substitute_model_or_ui");
            foreach (string clip in new[] { "idle", "attack", "hurt", "death" })
            {
                double duration = actor.TrainingClipLength(clip); clips.Add(clip, duration);
                actor.PlayTrainingClip(clip);
                Check(actor.TrainingPlaybackPosition <= .001, clip + "_starts_at_zero");
                await Hold(duration * .4);
                Check(actor.CurrentClip == clip && actor.TrainingPlaybackPosition > 0, clip + "_advances_in_engine");
                await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                using var pixels = GetViewport().GetTexture().GetImage();
                Check(!pixels.IsEmpty() && pixels.GetWidth() >= 800, clip + "_viewport_exists");
                var colors = new HashSet<uint>();
                for (int y = 0; y < pixels.GetHeight(); y += 4)
                    for (int x = 0; x < pixels.GetWidth(); x += 4) colors.Add(pixels.GetPixel(x, y).ToRgba32());
                Check(colors.Count > 32, clip + "_contains_rendered_model_pixels");
                string file = "original-player-" + clip + ".png";
                Check(pixels.SavePng(Path.Combine(output, file)) == Error.Ok, clip + "_capture_saved");
                captures.Add(new { file, clip, duration, position = actor.TrainingPlaybackPosition,
                    sampledColors = colors.Count, frame = Engine.GetProcessFrames(),
                    pixelSha256 = Convert.ToHexString(SHA256.HashData(pixels.GetData())).ToLowerInvariant() });
                actor.PlayTrainingClip(clip);
                Check(actor.TrainingPlaybackPosition <= .001, clip + "_repeat_restarts_at_zero");
                if (clip != "idle")
                {
                    await Hold(duration + .15);
                    double ended = actor.TrainingPlaybackPosition; await Hold(.1);
                    Check(actor.CurrentClip == clip && Math.Abs(actor.TrainingPlaybackPosition - ended) < .002,
                        clip + "_nonlooping_clip_stays_finished");
                }
            }
            actor.PlayTrainingClip("idle");
            Check(!actor.Dead, "idle_resets_presentation_death_flag");
            Release(actor); actor = null; await Frame();
            SourceModelLoader.Clear();
            Check(SourceModelLoader.CachedModelCount == 0, "model_cache_released");
            File.WriteAllText(Path.Combine(output, "player-asset-report.json"), JsonSerializer.Serialize(new
            {
                success = true, assertions, engine = Engine.GetVersionInfo()["string"].AsString(),
                display = DisplayServer.GetName(), clips, captures,
                limit = "Original-player recovery QA only. Neutral inspection canvas, no formal monster, server combat, game coordinates, login UI, or end-to-end acceptance. Original UI/font assets remain a separate prerequisite."
            }, new JsonSerializerOptions { WriteIndented = true }) + "\n");
            GetTree().Quit(0);
        }
        catch (Exception error)
        {
            GD.PrintErr("PLAYER_ASSET_RECOVERY_FAILED " + error);
            if (output.Length > 0 && Directory.Exists(output))
                File.WriteAllText(Path.Combine(output, "player-asset-report.json"), JsonSerializer.Serialize(new
                { success = false, assertions, error = error.GetType().Name, reason = error.Message, clips, captures }));
            if (actor is not null && GodotObject.IsInstanceValid(actor)) Release(actor);
            SourceModelLoader.Clear(); GetTree().Quit(1);
        }
    }
    private static void Release(Node node)
    {
        static void Forget(Node value)
        {
            if (value is MeshInstance3D mesh) SourceRenderOrder.Forget(mesh);
            foreach (Node child in value.GetChildren()) Forget(child);
        }
        Forget(node); node.GetParent()?.RemoveChild(node); node.QueueFree();
    }
}
