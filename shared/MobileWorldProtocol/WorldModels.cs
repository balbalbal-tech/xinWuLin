// Source-derived fields: jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8. See MOBILE_WORLD_CONTRACT.md.
namespace Jianxia2.MobileWorldProtocol;

public sealed class LocatableTail
{
    public InstGuid InstanceGuidConsumedDiscarded { get; set; }
    public Vector3f Position { get; set; }
    public Vector3f Direction { get; set; }
    public uint ModelId { get; set; }
    public uint SpawnElapsedMilliseconds { get; set; }
    public int LifeTimeMilliseconds { get; set; }
    public ObjGuid MasterGuid { get; set; }
    public string? MasterName { get; set; }
    public ObjGuid AttachGuid { get; set; }
    public string? AttachNode { get; set; }
}

public sealed class UnitMove
{
    public bool IsMoving { get; set; }
    public Vector3f FacePosition { get; set; }
    public Vector3f TargetPosition { get; set; }
    public float KeepDistance { get; set; }
    public uint MovePathIndex { get; set; }
    public List<Vector3f> Points { get; set; } = [];
    public bool IsTurning { get; set; }
    public Vector3f TargetDirection { get; set; }
}

public sealed class PlayerPath
{
    public Vector3f TargetPosition { get; set; }
    public float KeepDistance { get; set; }
    public uint MovePathIndex { get; set; }
    public List<Vector3f> Points { get; set; } = [];
}

public sealed class Buff
{
    public uint BuffKey { get; set; }
    public ObjGuid CasterGuid { get; set; }
    public ulong SpellInstanceGuid { get; set; }
    public uint SpellId { get; set; }
    public uint SpellLevel { get; set; }
    public uint EffectIndex { get; set; }
    public bool IsInAura { get; set; }
    public ulong Duration { get; set; }
    public ulong SurplusTime { get; set; }
    public string? ExtraArgs { get; set; }
}

public sealed class Cooldown
{
    public uint CooldownKey { get; set; }
    public ulong RecoveryTime { get; set; }
    public uint StorageMax { get; set; }
    public long ElapsedStartTime { get; set; }
    public float MoreCount { get; set; }
    public int CdTime { get; set; }
    public int CdPctTime { get; set; }
    public float ExtraMax { get; set; }
    public float ExtraRecover { get; set; }
}

public sealed class CooldownGroups
{
    public CooldownGroup[] Groups { get; set; } = [new(), new(), new()];
}

public sealed class CooldownGroup
{
    public List<Cooldown> Cooldowns { get; set; } = [];
}

public sealed class UnitTail
{
    public uint CharPrototypeId { get; set; }
    public bool IsDead { get; set; }
    public bool IsInCombat { get; set; }
    public UnitMove Move { get; set; } = new();
    public List<Buff> Buffs { get; set; } = [];
    public CooldownGroups CooldownGroups { get; set; } = new();
}

public sealed class CreatureTail
{
    public uint SpawnId { get; set; }
    public string? NameOverride { get; set; }
}

public sealed class ItemInSlot
{
    public uint Slot { get; set; }
    public ItemProp Item { get; set; } = new();
}

public sealed class Interactive
{
    public bool IsInteracting { get; set; }
    public ulong LastInteractingTime { get; set; }
    public uint ActionId { get; set; }
    public bool IsFollower { get; set; }
    public ObjGuid OtherGuid { get; set; }
    public string? TextAppearance { get; set; }
}

public sealed class PlayerTail
{
    public string? Slogan { get; set; }
    public string? Name { get; set; }
    public uint CreateConfigId { get; set; }
    public uint GuildId { get; set; }
    public string? GuildName { get; set; }
    public sbyte GuildTitle { get; set; }
    public string? GuildNickname { get; set; }
    public bool HasPlayerNavPath { get; set; }
    public PlayerPath PlayerNavPath { get; set; } = new();
    public List<ItemInSlot> VisibleEquipment { get; set; } = [];
    public Interactive Interactive { get; set; } = new();
    public uint EquippedTitleId { get; set; }
    public bool TitleUsesNickname { get; set; }
    public string? TitleNickname { get; set; }
}

