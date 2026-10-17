using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
namespace Jianxia2.Shared;

/// <summary>Version-1 reconstruction messages. These numbers are NEW extensions, not recovered legacy opcodes.</summary>
public static class Op
{
    public const ushort AuthRegister=1000, AuthLogin=1001, AuthResult=1002, AuthResume=1003, Logout=1004, Result=1009;
    public const ushort CharacterCreate=1010, CharacterList=1011, CharacterSelect=1012, CharacterListResult=1013, CharacterLeave=1014;
    public const ushort CharacterArchive=1015, CharacterRestore=1016;
    public const ushort WorldSnapshot=1100, Move=1101, Cast=1200, Revive=1201;
    public const ushort Equip=1250, UseItem=1251, Pickup=1252, Quest=1253, Interact=1254, NpcDialogue=1255;
    public const ushort Mount=1260;
    public const ushort ChatSend=1300, ChatBroadcast=1301, Ping=1400, Pong=1401;
    public const ushort MapList=1500, MapListResult=1501, Travel=1502;
    public const ushort ShopCatalog=1600, ShopCatalogResult=1601, ShopBuy=1602, ShopSell=1603, Forge=1604, SkillUpgrade=1605;
    public const ushort DungeonEnter=1700, DungeonLeave=1701, DungeonClaim=1702;
}
public static class WireJson
{
    public static readonly JsonSerializerOptions Options = CreateOptions();
    private static JsonSerializerOptions CreateOptions()
    {
        var resolver = new DefaultJsonTypeInfoResolver();
        resolver.Modifiers.Add(type =>
        {
            if (type.Type != typeof(AdventureCreationChoice)) return;
            foreach (var property in type.Properties)
                if (property.Name is "policyId" or "policyVersion" or "policySha256")
                    // Output-only compatibility for the exact original choice.
                    // Keep original three-field male wire shape; female and
                    // malformed nondefault metadata stay explicit. Input parsing
                    // and every other message/property are unchanged.
                    property.ShouldSerialize = static (value, _) => value is not AdventureCreationChoice
                        { AppearanceId: 1011, Gender: "male", PolicyId: "", PolicyVersion: 0, PolicySha256: "" };
        });
        return new(JsonSerializerDefaults.Web) { WriteIndented=false, TypeInfoResolver=resolver };
    }
    public static byte[] Encode<T>(T value)=>JsonSerializer.SerializeToUtf8Bytes(value,Options);
    public static T Decode<T>(ReadOnlySpan<byte> bytes)=>JsonSerializer.Deserialize<T>(bytes,Options) ?? throw new InvalidDataException("null_json");
}
public record Versioned { public int Version {get;init;}=1; public string RequestId {get;init;}=""; }
public sealed record EmptyRequest : Versioned;
public readonly record struct Vec3(float X=0,float Y=0,float Z=0)
{
    [System.Text.Json.Serialization.JsonIgnore] public bool IsFinite=>float.IsFinite(X)&&float.IsFinite(Y)&&float.IsFinite(Z);
    public static float Distance(Vec3 a,Vec3 b)=>MathF.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y)+(a.Z-b.Z)*(a.Z-b.Z));
}
public sealed record AuthRequest : Versioned { [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool IronSpear {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool Starter261 {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatRevive {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatRemoteLife {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatFuhu {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatWenshu {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatWeituo {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatDaxumi {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatMedicine {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatHpMedicine {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatMedicineShortcut {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatHpMedicineShortcut {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatChase {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatDensityChase {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatWander {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatDensityWander {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatFieldWander {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatRetaliation {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatField {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatSecond {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatDensity {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatPractice {get;init;}  [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool ManualLevelUp {get;init;}  [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool TaskValueNotifications {get;init;}  public string Username {get;init;}=""; public string Password {get;init;}=""; }
public sealed record ResumeRequest : Versioned { [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool IronSpear {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool Starter261 {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatRevive {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatRemoteLife {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatFuhu {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatWenshu {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatWeituo {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatDaxumi {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatMedicine {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatHpMedicine {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatMedicineShortcut {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatChase {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatHpMedicineShortcut {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatDensityChase {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatWander {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatDensityWander {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatFieldWander {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatRetaliation {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatField {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatSecond {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatDensity {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatPractice {get;init;}  [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool ManualLevelUp {get;init;}  [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool TaskValueNotifications {get;init;}  public string Token {get;init;}=""; }
public sealed record AuthResult : Versioned { [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool IronSpearAccepted {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool Starter261Accepted {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatReviveAccepted {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatRemoteLifeAccepted {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatFuhuAccepted {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatWenshuAccepted {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatWeituoAccepted {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatDaxumiAccepted {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatMedicineAccepted {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatHpMedicineAccepted {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatMedicineShortcutAccepted {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatChaseAccepted {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatHpMedicineShortcutAccepted {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatDensityChaseAccepted {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatWanderAccepted {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatDensityWanderAccepted {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatFieldWanderAccepted {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatRetaliationAccepted {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatFieldAccepted {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatSecondAccepted {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatDensityAccepted {get;init;} [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CombatPracticeAccepted {get;init;}  [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool ManualLevelUpAccepted {get;init;}  [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool TaskValueNotificationsAccepted {get;init;}  public RuntimeConfigurationProvenance? Configuration {get;init;}  public string RuntimeMode {get;init;}="demo-fixture"; public bool Success {get;init;} public string Error {get;init;}=""; public string Token {get;init;}=""; public string Username {get;init;}=""; public List<CharacterSummary> Characters {get;init;}=[];public List<CharacterSummary> ArchivedCharacters {get;init;}=[]; }
public sealed record ActionResult : Versioned { public ushort RequestOpcode {get;init;} public bool Success {get;init;} public string Error {get;init;}=""; public string Message {get;init;}=""; }
public sealed record CharacterCreateRequest : Versioned { public string Name {get;init;}=""; public uint AppearanceId {get;init;}=1011; public string Archetype {get;init;}="sword"; public string Gender {get;init;}="male"; }
public sealed record CharacterSelectRequest : Versioned { public uint CharacterId {get;init;} }
public sealed record CharacterLifecycleRequest : Versioned {public uint CharacterId {get;init;} public string ConfirmName {get;init;}="";}
public sealed record CharacterSummary { public uint Id {get;init;} public string Name {get;init;}=""; public int Level {get;init;}=1; public uint AppearanceId {get;init;}=1011; public uint MapId {get;init;}=10001; public string Archetype {get;init;}="sword"; public string Gender {get;init;}="male";public bool Archived {get;init;} }
public sealed record CharacterListResult : Versioned { public bool Success {get;init;}=true; public string Error {get;init;}=""; public List<CharacterSummary> Characters {get;init;}=[];public List<CharacterSummary> ArchivedCharacters {get;init;}=[]; }
public sealed record MoveRequest : Versioned { public Vec3 Target {get;init;} }
public sealed record TravelRequest : Versioned { public uint MapId {get;init;} }
public sealed record MapSummary
{
    public uint MapId {get;init;} public string Name {get;init;}=""; public string AssetPath {get;init;}="";
    public Vec3 Spawn {get;init;} public int RecommendedLevel {get;init;}=1; public int MinimumLevel {get;init;}=1;
    public int OnlinePlayers {get;init;} public bool Available {get;init;}=true;
}
public sealed record MapListResult : Versioned { public List<MapSummary> Maps {get;init;}=[]; public uint CurrentMapId {get;init;} }
public sealed record CastRequest : Versioned { public uint TargetGeneration {get;init;}  public uint TargetId {get;init;} public string SkillId {get;init;}="strike"; }
public sealed record EquipRequest : Versioned { public uint InstanceId {get;init;} public bool Equip {get;init;}=true; }
public sealed record MountRequest : Versioned { public bool Mounted {get;init;} }
public sealed record UseItemRequest : Versioned { public uint InstanceId {get;init;} }
public sealed record PickupRequest : Versioned { public uint LootId {get;init;} }
public sealed record QuestRequest : Versioned { public uint NpcId {get;init;} public string DialogueToken {get;init;}=""; public string QuestId {get;init;}="training"; public string Action {get;init;}="accept"; }
public sealed record InteractRequest : Versioned { public uint NpcId {get;init;}=900000; }
public sealed record NpcDialogue : Versioned { public List<QuestState> Quests {get;init;}=[]; public List<NativeDialogueLine> Lines {get;init;}=[]; public string DialogueToken {get;init;}=""; public uint TalkQuestId {get;init;}  public uint NpcId {get;init;} public string Title {get;init;}=""; public string Text {get;init;}=""; public QuestState Quest {get;init;}=new(); }
public sealed record NativeModelState
{
    public uint ModelId {get;init;} public string ResourceName {get;init;}=""; public string ModelPath {get;init;}=""; public string DefaultAnimation {get;init;}="";
}
public sealed record NativeNpcFunction
{
    public uint Id {get;init;} public uint Type {get;init;} public uint Param1 {get;init;} public uint Param2 {get;init;} public List<uint> Params1 {get;init;}=[]; public List<uint> Params2 {get;init;}=[];
    public bool Supported {get;init;}
}
public sealed record NpcState
{
    public uint Id {get;init;}=900000; public string Name {get;init;}="试炼师"; public Vec3 Position {get;init;} public string Role {get;init;}="quest";
    public uint SourceSpawnId {get;init;} public uint SourceEntryId {get;init;} public uint SourceMapId {get;init;} public uint MapId {get;init;} public string SourceKey {get;init;}="";
    public float HeadingDegrees {get;init;} public uint ModelId {get;init;} public string ModelResource {get;init;}=""; public string ModelPath {get;init;}=""; public string DefaultAnimation {get;init;}=""; public float ModelScale {get;init;}=1;
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public NativeModelState? LeftProp {get;init;}
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public NativeModelState? RightProp {get;init;}
    public bool HideName {get;init;} public bool Interactive {get;init;}=true; public float InteractionRadius {get;init;}=6; public List<NativeNpcFunction> Functions {get;init;}=[];
}
public sealed record SkillState { public string Id {get;init;}=""; public string Name {get;init;}=""; public int MpCost {get;init;} public float Range {get;init;} public long ReadyAtUnixMs {get;init;} public int Rank {get;init;}=1; public int UpgradeGoldCost {get;init;} public int RequiredLevelForNextRank {get;init;} public bool CanUpgrade {get;init;} }
public sealed record SkillRule { public string Id {get;init;}="strike"; public string Name {get;init;}="普通攻击"; public int MpCost {get;init;} public float Range {get;init;}=4; public int CooldownMs {get;init;}=700; public float DamageMultiplier {get;init;}=1; public int HealAmount {get;init;} }
public sealed record ChatRequest : Versioned { public string Text {get;init;}=""; }
public sealed record ChatLine : Versioned { public long Sequence {get;init;} public long UnixMilliseconds {get;init;} public uint CharacterId {get;init;} public string Name {get;init;}=""; public string Text {get;init;}=""; }
public sealed record InventoryItem { public uint NativeItemId {get;init;} public uint IconId {get;init;} public string IconSprite {get;init;}=""; public string IconAtlas {get;init;}=""; public string Description {get;init;}=""; public uint ModelId {get;init;} public uint HandType {get;init;} public uint AttachType {get;init;}  public uint InstanceId {get;init;} public string DefinitionId {get;init;}=""; public string Name {get;init;}=""; public int Quantity {get;init;}=1; public bool Equipped {get;init;} public string Kind {get;init;}=""; public int AttackBonus {get;init;} public int HealHp {get;init;} public string Slot {get;init;}=""; public int RequiredLevel {get;init;}=1; public int DefenseBonus {get;init;} public int MaxHpBonus {get;init;} public int UpgradeLevel {get;init;} public int SellPrice {get;init;} public string ModelPath {get;init;}=""; }
public sealed record NativeQuestConditionState
{
    public uint Type {get;init;} public List<uint> TargetIds {get;init;}=[]; public int Required {get;init;} public int Progress {get;init;} public bool Supported {get;init;}
    public bool Equals(NativeQuestConditionState? other)=>other is not null&&Type==other.Type&&Required==other.Required&&Progress==other.Progress&&Supported==other.Supported&&TargetIds.SequenceEqual(other.TargetIds);
    public override int GetHashCode(){var hash=new HashCode();hash.Add(Type);hash.Add(Required);hash.Add(Progress);hash.Add(Supported);foreach(uint id in TargetIds)hash.Add(id);return hash.ToHashCode();}
}
public sealed record NativeDialogueLine { public uint Id {get;init;} public uint GroupId {get;init;} public string Text {get;init;}=""; }
public sealed record QuestState { public uint NativeQuestId {get;init;} public uint PublisherNpcId {get;init;} public uint VerifierNpcId {get;init;} public string PublisherName {get;init;}=""; public string VerifierName {get;init;}=""; public string Status {get;init;}=""; public string BlockedReason {get;init;}=""; public bool CanAccept {get;init;} public bool CanClaim {get;init;} public List<NativeQuestConditionState> Conditions {get;init;}=[]; public string Id {get;init;}="training"; public string Name {get;init;}="山野试炼"; public bool Accepted {get;init;} public int Progress {get;init;} public int Required {get;init;}=3; public bool Claimed {get;init;} public int RewardGold {get;init;}=50; public string Description {get;init;}=""; public uint MapId {get;init;} public int RequiredLevel {get;init;}=1; public int RewardExperience {get;init;}
    // Native nested conditions preserve the value semantics of the original scalar-only quest record.
    public bool Equals(QuestState? other)=>other is not null&&NativeQuestId==other.NativeQuestId&&PublisherNpcId==other.PublisherNpcId&&VerifierNpcId==other.VerifierNpcId&&PublisherName==other.PublisherName&&VerifierName==other.VerifierName&&Status==other.Status&&BlockedReason==other.BlockedReason&&CanAccept==other.CanAccept&&CanClaim==other.CanClaim&&Id==other.Id&&Name==other.Name&&Accepted==other.Accepted&&Progress==other.Progress&&Required==other.Required&&Claimed==other.Claimed&&RewardGold==other.RewardGold&&Description==other.Description&&MapId==other.MapId&&RequiredLevel==other.RequiredLevel&&RewardExperience==other.RewardExperience&&Conditions.SequenceEqual(other.Conditions);
    public override int GetHashCode(){var hash=new HashCode();hash.Add(NativeQuestId);hash.Add(PublisherNpcId);hash.Add(VerifierNpcId);hash.Add(PublisherName);hash.Add(VerifierName);hash.Add(Status);hash.Add(BlockedReason);hash.Add(CanAccept);hash.Add(CanClaim);hash.Add(Id);hash.Add(Name);hash.Add(Accepted);hash.Add(Progress);hash.Add(Required);hash.Add(Claimed);hash.Add(RewardGold);hash.Add(Description);hash.Add(MapId);hash.Add(RequiredLevel);hash.Add(RewardExperience);foreach(var condition in Conditions)hash.Add(condition);return hash.ToHashCode();}
}
public sealed record PlayerState
{
    public uint NativeGeneration {get;init;} public long ActionUntilUnixMs {get;init;}
    public uint NativeRoleId {get;init;} public uint CareerId {get;init;} public uint BodyType {get;init;} public List<NativeModelState> BodyModels {get;init;}=[];
    public long NativeExperience {get;init;} public string ProgressionStatus {get;init;}="demo-fixture"; public string CombatStatus {get;init;}="demo-fixture";
    public uint Id {get;init;} public string Name {get;init;}=""; public uint AppearanceId {get;init;}=1011; public uint MapId {get;init;}=10001;
    public string Archetype {get;init;}="sword"; public string Gender {get;init;}="male"; public List<SkillState> Skills {get;init;}=[];
    public Vec3 Position {get;init;} public Vec3 Destination {get;init;} public bool Moving {get;init;} public float MoveSpeed {get;init;}
    public int Hp {get;init;} public int MaxHp {get;init;} public int Mp {get;init;} public int MaxMp {get;init;} public bool Dead {get;init;}
    public int Level {get;init;} public int Experience {get;init;} public int Gold {get;init;} public int Attack {get;init;}
    public long CastReadyAtUnixMs {get;init;} public List<InventoryItem> Inventory {get;init;}=[]; public QuestState Quest {get;init;}=new();
    public long ProtectedUntilUnixMs {get;init;} public bool InSafeZone {get;init;}
    public bool Mounted {get;init;}
    public int Defense {get;init;} public int NextLevelExperience {get;init;} public int InventoryCapacity {get;init;}=100; public List<QuestState> Quests {get;init;}=[];
    public string LastAction {get;init;}="";public long LastActionSequence {get;init;}
}
public sealed record MonsterState { public uint ModelId {get;init;} public float ModelScale {get;init;}=1; public bool SourceRespawnEnabled {get;init;}  public uint SourceSpawnId {get;init;} public uint SourceEntryId {get;init;} public uint SourceMapId {get;init;} public uint MapId {get;init;} public string SourceKey {get;init;}=""; public float HeadingDegrees {get;init;} public uint Generation {get;init;} public string CombatStatus {get;init;}=""; public string LastAction {get;init;}=""; public long LastActionSequence {get;init;} public long ActionUntilUnixMs {get;init;} public int SourceRespawnMs {get;init;} public int SourceDeadDisappearMs {get;init;}  public uint Id {get;init;} public string Name {get;init;}=""; public Vec3 Position {get;init;} public int Hp {get;init;} public int MaxHp {get;init;} public bool Dead {get;init;} public long RespawnAtUnixMs {get;init;} public int Level {get;init;}=1; public bool Elite {get;init;} public bool Boss {get;init;} public string ModelPath {get;init;}=""; }
public sealed record ItemStack { public string DefinitionId {get;init;}=""; public int Quantity {get;init;}=1; }
public sealed record LootState { public uint Id {get;init;} public Vec3 Position {get;init;} public string Name {get;init;}=""; public int Gold {get;init;} public long ExpiresAtUnixMs {get;init;} public List<ItemStack> Items {get;init;}=[]; }
public sealed record WorldSnapshot : Versioned
{
    public RuntimeConfigurationProvenance? Configuration {get;init;}
    public string RuntimeMode {get;init;}="demo-fixture";
    public NativeCombatInfo? NativeCombat {get;init;} public List<NativeCombatEvent> NativeCombatEvents {get;init;}=[];
    public long Tick {get;init;} public long ServerUnixMs {get;init;} public uint MapId {get;init;} public uint SelfId {get;init;}
    public List<PlayerState> Players {get;init;}=[]; public List<MonsterState> Monsters {get;init;}=[]; public List<LootState> Loot {get;init;}=[];
    public List<NpcState> Npcs {get;init;}=[];
    public List<ChatLine> Chat {get;init;}=[]; public GameRules Rules {get;init;}=new();
    public string ZoneId {get;init;}=""; public string MapName {get;init;}=""; public string MapAssetPath {get;init;}="";
    public DungeonStatus? Dungeon {get;init;}
    public int OnlinePlayerCount {get;init;} public bool VisibilityLimited {get;init;}
}
public sealed record GameRules
{
    public string Ruleset {get;init;}="jianxia2-reconstruction-v1"; public uint MapId {get;init;}=10001; public Vec3 Spawn {get;init;}=new(0,0,0);
    public float MinX {get;init;}=-40; public float MaxX {get;init;}=40; public float MinZ {get;init;}=-30; public float MaxZ {get;init;}=30;
    public float MoveSpeed {get;init;}=5; public float TickSeconds {get;init;}=0.1f; public int MaxPlayers {get;init;}=16;
    public int PlayerMaxHp {get;init;}=100; public int PlayerMaxMp {get;init;}=50; public int PlayerAttack {get;init;}=15;
    public float AttackRange {get;init;}=4; public int CastCooldownMs {get;init;}=700; public int CastMpCost {get;init;}=3;
    public int MonsterHp {get;init;}=45; public int MonsterAttack {get;init;}=7; public float MonsterAggroRange {get;init;}=10; public float MonsterAttackRange {get;init;}=2;
    public float MonsterMoveSpeed {get;init;}=2; public int MonsterAttackCooldownMs {get;init;}=1500; public int MonsterRespawnMs {get;init;}=8000;
    public List<Vec3> MonsterSpawns {get;init;}=[new(6,0,3),new(-7,0,5),new(4,0,-8)];
    public int KillExperience {get;init;}=10; public int LootGold {get;init;}=5; public int QuestKills {get;init;}=3; public int QuestRewardGold {get;init;}=50;
    public float PickupRange {get;init;}=4; public int ChatMaxLength {get;init;}=200; public int ChatCooldownMs {get;init;}=700;
    public float SpawnSafeRadius {get;init;}=0; public int ReviveProtectionMs {get;init;}=0;
    public float MountSpeedMultiplier {get;init;}=1.5f;
    public int VisiblePlayerLimit {get;init;}=12; public float AoiRadius {get;init;}=0;
    public List<SkillRule> Skills {get;init;}=[new(){Id="strike",Name="普通攻击",MpCost=0,Range=4,CooldownMs=700},new(){Id="power",Name="破阵",MpCost=10,Range=6,CooldownMs=3000,DamageMultiplier=1.8f},new(){Id="heal",Name="调息",MpCost=10,Range=0,CooldownMs=5000,DamageMultiplier=0,HealAmount=35}];
}
