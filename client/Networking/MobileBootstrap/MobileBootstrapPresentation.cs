using System.Collections.ObjectModel;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceWorld;

namespace Jianxia2.Client.Networking.MobileBootstrap;

// Immutable view values. Wire bodies/arrays never become renderer authority.
public sealed record MobileMapPresentation(Guid FacadeId, long ConnectionGeneration, long ScopeEpoch,
    ObjGuid HeroGuid, InstGuid InstanceGuid, Vector3f LoadPosition)
{
    public bool PortalTravel { get; init; }
    internal SourceSingleMapDisplayPlan? PreparedSingleMapPlan { get; init; }
    public SourceSingleMapPlanIdentity? SingleMapDomainIdentity => PreparedSingleMapPlan?.Identity;
    public MobileMapDefinition Definition => PreparedSingleMapPlan?.Definition ?? MobileMapDefinition.Resolve(InstanceGuid.MapId, PortalTravel);
    public uint ResourceMapId => Definition.ResourceMapId;
    public uint SourceGsMapId => checked((uint)Definition.SourceGsMapId);
}

public sealed record MobileHeroPresentation(ObjGuid Guid, InstGuid InstanceGuid, Vector3f Position,
    uint CharPrototypeId, string Name, int Level, long Hp, long MaxHp, long Experience, bool IsDead)
{
    // NEW finite metric-owner projection. Null is outside this supported domain,
    // not a claim that the original mobile client's signed zero values are unknown.
    public long? Mp { get; init; }
    public long? MaxMp { get; init; }
    public long? Ap { get; init; }
    public long? MaxAp { get; init; }
    public long? Cash { get; init; }
    public uint AppearanceId { get; init; } = 1011;
    public uint WireModelId => 0;
    public string Gender => AppearanceId == 10212 ? "female" : "male";
    public string ModelPath => AppearanceId == 10212 ? MobileBootstrapPresentation.FemaleHeroModelPath : MobileBootstrapPresentation.HeroModelPath;
    // NEW static Godot display policy, not a recovered conversion of wire heading.
    public float HeadingDegrees => 0;
    public double HpRatio => Math.Clamp((double)Hp / MaxHp, 0, 1);
}

public sealed record MobileNpcPresentation(ObjGuid Guid, InstGuid InstanceGuid, Vector3f Position, string Name, int Level)
{
    public uint SpawnId => 24849;
    public uint CharPrototypeId => 1116;
    public uint ModelId => 4075;
    public string ModelPath => MobileBootstrapPresentation.NpcModelPath;
    public uint RightPropModelId => 3035;
    public string RightPropModelPath => MobileBootstrapPresentation.NpcRightPropModelPath;
    public float HeadingDegrees => 270;
    public float ModelScale => 1;
    public bool IsDead => false;
}

// A local name overlay retains the actual82 creation reference; it never replaces it.
public sealed record MobileObjectName(object CreationIdentity, string? Name);

