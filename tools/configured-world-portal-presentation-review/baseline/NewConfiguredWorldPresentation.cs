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
            var fallbackClosure = MobileBootstrapAssets.VerifyActor(project, false,
                CancellationToken.None, combatHumanoid: true);
            var checkedModels = new Dictionary<string, IReadOnlyList<MobileBootstrapAssets.ModelClosure>>(StringComparer.Ordinal)
            { [NewConfiguredPresentationPolicy.WulaiModelPath] = fallbackClosure };
            foreach (var row in rows)
            {
                if (!epochCurrent(epoch)) { Clear(); return; }
                var choice = NewConfiguredPresentationPolicy.Resolve(row);
                ActorView? actor = null;
                try
                {
                    if (!checkedModels.TryGetValue(choice.ModelPath, out var closure))
                    {
                        var known = OrdinaryNpcPresentations.Find(row.PrototypeId, row.ModelId) ??
                            throw new InvalidDataException("configured_model_binding_unavailable");
                        closure = MobileBootstrapAssets.VerifyOrdinaryCreature(project,
                            known.Asset, CancellationToken.None);
                        checkedModels.Add(choice.ModelPath, closure);
                    }
                    actor = CreateActor(row, choice, closure, font);
                }
                catch (Exception error) when (!choice.IsFallback && IsAssetFailure(error))
                {
                    // Destroy the failed candidate before constructing the fallback.
                    if (actor is not null) Release(actor);
                    choice = NewConfiguredPresentationPolicy.Fallback("missing_or_invalid_model_asset");
                    actor = CreateActor(row, choice, fallbackClosure, font);
                }
                actor.UpdateState(map.RenderActorPosition(new Vec3((float)row.X, (float)row.Y, (float)row.Z)), false, !row.Alive, true);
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
                    map.RenderActorPosition(new Vec3((float)row.X, (float)row.Y, (float)row.Z)), font, group.Count() > 1);
                // The supplementary guide is explicitly NEW, unlike source
                // model0 portals. One named guide offers many explicit choices.
                if (NewConfiguredPresentationPolicy.IsSyntheticGuide(row))
                {
                    var guide = new NewConfiguredEntityPresentation(row.SpawnId, clientMapId, 0, 0,
                        row.Name, "Npc", row.X, row.Y, row.Z, row.Heading, "", false);
                    var actor = CreateActor(guide, NewConfiguredPresentationPolicy.Fallback("NEW-guide-no-original-model"), fallbackClosure, font);
                    actor.Reparent(carrier, false); actor.UpdateState(Vector3.Zero, false, false, true);
                    actor.SetSourceHeading((float)row.Heading);
                }
                foreach (var option in group) _portals.Add(option.Key, (option, carrier));
            }
            if (!epochCurrent(epoch)) { Clear(); return; }
            _active = true; Visible = true;
        }
        catch { Clear(); throw; }
    }

    private ActorView CreateActor(NewConfiguredEntityPresentation row, NewConfiguredMeshChoice choice,
        IReadOnlyList<MobileBootstrapAssets.ModelClosure> closure, Font font)
    {
        var actor = new ActorView(); AddChild(actor);
        try
        {
            var color = row.Role is "monster" or "Monster" or "CombatMonster" ? new Color("ffd29c") : new Color("b6f5b9");
            actor.Initialize(row.EntityId, row.Name, choice.ModelPath, color, nativePresentation: true);
            // Deliberately no health/target/combat changes from the fallback model.
            actor.AddChild(new Label3D { Name = "SourceIdentityName", Text = row.Name,
                Font = font, FontSize = 25, PixelSize = ActorOverheadHealthBar.SourcePixelSize,
                Billboard = BaseMaterial3D.BillboardModeEnum.Enabled, NoDepthTest = true,
                RenderPriority = 110, OutlineRenderPriority = 109, OutlineSize = 2,
                Modulate = color, Position = ActorOverheadHealthBar.NameAnchor });
            if (!choice.IsFallback && OrdinaryNpcPresentations.Find(row.PrototypeId, row.ModelId)?.RightProp is { } prop)
                actor.SetSourceProps(null, new NativeModelState { ModelId = prop.ModelId, ResourceName = prop.ResourceName, ModelPath = prop.ModelPath });
            MobileBootstrapAssets.VerifyLoaded(actor, closure);
            return actor;
        }
        catch { Release(actor); throw; }
    }

    private static bool IsAssetFailure(Exception e) => e is InvalidDataException or IOException or UnauthorizedAccessException or ArgumentException;
    public NewConfiguredEntityPresentation? CurrentEntity(uint id) => Current && _actors.TryGetValue(id, out var row) ? row.Row : null;
    public NewConfiguredPortalPresentation? CurrentPortal(string key) => Current && _portals.TryGetValue(key, out var row) ? row.Row : null;
    public bool TryPickPortal(Camera3D camera, Vector2 screen, out string key)
    {
        key = "";
        if (!Current || !IsVisibleInTree() || !screen.IsFinite() || !GodotObject.IsInstanceValid(camera) ||
            !camera.IsInsideTree() || !GetViewport().GetVisibleRect().HasPoint(screen)) return false;
        float nearest = float.PositiveInfinity;
        foreach (var (id, value) in _portals)
        {
            if (!value.Carrier.IsVisibleInTree() || camera.IsPositionBehind(value.Carrier.GlobalPosition)) continue;
            var anchor = camera.UnprojectPosition(value.Carrier.GlobalPosition);
            // NEW screen pick affordance, not a substituted original trigger radius.
            if (!new Rect2(anchor - new Vector2(80, 35), new Vector2(160, 70)).HasPoint(screen)) continue;
            float distance = screen.DistanceSquaredTo(anchor);
            if (distance < nearest) { nearest = distance; key = id; }
        }
        return key.Length != 0;
    }
    public void Clear()
    {
        _active = false; _ownerCurrent = null; Epoch = 0; Visible = false;
        _actors.Clear(); _portals.Clear();
        foreach (Node child in GetChildren()) Release(child);
    }
    private static void Release(Node node)
    {
        if (!GodotObject.IsInstanceValid(node)) return;
        if (node is Node3D display) display.Visible = false;
        node.GetParent()?.RemoveChild(node); node.QueueFree();
    }
    public override void _Process(double delta) { if (_active && !Current) Clear(); }
    public override void _ExitTree() => Clear();
}
