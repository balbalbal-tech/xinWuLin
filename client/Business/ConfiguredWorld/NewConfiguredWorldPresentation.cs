using Godot;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.World;
using Jianxia2.Shared;

namespace Jianxia2.Client.Business.ConfiguredWorld;

// Owns only a current map's display graph. The entry controller owns transport,
// movement and the server's scope/epoch; this class cannot teleport or attack.
public partial class NewConfiguredWorldPresentation : Node3D
{
    private readonly Dictionary<uint, (NewConfiguredEntityPresentation Row, ActorView Actor, NewConfiguredMeshChoice Mesh)> _actors = new();
    private readonly Dictionary<string, (NewConfiguredPortalPresentation Row, NewConfiguredPortalCarrier Carrier)> _portals = new(StringComparer.Ordinal);
    private Func<long, bool>? _ownerCurrent;
    private bool _active;
    // Disabled by default: actual 328-body profiling found excess managed
    // allocation in native current-clip guards. Keep guards/wake hooks intact
    // until an allocation-safe implementation is proven, not weakened.
    private static readonly bool ConfiguredIdleAnimationEnabled = false;
    private readonly ConfiguredIdleAnimationBudget _idleAnimationBudget = new();
    private bool _portalFeedbackKnown, _portalFeedbackCurrent, _portalFeedbackSent;
    private string? _portalFeedbackSelection;
    public long Epoch { get; private set; }
    public int EntityCount => Current ? _actors.Count : 0;
    public int PortalCount => Current ? _portals.Values.Select(x => x.Carrier).Distinct().Count() : 0;
    public int PortalOptionCount => Current ? _portals.Count : 0;
    public int FallbackCount => Current ? _actors.Values.Count(x => x.Mesh.IsFallback) : 0;
    public bool Current => _active && IsInsideTree() && !IsQueuedForDeletion() && _ownerCurrent?.Invoke(Epoch) == true;