public sealed record MobileBootstrapSnapshot
{
    public MobileMapPresentation? Map { get; }
    public bool Entered { get; }
    public MobileHeroPresentation? Hero { get; }
    public IReadOnlyDictionary<ObjGuid, MobileNpcPresentation> Npcs { get; }
    private readonly IReadOnlyDictionary<ObjGuid, MobileObjectName> names;
    public string CurrentName(ObjGuid guid)
    {
        object? creation = Hero is { } hero && hero.Guid == guid ? hero : Npcs.GetValueOrDefault(guid);
        if (creation is not null && names.TryGetValue(guid, out var value) && ReferenceEquals(value.CreationIdentity, creation))
            return value.Name ?? string.Empty; // Original null/empty name draws an empty label.
        return creation switch { MobileHeroPresentation h => h.Name, MobileNpcPresentation n => n.Name, _ => string.Empty };
    }
    public bool OwnerHpFixture { get; }
    public long? CurrentHp { get; }
    public long? CurrentMaxHp { get; }
    public long? CurrentMp { get; }
    public long? CurrentMaxMp { get; }
    public long? CurrentAp => Hero?.Ap;
    public long? CurrentMaxAp => Hero?.MaxAp;
    public long? TaskCash {get;init;}
    public long? CurrentCash => TaskCash??Hero?.Cash;
    public int? CurrentLevel { get; }
    public long? CurrentExperience { get; }
    public double? CurrentApRatio => CurrentAp is { } ap && CurrentMaxAp is > 0
        ? (double)ap / CurrentMaxAp.Value : null;
    public double? CurrentMpRatio => CurrentMp is { } mp && CurrentMaxMp is > 0
        ? (double)mp / CurrentMaxMp.Value : null;
    public double CurrentHpRatio => CurrentMaxHp is > 0 && CurrentHp is { } hp ? Math.Clamp((double)hp / CurrentMaxHp.Value, 0, 1) : 0;
    public MobileBootstrapSnapshot(MobileMapPresentation? map, bool entered, MobileHeroPresentation? hero,
        IReadOnlyDictionary<ObjGuid, MobileNpcPresentation> npcs, MobileAttributeState? attributes = null,
        IReadOnlyDictionary<ObjGuid, MobileObjectName>? names = null)
    {
        Map = map; Entered = entered; Hero = hero;
        this.names = new ReadOnlyDictionary<ObjGuid, MobileObjectName>(names is null ? new Dictionary<ObjGuid, MobileObjectName>() : new Dictionary<ObjGuid, MobileObjectName>(names));
        OwnerHpFixture = attributes is { Active: true, OwnerHpFixture: true };
        CurrentHp = hero is null ? null : attributes is { Active: true } && ReferenceEquals(attributes.Scope.CreationIdentity, hero)
            ? checked((long)attributes.ReadRaw(3)) : hero.Hp;
        CurrentMaxHp = hero is null ? null : attributes is { Active: true } && ReferenceEquals(attributes.Scope.CreationIdentity, hero)
            ? checked((long)attributes.ReadRaw(4)) : hero.MaxHp;
        bool currentAttributes = attributes is { Active: true } && hero is not null && ReferenceEquals(attributes.Scope.CreationIdentity, hero);
        // Raw 85 updates remain attached to this exact Hero creation. Existing
        // finite metric admission on 82 decides whether MP is known at all.
        CurrentMp = hero is null || hero.Mp is null ? null : currentAttributes ? checked((long)attributes!.ReadRaw(5)) : hero.Mp;
        CurrentMaxMp = hero is null || hero.MaxMp is null ? null : currentAttributes ? checked((long)attributes!.ReadRaw(6)) : hero.MaxMp;
        CurrentLevel = hero is null ? null : currentAttributes && attributes!.HasValues32 ? attributes.ReadRaw32(4) : hero.Level;
        CurrentExperience = hero is null ? null : currentAttributes ? checked((long)attributes!.ReadRaw(22)) : hero.Experience;
        Npcs = new ReadOnlyDictionary<ObjGuid, MobileNpcPresentation>(new Dictionary<ObjGuid, MobileNpcPresentation>(npcs));
    }
    // Each admitted 82 creates a fresh immutable projection instance. Reference
    // identity preserves an 83 -> 82 replacement even when Pump coalesces both
    // into one published snapshot, including byte-identical replacements.
    // This is a local creation identity, never a fabricated wire generation.
    public bool ContainsCreation(ObjGuid guid, object projection) => Entered &&
        (Hero is { } hero && hero.Guid == guid && ReferenceEquals(hero, projection) ||
         Npcs.TryGetValue(guid, out var npc) && ReferenceEquals(npc, projection));

    public static MobileBootstrapSnapshot Empty { get; } = new(null, false, null,
        new Dictionary<ObjGuid, MobileNpcPresentation>());
}

