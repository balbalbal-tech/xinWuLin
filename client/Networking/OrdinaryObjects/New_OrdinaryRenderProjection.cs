using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Networking.OrdinaryObjects;

// NEW opt-in finite renderer admission, not recovered GS AOI or an asset resolver.
public enum OrdinaryAssetContract { Male1011, Creature1116 }
public sealed record New_OrdinaryRenderProjection(ObjGuid Guid, OrdinaryAssetContract Asset,
    Vector3f Position, string Name, bool Dead)
{
    public static New_OrdinaryRenderProjection Project(CreateObjectMessage message, ObjGuid hero, InstGuid instance)
    {
        var body = message.Body; var loc = body.Locatable; var unit = body.Unit; var move = unit.Move;
        if (message.Guid == hero || message.Guid.Uid == 0 || loc.InstanceGuidConsumedDiscarded != instance ||
            !Finite(loc.Position) || !Finite(loc.Direction)) throw Invalid("identity_or_position");
        if (loc.SpawnElapsedMilliseconds != 0 || loc.LifeTimeMilliseconds != 0 || loc.MasterGuid != default ||
            !string.IsNullOrEmpty(loc.MasterName) || loc.AttachGuid != default || !string.IsNullOrEmpty(loc.AttachNode) ||
            unit.IsInCombat || unit.Buffs.Count != 0 || unit.CooldownGroups.Groups.Length != 3 ||
            unit.CooldownGroups.Groups.Any(g => g.Cooldowns.Count != 0) || move.IsMoving || move.IsTurning ||
            move.Points.Count != 0 || move.FacePosition != default || move.TargetPosition != default ||
            move.TargetDirection != default || move.KeepDistance != 0 || move.MovePathIndex != 0)
            throw Invalid("unsupported_state");
        if (body.Values32.Length != body.PropertyCount32 || body.Values64.Length != body.PropertyCount64 || body.Values32[4] < 1)
            throw Invalid("stats");
        if (message.Guid.TypeId == 10 && body is CreatureCreateBody npc)
        {
            if (unit.CharPrototypeId != 1116 || loc.ModelId != 4075 || npc.Creature.SpawnId != 24849)
                throw Invalid("creature_asset");
            return new(message.Guid, OrdinaryAssetContract.Creature1116, loc.Position, NameOf(npc.Creature.NameOverride), unit.IsDead);
        }
        if (message.Guid.TypeId == 11 && body is PlayerCreateBody player && body is not HeroCreateBody)
        {
            var p = player.Player; var path = p.PlayerNavPath; var interactive = p.Interactive;
            if (loc.ModelId != 0 || p.CreateConfigId != 1011 || unit.CharPrototypeId == 0) throw Invalid("player_asset");
            if (p.VisibleEquipment.Count != 0 || p.HasPlayerNavPath || path.Points.Count != 0 || path.TargetPosition != default ||
                path.KeepDistance != 0 || path.MovePathIndex != 0 || interactive.IsInteracting || interactive.LastInteractingTime != 0 ||
                interactive.ActionId != 0 || interactive.IsFollower || interactive.OtherGuid != default ||
                !string.IsNullOrEmpty(interactive.TextAppearance) || !string.IsNullOrEmpty(p.Slogan) || p.GuildId != 0 ||
                !string.IsNullOrEmpty(p.GuildName) || p.GuildTitle != 0 || !string.IsNullOrEmpty(p.GuildNickname) ||
                p.EquippedTitleId != 0 || p.TitleUsesNickname || !string.IsNullOrEmpty(p.TitleNickname)) throw Invalid("player_state");
            return new(message.Guid, OrdinaryAssetContract.Male1011, loc.Position, NameOf(p.Name), unit.IsDead);
        }
        throw Invalid("ordinary_type");
    }
    private static bool Finite(Vector3f p) => float.IsFinite(p.X) && float.IsFinite(p.Y) && float.IsFinite(p.Z);
    private static string NameOf(string? name) => name is { Length: > 0 and <= 32 } && !name.Any(char.IsControl)
        ? name : throw Invalid("name");
    private static InvalidDataException Invalid(string code) => new("ordinary_render_" + code);
}

// Reusable owner-thread ingress for a future explicit profile. Existing registry
// owns lifetime; tracked keys are only an enumeration index, never entity state.
public sealed class New_OrdinaryRenderScope
{
    public New_DecodedOrdinaryRegistry Registry { get; }
    public ObjGuid Hero { get; }
    public InstGuid Instance { get; }
    private readonly HashSet<ObjGuid> keys = [];
    public New_OrdinaryRenderScope(ObjGuid hero, InstGuid instance, int capacity)
    { Hero = hero; Instance = instance; Registry = new(hero, capacity); }
    public IEnumerable<New_OrdinaryObject> Entries => Registry.Active
        ? keys.Select(key => Registry.FindController(key)).OfType<New_OrdinaryObject>().ToArray() : [];
    public void Receive(Packet packet)
    {
        if (!Registry.Active) throw new InvalidOperationException("ordinary_scope_retired");
        if (packet.Opcode == 82)
        {
            var decoded = MobileWorldCodec.DecodeCreateObject(packet, Hero);
            var next = New_OrdinaryRenderProjection.Project(decoded, Hero, Instance);
            if (Registry.FindController(decoded.Guid) is { } old && Project(old).Asset != next.Asset)
                throw new InvalidDataException("ordinary_asset_changed");
            var entry = Registry.Receive82(packet); keys.Add(entry.Guid);
        }
        else if (packet.Opcode == 83)
        {
            var guid = MobileWorldCodec.DecodeRemoveObject(packet);
            Registry.Receive83(packet); keys.Remove(guid);
        }
        else throw new InvalidDataException("ordinary_opcode");
    }
    public New_OrdinaryRenderProjection Project(New_OrdinaryObject entry) =>
        New_OrdinaryRenderProjection.Project(entry.Snapshot(), Hero, Instance);
    public bool Current(New_OrdinaryObject entry) => Registry.Active && entry.Alive &&
        ReferenceEquals(entry.ScopeIdentity, Registry.ScopeIdentity) && ReferenceEquals(Registry.FindController(entry.Guid), entry);
    public void Retire() { Registry.Retire(); keys.Clear(); }
}