public sealed class Inventory
{
    public uint BagCapacity { get; set; }
    public uint BankCapacity { get; set; }
    public uint LifeBagCapacity { get; set; }
    public uint SeaPearlBagCapacity { get; set; }
    public uint ElementSealBagCapacity { get; set; }
    public List<ItemInSlot> Equipment { get; set; } = [];
    public List<ItemInSlot> Bag { get; set; } = [];
    public List<ItemInSlot> Bank { get; set; } = [];
    public List<ItemInSlot> LifeBag { get; set; } = [];
    public List<ItemInSlot> SeaPearlBag { get; set; } = [];
    public List<ItemInSlot> ElementSealBag { get; set; } = [];
    public List<ItemInSlot> WardrobeBag { get; set; } = [];
}

public sealed class Modifier
{
    public uint SpellId { get; set; }
    public long CastCostHP { get; set; }
    public float CastCostHPPct { get; set; }
    public long CastCostMP { get; set; }
    public float CastCostMPPct { get; set; }
    public float CastDist { get; set; }
    public float CastDistPct { get; set; }
    public float MissileSpeed { get; set; }
    public float CastSpeed { get; set; }
    public float EffectRange0 { get; set; }
    public float EffectRange1 { get; set; }
    public int EffectLevel { get; set; }
}

public sealed class Replacement
{
    public uint Discarded0 { get; set; }
    public uint Discarded1 { get; set; }
    public uint Discarded2 { get; set; }
}

public sealed class HeroTail
{
    public Inventory Inventory { get; set; } = new();
    public QuestStorage Quests { get; set; } = new();
    public List<uint> UnlockedFunctions { get; set; } = [];
    public List<Buff> HeroBuffs { get; set; } = [];
    public CooldownGroups HeroCooldownGroups { get; set; } = new();
    public List<Modifier> Modifiers { get; set; } = [];
    public List<Replacement> Replacements { get; set; } = [];
    public bool IsStealthLogin { get; set; }
}

public sealed class KeyDouble
{
    public uint Key { get; set; }
    public double Value { get; set; }
}

public sealed class ByteU32
{
    public byte Key { get; set; }
    public uint Value { get; set; }
}

public sealed class U32Pair
{
    public uint First { get; set; }
    public uint Second { get; set; }
}

public sealed class StringPair
{
    public string? Key { get; set; }
    public string? Value { get; set; }
}

public sealed class U16Byte
{
    public ushort Key { get; set; }
    public byte Value { get; set; }
}

public sealed class MountEquipAttribute
{
    public uint First { get; set; }
    public uint Second { get; set; }
    public byte Third { get; set; }
}

public sealed class LingShi
{
    public uint Id { get; set; }
    public uint LingQi { get; set; }
    public string? PropertyText { get; set; }
    public uint Level { get; set; }
    public List<double> Attributes { get; set; } = [];
}

