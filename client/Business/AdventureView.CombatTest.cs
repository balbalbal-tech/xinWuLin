using Godot;
using System.Text.Json;
using System.Text.RegularExpressions;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// NEW snapshot presentation. No transport, authority, combat formula, spawn plan,
// event synthesis, attack animation, or effect implementation is owned here.
internal partial class AdventureView
{
    private readonly CombatTestMonsterProjection _combatProjection = new();
    private CombatTestViewBinding? _combatViewBinding;
    private Node3D? _combatRoot;
    private readonly Dictionary<long, (int Generation, ActorView Actor, Label3D Label)> _combatActors = [];
    private Dictionary<string,IReadOnlyList<(string Name,int Bytes,string Hash)>>? _combatModelClosures;
    private bool _combatSyncInProgress;
    internal string CombatTestDiagnostic { get; private set; } = "inactive";
    internal CombatTestTargetRef? SelectedCombatTestTarget => CombatTestActorsReady ? _combatProjection.Selected : null;

    private CombatTestViewBinding? CurrentCombatViewBinding()
    {
        if (_exiting || _binding is not { } b) return null;
        var value = new CombatTestViewBinding(b.Authentication, _epoch, b.Character, b.Generation,
            b.Session, b.MapEpoch, b.GsMap, b.ClientMap);
        return CombatTestMonsterProjection.ValidBinding(value) ? value : null;
    }
    internal bool CombatTestActorsReady => IsReady && _combatRoot is { } &&
        GodotObject.IsInstanceValid(_combatRoot) && !_combatRoot.IsQueuedForDeletion() && _combatRoot.Visible &&
        _combatProjection.Frame is { } frame && frame.Binding == CurrentCombatViewBinding() &&
        _combatActors.Count == frame.Monsters.Count && frame.Monsters.All(m =>
            _combatActors.TryGetValue(m.EntityId, out var shown) && shown.Generation == m.Generation &&
            GodotObject.IsInstanceValid(shown.Actor) && !shown.Actor.IsQueuedForDeletion() &&
            shown.Actor.NativePresentation && shown.Actor.SourceMeshCount > 0 && shown.Actor.ModelPath == m.ModelPath &&
            (shown.Actor.Dead == !m.Alive || TryHoldCombatTargetLife(m, shown.Actor)));