/// <summary>
/// Finite, explicitly NEW Godot bridge. CreateConfig1011 selects the existing
/// male1011 renderer directly; Unit.CharPrototype is diagnostic data and never
/// looked up (900 is not a recovered Unity row). This is not GS authority.
/// </summary>
public static class MobileBootstrapPresentation
{
    public const string HeroModelPath = "res://assets/characters/player_unity_1011.gltf";
    public const string FemaleHeroModelPath = "res://assets/characters/player_unity_10212.gltf";
    public const string NpcModelPath = "res://assets/characters/npc_10045.gltf";
    public const string NpcRightPropModelPath = "res://assets/characters/wea_npc_10040_spear.gltf";
    public static Vector3f NpcSourcePosition => new(74.41600036621094f, 0, 79.4822998046875f);

    public static MobileMapPresentation ProjectMap(Guid facadeId, long connectionGeneration, long scopeEpoch,
        PlayerLoadMap load, uint selectedCharacter, SourceSingleMapDisplayPlan? singleMapPlan = null)
    {
        if (load.HeroGuid != ObjGuid.Create(selectedCharacter, 11) || selectedCharacter == 0 ||
            !SupportedInstance(load.InstanceGuid, singleMapPlan))
            throw Invalid("map_identity");
        var p = load.LoadPosition;
        if (!Finite(new(p.X, p.Y, p.Z)) || !float.IsFinite(p.W)) throw Invalid("map_position");
        return new(facadeId, connectionGeneration, scopeEpoch, load.HeroGuid, load.InstanceGuid, new(p.X, p.Y, p.Z))
        { PreparedSingleMapPlan = singleMapPlan };
    }

    public static void ValidateEnter(MobileMapPresentation map, PlayerEnterMap enter)
    {
        if (enter.HeroGuid != map.HeroGuid || enter.InstanceGuid != map.InstanceGuid ||
            !Finite(enter.Position) || !Finite(enter.Direction) || enter.Position != map.LoadPosition)
            throw Invalid("enter_identity_or_position");
    }