public sealed class ItemProp
{
    public uint SerialNumber { get; set; }
    public uint Guid { get; set; }
    public uint TypeId { get; set; }
    public uint Count { get; set; }
    public uint Owner { get; set; }
    public uint Creator { get; set; }
    public uint Status { get; set; }
    public long ExpireTime { get; set; }
    public uint ConsumableUseCount { get; set; }
    public uint TransactionCount { get; set; }
    public List<StringPair> StringArgs { get; set; } = [];
    public uint ForgeLevel { get; set; }
    public uint ForgePoint { get; set; }
    public uint Durability { get; set; }
    public uint DurabilityMax { get; set; }
    public List<ushort> DurableStatus { get; set; } = [];
    public List<KeyDouble> Attributes { get; set; } = [];
    public List<KeyDouble> RandomAttributes { get; set; } = [];
    public bool UnlockHole { get; set; }
    public List<ByteU32> StarGems { get; set; } = [];
    public uint RareBookLevel { get; set; }
    public ulong RareBookExp { get; set; }
    public List<U32Pair> RareBookAddition { get; set; } = [];
    public List<U32Pair> RareBookQuality { get; set; } = [];
    public List<uint> RareBookEssentials { get; set; } = [];
    public List<uint> ZhengWuAttribute { get; set; } = [];
    public List<byte> ZhengWuCount { get; set; } = [];
    public List<uint> ZhengWuExp { get; set; } = [];
    public uint DurabilityAgain11 { get; set; }
    public uint DurabilityMaxAgain11 { get; set; }
    public uint DurabilityAgain13 { get; set; }
    public uint DurabilityMaxAgain13 { get; set; }
    public uint GuMuHunger { get; set; }
    public List<uint> GuMuAbility { get; set; } = [];
    public List<uint> GuMuRate { get; set; } = [];
    public uint TianYiLevel { get; set; }
    public uint TianYiFailCount { get; set; }
    public List<U16Byte> TianYiAttrs { get; set; } = [];
    public uint SwordLevel { get; set; }
    public uint MartenLevel { get; set; }
    public uint MartenSpirituality { get; set; }
    public uint MartenTrainingDegree { get; set; }
    public uint MartenQuality { get; set; }
    public uint MartenHunger { get; set; }
    public uint MartenHungerTime { get; set; }
    public uint MartenHungerTipsTime { get; set; }
    public uint MartenSpellId { get; set; }
    public uint GlyphsLevel { get; set; }
    public uint GlyphsQuality { get; set; }
    public List<uint> GlyphsAttrIds { get; set; } = [];
    public List<MountEquipAttribute> MountEquipAttrs { get; set; } = [];
    public uint FengShiFuId { get; set; }
    public List<LingShi> LingShi { get; set; } = [];
    public uint LingQi { get; set; }
    public uint LingShiAttrType { get; set; }
    public uint LingLv { get; set; }
    public List<double> LingShiRatios { get; set; } = [];
    public uint ElementSealLevel { get; set; }
    public uint ElementSealRefineLevel { get; set; }
    public uint ElementSealRefineRate { get; set; }
    public List<uint> ElementZAttrIds { get; set; } = [];
    public List<U32Pair> ElementFAttrIdAndLevels { get; set; } = [];
    public uint SeaPearlRefineTime { get; set; }
    public List<uint> SeaPearlIds { get; set; } = [];
    public List<U32Pair> SeaPearlIdAndLevels { get; set; } = [];
}

public sealed class QuestConditionProgress
{
    public long Progress { get; set; }
    public long UserData { get; set; }
}

public sealed class QuestByteLong
{
    public byte Key { get; set; }
    public long Value { get; set; }
}

public sealed class QuestProp
{
    public uint DiscardedFirst { get; set; }
    public uint QuestTypeId { get; set; }
    public uint Status { get; set; }
    public long AcceptTime { get; set; }
    public long ExpireTime { get; set; }
    public List<QuestConditionProgress> ConditionProgress { get; set; } = [];
    public List<QuestByteLong> Arguments { get; set; } = [];
    public List<StringPair> StringArguments { get; set; } = [];
}

public sealed class QuestObjInst
{
    public uint ObjectType { get; set; }
    public uint ObjectId { get; set; }
}

public sealed class QuestCondition
{
    public uint ConditionType { get; set; }
    public List<uint> ConditionIds { get; set; } = [];
    public ulong ConditionNum { get; set; }
    public List<uint> ConditionArgs { get; set; } = [];
    public List<bool> ConditionFlags { get; set; } = [];
    public QuestObjInst NavInfo { get; set; } = new();
}

public sealed class QuestChequeReward
{
    public byte ChequeType { get; set; }
    public ulong ChequeValue { get; set; }
    public bool IsExtra { get; set; }
    public float Chance { get; set; }
}