    // All five context arguments are captured with the admitted request. In
    // particular, viewEpoch is never filled from today's view on a late reply.
    internal bool ApplyCombatTest(CombatTestState state, AdventureMovementState movement,
        long authentication, string mapEpoch, long viewEpoch)
    {
        var current = CurrentCombatViewBinding();
        if (current is null || viewEpoch != _epoch || _binding is not { } b ||
            authentication != b.Authentication || mapEpoch != b.MapEpoch ||
            movement.CharacterId != b.Character || movement.CharacterGeneration != b.Generation ||
            movement.Session != b.Session || movement.GsMap != b.GsMap || movement.ClientMap != b.ClientMap ||
            movement.PolicyId != b.Policy || movement.PolicyVersion != b.PolicyVersion || movement.NavigationSha256 != b.Navigation)
            return false;
        // Bind from the already admitted LOCAL view, not any identity in state.
        // Loading geometry may cache a matching immutable frame until publication.
        BindCurrentCombatScene(current);
        if (!_combatProjection.TryApply(current, state)) { CombatTestDiagnostic = _combatProjection.Diagnostic; return false; }
        _combatOverheadSelf = (current, state.PlayerRevision, state.Hp, state.MaxHp);
        SyncCombatTestActors();
        return _combatProjection.Frame is { } frame && frame.Binding == current && CombatTestDiagnostic != "original_monster_assets_failed";
    }
    private void BindCurrentCombatScene(CombatTestViewBinding current)
    {
        if (_combatViewBinding == current) return;
        ClearCombatTestActors();
        if (!_combatProjection.Bind(current)) throw new InvalidDataException(_combatProjection.Diagnostic);
        _combatViewBinding = current; CombatTestDiagnostic = "awaiting_server_snapshot";
    }
    internal void ClearCombatTestActors()
    {
        _combatProjection.Retire(); _combatViewBinding = null; _combatOverheadSelf = null;
        ReleaseCombatNativeActors(); CombatTestDiagnostic = "inactive";
    }
    private void ReleaseCombatNativeActors()
    {
        ClearCombatTargetSelection();
        if (_combatRoot is not null) ReleaseScene(_combatRoot);
        _combatRoot = null; _combatActors.Clear(); _combatModelClosures = null;
    }
    internal void SyncCombatTestActors()
    {
        if(_combatSyncInProgress)return;
        _combatSyncInProgress=true;
        try { SyncCombatTestActorsCore(); }
        finally { _combatSyncInProgress=false; }
    }
    private void SyncCombatTestActorsCore()
    {
        var current = CurrentCombatViewBinding();
        if (current is null) { ClearCombatTestActors(); return; }
        BindCurrentCombatScene(current);
        if (!IsReady || _held is null || _map is null || _combatProjection.Frame is not { } frame) return;
        if (frame.Binding != current) return;
        Node3D? candidate = null;
        try
        {
            bool rebuild = _combatRoot is null || !GodotObject.IsInstanceValid(_combatRoot) || _combatRoot.IsQueuedForDeletion() ||
                _combatActors.Count != frame.Monsters.Count || frame.Monsters.Any(m =>
                    !_combatActors.TryGetValue(m.EntityId, out var shown) ||
                    !CombatTestDeployment.IsField(frame.DeploymentId) && shown.Generation != m.Generation ||
                    !GodotObject.IsInstanceValid(shown.Actor) || shown.Actor.IsQueuedForDeletion() || shown.Actor.ModelPath != m.ModelPath);
            if (rebuild)
            {
                // Read the real complete closure before creating any visible actor.
                var closures = VerifyCombatModelClosuresAt(frame, ProjectSettings.GlobalizePath("res://"));
                candidate = new Node3D { Name = "CombatTestMonsterCandidate", Visible = false }; _held.AddChild(candidate);
                var actors = new Dictionary<long, (int Generation, ActorView Actor, Label3D Label)>();
                foreach (var monster in frame.Monsters)
                {
                    var shown=CreateCombatMonsterActor(candidate,monster,closures[monster.ModelResource]);
                    actors.Add(monster.EntityId,shown);
                }
                // Protect publication even if a scene callback retired this view.
                if (CurrentCombatViewBinding() != current || !ReferenceEquals(_combatProjection.Frame, frame)) return;
                ReleaseCombatNativeActors(); _combatRoot = candidate; candidate = null;
                foreach (var pair in actors) _combatActors.Add(pair.Key, pair.Value);
                _combatModelClosures=closures;
            }
            else if(CombatTestDeployment.IsField(frame.DeploymentId) &&
                frame.Monsters.Any(m=>_combatActors[m.EntityId].Generation!=m.Generation))
            {
                if(!ReplaceCombatMonsterGenerations(current,frame))return;
            }
            SyncOverheadSelfHealth();
            foreach (var monster in frame.Monsters)
            {
                var shown = _combatActors[monster.EntityId];
                // Snapshot-only reconciliation uses the terminal original death
                // pose, rather than replaying an old kill on reconnect/poll.
                shown.Actor.UpdateState(_map.RenderActorPosition(monster.Position), false, shown.Actor.Dead, snap: true);
                if (shown.Actor.Dead == monster.Alive && !TryHoldCombatTargetLife(monster, shown.Actor)) shown.Actor.ReconcileActiveSkillLife(!monster.Alive);
                // No SetSourceHeading/FacePoint: the current wire has no heading.
                shown.Actor.SetOverheadHealth(monster.Generation, monster.Revision, monster.Hp, monster.MaxHp);
                SetCombatMonsterLabel(monster, shown.Label);
            }
            _combatRoot!.Name = "ServerCombatTestMonsters"; _combatRoot.Visible = true; CombatTestDiagnostic = "ready";
            SyncCombatTargetSelection();
        }
        catch (Exception error)
        {
            if (CurrentCombatViewBinding() == current)
            {
                ReleaseCombatNativeActors(); CombatTestDiagnostic = "original_monster_assets_failed";
                Phase = "failed"; if (_held is not null) _held.Visible = false;
                Changed?.Invoke(Phase, "原怪物资源加载失败。可重试、使用测试恢复返城，或按 Esc 返回角色列表");
                GD.PrintErr("COMBAT_TEST_MONSTER_PRESENTATION_FAILED " + error.GetType().Name + " " + error.Message);
            }
        }
        finally { if (candidate is not null) ReleaseScene(candidate); }
    }
    private (int Generation,ActorView Actor,Label3D Label) CreateCombatMonsterActor(Node3D parent,
        CombatTestMonsterPresentation monster,IReadOnlyList<(string Name,int Bytes,string Hash)> closure,bool hidden=false)
    {
        var actor=new ActorView{Visible=!hidden}; parent.AddChild(actor);
        try
        {
        actor.Initialize(checked((uint)monster.EntityId),monster.Name,monster.ModelPath,Colors.White,nativePresentation:true);
        bool Found(Node node)=>node is Node3D model && SourceModelLoader.HasExactLoadedSource(model,monster.ModelPath,closure) || node.GetChildren().Any(Found);
        if(!Found(actor)||actor.SourceMeshCount<1)throw new InvalidDataException("combat_monster_native_closure_missing");
        actor.TrainingClipLength("idle"); actor.TrainingClipLength("death");
        var label=new Label3D {Name="ServerMonsterName",Font=Jianxia2.Client.UI.SourceFonts.Load(TrainingAssets.Font),
            FontSize=25,PixelSize=ActorOverheadHealthBar.SourcePixelSize,Billboard=BaseMaterial3D.BillboardModeEnum.Enabled,NoDepthTest=true,
            RenderPriority=110,OutlineRenderPriority=109,OutlineSize=2,VerticalAlignment=VerticalAlignment.Bottom,Position=ActorOverheadHealthBar.NameAnchor};
        actor.AddChild(label); return(monster.Generation,actor,label);
        }
        catch { ReleaseScene(actor); throw; }
    }
    // Only the new bounded field permits independently replaced generations.
    // The model/texture cache is shared, but Actor/Animator/Skeleton/Label and
    // all target feedback ownership remain per entity and per generation.
    private bool ReplaceCombatMonsterGenerations(CombatTestViewBinding current,CombatTestMonsterFrame frame)
    {
        if(_held is null || _map is null || _combatRoot is null || _combatModelClosures is null)return false;
        var heldRoot=_combatRoot;
        bool Current()=>CurrentCombatViewBinding()==current && ReferenceEquals(_combatProjection.Frame,frame) &&
            ReferenceEquals(_combatRoot,heldRoot) && GodotObject.IsInstanceValid(heldRoot) && !heldRoot.IsQueuedForDeletion();
        var replacements=new Dictionary<long,(int Generation,ActorView Actor,Label3D Label)>();
        try
        {
            foreach(var monster in frame.Monsters.Where(m=>_combatActors[m.EntityId].Generation!=m.Generation))
            {
                var shown=CreateCombatMonsterActor(heldRoot,monster,_combatModelClosures[monster.ModelResource],hidden:true);
                replacements.Add(monster.EntityId,shown);
                shown.Actor.UpdateState(_map.RenderActorPosition(monster.Position),false,false,snap:true);
                if(!monster.Alive)shown.Actor.ReconcileActiveSkillLife(true);
                shown.Actor.SetOverheadHealth(monster.Generation,monster.Revision,monster.Hp,monster.MaxHp);
                SetCombatMonsterLabel(monster,shown.Label);
            }
            if(!Current())return false;
            foreach(var pair in replacements)
            {
                var previous=_combatActors[pair.Key];
                // Retire the exact old generation before its native instance:
                // old impacts/texts cannot attach to the replacement, and the
                // bounded feedback dictionary cannot leak one slot per life.
                if(_combatTestVisual is not null && GodotObject.IsInstanceValid(_combatTestVisual) && !_combatTestVisual.IsQueuedForDeletion())
                    _combatTestVisual.RetireTarget(pair.Key,previous.Generation);
                if(!Current())return false;
                // Never reparent an initialized ActorView: its real _ExitTree
                // clears/disposes registered source meshes/materials. Candidates
                // were built hidden under this final root from their first entry.
                _combatActors[pair.Key]=pair.Value;
                pair.Value.Actor.Visible=true;
                ReleaseScene(previous.Actor);
                if(!Current())return false;
                pair.Value.Actor.Name="Actor_"+pair.Key;
            }
            return true;
        }
        finally
        {
            foreach(var pair in replacements)
                if(!_combatActors.TryGetValue(pair.Key,out var published)||!ReferenceEquals(published.Actor,pair.Value.Actor))
                    ReleaseScene(pair.Value.Actor);
        }
    }
    private void SetCombatMonsterLabel(CombatTestMonsterPresentation monster, Label3D label)
    {
        bool selected = _combatProjection.Selected?.EntityId == monster.EntityId && monster.Alive;
        string text=$"{monster.Name}({monster.Level})" +
            (monster.Alive ? selected ? " · 已选中" : "" : " · 已击倒");
        // Avoid invalidating 40 shaped labels on every unchanged snapshot/frame.
        if(label.Text!=text)label.Text=text;
        var color=!monster.Alive?Colors.LightGray:selected?Colors.Gold:Colors.LightGreen;
        if(label.Modulate!=color)label.Modulate=color;
    }
    internal bool SelectCombatTestTarget(CombatTestTargetRef? target)
    {
        if (!CombatTestActorsReady || CurrentCombatViewBinding() is not { } current || !_combatProjection.Select(current, target)) return false;
        foreach (var monster in _combatProjection.Frame!.Monsters) SetCombatMonsterLabel(monster, _combatActors[monster.EntityId].Label);
        SyncCombatTargetSelection();
        return true;
    }
    // NEW screen-space hit testing of the original mesh and the actual shaped
    // name label separately. The space between them is not a hit rectangle.
    internal bool TryHitCombatTest(Vector2 screen, out CombatTestTargetRef target)
    {
        target = null!;
        if (!CombatTestActorsReady || !screen.IsFinite() || _camera is null) return false;
        float closest = float.PositiveInfinity;
        foreach (var monster in _combatProjection.Frame!.Monsters)
        {
            if (!monster.Alive) continue;
            var shown = _combatActors[monster.EntityId];
            bool meshHit = TryCombatScreenBounds(shown.Actor, out var bounds) && bounds.Grow(6).HasPoint(screen);
            bool labelHit = TryCombatLabelScreenBounds(shown.Label, out var labelBounds) && labelBounds.Grow(3).HasPoint(screen);
            var health = shown.Actor.OverheadHealth;
            bool healthHit = health is { Visible: true } && health.ScreenBounds.HasPoint(screen);
            if (!meshHit && !labelHit && !healthHit) continue;
            float distance = Math.Min(meshHit ? bounds.GetCenter().DistanceSquaredTo(screen) : float.PositiveInfinity,
                labelHit ? labelBounds.GetCenter().DistanceSquaredTo(screen) : float.PositiveInfinity);
            if (healthHit) distance = Math.Min(distance, health!.ScreenBounds.GetCenter().DistanceSquaredTo(screen));
            if (distance >= closest) continue;
            var observed = _combatProjection.Target(monster.EntityId); if (observed is null) continue;
            closest = distance; target = observed;
        }
        return target is not null;
    }
    internal Vector2? CombatTestTargetScreenPoint(long entityId) => CombatTestActorsReady && _combatActors.TryGetValue(entityId, out var shown) &&
        TryCombatScreenBounds(shown.Actor, out var bounds) ? bounds.GetCenter() : null;
    private bool TryCombatLabelScreenBounds(Label3D label, out Rect2 bounds)
    {
        bounds = default;
        if (_camera is null || !GodotObject.IsInstanceValid(label) || label.IsQueuedForDeletion() || !label.IsVisibleInTree()) return false;
        // Godot supplies the shaped text bounds (including multiline layout),
        // already in PixelSize-scaled local units. This local RefCounted wrapper
        // owns only a reference; the label retains its cached native mesh.
        using var mesh = label.GenerateTriangleMesh();
        if (mesh is null) return false;
        var vertices = mesh.GetFaces(); if (vertices.Length == 0) return false;
        var camera = _camera;
        Vector2 minimum = new(float.PositiveInfinity, float.PositiveInfinity), maximum = new(float.NegativeInfinity, float.NegativeInfinity);
        Vector3 right = camera.GlobalTransform.Basis.X.Normalized(), up = camera.GlobalTransform.Basis.Y.Normalized();
        float scaleX = label.GlobalTransform.Basis.X.Length(), scaleY = label.GlobalTransform.Basis.Y.Length();
        foreach (var vertex in vertices)
        {
            Vector3 world = label.Billboard == BaseMaterial3D.BillboardModeEnum.Enabled
                ? label.GlobalPosition + right * vertex.X * scaleX + up * vertex.Y * scaleY : label.GlobalTransform * vertex;
            if (camera.IsPositionBehind(world)) return false;
            Vector2 point = camera.UnprojectPosition(world); if (!point.IsFinite()) return false;
            minimum = minimum.Min(point); maximum = maximum.Max(point);
        }
        bounds = new(minimum, maximum - minimum); return bounds.Size.X > 0 && bounds.Size.Y > 0;
    }
    private bool TryCombatScreenBounds(ActorView actor, out Rect2 bounds)
    {
        bounds = default; if (_camera is null) return false;
        var camera = _camera; Vector2 minimum = new(float.PositiveInfinity, float.PositiveInfinity), maximum = new(float.NegativeInfinity, float.NegativeInfinity); bool found = false;
        void Visit(Node node)
        {
            if (node is MeshInstance3D mesh && mesh.IsVisibleInTree())
            {
                var box = mesh.GetAabb();
                for (int i = 0; i < 8; i++)
                {
                    Vector3 world = mesh.GlobalTransform * box.GetEndpoint(i); if (camera.IsPositionBehind(world)) continue;
                    Vector2 point = camera.UnprojectPosition(world); if (!point.IsFinite()) continue;
                    minimum = minimum.Min(point); maximum = maximum.Max(point); found = true;
                }
            }
            foreach (Node child in node.GetChildren()) Visit(child);
        }
        Visit(actor); if (!found) return false;
        bounds = new Rect2(minimum, maximum - minimum); return bounds.Size.X > 0 && bounds.Size.Y > 0;
    }
    private static Dictionary<string, IReadOnlyList<(string Name, int Bytes, string Hash)>> VerifyCombatModelClosuresAt(CombatTestMonsterFrame frame, string project)
    {
        _ = AssetFile.Read(project, TrainingAssets.Font[6..], CancellationToken.None);
        using var manifest = JsonDocument.Parse(AssetFile.Read(project, "assets/characters/manifest.json", CancellationToken.None, 16 * 1024 * 1024));
        var allowed = manifest.RootElement.GetProperty("models").EnumerateArray().Select(m => m.GetProperty("scene").GetString()).ToHashSet(StringComparer.Ordinal);
        var result = new Dictionary<string, IReadOnlyList<(string Name, int Bytes, string Hash)>>(StringComparer.Ordinal);
        foreach (var monster in frame.Monsters)
        {
            if (!allowed.Contains(monster.ModelPath)) throw new InvalidDataException("combat_monster_original_manifest_entry_missing");
            string relative = "assets/characters/", name = monster.ModelResource;
            // Several authenticated server entities may share one immutable
            // model closure. Actor instances remain separate per EntityId.
            if(result.ContainsKey(name))continue;
            byte[] gltf = AssetFile.Read(project, relative + name + ".gltf", CancellationToken.None);
            byte[] binary = AssetFile.Read(project, relative + name + ".bin", CancellationToken.None);
            using var document = JsonDocument.Parse(gltf); var root = document.RootElement;
            var buffers = root.GetProperty("buffers");
            if (buffers.GetArrayLength() != 1 || buffers[0].GetProperty("uri").GetString() != name + ".bin" ||
                buffers[0].GetProperty("byteLength").GetInt32() != binary.Length) throw new InvalidDataException("combat_monster_original_buffer_missing");
            var clips = root.GetProperty("animations").EnumerateArray().Select(a => a.GetProperty("name").GetString()).ToHashSet();
            if (!clips.Contains("idle") || !clips.Contains("death")) throw new InvalidDataException("combat_monster_original_life_clip_missing");
            // The legacy HasExactLoadedSource API checks loaded path closure, not
            // historical hashes. Original bytes are separately pinned in QA.
            var files = new List<(string Name, int Bytes, string Hash)> { (name + ".gltf", gltf.Length, ""), (name + ".bin", binary.Length, "") };
            foreach (var image in root.GetProperty("images").EnumerateArray())
            {
                string uri = image.GetProperty("uri").GetString() ?? "";
                if (!Regex.IsMatch(uri, "^textures/[0-9a-f]{16}\\.png$", RegexOptions.CultureInvariant)) throw new InvalidDataException("combat_monster_original_texture_path");
                if (files.Any(f => f.Name == uri)) continue;
                files.Add((uri, AssetFile.Read(project, relative + uri, CancellationToken.None).Length, ""));
            }
            result.Add(name, files.AsReadOnly());
        }
        return result;
    }
}
