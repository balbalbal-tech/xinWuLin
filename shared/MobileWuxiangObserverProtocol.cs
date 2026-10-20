using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

// NEW public self-support identity on the existing NEW2964 envelope. This is
// deliberately not an attack definition, NPC target, hit witness or buff ledger.
public static class MobileWuxiangObserverContract
{
    public const ushort Start = MobileBladeObserverContract.Start;
    public const string PolicyId = "NEW-self53-current-known-observer-v1";
    public const int PolicyVersion = 1;
    public const string CapabilityShape = "NEW-self53-current-known-observer-v1|1|2964|53|11057|self-player11|male1011|staff1010|0,0,500|193,194,195,197|no-private-ledger|no-176|current-known-creation-death-scope";
    public const string CapabilitySha256 = "51936d975ac73d1750fed4ea5572bed21209f0b7973de5aa13501f1fea9cf0a8";
    public static bool IsCapability(int version, string? sha256) => version == PolicyVersion && sha256 == CapabilitySha256;
    public static bool IsStartValid(MobileWuxiangObserverStart? s) => s is not null &&
        s.Version == 1 && s.RequestId == "" && s.PolicyId == PolicyId && s.PolicyVersion == PolicyVersion &&
        MobileBladeObserverContract.IsEpoch(s.PublicationId) &&
        s.ObserverCharacterId is > 0 and < MobileTumoWeaponCatalog.CharacterLimitExclusive && s.ObserverGeneration > 0 &&
        MobileBladeObserverContract.IsEpoch(s.ObserverMovementSession) && s.MapId is 8 or 25 &&
        s.CasterUid is > 0 and < MobileTumoWeaponCatalog.CharacterLimitExclusive && s.CasterUid != s.ObserverCharacterId &&
        s.CasterCharacterGeneration > 0 && s.CasterCreationGeneration > 0 && s.CasterDeathGeneration >= 0 &&
        s.TargetUid == s.CasterUid && s.SourceSkillId == 53 && s.DisplaySkillId == 11057 && s.Level == 1 &&
        s.CastSerial > 0 && (s.CastInstance >> 32) == s.CasterUid &&
        (s.CastInstance & 0xC0000000UL) == 0x40000000UL && (s.CastInstance & 0x3FFFFFFFUL) > 0 &&
        s.ChantMs == 0 && s.ChannelMs == 0 && s.CastMs == 500;
}
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record MobileWuxiangObserverStart : Versioned
{
    [JsonRequired] public string PolicyId { get; init; } = MobileWuxiangObserverContract.PolicyId;
    [JsonRequired] public int PolicyVersion { get; init; } = MobileWuxiangObserverContract.PolicyVersion;
    [JsonRequired] public string PublicationId { get; init; } = "";
    [JsonRequired] public uint ObserverCharacterId { get; init; }
    [JsonRequired] public int ObserverGeneration { get; init; }
    [JsonRequired] public string ObserverMovementSession { get; init; } = "";
    [JsonRequired] public int MapId { get; init; }
    [JsonRequired] public uint CasterUid { get; init; }
    [JsonRequired] public int CasterCharacterGeneration { get; init; }
    [JsonRequired] public long CasterCreationGeneration { get; init; }
    [JsonRequired] public long CasterDeathGeneration { get; init; }
    [JsonRequired] public uint TargetUid { get; init; }
    [JsonRequired] public int SourceSkillId { get; init; } = 53;
    [JsonRequired] public int DisplaySkillId { get; init; } = 11057;
    [JsonRequired] public int Level { get; init; } = 1;
    [JsonRequired] public uint CastSerial { get; init; }
    [JsonRequired] public ulong CastInstance { get; init; }
    [JsonRequired] public uint ChantMs { get; init; }
    [JsonRequired] public uint ChannelMs { get; init; }
    [JsonRequired] public uint CastMs { get; init; } = 500;
}