public sealed class QuestItemReward
{
    public uint ItemTypeId { get; set; }
    public uint ItemCount { get; set; }
    public uint ReqCareer { get; set; }
    public uint ReqGender { get; set; }
    public bool IsExtra { get; set; }
    public bool IsBinding { get; set; }
    public float Chance { get; set; }
}

public sealed class QuestPrivateTail
{
    public List<QuestCondition> Conditions { get; set; } = [];
    public List<QuestChequeReward> ChequeRewards { get; set; } = [];
    public List<QuestItemReward> ItemRewards { get; set; } = [];
    public uint[] BeforeDialogues { get; set; } = new uint[5];
    public uint[] AfterDialogues { get; set; } = new uint[5];
    public uint SubClass { get; set; }
    public QuestObjInst Verifier { get; set; } = new();
}

public sealed class QuestRecord
{
    public QuestProp QuestProp { get; set; } = new();
    public QuestPrivateTail PrivateTail { get; set; } = new();
}

public sealed class QuestWatch
{
    public uint QuestTypeId { get; set; }
    public sbyte QuestStatus { get; set; }
}

public sealed class QuestStorage
{
    public List<QuestRecord> Quests { get; set; } = [];
    public List<QuestWatch> WatchedStatuses { get; set; } = [];
}

public sealed class CharacterPreview
{
    public uint PlayerId { get; set; }
    public string? Nickname { get; set; }
    public uint CharTypeId { get; set; }
    public uint CreateConfigId { get; set; }
    public byte Career { get; set; }
    public byte Gender { get; set; }
    public long Experience { get; set; }
    public uint Level { get; set; }
    public uint VipLevel { get; set; }
    public long CreateTime { get; set; }
    public long LastOnlineTime { get; set; }
    public string? EffectItems { get; set; }
    public uint LastMapId { get; set; }
}

public abstract class ObjectCreateBody
{
    public abstract int PropertyCount32 { get; }
    public abstract int PropertyCount64 { get; }
    public int[] Values32 { get; set; } = [];
    public long[] Values64 { get; set; } = [];
    public LocatableTail Locatable { get; set; } = new();
    public UnitTail Unit { get; set; } = new();
}
public sealed class CreatureCreateBody : ObjectCreateBody
{
    public override int PropertyCount32 => 25;
    public override int PropertyCount64 => 24;
    public CreatureTail Creature { get; set; } = new();
    public CreatureCreateBody() { Values32 = new int[25]; Values64 = new long[24]; }
}
public class PlayerCreateBody : ObjectCreateBody
{
    public override int PropertyCount32 => 38;
    public override int PropertyCount64 => 80;
    public PlayerTail Player { get; set; } = new();
    public PlayerCreateBody() { Values32 = new int[38]; Values64 = new long[80]; }
}
public sealed class HeroCreateBody : PlayerCreateBody
{
    public HeroTail Hero { get; set; } = new();
}
public sealed record CreateObjectMessage(ObjGuid Guid, ObjectCreateBody Body);
public sealed record PlayerEnterMap(ObjGuid HeroGuid, InstGuid InstanceGuid, Vector3f Position, Vector3f Direction);
public sealed record PlayerLeaveMap(ObjGuid HeroGuid, InstGuid InstanceGuid);
public sealed record PlayerLoadMap(ObjGuid HeroGuid, InstGuid InstanceGuid, Vector4f LoadPosition);
public sealed record MmorpgLogin(string? DeviceModel, string? OperatingSystem, string? GraphicsDeviceName, string? GraphicsDeviceVersion, string? Platform, uint ChannelType, int LanguageType, uint GsId, uint AccountId, byte[]? Token, string? AccountSession, bool IsReconnect);
public sealed record MmorpgLoginResponse(uint DiscardedAccountField, int Error, string? ErrorText, byte[]? ReconnectToken);
public sealed record CharacterCreate(string? Name, uint CreateConfigId);
public sealed record CharacterCreateSuccess(uint PlayerId, uint? AreaId);