    public void Mount(MapLoader map, uint clientMapId, long epoch,
        IEnumerable<NewConfiguredEntityPresentation> entities,
        IEnumerable<NewConfiguredPortalPresentation> portals, Func<long, bool> epochCurrent)
    {
        Clear();
        ArgumentNullException.ThrowIfNull(map); ArgumentNullException.ThrowIfNull(epochCurrent);
        ArgumentNullException.ThrowIfNull(entities); ArgumentNullException.ThrowIfNull(portals);
        if (clientMapId == 0 || epoch <= 0 || !IsInsideTree() || !map.IsInsideTree() || !epochCurrent(epoch))
            throw new InvalidDataException("configured_presentation_owner");
        // Preflight all identities before creating any visible object.
        var rows = entities.Take(65537).ToArray(); var exits = portals.Take(4097).ToArray();
        if (rows.Length > 65536 || exits.Length > 4096) throw new InvalidDataException("configured_presentation_count_budget");
        var ids = new HashSet<uint>(); var keys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var row in rows)
        { NewConfiguredPresentationPolicy.Validate(row, clientMapId); if (!ids.Add(row.EntityId)) throw new InvalidDataException("configured_entity_duplicate"); }
        foreach (var row in exits)
        { NewConfiguredPresentationPolicy.Validate(row, clientMapId); if (!keys.Add(row.Key)) throw new InvalidDataException("configured_portal_duplicate"); }
        Epoch = epoch; _ownerCurrent = epochCurrent; Visible = false;
        try
        {
            var font = Jianxia2.Client.UI.SourceFonts.Load("res://assets/fonts/simhei.ttf");
            string project = ProjectSettings.GlobalizePath("res://");
            // Verify the exact established fallback closure once. A missing
            // fallback is a real asset failure, never a synthetic human capsule.
            var fallbackClosure = CanonicalFallbackClosure(project);
            using var mountManifests = new MobileBootstrapAssets.MountManifestContext();
            var checkedModels = new Dictionary<string, IReadOnlyList<MobileBootstrapAssets.ModelClosure>>(StringComparer.Ordinal)
            { [NewConfiguredPresentationPolicy.WulaiModelPath] = fallbackClosure };
            foreach (var row in rows)
            {
                if (!epochCurrent(epoch)) { Clear(); return; }
                var choice = NewConfiguredPresentationPolicy.Resolve(row);
                ActorView? actor = null;
                if (!choice.IsFallback && choice.ModelPath.Length == 0 && NewConfiguredPresentationPolicy.IsOriginalNonRenderable(row))
                {
                    actor = new ActorView(); AddChild(actor);
                    actor.InitializeConfiguredMissingBody(row.EntityId, "");
                    actor.SetMeta("original_nonrenderable_source", choice.Reason);
                    actor.UpdateState(map.RenderActorPosition(new Vec3((float)row.X, (float)row.Y, (float)row.Z)), false, !row.Alive, true);
                    actor.Visible = false;
                    _actors.Add(row.EntityId, (row, actor, choice));
                    continue;
                }
                try
                {
                    if (!checkedModels.TryGetValue(choice.ModelPath, out var closure))
                    {
                        if (NewConfiguredPresentationPolicy.IsConfiguredStaticWoodstake(row) &&
                            choice.ModelPath == NewConfiguredPresentationPolicy.StaticWoodstakeModelPath)
                            closure = MobileBootstrapAssets.VerifyConfiguredStaticWoodstake(project, CancellationToken.None);
                        else if (NewConfiguredPresentationPolicy.IsConfiguredNpcIdle(row))
                            closure = MobileBootstrapAssets.VerifyConfiguredNpcIdle(project, row, CancellationToken.None, mountManifests);
                        else if (NewConfiguredPresentationPolicy.IsConfiguredCatalogBody(row))
                            closure = MobileBootstrapAssets.VerifyConfiguredCatalogBody(project, row, CancellationToken.None, mountManifests);
                        else if (NewConfiguredPresentationPolicy.IsConfiguredRetainedRabbit(row))
                            closure = MobileBootstrapAssets.VerifyConfiguredRabbit(project, row.PrototypeId, CancellationToken.None);
                        else if (NewConfiguredPresentationPolicy.IsConfiguredRetained1184(row) &&
                            choice.ModelPath == NewConfiguredPresentationPolicy.Retained1184ModelPath)
                            closure = MobileBootstrapAssets.VerifyConfiguredRetained1184(project, CancellationToken.None);
                        else if (NewConfiguredPresentationPolicy.IsConfiguredRetained1185(row) &&
                            choice.ModelPath == NewConfiguredPresentationPolicy.Retained1185ModelPath)
                            closure = MobileBootstrapAssets.VerifyConfiguredRetained1185(project, CancellationToken.None);
                        else if (NewConfiguredPresentationPolicy.IsConfiguredRetained2009(row) &&
                            choice.ModelPath == NewConfiguredPresentationPolicy.Retained2009ModelPath)
                            closure = MobileBootstrapAssets.VerifyConfiguredRetained2009(project, CancellationToken.None);
                        else if (NewConfiguredPresentationPolicy.IsConfiguredRetained2008(row) &&
                            choice.ModelPath == NewConfiguredPresentationPolicy.Retained2008ModelPath)
                            closure = MobileBootstrapAssets.VerifyConfiguredRetained2008(project, CancellationToken.None);
                        else if (NewConfiguredPresentationPolicy.IsConfiguredRetained2006(row) &&
                            choice.ModelPath == NewConfiguredPresentationPolicy.Retained2006ModelPath)
                            closure = MobileBootstrapAssets.VerifyConfiguredRetained2006(project, CancellationToken.None);
                        else if (NewConfiguredPresentationPolicy.IsConfiguredRetained2007(row) &&
                            choice.ModelPath == NewConfiguredPresentationPolicy.Retained2007ModelPath)
                            closure = MobileBootstrapAssets.VerifyConfiguredRetained2007(project, CancellationToken.None);
                        else
                        {
                            var known = OrdinaryNpcPresentations.Find(row.PrototypeId, row.ModelId) ??
                                throw new InvalidDataException("configured_model_binding_unavailable");
                            closure = MobileBootstrapAssets.VerifyOrdinaryCreature(project,
                                known.Asset, CancellationToken.None);
                        }
                        checkedModels.Add(choice.ModelPath, closure);
                    }
                    actor = CreateActor(row, choice, closure, font);
                }
                catch (Exception error) when (!choice.IsFallback && IsAssetFailure(error))
                {
                    // Destroy the failed candidate before constructing the fallback.
                    if (actor is not null) Release(actor);
                    choice = AssetFailureChoice(error);
                    actor = CreateActor(row, choice, fallbackClosure, font);
                }
                actor.UpdateState(map.RenderActorPosition(new Vec3((float)row.X, (float)row.Y, (float)row.Z)), false, !row.Alive, true);
                if (actor.ConfiguredBodyMissing) actor.Visible = row.Alive;
                actor.SetSourceHeading((float)row.Heading);
                _actors.Add(row.EntityId, (row, actor, choice));
            }
            foreach (var group in exits.GroupBy(x => x.SpawnId))
            {
                var row = group.First();
                if (group.Any(other => other.PrototypeId != row.PrototypeId || other.ClientMapId != row.ClientMapId ||
                    other.X != row.X || other.Y != row.Y || other.Z != row.Z || other.Heading != row.Heading || other.Name != row.Name))
                    throw new InvalidDataException("configured_portal_carrier_identity_conflict");
                if (!epochCurrent(epoch)) { Clear(); return; }
                // Original StaticObjectController loads no mesh for modelId0.
                // Do not run the NPC fallback over this intentionally empty carrier.
                var carrier = new NewConfiguredPortalCarrier { Name = "PortalNpc_" + row.SpawnId };
                AddChild(carrier);
                carrier.Initialize(row with { TravelAvailable = group.Any(x => x.TravelAvailable) },
                    map.RenderActorPosition(new Vec3((float)row.X, (float)row.Y, (float)row.Z)), font, group.Count() > 1,
                    NewConfiguredPortalFeedback.ReadGroup(true, group.Select(x => new NewConfiguredPortalFeedbackOption(x.Key, x.TravelAvailable, x.BlockedReason)), null, false));
                // The supplementary guide is explicitly NEW, unlike source
                // model0 portals. One named guide offers many explicit choices.
                if (NewConfiguredPresentationPolicy.IsSyntheticGuide(row))
                {
                    var guide = new NewConfiguredEntityPresentation(row.SpawnId, clientMapId, 0, 0,
                        row.Name, "Npc", row.X, row.Y, row.Z, row.Heading, "", false);
                    var actor = CreateActor(guide, NewConfiguredPresentationPolicy.Fallback("NEW-guide-no-original-model"), fallbackClosure, font, carrier);
                    actor.UpdateState(Vector3.Zero, false, false, true);
                    actor.SetSourceHeading((float)row.Heading);
                }
                foreach (var option in group) _portals.Add(option.Key, (option, carrier));
            }
            if (!epochCurrent(epoch)) { Clear(); return; }
            _active = true; Visible = true;
        }
        catch { Clear(); throw; }
    }

    private ActorView CreateActorWithSourceBody(NewConfiguredEntityPresentation row, NewConfiguredMeshChoice choice,
        IReadOnlyList<MobileBootstrapAssets.ModelClosure> closure, Font font, Node? parent = null, bool prepareDetached = false)
    {
        var actor = new ActorView(); if(prepareDetached)actor.BeginDetachedPreparation(); (parent ?? this).AddChild(actor);
        try
        {
            var color = row.Role is "monster" or "Monster" or "CombatMonster" ? new Color("ffd29c") : new Color("b6f5b9");
            actor.Initialize(row.EntityId, row.Name, choice.ModelPath, color, nativePresentation: true);
            ValidateConfiguredBody(actor, choice);
            if (!choice.IsFallback && NewConfiguredPresentationPolicy.ConfiguredCatalogBinding(row) is { } sourceBinding)
                actor.SetSourceScale(sourceBinding.SourceScale);
            // Deliberately no health/target/combat changes from the fallback model.
            actor.AddChild(new Label3D { Name = "SourceIdentityName", Text = ConfiguredVisualName(row.Name, choice),
                Font = font, FontSize = 25, PixelSize = ActorOverheadHealthBar.SourcePixelSize,
                Billboard = BaseMaterial3D.BillboardModeEnum.Enabled, NoDepthTest = true,
                RenderPriority = 110, OutlineRenderPriority = 109, OutlineSize = 2,
                Modulate = color, Position = ActorOverheadHealthBar.NameAnchor });
            if (!choice.IsFallback && !NewConfiguredPresentationPolicy.IsConfiguredNpcIdle(row) && OrdinaryNpcPresentations.Find(row.PrototypeId, row.ModelId)?.RightProp is { } prop)
                actor.SetSourceProps(null, new NativeModelState { ModelId = prop.ModelId, ResourceName = prop.ResourceName, ModelPath = prop.ModelPath });
            if (!choice.IsFallback && NewConfiguredPresentationPolicy.IsConfiguredRetained1184(row))
                actor.SetSourceProps(null, new NativeModelState { ModelId = 3027,
                    ResourceName = "wea_monster_10011_stick", ModelPath = NewConfiguredPresentationPolicy.Retained1184RightProp });
            if (!choice.IsFallback && NewConfiguredPresentationPolicy.IsConfiguredRetained2009(row))
                actor.SetSourceProps(null, new NativeModelState { ModelId = 4369,
                    ResourceName = "wea_monster_10122_sword", ModelPath = NewConfiguredPresentationPolicy.Retained2009RightProp });
            if (!choice.IsFallback && NewConfiguredPresentationPolicy.IsConfiguredRetained2008(row))
                actor.SetSourceProps(new NativeModelState { ModelId = 3083,
                    ResourceName = "wea_monster_10051_box", ModelPath = NewConfiguredPresentationPolicy.Retained2008LeftProp },
                    new NativeModelState { ModelId = 3082,
                    ResourceName = "wea_monster_10051_knife", ModelPath = NewConfiguredPresentationPolicy.Retained2008RightProp });
            if (!choice.IsFallback && NewConfiguredPresentationPolicy.IsConfiguredRetained2006(row))
                actor.SetSourceProps(null, new NativeModelState { ModelId = 4410,
                    ResourceName = "wea_npc_10202_hammer", ModelPath = NewConfiguredPresentationPolicy.Retained2006RightProp });
            if (!choice.IsFallback && (NewConfiguredPresentationPolicy.IsConfiguredNpcIdle(row) || NewConfiguredPresentationPolicy.ConfiguredCatalogBinding(row)?.Contract == "body-source-props"))
            {
                var npcBinding = NewConfiguredPresentationPolicy.ConfiguredCatalogBinding(row)!;
                static NativeModelState? SourceProp(uint id, string? path) => path is null ? null :
                    new NativeModelState { ModelId = id, ResourceName = System.IO.Path.GetFileNameWithoutExtension(path), ModelPath = path };
                actor.SetSourcePropsPreservingRootScale(SourceProp(npcBinding.LeftPropModelId, npcBinding.LeftPropPath),
                    SourceProp(npcBinding.RightPropModelId, npcBinding.RightPropPath));
            }
            MobileBootstrapAssets.VerifyLoaded(actor, closure);
            if (prepareDetached) _preparedBindings.Add(new(row,choice,closure,font,actor,parent??this));
            else BindPreparedSourceBody(actor,row,choice,closure);
            return actor;
        }
        catch { Release(actor); throw; }
    }

    private void BindPreparedSourceBody(ActorView actor,NewConfiguredEntityPresentation row,NewConfiguredMeshChoice choice,IReadOnlyList<MobileBootstrapAssets.ModelClosure> closure)
    {
            if (!choice.IsFallback && NewConfiguredPresentationPolicy.IsConfiguredNpcIdle(row))
            {
                long ownerEpoch = Epoch;
                actor.BindConfiguredNpcIdleBody(row, closure, ownerEpoch,
                    () => Epoch == ownerEpoch && _ownerCurrent?.Invoke(ownerEpoch) == true);
            }
            if (!choice.IsFallback && NewConfiguredPresentationPolicy.IsConfiguredCatalogBody(row))
                actor.BindConfiguredCatalogBody(row, closure);
            if (!choice.IsFallback && NewConfiguredPresentationPolicy.IsConfiguredRetainedRabbit(row))
                actor.BindConfiguredRabbitBody(row, closure);
            if (!choice.IsFallback && NewConfiguredPresentationPolicy.IsConfiguredRetained1184(row))
                actor.BindConfiguredRetained1184Body(row, closure);
            if (!choice.IsFallback && NewConfiguredPresentationPolicy.IsConfiguredRetained1185(row))
                actor.BindConfiguredRetained1185Body(row, closure);
            if (!choice.IsFallback && NewConfiguredPresentationPolicy.IsConfiguredRetained2009(row))
                actor.BindConfiguredRetained2009Body(row, closure);
            if (!choice.IsFallback && NewConfiguredPresentationPolicy.IsConfiguredRetained2008(row))
                actor.BindConfiguredRetained2008Body(row, closure);
            if (!choice.IsFallback && NewConfiguredPresentationPolicy.IsConfiguredRetained2006(row))
                actor.BindConfiguredRetained2006Body(row, closure);
            if (!choice.IsFallback && NewConfiguredPresentationPolicy.IsConfiguredRetained2007(row))
                actor.BindConfiguredRetained2007Body(row, closure);
            if (!choice.IsFallback && NewConfiguredPresentationPolicy.IsConfiguredStaticWoodstake(row))
            {
                // Local body provenance only, not a wire-policy/save identity or
                // a claim that the original animation/strike implementation exists.
                actor.BindConfiguredStaticWoodstakeBody(row, closure);
                actor.SetMeta("configured_static_body", "retained-converted-monster_10013");
                actor.SetMeta("configured_static_animation_binding", "none-original-cover-absent");
            }
            if (ConfiguredIdleAnimationEnabled) actor.ConfigureConfiguredIdleAnimation(_idleAnimationBudget);
    }

    private static bool IsAssetFailure(Exception e) => e is InvalidDataException or IOException or UnauthorizedAccessException or ArgumentException;
    public NewConfiguredEntityPresentation? CurrentEntity(uint id) => Current && _actors.TryGetValue(id, out var row) ? row.Row : null;
    public void RefreshPortalFeedback(string? selected, bool sent)
    {
        bool current = Current;
        // Portal rows are immutable for this mounted epoch. Unchanged display intent
        // must not rebuild groups, options, feedback records and label strings each frame.
        if (_portalFeedbackKnown && _portalFeedbackCurrent == current &&
            _portalFeedbackSent == sent && _portalFeedbackSelection == selected) return;
        _portalFeedbackKnown = true; _portalFeedbackCurrent = current;
        _portalFeedbackSent = sent; _portalFeedbackSelection = selected;
        foreach (var group in _portals.Values.GroupBy(x => x.Carrier))
            group.Key.SetFeedback(current, NewConfiguredPortalFeedback.ReadGroup(current,
                group.Select(x => new NewConfiguredPortalFeedbackOption(x.Row.Key, x.Row.TravelAvailable, x.Row.BlockedReason)), selected, sent));
    }
    public NewConfiguredPortalPresentation? CurrentPortal(string key) => Current && _portals.TryGetValue(key, out var row) ? row.Row : null;
    public bool TryPickPortal(Camera3D camera, Vector2 screen, out string key)
    {
        key = "";
        if (!Current || !IsVisibleInTree() || !screen.IsFinite() || !GodotObject.IsInstanceValid(camera) ||
            !camera.IsInsideTree() || !GetViewport().GetVisibleRect().HasPoint(screen)) return false;
        float nearest = float.PositiveInfinity, nearestMesh = float.PositiveInfinity;
        string meshKey = "";
        var visited = new HashSet<NewConfiguredPortalCarrier>();
        foreach (var (id, value) in _portals)
        {
            if (!visited.Add(value.Carrier) || !value.Carrier.TryScreenHit(camera, screen, out float distance, out float meshDistance)) continue;
            if (distance < nearest) { nearest = distance; key = id; }
            if (meshDistance < nearestMesh) { nearestMesh = meshDistance; meshKey = id; }
        }
        if (meshKey.Length != 0) key = meshKey;
        return key.Length != 0;
    }
    // NEW pointer affordance only. Exact identity, generation and 2-unit contact are server-owned.
    public bool TryPickNpc(Camera3D camera,Vector2 screen,out uint entityId)
    {
        entityId=0;
        if(!Current||!IsVisibleInTree()||!screen.IsFinite()||!GodotObject.IsInstanceValid(camera)||!camera.IsInsideTree()||!GetViewport().GetVisibleRect().HasPoint(screen))return false;
        float meshDistance=float.PositiveInfinity,labelDistance=float.PositiveInfinity;uint labelId=0;
        foreach(var (id,value) in _actors)
        {
            if(!value.Mesh.IsFallback && NewConfiguredPresentationPolicy.IsConfiguredNpcIdle(value.Row) && !value.Actor.HasConfiguredNpcIdleBody())continue;
            if(value.Row.Role!="Npc"||!value.Row.Alive||!value.Actor.IsVisibleInTree()||value.Actor.Dead||camera.IsPositionBehind(value.Actor.GlobalPosition))continue;
            if(value.Actor.TrySourceMeshHit(camera.ProjectRayOrigin(screen),camera.ProjectRayNormal(screen),float.MaxValue,out float hit)&&hit<meshDistance){meshDistance=hit;entityId=id;}
            foreach(var label in value.Actor.GetChildren().OfType<Label3D>().Where(x=>x.Name=="SourceIdentityName"&&x.IsVisibleInTree()))
            {
                var anchor=camera.UnprojectPosition(label.GlobalPosition);
                if(new Rect2(anchor-new Vector2(85,18),new Vector2(170,36)).HasPoint(screen)&&screen.DistanceSquaredTo(anchor)<labelDistance){labelDistance=screen.DistanceSquaredTo(anchor);labelId=id;}
            }
        }
        if(entityId==0)entityId=labelId;
        return entityId!=0;
    }
    public void Clear()
    {
        _idleAnimationBudget.Invalidate();
        _active = false; _ownerCurrent = null; Epoch = 0; Visible = false;
        _actors.Clear(); _portals.Clear();
        _portalFeedbackKnown = false; _portalFeedbackSelection = null;
        foreach (Node child in GetChildren()) Release(child);
    }
    private static void Release(Node node)
    {
        if (!GodotObject.IsInstanceValid(node)) return;
        if (!node.IsInsideTree() && (node is ActorView { OwnsDetachedPreparation:true } || node is NewConfiguredPortalCarrier { OwnsStagedResources:true }))
        {
            ReleaseDetachedResources(node);node.GetParent()?.RemoveChild(node);node.Free();return;
        }
        if (node is ActorView actor) actor.ReleaseConfiguredNpcIdleBody();
        if (node is Node3D display) display.Visible = false;
        node.GetParent()?.RemoveChild(node); node.QueueFree();
    }
    public override void _Process(double delta)
    {
        bool current = Current;
        if (_active && !current) Clear();
        if (ConfiguredIdleAnimationEnabled)
            _idleAnimationBudget.Refresh(current, current ? GetViewport().GetCamera3D() : null);
    }
    public override void _ExitTree() => Clear();
}
