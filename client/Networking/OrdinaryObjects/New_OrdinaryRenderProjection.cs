using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceVisuals;
using Jianxia2.MobileAttributeProtocol;
using Packet = Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.Client.Networking.OrdinaryObjects;

// NEW opt-in finite renderer admission, not recovered GS AOI or an asset resolver.
public enum OrdinaryAdmissionPolicy { ExistingPreviewV1, CanonicalCreatureV1, RemotePlayerV1, SourceNpcDisplayV1 }
// BEGIN GENERATED ORDINARY NPC PRESENTATION V1
public enum OrdinaryAssetContract { Male1011 = 0, Female10212 = 1, Creature1116 = 2, Creature1797 = 3, Creature1166 = 4, Creature1449 = 5, Creature1183 = 6, Creature1438 = 7, SourceNpc = 8, Creature1441 = 9, Creature1443 = 10 }
public sealed record OrdinaryNpcProp(uint ModelId, string ResourceName, string ModelPath);
public sealed record OrdinaryNpcPresentation(OrdinaryAssetContract Asset, uint PrototypeId, uint ModelId, string ModelPath, bool ShowCombatStats, int FallbackHeading, OrdinaryNpcProp? RightProp);
public static class OrdinaryNpcPresentations
{
    private static readonly IReadOnlyList<OrdinaryNpcPresentation> entries = Array.AsReadOnly(new OrdinaryNpcPresentation[] {
        new(OrdinaryAssetContract.Creature1116, 1116u, 4075u, "res://assets/characters/npc_10045.gltf", false, 270, new OrdinaryNpcProp(3035u, "wea_npc_10040_spear", "res://assets/characters/wea_npc_10040_spear.gltf")),
        new(OrdinaryAssetContract.Creature1797, 1797u, 4300u, "res://assets/characters/npc_10170.gltf", false, 180, null),
        new(OrdinaryAssetContract.Creature1166, 1166u, 4152u, "res://assets/characters/npc_10107.gltf", false, 180, null),
        new(OrdinaryAssetContract.Creature1449, 1449u, 4134u, "res://assets/characters/npc_10088.gltf", false, 270, null),
        new(OrdinaryAssetContract.Creature1183, 1183u, 4058u, "res://assets/characters/monster_10019.gltf", true, 270, null),
        new(OrdinaryAssetContract.Creature1438, 1438u, 4115u, "res://assets/characters/npc_10069.gltf", false, 180, null),
        new(OrdinaryAssetContract.Creature1441, 1441u, 4118u, "res://assets/characters/npc_10072.gltf", false, 180, null),
        new(OrdinaryAssetContract.Creature1443, 1443u, 4120u, "res://assets/characters/npc_10074.gltf", false, 180, null),
    });
    public static IReadOnlyList<OrdinaryNpcPresentation> Entries => entries;
    public static OrdinaryNpcPresentation? Find(uint prototypeId, uint modelId) => entries.FirstOrDefault(x => x.PrototypeId == prototypeId && x.ModelId == modelId);
    public static OrdinaryNpcPresentation? Find(OrdinaryAssetContract asset) => entries.FirstOrDefault(x => x.Asset == asset);
    public static OrdinaryNpcPresentation Require(OrdinaryAssetContract asset) => Find(asset) ?? throw new InvalidDataException("ordinary_npc_asset");
    public static bool IsResourcePath(string? path) => !string.IsNullOrEmpty(path) && entries.Any(x => x.ModelPath == path || x.RightProp?.ModelPath == path);
}
// END GENERATED ORDINARY NPC PRESENTATION V1
public sealed record New_OrdinaryRenderProjection(ObjGuid Guid, OrdinaryAssetContract Asset,
    Vector3f Position, string Name, bool Dead, float? HeadingDegrees = null, bool Moving = false, bool PlayerWalkMode = false, IReadOnlyList<ItemInSlot>? VisibleEquipment = null, long? Health64 = null, long? MaximumHealth64 = null, int? MoveSpeedRaw32 = null, int? Level = null, SourceNpcPresentation? SourceNpc = null)
{
    public SourceFixedPresentation? SourceFixed { get; init; }
    public ISourceNpcPresentation? SourcePresentation => (ISourceNpcPresentation?)SourceNpc ?? SourceFixed;
    // Fixed char_prototype900.speedWalk=2.0, independent of appearance1011.
    // AnimationComponent.PlayAnim505-512 uses this exact float operation order.
    // Run only; no positive clamp: the original assigns zero/negative rates too.
    public float? RemotePlayerRunAnimationSpeed => MoveSpeedRaw32 is { } raw
        ? 1f + (BitConverter.Int32BitsToSingle(raw) - 2f) : null;

    public static New_OrdinaryRenderProjection Project(CreateObjectMessage message, ObjGuid hero, InstGuid instance, OrdinaryAdmissionPolicy policy = OrdinaryAdmissionPolicy.ExistingPreviewV1, bool relocated = false, bool allowPath = false, bool allowWestCreature = false, MobileOrdinaryDefinition? definition = null, bool allowCrossMapRemote = false, bool allowEquipment = false, bool allowFemalePlayer = false, SourceNpcPresentation? sourceNpc = null, SourceFixedPresentation? sourceFixed = null)
    {
        var body = message.Body; var loc = body.Locatable; var unit = body.Unit; var move = unit.Move;
        if (message.Guid == hero || message.Guid.Uid == 0 || loc.InstanceGuidConsumedDiscarded != instance ||
            !Finite(loc.Position) || !Finite(loc.Direction)) throw Invalid("identity_or_position");
        if (policy == OrdinaryAdmissionPolicy.SourceNpcDisplayV1)
        {
            if (sourceNpc is not null && sourceFixed is not null) throw Invalid("source_duplicate_origin");
            return sourceFixed is not null ? ProjectFixedSource(message, instance, sourceFixed) : ProjectSource(message, instance, sourceNpc);
        }
        bool canonical = policy == OrdinaryAdmissionPolicy.CanonicalCreatureV1;
        bool remote=policy==OrdinaryAdmissionPolicy.RemotePlayerV1;
        if(allowFemalePlayer&&(!remote||!allowEquipment||instance.MapId!=25))throw Invalid("female_remote_policy");
        if(remote && (message.Guid.TypeId!=11||message.Guid.ServerId!=0||body is not PlayerCreateBody||body is HeroCreateBody||!(instance.MapId==25||allowCrossMapRemote&&instance.MapId==8)))throw Invalid("remote_identity");
        definition ??= canonical ? MobileOrdinaryDefinitions.ForMap(instance.MapId, allowWestCreature).FirstOrDefault(d => message.Guid == ObjGuid.Create(d.SpawnId, 10)) : null;
        if (policy is not (OrdinaryAdmissionPolicy.ExistingPreviewV1 or OrdinaryAdmissionPolicy.CanonicalCreatureV1 or OrdinaryAdmissionPolicy.RemotePlayerV1)) throw Invalid("policy");
        if (canonical && (definition is null || definition.MapId != instance.MapId || message.Guid != ObjGuid.Create(definition.SpawnId, 10) || body is not CreatureCreateBody)) throw Invalid("canonical_creature_identity");
        // Full82 matches the exact fixed definition heading; admitted64 updates may rotate.
        if (canonical && !relocated && !allowPath && loc.Direction != (definition!.HeadingDegrees switch { 0 => new Vector3f(0,0,1), 90 => new Vector3f(1,0,0), 180 => new Vector3f(0,0,-1), 270 => new Vector3f(-1,0,0), _ => throw Invalid("canonical_heading") })) throw Invalid("canonical_direction");
        if (relocated && (!canonical && !remote || loc.Direction.Y != 0 || (!allowPath && loc.Direction.X == 0 && loc.Direction.Z == 0)))
            throw Invalid("relocate_direction");
        // NEW bounded lifetime contract: canonical instances start and remain immortal.
        // Elapsed age is the received uint value, never reset for this observer or refreshed locally.
        if ((!canonical && loc.SpawnElapsedMilliseconds != 0) || loc.LifeTimeMilliseconds != (canonical ? -1 : 0) || loc.MasterGuid != default ||
            !string.IsNullOrEmpty(loc.MasterName) || loc.AttachGuid != default || !string.IsNullOrEmpty(loc.AttachNode) ||
            unit.IsInCombat || unit.Buffs.Count != 0 || unit.CooldownGroups.Groups.Length != 3 ||
            unit.CooldownGroups.Groups.Any(g => g.Cooldowns.Count != 0) || (!allowPath && (move.IsMoving || move.IsTurning ||
            move.Points.Count != 0 || move.FacePosition != default || move.TargetPosition != default ||
            move.TargetDirection != default || move.KeepDistance != 0 || move.MovePathIndex != 0)))
            throw Invalid("unsupported_state");
        if(allowPath) { if(loc.Position.Y!=0||loc.Direction.Y!=0)throw Invalid("path_horizontal_domain"); _ = OrdinaryPathState.From82(message,remote); }
        if (body.Values32.Length != body.PropertyCount32 || body.Values64.Length != body.PropertyCount64 || body.Values32[4] < 1)
            throw Invalid("stats");
        if (canonical && (body.Values32[23] != definition!.LeftWeapon || body.Values32[24] != definition.RightWeapon)) throw Invalid("canonical_weapons");
        if (message.Guid.TypeId == 10 && body is CreatureCreateBody npc)
        {
            if (unit.CharPrototypeId != (definition?.PrototypeId ?? 1116u) || loc.ModelId != (definition?.ModelId ?? 4075u) || npc.Creature.SpawnId != (definition?.SpawnId ?? 24849u))
                throw Invalid("creature_asset");
            var presentation = OrdinaryNpcPresentations.Find(unit.CharPrototypeId, loc.ModelId) ?? throw Invalid("unmapped_asset");
            if (canonical && (definition!.LeftWeapon != 0 || definition.RightWeapon < 0 ||
                (presentation.RightProp?.ModelId ?? 0u) != (uint)definition.RightWeapon)) throw Invalid("canonical_presentation_weapons");
            var asset = presentation.Asset;
            return new(message.Guid, asset, loc.Position, NameOf(npc.Creature.NameOverride), unit.IsDead,
                relocated ? MathF.Atan2(loc.Direction.X, loc.Direction.Z) * (180f / MathF.PI) : definition?.HeadingDegrees, Health64:presentation.ShowCombatStats?body.Values64[3]:null, MaximumHealth64:presentation.ShowCombatStats?body.Values64[4]:null, Level:presentation.ShowCombatStats?body.Values32[4]:null);
        }
        if (message.Guid.TypeId == 11 && body is PlayerCreateBody player && body is not HeroCreateBody)
        {
            var p = player.Player; var path = p.PlayerNavPath; var interactive = p.Interactive;
            if (loc.ModelId != 0 || p.CreateConfigId != (allowFemalePlayer?10212u:1011u) || unit.CharPrototypeId == 0) throw Invalid("player_asset");
            if (remote && unit.CharPrototypeId != 900) throw Invalid("remote_prototype");
            if(remote){ValidateEquipment(p.VisibleEquipment);if(allowFemalePlayer)ValidateFemaleEquipment(p.VisibleEquipment,message.Guid);}
            if(!allowEquipment && p.VisibleEquipment.Count!=0)throw Invalid("equipment_disabled");
            if ((!remote && p.VisibleEquipment.Count != 0) || (!remote && (p.HasPlayerNavPath || path.Points.Count != 0 || path.TargetPosition != default ||
                path.KeepDistance != 0 || path.MovePathIndex != 0)) || interactive.IsInteracting || interactive.LastInteractingTime != 0 ||
                interactive.ActionId != 0 || interactive.IsFollower || interactive.OtherGuid != default ||
                !string.IsNullOrEmpty(interactive.TextAppearance) || !string.IsNullOrEmpty(p.Slogan) || p.GuildId != 0 ||
                !string.IsNullOrEmpty(p.GuildName) || p.GuildTitle != 0 || !string.IsNullOrEmpty(p.GuildNickname) ||
                p.EquippedTitleId != 0 || p.TitleUsesNickname || !string.IsNullOrEmpty(p.TitleNickname)) throw Invalid("player_state");
            if(remote && unit.Move.IsMoving)throw Invalid("remote_movement_policy");
            return new(message.Guid, allowFemalePlayer?OrdinaryAssetContract.Female10212:OrdinaryAssetContract.Male1011, loc.Position, NameOf(p.Name), unit.IsDead,
                remote && (loc.Direction.X!=0||loc.Direction.Z!=0)?MathF.Atan2(loc.Direction.X,loc.Direction.Z)*180/MathF.PI:null, VisibleEquipment:remote?p.VisibleEquipment.AsReadOnly():null,
                Health64:remote?body.Values64[3]:null, MaximumHealth64:remote?body.Values64[4]:null, MoveSpeedRaw32:remote?body.Values32[9]:null, Level:remote && body.Values32[4] is >=1 and <=2 ? body.Values32[4] : null);
        }
        throw Invalid("ordinary_type");
    }
    private static New_OrdinaryRenderProjection ProjectSource(CreateObjectMessage message, InstGuid instance, SourceNpcPresentation? source)
    {
        if (source is null || !source.Current || source.Owner.Instance != instance || message.Guid != source.Guid ||
            message.Guid.ServerId != 0 || message.Body is not CreatureCreateBody body) throw Invalid("source_identity");
        var row = source.Instance; var template = source.Template; var loc = body.Locatable; var unit = body.Unit; var move = unit.Move;
        bool fixedIdle = source.PresentationDescriptor.PresentationKind == SourceVisualPresentationKind.FixedIdleOnly;
        bool quarantineMoving = fixedIdle && move.IsMoving;
        // Validate real path shape without enabling path simulation. Only the adapter decides
        // local per-creation quarantine; malformed state and identity still fail strictly.
        if (quarantineMoving) _ = OrdinaryPathState.From82(message);
        // NEW stationary display: source native0 is +nativeY, mapped by the
        // server to scene +Z. No client inverse projection or per-species rule.
        if (row.NativeDirection64 != 0 || loc.Position != new Vector3f(row.X, row.Y, row.Z) || loc.Direction != new Vector3f(0, 0, 1) ||
            loc.ModelId != template.ModelId || unit.CharPrototypeId != template.PrototypeId || body.Creature.SpawnId != row.RuntimeUid ||
            NameOf(body.Creature.NameOverride) != template.DisplayName || loc.LifeTimeMilliseconds != -1 ||
            loc.MasterGuid != default || !string.IsNullOrEmpty(loc.MasterName) || loc.AttachGuid != default || !string.IsNullOrEmpty(loc.AttachNode) ||
            (!fixedIdle && unit.IsDead) || unit.IsInCombat || unit.Buffs.Count != 0 || unit.CooldownGroups.Groups.Length != 3 ||
            unit.CooldownGroups.Groups.Any(g => g.Cooldowns.Count != 0) || (!quarantineMoving && (move.IsMoving || move.IsTurning || move.Points.Count != 0 ||
            move.FacePosition != default || move.TargetPosition != default || move.TargetDirection != default || move.KeepDistance != 0 || move.MovePathIndex != 0)))
            throw Invalid("source_display_state");
        if (body.Values32.Length != body.PropertyCount32 || body.Values64.Length != body.PropertyCount64 ||
            body.Values32[4] != template.Level ||
            (fixedIdle && unit.IsDead ? body.Values64[3] < 0 || body.Values64[3] > template.InitialHp : body.Values64[3] != template.InitialHp) ||
            body.Values64[4] != template.InitialHp ||
            body.Values32[18] != -1 || body.Values32.Where((value, index) => index is not (4 or 18)).Any(value => value != 0) ||
            body.Values64.Where((value, index) => index is not (3 or 4)).Any(value => value != 0)) throw Invalid("source_stats");
        return new(message.Guid, OrdinaryAssetContract.SourceNpc, loc.Position, template.DisplayName, unit.IsDead, 0, Moving: move.IsMoving,
            Health64: body.Values64[3], MaximumHealth64: body.Values64[4], Level: body.Values32[4], SourceNpc: source);
    }
    private static New_OrdinaryRenderProjection ProjectFixedSource(CreateObjectMessage message, InstGuid instance, SourceFixedPresentation? source)
    {
        if (source is null || !source.Current || source.Owner.Instance != instance || message.Guid != source.Guid ||
            message.Guid.ServerId != 0 || message.Body is not CreatureCreateBody body) throw Invalid("source_identity");
        var row = source.Instance; var template = source.Template; var initialization = template.Initialization; var loc = body.Locatable; var unit = body.Unit; var move = unit.Move;
        bool fixedIdle = source.PresentationDescriptor.PresentationKind == SourceVisualPresentationKind.FixedIdleOnly;
        if (!fixedIdle) throw Invalid("fixed_visual_capability");
        bool quarantineMoving = fixedIdle && move.IsMoving;
        // Validate real path shape without enabling path simulation. Only the adapter decides
        // local per-creation quarantine; malformed state and identity still fail strictly.
        if (quarantineMoving) _ = OrdinaryPathState.From82(message);
        // NEW stationary display: source native0 is +nativeY, mapped by the
        // server to scene +Z. No client inverse projection or per-species rule.
        if (row.NativeDirection64 != 0 || loc.Position != new Vector3f(row.X, row.Y, row.Z) || loc.Direction != new Vector3f(0, 0, 1) ||
            loc.ModelId != template.ModelId || unit.CharPrototypeId != template.PrototypeId || body.Creature.SpawnId != row.RuntimeUid ||
            body.Creature.NameOverride != row.RecordDisplayName || loc.LifeTimeMilliseconds != -1 ||
            loc.MasterGuid != default || !string.IsNullOrEmpty(loc.MasterName) || loc.AttachGuid != default || !string.IsNullOrEmpty(loc.AttachNode) ||
            (!fixedIdle && unit.IsDead) || unit.IsInCombat || unit.Buffs.Count != 0 || unit.CooldownGroups.Groups.Length != 3 ||
            unit.CooldownGroups.Groups.Any(g => g.Cooldowns.Count != 0) || (!quarantineMoving && (move.IsMoving || move.IsTurning || move.Points.Count != 0 ||
            move.FacePosition != default || move.TargetPosition != default || move.TargetDirection != default || move.KeepDistance != 0 || move.MovePathIndex != 0)))
            throw Invalid("source_display_state");
        if (body.Values32.Length != body.PropertyCount32 || body.Values64.Length != body.PropertyCount64 ||
            body.Values32[4] != initialization.InternalLevel ||
            (fixedIdle && unit.IsDead ? body.Values64[3] < 0 || body.Values64[3] > initialization.InternalHp : body.Values64[3] != initialization.InternalHp) ||
            body.Values64[4] != initialization.InternalHp ||
            body.Values32[18] != -1 || body.Values32.Where((value, index) => index is not (4 or 18)).Any(value => value != 0) ||
            body.Values64.Where((value, index) => index is not (3 or 4)).Any(value => value != 0)) throw Invalid("source_stats");
        return new(message.Guid, OrdinaryAssetContract.SourceNpc, loc.Position, row.RecordDisplayName, unit.IsDead, 0, Moving: move.IsMoving,
            Health64: null, MaximumHealth64: null, Level: template.SourceLevel) { SourceFixed = source };
    }
    internal static void ValidateFemaleEquipment(IReadOnlyList<ItemInSlot> equipment,ObjGuid owner)
    {
        if(owner.TypeId!=11||owner.ServerId!=0||owner.Uid is 0 or >0x00ffffff||equipment.Count>1)throw Invalid("female_equipment_owner_or_count");
        foreach(var value in equipment)
        {
            var item=value.Item;var entry=MobileFemaleEquipmentCatalog.FindType(item.TypeId);
            if(value.Slot!=10||entry is null||item.Count!=1||item.Status!=0||item.Owner!=owner.Uid||item.Creator!=owner.Uid||
                item.Guid!=MobileFemaleEquipmentCatalog.WireGuid(owner.Uid,entry.Ordinal)||item.SerialNumber!=item.Guid)
                throw Invalid("female_equipment_identity");
        }
    }
    internal static void ValidateEquipment(IReadOnlyList<ItemInSlot> equipment)
    {
        // NEW defensive admission. Original Player owns exactly42 slots and replaces the whole array.
        if(equipment.Count>42)throw Invalid("equipment_count");
        var slots=new HashSet<uint>();
        foreach(var item in equipment)
            if(item is null||item.Item is null||item.Slot>=42||!slots.Add(item.Slot))throw Invalid("equipment_slot");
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
    public OrdinaryAdmissionPolicy AdmissionPolicy { get; }
    public bool AllowPathMotion { get; }
    public bool AllowCombatWander { get; }
    public bool AllowCombatDensityWander { get; }
    public bool AllowCombatFieldWander { get; }
    public bool AllowsCombatWander(ObjGuid guid)=>AllowCombatWander&&Instance.MapId==8&&guid==ObjGuid.Create(guid.Uid,10)&&definitions.ContainsKey(guid)&&MobileOrdinaryDefinitions.IsCombatPracticeTarget(8,guid.Uid,AllowCombatDensityWander,AllowCombatFieldWander);
    public bool AllowBladeEnemyChase { get; }
    public bool AllowBladeEnduranceCamp { get; }
    public bool AllowsBladeEnemyChase(ObjGuid guid)=>AllowBladeEnemyChase&&Instance.MapId==MobileBladeEnemyCombatContract.MapId&&
        guid==ObjGuid.Create(MobileBladeEnemyCombatContract.NpcUid,10)&&definitions.TryGetValue(guid,out var d)&&
        d.PrototypeId==MobileBladeEnemyCombatContract.PrototypeId&&d.ModelId==MobileBladeEnemyCombatContract.ModelId;
    private bool AllowsPath(ObjGuid guid)=>AllowPathMotion||AllowsCombatWander(guid)||AllowsBladeEnemyChase(guid);
    public bool AllowCrossMapRemote { get; }
    public bool AllowEquipment { get; }
    public bool AllowFemalePlayer { get; }
    public bool AllowWestCreature { get; }
    private readonly IReadOnlyDictionary<ObjGuid, MobileOrdinaryDefinition> definitions;
    public SourceNpcRoster? SourceRoster { get; }
    public SourceFixedRoster? FixedRoster { get; }
    private bool SourceOwnersCurrent => (SourceRoster is null || SourceRoster.OwnerCurrent && SourceRoster.IsCommitted) &&
        (FixedRoster is null || FixedRoster.OwnerCurrent && FixedRoster.IsCommitted);
    public bool Active { get { if (!SourceOwnersCurrent) Retire(); return Registry.Active; } }
    public ISourceNpcPresentation? FindSourcePresentation(ObjGuid guid) => SourceOwnersCurrent
        ? (ISourceNpcPresentation?)SourceRoster?.Find(guid) ?? FixedRoster?.Find(guid) : null;
    public bool AllowsCreature(ObjGuid guid) => SourceRoster is not null ? FindSourcePresentation(guid) is not null : definitions.ContainsKey(guid);
    public ObjGuid ExpectedCreatureGuid => ObjGuid.Create(AllowWestCreature ? 45132u : 24849u, 10);
    public New_OrdinaryRenderScope(ObjGuid hero, InstGuid instance, int capacity, OrdinaryAdmissionPolicy admissionPolicy = OrdinaryAdmissionPolicy.ExistingPreviewV1, bool allowPathMotion = false, bool allowWestCreature = false, bool crossMapEntries = false, bool allowCrossMapRemote = false, bool allowEquipment = false, bool allowCombatNpc = false, bool allowCombatDensity = false, bool allowCombatField = false, bool allowCombatWander = false, bool allowCombatDensityWander = false, bool allowCombatFieldWander = false, bool allowFemalePlayer = false, bool allowBladeEnemyChase = false, bool allowBladeEnduranceCamp = false, IReadOnlyList<MobileConfiguredSpawnDescriptor>? configuredSpawns = null, SourceNpcRoster? sourceRoster = null, SourceFixedRoster? fixedRoster = null)
    {
        if (admissionPolicy == OrdinaryAdmissionPolicy.SourceNpcDisplayV1)
        {
            if (sourceRoster is null || !sourceRoster.OwnerCurrent || !sourceRoster.IsCommitted || sourceRoster.Instance != instance || capacity != sourceRoster.Count + (fixedRoster?.Count ?? 0) || capacity > Jianxia2.Shared.SourceWorld.SourceWorldWire.MaximumInstances ||
                fixedRoster is not null && (!fixedRoster.OwnerCurrent || !fixedRoster.IsCommitted || fixedRoster.Instance != instance || fixedRoster.WorldEpoch != sourceRoster.WorldEpoch || fixedRoster.SelectionEpoch != sourceRoster.SelectionEpoch) ||
                allowPathMotion || allowWestCreature || crossMapEntries || allowCrossMapRemote || allowEquipment || allowCombatNpc || allowCombatDensity || allowCombatField ||
                allowCombatWander || allowCombatDensityWander || allowCombatFieldWander || allowFemalePlayer || allowBladeEnemyChase || allowBladeEnduranceCamp || configuredSpawns is not null)
                throw new ArgumentException("source_render_scope");
            if (fixedRoster is not null && sourceRoster.Entries.Select(x => x.Guid).Intersect(fixedRoster.Entries.Select(x => x.Guid)).Any())
                throw new ArgumentException("source_duplicate_origin_uid");
            SourceRoster = sourceRoster; FixedRoster = fixedRoster; Hero = hero; Instance = instance; AdmissionPolicy = admissionPolicy;
            definitions = new System.Collections.ObjectModel.ReadOnlyDictionary<ObjGuid, MobileOrdinaryDefinition>(new Dictionary<ObjGuid, MobileOrdinaryDefinition>());
            Registry = new(hero, Math.Max(1, capacity)); return;
        }
        if (sourceRoster is not null || fixedRoster is not null) throw new ArgumentException("source_roster_wrong_policy");
        if(allowBladeEnemyChase&&(!allowCombatNpc||!crossMapEntries||allowPathMotion||allowCombatWander||admissionPolicy!=OrdinaryAdmissionPolicy.CanonicalCreatureV1))throw new ArgumentException("blade_enemy_chase_scope");
        if(allowBladeEnduranceCamp && (!allowCombatNpc || allowCombatDensity || allowCombatField || allowPathMotion || allowCombatWander || admissionPolicy!=OrdinaryAdmissionPolicy.CanonicalCreatureV1 || !crossMapEntries))throw new ArgumentException("blade_endurance_camp_scope");
        AllowBladeEnduranceCamp=allowBladeEnduranceCamp;
        AllowBladeEnemyChase=allowBladeEnemyChase;
        if(allowCombatWander&&(!allowCombatNpc||admissionPolicy!=OrdinaryAdmissionPolicy.CanonicalCreatureV1))throw new ArgumentException("combat_wander_scope");
        AllowCombatWander=allowCombatWander;
        if(allowCombatDensityWander&&(!allowCombatWander||!allowCombatDensity))throw new ArgumentException("combat_density_wander_scope");
        AllowCombatDensityWander=allowCombatDensityWander;
        if(allowCombatFieldWander&&(!allowCombatDensityWander||!allowCombatField))throw new ArgumentException("combat_field_wander_scope");
        AllowCombatFieldWander=allowCombatFieldWander;
        if(allowCombatField&&!allowCombatDensity)throw new ArgumentException("combat_field_scope");
        if(allowCombatDensity&&!allowCombatNpc)throw new ArgumentException("combat_density_scope");
        if(allowCombatNpc && (admissionPolicy!=OrdinaryAdmissionPolicy.CanonicalCreatureV1||!crossMapEntries))throw new ArgumentException("combat_npc_scope");
        if(allowCrossMapRemote && admissionPolicy!=OrdinaryAdmissionPolicy.RemotePlayerV1)throw new ArgumentException("remote_crossmap_scope_policy");
        if (admissionPolicy is not (OrdinaryAdmissionPolicy.ExistingPreviewV1 or OrdinaryAdmissionPolicy.CanonicalCreatureV1 or OrdinaryAdmissionPolicy.RemotePlayerV1) ||
            admissionPolicy == OrdinaryAdmissionPolicy.CanonicalCreatureV1 && capacity < 1)
            throw new ArgumentException("ordinary_admission_policy");
        if(allowPathMotion && (admissionPolicy is not (OrdinaryAdmissionPolicy.CanonicalCreatureV1 or OrdinaryAdmissionPolicy.RemotePlayerV1) || !(instance.MapId==25||allowCrossMapRemote&&instance.MapId==8)))throw new ArgumentException("ordinary_path_policy");
        if (allowWestCreature && (admissionPolicy != OrdinaryAdmissionPolicy.CanonicalCreatureV1 || instance.MapId != 8 || allowPathMotion)) throw new ArgumentException("ordinary_west_policy");
        IReadOnlyList<MobileOrdinaryDefinition> entries = admissionPolicy == OrdinaryAdmissionPolicy.CanonicalCreatureV1 ? MobileOrdinaryDefinitions.ForMap(instance.MapId, allowWestCreature || crossMapEntries, includeLearningNpc: crossMapEntries, includeCombatNpc: allowCombatNpc && configuredSpawns?.Any(d=>d.Role==MobileConfiguredSpawnRole.CombatMonster)!=true, includeCombatDensity: allowCombatDensity, includeCombatField: allowCombatField) : Array.Empty<MobileOrdinaryDefinition>();
        if(configuredSpawns is not null)
        {
            foreach(var d in configuredSpawns){MobileConfiguredSpawnCatalog.RequireCanonical(d);if(d.MapId!=instance.MapId)throw new ArgumentException("configured_render_map");if(d.Role==MobileConfiguredSpawnRole.CombatMonster&&(!allowCombatNpc||allowBladeEnduranceCamp||allowBladeEnemyChase||allowCombatDensity||allowCombatField))throw new ArgumentException("configured_render_basic_only");}
            entries=entries.Concat(configuredSpawns.Select(d=>d.Definition)).ToArray();
        }
        if(allowBladeEnduranceCamp && instance.MapId==8)entries=entries.Concat(MobileBladeEnduranceCampContract.TargetCatalog).ToArray();
        if (admissionPolicy == OrdinaryAdmissionPolicy.CanonicalCreatureV1 && (entries.Count != capacity || crossMapEntries && allowPathMotion)) throw new ArgumentException("ordinary_entry_table");
        definitions = new System.Collections.ObjectModel.ReadOnlyDictionary<ObjGuid, MobileOrdinaryDefinition>(entries.ToDictionary(d => ObjGuid.Create(d.SpawnId,10)));
        if(admissionPolicy==OrdinaryAdmissionPolicy.RemotePlayerV1 && (capacity!=1||!allowPathMotion||!(instance.MapId==25||allowCrossMapRemote&&instance.MapId==8)))throw new ArgumentException("remote_scope_policy");
        if(allowEquipment && admissionPolicy!=OrdinaryAdmissionPolicy.RemotePlayerV1)throw new ArgumentException("remote_equipment_policy");
        if(allowFemalePlayer&&(admissionPolicy!=OrdinaryAdmissionPolicy.RemotePlayerV1||!allowEquipment||instance.MapId!=25||allowCrossMapRemote))throw new ArgumentException("female_remote_scope_policy");
        AllowFemalePlayer=allowFemalePlayer;
        AllowEquipment=allowEquipment;
        AllowCrossMapRemote=allowCrossMapRemote;
        AllowWestCreature = allowWestCreature;
        Hero = hero; Instance = instance; AdmissionPolicy = admissionPolicy; AllowPathMotion=allowPathMotion; Registry = new(hero, capacity, allowPathMotion, admissionPolicy==OrdinaryAdmissionPolicy.RemotePlayerV1,additionalPathGuids:definitions.Keys.Where(guid=>AllowsCombatWander(guid)||AllowsBladeEnemyChase(guid)).ToArray());
    }
    public IEnumerable<New_OrdinaryObject> Entries => Registry.Active
        ? keys.Select(key => Registry.FindController(key)).OfType<New_OrdinaryObject>().ToArray() : [];
    public void Receive(Packet packet)
    {
        if (!SourceOwnersCurrent) { Retire(); throw new InvalidOperationException("source_owner_retired"); }
        if (!Registry.Active) throw new InvalidOperationException("ordinary_scope_retired");
        if (packet.Opcode == 82)
        {
            var decoded = MobileWorldCodec.DecodeCreateObject(packet, Hero);
            var next = New_OrdinaryRenderProjection.Project(decoded, Hero, Instance, AdmissionPolicy, allowPath: AllowsPath(decoded.Guid), allowWestCreature: AllowWestCreature, definition: definitions.GetValueOrDefault(decoded.Guid), allowCrossMapRemote: AllowCrossMapRemote, allowEquipment: AllowEquipment, allowFemalePlayer: AllowFemalePlayer, sourceNpc: SourceRoster?.Find(decoded.Guid), sourceFixed: FixedRoster?.Find(decoded.Guid));
            if (Registry.FindController(decoded.Guid) is { } old && Project(old).Asset != next.Asset)
                throw new InvalidDataException("ordinary_asset_changed");
            if (SourceRoster is not null && Registry.FindController(decoded.Guid) is not null) throw new InvalidDataException("source_duplicate_create");
            var entry = Registry.Receive82(packet); keys.Add(entry.Guid);
        }
        else if (packet.Opcode == 83)
        {
            var guid = MobileWorldCodec.DecodeRemoveObject(packet);
            if (SourceRoster is not null)
            {
                if (SourceRoster.Find(guid) is not null) SourceRoster.Remove(guid);
                else if (FixedRoster?.Find(guid) is not null) FixedRoster.Remove(guid);
                else throw new InvalidDataException("source_remove_unknown");
            }
            Registry.Receive83(packet); keys.Remove(guid);
        }
        else throw new InvalidDataException("ordinary_opcode");
    }
    // Already decoded once by the facade. This is not a second wire ingress.
    public bool ApplyMoveSpeed32(ObjGuid guid, int? raw, int? turnRaw = null)
    {
        if (AdmissionPolicy != OrdinaryAdmissionPolicy.CanonicalCreatureV1 || !Registry.Active)
            throw new InvalidOperationException("ordinary_speed_scope");
        if (raw.HasValue && (!float.IsFinite(BitConverter.Int32BitsToSingle(raw.Value)) || BitConverter.Int32BitsToSingle(raw.Value) < 0))
            throw new InvalidDataException("ordinary_speed_range");
        if (turnRaw.HasValue && (!float.IsFinite(BitConverter.Int32BitsToSingle(turnRaw.Value)) || BitConverter.Int32BitsToSingle(turnRaw.Value) < 0))
            throw new InvalidDataException("ordinary_turn_speed_range");
        return Registry.ApplyMoveSpeed32(guid, raw, turnRaw);
    }
    public bool ApplyHealth64(ObjGuid guid, long? health, long? maximum)
    {
        if (AdmissionPolicy != OrdinaryAdmissionPolicy.CanonicalCreatureV1 || !Registry.Active)
            throw new InvalidOperationException("ordinary_health_scope");
        if (health is < 0 or > int.MaxValue || maximum is < 0 or > int.MaxValue)
            throw new InvalidDataException("ordinary_health_range");
        return Registry.ApplyHealth64(guid, health, maximum);
    }
    public bool ApplyDead(ObjGuid guid, bool dead)
    {
        if (AdmissionPolicy != OrdinaryAdmissionPolicy.CanonicalCreatureV1 || !Registry.Active)
            throw new InvalidOperationException("ordinary_dead_scope");
        return Registry.ApplyDead(guid, dead);
    }
    public bool ApplyRelocate(ObjGuid guid, Vector3f position, Vector3f direction)
    {
        if (AdmissionPolicy is not (OrdinaryAdmissionPolicy.CanonicalCreatureV1 or OrdinaryAdmissionPolicy.RemotePlayerV1) || !Registry.Active)
            throw new InvalidOperationException("ordinary_relocate_scope");
        if (AdmissionPolicy == OrdinaryAdmissionPolicy.RemotePlayerV1 &&
            (guid == Hero || guid.TypeId != 11 || guid.ServerId != 0 || guid.Uid == 0 || position.Y != 0))
            throw new InvalidDataException("remote_relocate_identity_or_position");
        if (!float.IsFinite(position.X) || !float.IsFinite(position.Y) || !float.IsFinite(position.Z) ||
            !float.IsFinite(direction.X) || !float.IsFinite(direction.Y) || !float.IsFinite(direction.Z) ||
            direction.Y != 0 || (direction.X == 0 && direction.Z == 0))
            throw new InvalidDataException("ordinary_relocate_transform");
        // A retained path must stay inside its existing finite horizontal domain.
        if (AllowsPath(guid) && (position.Y != 0 || Math.Abs(position.X) > 100000 || Math.Abs(position.Z) > 100000 ||
            Math.Abs(direction.X) > 100000 || Math.Abs(direction.Z) > 100000))
            throw new InvalidDataException("ordinary_relocate_path_domain");
        return Registry.ApplyRelocate(guid, position, direction);
    }
    public bool ApplyStopCorrection(ObjGuid guid, Vector3f position, Vector3f direction)
    {
        if (AdmissionPolicy != OrdinaryAdmissionPolicy.CanonicalCreatureV1 || !Registry.Active)
            throw new InvalidOperationException("ordinary_stop_scope");
        if (!float.IsFinite(position.X) || !float.IsFinite(position.Y) || !float.IsFinite(position.Z) ||
            !float.IsFinite(direction.X) || !float.IsFinite(direction.Y) || !float.IsFinite(direction.Z) ||
            (direction.Y < 2147483648f && (direction.Y != 0 || (direction.X == 0 && direction.Z == 0))))
            throw new InvalidDataException("ordinary_stop_transform");
        return Registry.ApplyStopCorrection(guid, position, direction);
    }
    internal bool ApplyPath(OrdinaryPathPacket packet,bool start)
    {
        if(!AllowsPath(packet.Guid)||AdmissionPolicy is not (OrdinaryAdmissionPolicy.CanonicalCreatureV1 or OrdinaryAdmissionPolicy.RemotePlayerV1)||!Registry.Active)throw new InvalidOperationException("ordinary_path_scope");
        return Registry.ApplyPath(packet,start);
    }
    internal void ReceiveTurn(Packet packet)
    {
        if(!AllowPathMotion||AdmissionPolicy is not (OrdinaryAdmissionPolicy.CanonicalCreatureV1 or OrdinaryAdmissionPolicy.RemotePlayerV1)||!Registry.Active)
            throw new InvalidOperationException("ordinary_turn_scope");
        if(packet.Opcode is not (219 or 220 or 221))throw new InvalidDataException("ordinary_turn_opcode");
        var r=new PacketReader(packet.Payload);var guid=r.Guid();var position=r.Vec3();var direction=r.Vec3();
        var target=packet.Opcode==219?r.Vec3():default;r.EnsureEnd();
        if(guid==Hero||guid.ServerId!=0||guid.Uid==0||guid.TypeId!=(AdmissionPolicy==OrdinaryAdmissionPolicy.RemotePlayerV1?11:10))
            throw new InvalidDataException("ordinary_turn_identity");
        static bool Horizontal(Vector3f v)=>float.IsFinite(v.X)&&float.IsFinite(v.Y)&&float.IsFinite(v.Z)&&v.Y==0&&Math.Abs(v.X)<=100000&&Math.Abs(v.Z)<=100000;
        if(!Horizontal(position)||!float.IsFinite(direction.X)||!float.IsFinite(direction.Y)||!float.IsFinite(direction.Z)||
           (direction.Y<2147483648f&&(!Horizontal(direction)||(direction.X==0&&direction.Z==0)))||
           packet.Opcode==219&&!Horizontal(target))throw new InvalidDataException("ordinary_turn_transform");
        Registry.ApplyTurn(guid,packet.Opcode,position,direction,target);
    }
    internal void ReceiveRemoteEquipment(Packet packet)
    {
        if(!AllowEquipment||AdmissionPolicy!=OrdinaryAdmissionPolicy.RemotePlayerV1||!Registry.Active)throw new InvalidOperationException("remote_equipment_scope");
        var update=MobileWorldCodec.DecodeEquipmentReload(packet);
        if(update.Guid.TypeId!=11||update.Guid.ServerId!=0||update.Guid.Uid==0||update.Guid==Hero)throw new InvalidDataException("remote_equipment_identity");
        New_OrdinaryRenderProjection.ValidateEquipment(update.Equipment);
        if(AllowFemalePlayer)New_OrdinaryRenderProjection.ValidateFemaleEquipment(update.Equipment,update.Guid);
        Registry.ApplyEquipment(update); // Unknown full GUID is a no-op after strict whole-packet validation.
    }
    internal void ReceiveRemoteAttributes(Packet packet, bool allowLevel = false)
    {
        if(AdmissionPolicy!=OrdinaryAdmissionPolicy.RemotePlayerV1||!Registry.Active)throw new InvalidOperationException("remote_attribute_scope");
        var update=AttributeCodec.Decode(packet,ObjectPropertyType.Player);
        if(update.Guid.TypeId!=11||update.Guid.ServerId!=0||update.Guid.Uid==0||update.Guid==Hero)throw new InvalidDataException("remote_attribute_identity");
        // Negotiated84 adds actual signed level1..2. Original86/87 are raw writes
        // without property-change notifications; these overlays emit no events.
        if(packet.Opcode is 84 or 86)
        {
            if(update.Mask is { } mask32)
                for(int i=0;i<mask32.Length;i++)if((mask32.Span[i] & ~(i==0 && allowLevel && packet.Opcode==84?16:i==1?6:i==2?64:0))!=0)throw new InvalidDataException("remote_attribute32_mask");
            int? speed=null,turn=null,flags=null,level=null;
            foreach(var value in update.Values)
            {
                int bits=value.AsSigned32();
                if(value.Index==4 && allowLevel && packet.Opcode==84)
                { if(bits is <1 or >2)throw new InvalidDataException("remote_level_domain");level=bits;continue; }
                if(value.Index==22){flags=bits;continue;} // Raw I32. Only bit0x800 has a presentation meaning here.
                float v=BitConverter.Int32BitsToSingle(bits);
                if(!float.IsFinite(v)||v<0)throw new InvalidDataException("remote_attribute32_value");
                if(value.Index==9)speed=bits;else if(value.Index==10)turn=bits;else throw new InvalidDataException("remote_attribute32_slot");
            }
            Registry.ApplyRemotePlayer32(update.Guid,speed,turn,flags,level);
        }
        else if(packet.Opcode is 85 or 87)
        {
            if(update.Mask is { } mask64)
                for(int i=0;i<mask64.Length;i++)if((mask64.Span[i] & ~(i==0?24:0))!=0)throw new InvalidDataException("remote_attribute64_mask");
            long? hp=null,max=null;
            foreach(var value in update.Values)
            {
                if(value.RawBits>int.MaxValue)throw new InvalidDataException("remote_attribute64_value");
                if(value.Index==3)hp=(long)value.RawBits;else if(value.Index==4)max=(long)value.RawBits;else throw new InvalidDataException("remote_attribute64_slot");
            }
            Registry.ApplyHealth64(update.Guid,hp,max);
        }
        else throw new InvalidDataException("remote_attribute_opcode");
    }
    // Shared decode-only bridge for live Player motion and the explicitly held
    // old female connection/scope prefix. No synthetic object or scope is built.
    internal static OrdinaryPathPacket DecodeRemotePath(Packet packet)
    {
        if(packet.Opcode is not (47 or 48))throw new InvalidDataException("remote_path_opcode");
        var r=new PacketReader(packet.Payload);var guid=r.Guid();_=r.U32();var position=r.Vec3();var direction=r.Vec3();
        var w=new PacketWriter();w.Guid(guid);w.Vec3(position);w.Vec3(direction);
        if(packet.Opcode==47)
        {
            var target=r.Vec3();float keep=r.F32();uint index=r.U32();int n=r.Count(r.U32(),12);
            w.Vec3(new(0,float.MaxValue,0));w.Vec3(target);w.F32(keep);w.U32(index);w.U32((uint)n);
            for(int i=0;i<n;i++)w.Vec3(r.Vec3());r.EnsureEnd();
            return OrdinaryPathPacket.Decode(new(215,w.ToArray())); // shared PathMove schema, not a received NPC opcode.
        }
        w.U32(r.U32());r.EnsureEnd();return OrdinaryPathPacket.Decode(new(216,w.ToArray()));
    }
    internal void ReceiveRemoteMotion(Packet packet)
    {
        if(AdmissionPolicy!=OrdinaryAdmissionPolicy.RemotePlayerV1||!Registry.Active)throw new InvalidOperationException("remote_motion_scope");
        if(packet.Opcode is 47 or 48){Registry.ApplyPath(DecodeRemotePath(packet),packet.Opcode==47);return;}
        if(packet.Opcode!=49)throw new InvalidDataException("remote_motion_opcode");
        var r=new PacketReader(packet.Payload);var guid=r.Guid();_=r.U32();var position=r.Vec3();var direction=r.Vec3();r.EnsureEnd();
        if(!float.IsFinite(position.X)||!float.IsFinite(position.Y)||!float.IsFinite(position.Z)||position.Y!=0||
           !float.IsFinite(direction.X)||!float.IsFinite(direction.Y)||!float.IsFinite(direction.Z)||direction.Y!=0||(direction.X==0&&direction.Z==0))throw new InvalidDataException("remote_stop_transform");
        Registry.ApplyStopCorrection(guid,position,direction);
    }
    public void AdvanceStopCorrections(float seconds) => Registry.AdvanceStopCorrections(seconds);
    public New_OrdinaryRenderProjection Project(New_OrdinaryObject entry)
    {
        var value=New_OrdinaryRenderProjection.Project(entry.Snapshot(),Hero,Instance,AdmissionPolicy,entry.HasRelocation,AllowsPath(entry.Guid),AllowWestCreature,definitions.GetValueOrDefault(entry.Guid),AllowCrossMapRemote,AllowEquipment,AllowFemalePlayer, SourceRoster?.Find(entry.Guid), FixedRoster?.Find(entry.Guid));
        return value with { Position=entry.RemoteSpellStopPosition ?? value.Position, Name=entry.HasRename ? entry.RenamedName ?? string.Empty : value.Name, Moving=value.SourcePresentation is not null ? value.Moving : entry.PathMoving, HeadingDegrees=entry.PathHeadingDegrees ?? value.HeadingDegrees, PlayerWalkMode=AdmissionPolicy==OrdinaryAdmissionPolicy.RemotePlayerV1&&(entry.Snapshot().Body.Values32[22]&0x800)!=0 };
    }
    public bool Current(New_OrdinaryObject entry) => Active && SourceOwnersCurrent && (SourceRoster is null || FindSourcePresentation(entry.Guid) is not null) && entry.Alive &&
        ReferenceEquals(entry.ScopeIdentity, Registry.ScopeIdentity) && ReferenceEquals(Registry.FindController(entry.Guid), entry);
    public void Retire() { SourceRoster?.Retire(); FixedRoster?.Retire(); Registry.Retire(); keys.Clear(); }
}
