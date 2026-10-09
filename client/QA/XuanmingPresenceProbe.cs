using Godot;
using System.IO;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.QA;

// Actual native source loading; supplied World is a test fixture, not a live Host claim.
// Each omitted asset/manifest and exact-restored case must run in a fresh isolated process.
public partial class XuanmingPresenceProbe : Node
{
    public override async void _Ready()
    {
        var view = new AdventureView(); AddChild(view); int count = 0;
        void Check(bool condition, string name) { if (!condition) throw new InvalidOperationException(name); count++; GD.Print("PASS XUANMING_PRESENCE " + name); }
        try
        {
            string runId = OS.GetEnvironment("XUANMING_RUN_ID");
            Check(runId.Length == 32 && runId.All(char.IsAsciiHexDigit), "fresh_process_run_identity");
            string missing = OS.GetEnvironment("XUANMING_MISSING_ASSET");
            bool missingManifest = OS.GetEnvironment("XUANMING_MISSING_NATIVE_MANIFEST") == "1";
            string project = ProjectSettings.GlobalizePath("res://");
            if (missing.Length != 0)
            {
                Check(missing is "npc_10052.gltf" or "npc_10052.bin" or "textures/bed17843a58ed6a5.png", "known_missing_dependency");
                bool exactFailure = false;
                try { FactionTravelAssets.VerifyNpcs(project, 204, CancellationToken.None); }
                catch (InvalidDataException e) { exactFailure = e.Message.Contains("assets/characters/" + missing, StringComparison.Ordinal); }
                Check(exactFailure, "actual_asset_reader_names_missing_dependency");
            }
            var profile = AdventureMapProfiles.Shaolin;
            var position = new Vec3((float)(profile.AnchorX + .32 * (1501 - profile.AnchorGsX)), 0, (float)(profile.AnchorZ - .16 * (3328 - profile.AnchorGsY)));
            var player = new AdventurePlayerSummary { CharacterId = 1, CharacterGeneration = 1, Revision = 1, AppearanceId = 1011, Gender = "male", Hp = 100, MaxHp = 100 };
            var actor = new BusinessActorState { CharacterId = 1, Generation = 1, Revision = 1, GsMap = 204, Name = "玄明原资源检查", Level = 1, Adventure = player };
            var movement = new AdventureMovementState { CharacterId = 1, CharacterGeneration = 1, PositionRevision = 1, Session = new('a', 32),
                PolicyId = profile.Policy, PolicyVersion = profile.Version, NavigationSha256 = profile.NavigationHash, GsMap = 204, ClientMap = 10007,
                XQ16 = 1501L * 65536, YQ16 = 3328L * 65536, Position = position, Destination = position, Saved = true, Speed = 4 };
            var xuanming = new AdventureVisibleNpc(FactionTravelAssets.XuanmingKey, "玄明", "npc_10052", new(84.71839904785156f, 0, 75.4999008178711f), 180, false, false);
            var world = new AdventureWorldState { CharacterId = 1, CharacterGeneration = 1, Sequence = 1, PolicyId = profile.Policy,
                PolicyVersion = profile.Version, NavigationSha256 = profile.NavigationHash, GsMap = 204, ClientMap = 10007, MapName = "少林", Saved = true,
                Self = player, Movement = movement, Npcs = [
                    new(FactionTravelAssets.ReturnKey, "净圆", "npc_10048", new(73.77429962158203f, 0, 52.20989990234375f), 180, false, true),
                    new(FactionTravelAssets.XuanciKey, "玄慈", "npc_10018", new(102.88800048828125f, 0, 70.89469909667969f), 180, false, true), xuanming] };
            view.Apply(actor, movement, 7, "initial"); var deadline = DateTime.UtcNow.AddSeconds(120);
            while (view.Phase == "loading")
            { if (DateTime.UtcNow > deadline) throw new TimeoutException("actual_native_build"); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
            if (missing.Length != 0)
            {
                Check(view.Phase == "failed" && !view.IsReady && !view.ReadyFor(movement, 7, "initial"), "missing_xuanming_resource_denies_ready:" + missing);
            }
            else
            {
                Check(view.IsReady && view.Map?.MapId == 10007 && view.Player?.SourceMeshCount > 0, "actual_shaolin_geometry_native_player");
                Check(!view.ReadyFor(movement, 7, "initial"), "delayed_world_never_ready");
                view.ApplyWorld(world with { Movement = movement with { Session = new('b', 32) } });
                Check(!view.ReadyFor(movement, 7, "initial"), "stale_world_never_ready");
                view.ApplyWorld(world);
                if (missingManifest)
                {
                    Check(view.Phase == "failed" && !view.IsReady && !view.ReadyFor(movement, 7, "initial"), "native_manifest_omission_denies_ready");
                    Check(SourceModelLoader.LastError.Contains("model-not-in-source-manifest", StringComparison.Ordinal), "real_native_manifest_gate_refused_model");
                }
                else
                {
                    Check(view.ReadyFor(movement, 7, "initial"), "three_original_native_npcs_loaded_before_ready");
                    var found = Descendants(view).OfType<ActorView>().Where(a => a.EntityId == 15285).ToArray();
                    Check(found.Length == 1, "one_source_spawn_15285"); var native = found.Single();
                    Check(native.NativePresentation && native.SourceMeshCount > 0 && native.ModelPath == "res://assets/characters/npc_10052.gltf", "real_xuanming_mesh");
                    Check(native.SourceHeadingDegrees == 180 && native.CurrentClip == "idle", "source_heading_and_idle");
                    Check(Descendants(native).OfType<Label3D>().Any(label => label.Text == "玄明"), "source_name_label");
                    Check(!xuanming.CanContact && !xuanming.InteractionImplemented, "fixture_remains_display_only");
                    Check(!view.ReadyFor(movement, 8, "initial") && !view.ReadyFor(movement, 7, new('c', 64)), "owner_and_epoch_fenced");
                }
            }
            view.Clear(false); Check(!view.ReadyFor(movement, 7, "initial"), "retired_view_never_ready");
            GD.Print($"XUANMING_PRESENCE_NATIVE_PASS checks={count} missingAsset={missing} missingManifest={missingManifest} native=true host=false syntheticWorld=true runId={runId} processId={System.Environment.ProcessId}");
            GetTree().Quit(0);
        }
        catch (Exception e) { GD.PrintErr("XUANMING_PRESENCE_NATIVE_FAILED " + e); GetTree().Quit(1); }
    }
    private static IEnumerable<Node> Descendants(Node node)
    { foreach (Node child in node.GetChildren()) { yield return child; foreach (Node item in Descendants(child)) yield return item; } }
}