    public static MobileHeroPresentation ProjectHero(PlayerEnterMap entered, CreateObjectMessage message, bool allowEquipment = false, bool allowMetricMp = false, IReadOnlyList<ItemInSlot>? inventoryBag = null, bool allowIronSpear = false, bool allowWeaponSupply = false, bool femaleProfile = false, bool femaleEquipment = false, bool tumoDemo = false, bool luohanRoot = false, bool rootWeaponExtension = false,ConfiguredWeaponViewV2? configuredEquipment = null,bool configuredSourceAccepted=false,IReadOnlyList<MobileTaskCashCapability>? taskCashCapabilities=null,SourceSingleMapDisplayPlan? singleMapPlan=null)
    {
        if(luohanRoot&&!tumoDemo)throw Invalid("luohan_equipment_requires_root_domain");
        if(tumoDemo&&(!allowEquipment||femaleProfile||femaleEquipment||allowIronSpear||allowWeaponSupply))throw Invalid("tumo_equipment_profile_required");
        if(femaleEquipment&&(!femaleProfile||!allowEquipment))throw Invalid("female_equipment_profile_required");
        if (femaleProfile && (allowEquipment && !femaleEquipment || allowIronSpear || allowWeaponSupply)) throw Invalid("female_profile_basic_only");
        if (message.Guid != entered.HeroGuid || message.Guid.TypeId != 11 || message.Guid.Uid == 0 || message.Guid.ServerId != 0 ||
            message.Body is not HeroCreateBody body) throw Invalid("hero_identity");
        ValidateCommon(body, entered.InstanceGuid, singleMapPlan);
        if (body.Locatable.ModelId != 0 || body.Unit.CharPrototypeId == 0 || body.Player.CreateConfigId != (femaleProfile ? 10212u : 1011u) ||
            femaleProfile && entered.InstanceGuid.MapId != 25 ||
            body.Locatable.Position != entered.Position) throw Invalid("hero_appearance_or_position");
        var player = body.Player;
        var path = player.PlayerNavPath;
        var interactive = player.Interactive;
        if (player.HasPlayerNavPath || path.Points.Count != 0 || path.TargetPosition != default ||
            path.KeepDistance != 0 || path.MovePathIndex != 0 || !allowEquipment && player.VisibleEquipment.Count != 0 ||
            interactive.IsInteracting || interactive.LastInteractingTime != 0 || interactive.ActionId != 0 ||
            interactive.IsFollower || interactive.OtherGuid != default || !string.IsNullOrEmpty(interactive.TextAppearance) ||
            !string.IsNullOrEmpty(player.Slogan) || player.GuildId != 0 || !string.IsNullOrEmpty(player.GuildName) ||
            player.GuildTitle != 0 || !string.IsNullOrEmpty(player.GuildNickname) || player.EquippedTitleId != 0 ||
            player.TitleUsesNickname || !string.IsNullOrEmpty(player.TitleNickname)) throw Invalid("hero_unsupported_state");
        var hero = body.Hero; var inventory = hero.Inventory;
        if ((!allowEquipment && (inventory.Equipment.Count != 0 || inventory.Bag.Count != 0)) || inventory.Bank.Count != 0 ||
            inventory.LifeBag.Count != 0 || inventory.SeaPearlBag.Count != 0 || inventory.ElementSealBag.Count != 0 ||
            inventory.WardrobeBag.Count != 0 || inventory.BankCapacity != 0 || inventory.LifeBagCapacity != 0 ||
            inventory.SeaPearlBagCapacity != 0 || inventory.ElementSealBagCapacity != 0 || inventory.BagCapacity > 128 ||
            hero.Quests.Quests.Count != 0 || hero.Quests.WatchedStatuses.Count != 0 || hero.UnlockedFunctions.Count != 0 ||
            hero.HeroBuffs.Count != 0 || !Empty(hero.HeroCooldownGroups) || hero.Modifiers.Count != 0 ||
            hero.Replacements.Count != 0 || hero.IsStealthLogin) throw Invalid("hero_owned_state");
        if (body.Values32.Length != 38 || body.Values64.Length != 80 || body.Values32[4] < 1 ||
            body.Values64[4] <= 0 || body.Values64[3] < 0 || body.Values64[3] > body.Values64[4] || body.Values64[22] < 0)
            throw Invalid("hero_display_values");
        if(allowEquipment)_=new MobileEquipmentState(message.Guid,body,inventoryBag,allowIronSpear:allowIronSpear,allowWeaponSupply:allowWeaponSupply,femaleEquipment:femaleEquipment,tumoDemo:tumoDemo,luohanRoot:luohanRoot,allowRootWeaponExtension:rootWeaponExtension,configuredEquipment:configuredEquipment,configuredSourceAccepted:configuredSourceAccepted);
        string name = BoundedName(player.Name);
        return new(message.Guid, entered.InstanceGuid, body.Locatable.Position, body.Unit.CharPrototypeId,
            name, body.Values32[4], body.Values64[3], body.Values64[4], body.Values64[22], body.Unit.IsDead)
        {
            AppearanceId = body.Player.CreateConfigId,
            // Actual wire slots, held by this82 creation. Do not fabricate a value
            // for the old restricted0/0 bootstrap or consume unrelated84/85 updates.
            Mp = allowMetricMp && body.Values64[6] is >= 1 and <= 1_000_000 &&
                body.Values64[5] >= 0 && body.Values64[5] <= body.Values64[6] ? body.Values64[5] : null,
            MaxMp = allowMetricMp && body.Values64[6] is >= 1 and <= 1_000_000 &&
                body.Values64[5] >= 0 && body.Values64[5] <= body.Values64[6] ? body.Values64[6] : null,
            // Reuse the same explicit metric-resource profile gate; no new wire flag.
            Ap = allowMetricMp && body.Values64[12] is >= 1 and <= 1_000_000 &&
                body.Values64[11] >= 0 && body.Values64[11] <= body.Values64[12] ? body.Values64[11] : null,
            MaxAp = allowMetricMp && body.Values64[12] is >= 1 and <= 1_000_000 &&
                body.Values64[11] >= 0 && body.Values64[11] <= body.Values64[12] ? body.Values64[12] : null,
            // NEW supported metric-owner cash domain is exactly zero copper.
            // Preserve signed I64; never reinterpret an unsupported negative as U64.
            Cash = taskCashCapabilities is not null ? MobileTaskCashContract.IsPossibleBalance(taskCashCapabilities,body.Values64[27])?body.Values64[27]:throw Invalid("task_cash_creation_domain") : allowMetricMp && body.Values64[27] == 0 ? 0L : null
        };
    }

