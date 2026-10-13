using Godot;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.QA;

// Synthetic wire observations + actual production View, original map and five
// original models. No network/Host, damage calculation, forced GC or fake mesh.
public partial class CombatTestMonsterViewProbe : Node
{
    private readonly List<string> _checks = [];
    private string _output = "";
    private void Check(bool pass, string name)
    { if (!pass) throw new InvalidOperationException(name); _checks.Add(name); GD.Print("PASS " + name); }
    private async Task Frames() { await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
    private static CombatTestCombatSnapshot Combat(CombatTestState s) => s.Combat ?? throw new InvalidDataException("qa_combat_missing");
    private static CombatTestMonsterFrame Frame(AdventureView view) => view.QaCombatFrame ?? throw new InvalidDataException("qa_frame_missing");
    private static string Sha(string path) => Convert.ToHexString(SHA256.HashData(System.IO.File.ReadAllBytes(path))).ToLowerInvariant();
    private static CombatTestState Snapshot(long revision, int generation = 1)
    {
        string[] names = ["小白兔", "小灰兔", "小黑兔", "无赖", "小野猪"];
        // Synthetic DTO coordinates are based on the published bounded test
        // deployment, not original raw GS spawn fidelity or client authority.
        Vec3[] positions = [new(42.62778f,0,48.60556f),new(44.8125f,0,51.82084f),new(46.375f,0,53.30834f),new(39.5f,0,53.09f),new(40.29583f,0,47.15417f)];
        return new() { Enabled = true, CharacterId = 7, Generation = 1, Map = 105, Revision = revision,
            ActorRevision = revision, PlayerRevision = revision, Combat = new() { Epoch = new string('a',32),
                GsMap = 105, ClientMap = 10008, RulesSha256 = new string('b',64), SourceCatalogSha256 = new string('c',64),
                Monsters = names.Select((name,i) => new CombatTestMonsterSnapshot { EntityId = 105001+i, Generation = generation, Revision = 1,
                    TemplateKey = name, SourceKey = "sort"+i, Name = name, ModelResource = CombatTestMonsterProjection.ModelForTemplate(name) ?? throw new InvalidDataException("fixture_model_binding_missing"),
                    Position = positions[i], Level = 2, Hp = 100+i, MaxHp = 100+i }).ToArray() } };
    }
    public override async void _Ready()
    {
        AdventureView? view = null;
        try
        {
            _output = System.Environment.GetEnvironmentVariable("COMBAT_TEST_MONSTER_OUTPUT") ?? ProjectSettings.GlobalizePath("user://combat-monster-view-probe");
            Directory.CreateDirectory(_output);
            var profile = AdventureMapProfiles.Find(105,10008) ?? throw new InvalidDataException("real_combat_map_profile_missing");
            var movement = new AdventureMovementState { CharacterId = 7, CharacterGeneration = 1, Session = "qa-movement-one",
                GsMap = 105, ClientMap = 10008, PolicyId = profile.Policy, PolicyVersion = profile.Version,
                NavigationSha256 = profile.NavigationHash, Position = new(43.047934f,0,50.666993f), Speed = 4 };
            var state = Snapshot(1); const string mapEpoch = "qa-map-one";
            view = new AdventureView(); AddChild(view); view.QaBeginMonsterView(movement,1,mapEpoch); long epoch = view.LoadEpoch;
            Check(view.ApplyCombatTest(state,movement,1,mapEpoch,epoch), "matching_loading_snapshot_cached");
            Check(!view.CombatTestActorsReady && view.QaCombatActorReferences().Length == 0, "no_native_monsters_before_geometry");
            view.QaPublishMonsterGeometry(); await Frames();
            Check(view.CombatTestActorsReady, "five_real_native_monsters_ready");
            var actualMap = view.Map ?? throw new InvalidDataException("actual_native_map_missing");
            var originalActors = view.QaCombatActorReferences(); Check(originalActors.Length == 5, "exactly_five_native_actors");
            for (int i=0;i<5;i++)
            {
                var actor = originalActors[i]; var monster = Combat(state).Monsters[i];
                Check(actor.NativePresentation && actor.SourceMeshCount > 0 && actor.ModelPath == "res://assets/characters/"+monster.ModelResource+".gltf", "actual_original_model_"+i);
                Check(actor.EntityId == monster.EntityId && actor.DesiredPosition == actualMap.RenderActorPosition(monster.Position), "identity_and_original_map_ground_projection_"+i);
                Check(view.QaCombatLabel(monster.EntityId).Contains(monster.Name) && actor.OverheadHealth?.State is { } hp && hp.Hp == monster.Hp && hp.MaxHp == monster.MaxHp, "server_name_and_hp_bar_"+i);
                Check(actor.SourceHeadingDegrees == 0 && Frame(view).Monsters[i].HeadingDegrees is null, "model_default_not_server_heading_"+i);
                Vector2 point = view.CombatTestTargetScreenPoint(monster.EntityId) ?? throw new InvalidDataException("actual_mesh_screen_bounds_missing");
                Check(view.TryHitCombatTest(point,out var hit) && hit.EntityId == monster.EntityId, "real_mesh_hit_selection_"+i);
                Check(view.SelectCombatTestTarget(hit) && view.SelectedCombatTestTarget == hit, "selection_only_observation_reference_"+i);
            }
            var selected = view.SelectedCombatTestTarget ?? throw new InvalidDataException("selection_missing");
            var currentFrame = Frame(view);
            Check(!view.ApplyCombatTest(Snapshot(100),movement,1,mapEpoch,epoch-1) && ReferenceEquals(Frame(view),currentFrame), "late_view_epoch_cannot_change_current_frame");
            Check(!view.ApplyCombatTest(Snapshot(100),movement with { Session="old-session" },1,mapEpoch,epoch), "late_movement_session_rejected");
            Check(!view.ApplyCombatTest(Snapshot(100),movement,2,mapEpoch,epoch), "late_authentication_rejected");
            Check(!view.ApplyCombatTest(Snapshot(100),movement,1,"old-map",epoch), "late_map_epoch_rejected");
            Check(view.SelectedCombatTestTarget == selected, "late_contexts_preserve_selection");
            var dead = Snapshot(2); dead = dead with { Combat = Combat(dead) with { Monsters = Combat(dead).Monsters.Select((m,i) => i==4 ? m with { Hp=0,Lifecycle="dead",Revision=2 } : m).ToArray() } };
            Check(view.ApplyCombatTest(dead,movement,1,mapEpoch,epoch), "server_death_snapshot_admitted");
            Check(originalActors[4].Dead && originalActors[4].CurrentClip == "death" && view.SelectedCombatTestTarget is null, "terminal_original_death_pose_and_selection_retired");
            Check(!view.SelectCombatTestTarget(selected), "dead_target_selection_rejected");
            Check(view.ApplyCombatTest(Snapshot(3,2),movement,1,mapEpoch,epoch), "server_reset_rebuilds_generation");
            await Frames();
            Check(originalActors.All(a => !GodotObject.IsInstanceValid(a)), "old_generation_native_nodes_freed_after_two_frames");
            Check(view.CombatTestActorsReady && view.SelectedCombatTestTarget is null, "new_generation_ready_without_auto_selection");
            var resetActors = view.QaCombatActorReferences();
            Check(!view.SelectCombatTestTarget(selected), "old_generation_reference_rejected");
            Vector2 retryPoint = view.CombatTestTargetScreenPoint(105005) ?? throw new InvalidDataException("retry_target_bounds_missing");
            Check(view.TryHitCombatTest(retryPoint,out var retryTarget) && view.SelectCombatTestTarget(retryTarget), "current_generation_selected_before_scene_retry");
            VerifyMissingOriginalPng(Frame(view));
            view.Clear(false); await Frames();
            Check(resetActors.All(a => !GodotObject.IsInstanceValid(a)), "clear_frees_native_actor_nodes_after_two_frames");
            Check(!view.ApplyCombatTest(Snapshot(999),movement,1,mapEpoch,epoch) && view.QaCombatActorReferences().Length == 0, "late_reply_after_clear_cannot_recreate_monsters");
            view.QaBeginMonsterView(movement,1,mapEpoch); long replacementEpoch = view.LoadEpoch;
            Check(replacementEpoch != epoch, "same_session_scene_retry_gets_new_view_epoch");
            Check(!view.ApplyCombatTest(Snapshot(3,2),movement,1,mapEpoch,epoch) && view.QaCombatFrame is null, "old_epoch_reply_cannot_seed_replacement_scene");
            Check(view.ApplyCombatTest(Snapshot(3,2),movement,1,mapEpoch,replacementEpoch), "new_captured_epoch_can_seed_replacement");
            view.QaPublishMonsterGeometry(); await Frames();
            Check(view.CombatTestActorsReady && !view.SelectCombatTestTarget(retryTarget), "replacement_ready_same_generation_old_view_reference_rejected");
            var finalActors = view.QaCombatActorReferences(); view.QueueFree(); await Frames();
            Check(!GodotObject.IsInstanceValid(view) && finalActors.All(a => !GodotObject.IsInstanceValid(a)), "view_exit_retires_all_owned_native_actors");
            view = null;
            Check(Performance.GetMonitor(Performance.Monitor.ObjectOrphanNodeCount) == 0, "no_orphan_native_nodes");
            Save(true,null); GD.Print("COMBAT_TEST_MONSTER_VIEW_PASS "+_checks.Count); GetTree().Quit(0);
        }
        catch(Exception error)
        {
            if (view is not null && GodotObject.IsInstanceValid(view)) { view.QueueFree(); await Frames(); }
            Save(false,error.GetType().Name+":"+error.Message); GD.PrintErr("COMBAT_TEST_MONSTER_VIEW_FAIL "+error.Message); GetTree().Quit(1);
        }
    }
    private void VerifyMissingOriginalPng(CombatTestMonsterFrame frame)
    {
        string original = ProjectSettings.GlobalizePath("res://"), isolated = Path.Combine(_output,"missing-original-png");
        if (Directory.Exists(isolated)) throw new InvalidDataException("fresh_negative_fixture_required");
        var paths = new HashSet<string>(StringComparer.Ordinal) { "assets/characters/manifest.json", "assets/fonts/simhei.ttf" };
        foreach (var monster in frame.Monsters)
        {
            string prefix="assets/characters/"+monster.ModelResource;
            paths.Add(prefix+".gltf"); paths.Add(prefix+".bin");
            using var data=JsonDocument.Parse(System.IO.File.ReadAllBytes(Path.Combine(original,prefix+".gltf")));
            foreach(var item in data.RootElement.GetProperty("images").EnumerateArray()) paths.Add("assets/characters/"+item.GetProperty("uri").GetString());
        }
        string missing=paths.Where(p=>p.EndsWith(".png",StringComparison.Ordinal)).OrderBy(p=>p,StringComparer.Ordinal).First();
        var before=paths.ToDictionary(p=>p,p=>Sha(Path.Combine(original,p)),StringComparer.Ordinal);
        foreach(string relative in paths.Where(p=>p!=missing))
        { string destination=Path.Combine(isolated,relative);Directory.CreateDirectory(Path.GetDirectoryName(destination) ?? throw new InvalidDataException("fixture_directory_missing"));System.IO.File.Copy(Path.Combine(original,relative),destination); }
        bool rejected=false;
        try { AdventureView.QaVerifyMonsterResourcesAt(frame,isolated); }
        catch(InvalidDataException error) { rejected=error.Message.Contains(missing,StringComparison.Ordinal); }
        Check(rejected,"missing_real_png_fails_exact_production_resource_verifier");
        Check(paths.All(p=>Sha(Path.Combine(original,p))==before[p]),"negative_fixture_never_changes_original_assets");
    }
    private void Save(bool passed,string? error)
    {
        if (_output.Length==0) return;
        System.IO.File.WriteAllText(Path.Combine(_output,"result.json"),JsonSerializer.Serialize(new { passed,error,checks=_checks.Count,assertions=_checks,
            scope="NEW-synthetic-wire-real-map-and-five-original-models",fullClientLoginTested=false,networkTested=false,
            producer=CombatTestRuntimeProducer.Capture(GetType().Assembly),forcedGC=false,screenRenderedPixels=false,
            objectCount=Performance.GetMonitor(Performance.Monitor.ObjectCount),orphanNodes=Performance.GetMonitor(Performance.Monitor.ObjectOrphanNodeCount) },new JsonSerializerOptions { WriteIndented=true }));
    }
}