    public static MobileNpcPresentation ProjectNpc(PlayerEnterMap entered, CreateObjectMessage message)
    {
        if (message.Guid != ObjGuid.Create(24849, 10) || message.Body is not CreatureCreateBody body)
            throw Invalid("npc_identity");
        ValidateCommon(body, entered.InstanceGuid);
        if (!MobileMapDefinition.Resolve(entered.InstanceGuid.MapId).AllowsOrdinaryCreature) throw Invalid("npc_map_not_configured");
        if (body.Creature.SpawnId != 24849 || body.Unit.CharPrototypeId != 1116 || body.Locatable.ModelId != 4075 ||
            body.Locatable.Position != NpcSourcePosition || body.Locatable.Direction != new Vector3f(0, 0, 1) ||
            body.Creature.NameOverride != "野叟" || body.Unit.IsDead || body.Values32.Length != 25 ||
            body.Values64.Length != 24 || body.Values32[4] != 80 || body.Values64.Any(v => v != 0) ||
            body.Values32.Where((_, index) => index != 4).Any(v => v != 0))
            throw Invalid("npc_display_tuple");
        return new(message.Guid, entered.InstanceGuid, body.Locatable.Position, "野叟", body.Values32[4]);
    }

    private static void ValidateCommon(ObjectCreateBody body, InstGuid instance, SourceSingleMapDisplayPlan? singleMapPlan = null)
    {
        var loc = body.Locatable; var unit = body.Unit; var move = unit.Move;
        if (!SupportedInstance(instance, singleMapPlan) || loc.InstanceGuidConsumedDiscarded != instance)
            throw Invalid("object_instance");
        if (!Finite(loc.Position) || !Finite(loc.Direction)) throw Invalid("object_position");
        if (loc.SpawnElapsedMilliseconds != 0 || loc.LifeTimeMilliseconds != 0 || loc.MasterGuid != default ||
            !string.IsNullOrEmpty(loc.MasterName) || loc.AttachGuid != default || !string.IsNullOrEmpty(loc.AttachNode) ||
            unit.IsInCombat || unit.Buffs.Count != 0 || !Empty(unit.CooldownGroups) ||
            move.IsMoving || move.IsTurning || move.Points.Count != 0 || move.FacePosition != default ||
            move.TargetPosition != default || move.TargetDirection != default || move.KeepDistance != 0 || move.MovePathIndex != 0)
            throw Invalid("object_unsupported_state");
    }
    internal static bool SupportedInstance(InstGuid instance) => instance.MapId is 25 or 8 &&
        instance == InstGuid.Create(1, instance.MapId, MobileMapDefinition.Resolve(instance.MapId).InstanceType);
    // An explicit prepared domain is exact; it does not union its map with the legacy set.
    internal static bool SupportedInstance(InstGuid instance, SourceSingleMapDisplayPlan? singleMapPlan) => singleMapPlan is null
        ? SupportedInstance(instance)
        : instance == InstGuid.Create(1, checked((ushort)singleMapPlan.Definition.MobileMapId), singleMapPlan.Definition.InstanceType);
    private static bool Empty(CooldownGroups groups) => groups.Groups.Length == 3 && groups.Groups.All(g => g.Cooldowns.Count == 0);
    private static bool Finite(Vector3f p) => float.IsFinite(p.X) && float.IsFinite(p.Y) && float.IsFinite(p.Z);
    private static string BoundedName(string? name) => name is { Length: > 0 and <= 32 } && !name.Any(char.IsControl)
        ? name : throw Invalid("hero_name");
    private static InvalidDataException Invalid(string part) => new("mobile_presentation_" + part);
}
