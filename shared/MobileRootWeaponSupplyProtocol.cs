using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

// NEW JSON control contract. These numbers share only the existing control
// envelope; neither the legacy CombatTest schema nor GS NPC semantics apply.
public static class MobileRootWeaponSupplyContract
{
    public const ushort State=2700,Open=2701,Grant=2702,Reply=2703;
    public const uint Supplier=24849;
    public const string PolicyId="NEW-root-real-npc-stick-spear-supply-v1";
    public const string InventoryRules=MobileRootWeaponInventoryCatalog.PolicyId+";owner=existing-v3;source8=1009,0,5,29,50,18,36,0,70,0x6b;"+
        "source9=1006,0,6,97,20,10,30,0,70,0x6c;generation=1;slot=2;required-level=1;quantity=1;"+
        "reserve-medicine=4..7;next=extension?10:medicine?8:4;explicit-once;independent-item-inputs;no-load-grant;"+
        "owner-player-revision+1;actor-revision-unchanged;atomic-pair;historical-initial-bag-slots;whole-commit-only";
    public const string RebuildSha256="ed7382e75f534e6b3c151bcd73a2ea5ac3caf709416da646b757fcc95dfc9869";
    public static readonly string InventoryProfileSha256=Digest(InventoryRules+"|source="+MobileTumoWeaponCatalog.SourceSha256+"|rebuild="+RebuildSha256);
    public const string Rules=PolicyId+";request=version,requestId,policyId,policyVersion,capabilitySha256,characterId,generation,movementSession,mapId,targetNpc,action,expectedOwnerRevision,expectedPlayerRevision,expectedActorRevision,expectedStateSequence,contactToken;"+
        "reply=identity+requestOpcode,accepted,saved,wasReplay,code,state,grant;state=sequence,owner/player/actor-revision,creation,contact-token,expiry,has-extension,can-grant,busy,free-cells,weight,max-weight,owned-items;"+
        "receipt=operation/hash,accepted,owner/player-before-after,actor,exact-two-initial-items;"+
        "Root-only-exact-nullable-capability;map25-real24849-live-known-creation-lease-stopped2m;menu60s-position-revision-fence;"+
        "state-open-no-grant;explicit-pair-only-same-owner-wholecommit;102x2-then-final-reply-client-atomic-pair;replay-no102;"+
        "cold-five-requires-cap-before-any102;extended-selected-observer-population-requires-cap-before-select-or-grant-no-kick;old-three-no-auto-grant;no-skill-unlock;HPMP-Gas-RNG-CD-actor-unchanged;"+
        "pending-cast-support-medicine-exclusive;typed-no-fallback;scope-exit-bounded-drain;"+
        "published-view-exact-sequence-peer-scope-lease-60s-owner-actor-and-semantic-fingerprint;only-idle-player-metric-top-revision-normalized;grant-current-player-before-after;"+
        "full-fingerprint-may-advance-only-by-actual-SourceReturned-5aaec4-idle-save-before-after-proof;four-source-counters-not-ignored;HPMP-Third-Word18B4-position-facing-queue-history-exact";
    public static readonly string Sha256=Digest(Rules+"|inventory="+InventoryProfileSha256);
    public static string Digest(string s)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s))).ToLowerInvariant();
    public static string RequestHash(MobileRootWeaponSupplyRequest r)=>Convert.ToHexString(SHA256.HashData(WireJson.Encode(r))).ToLowerInvariant();
    public static string OperationId(MobileRootWeaponSupplyRequest r)=>Digest(PolicyId+"|"+r.MovementSession+"|"+r.RequestId);
    public static bool IsRequestOpcode(ushort op)=>op is State or Open or Grant;
    public static string Action(ushort op)=>op switch{State=>"state",Open=>"open",Grant=>"grant",_=>""};
    public static bool Hash(string? s)=>s is{Length:64}&&s.All(c=>char.IsAsciiHexDigit(c)&&!char.IsAsciiLetterUpper(c));
    public static bool Scope(uint id,int generation,string? session,int map)=>id is>0 and<=0xffffff&&generation>0&&map==25&&session is{Length:32}&&session.All(char.IsAsciiHexDigit);
    public static bool ValidRequest(ushort op,MobileRootWeaponSupplyRequest r)=>r.Version==1&&r.RequestId is{Length:>=1 and<=64}&&
        r.RequestId.All(c=>char.IsAsciiLetterOrDigit(c)||c is '_' or '-' or '.')&&r.PolicyId==PolicyId&&r.PolicyVersion==1&&r.CapabilitySha256==Sha256&&
        Scope(r.CharacterId,r.Generation,r.MovementSession,r.MapId)&&r.TargetNpc==Supplier&&Action(op)==r.Action&&IsRequestOpcode(op)&&
        r.ExpectedOwnerRevision>0&&r.ExpectedPlayerRevision>0&&r.ExpectedActorRevision>0&&(op==State?r.ExpectedStateSequence>=0:r.ExpectedStateSequence>0)&&
        (op==Grant?r.ContactToken is{Length:64}&&r.ContactToken.All(char.IsAsciiHexDigit):r.ContactToken=="");
    public static bool ValidItem(MobileRootWeaponSupplyItem i,uint character,bool extension)=>
        i.SourceInstanceId==MobileRootWeaponInventoryCatalog.KnownInstance(i.Type,extension)&&i.SourceInstanceId>0&&i.SourceGeneration==1&&
        i.WireGuid==MobileRootWeaponInventoryCatalog.KnownWire(character,i.Type,extension)&&i.Serial==i.WireGuid&&
        (i.Storage==1&&i.Slot<64||i.Storage==0&&i.Slot==10);
    public static bool ValidState(MobileRootWeaponSupplyState? s,uint character)=>s is not null&&s.Sequence>0&&s.OwnerRevision>0&&s.PlayerRevision>0&&s.ActorRevision>0&&
        s.FreeCells is>=0 and<=64&&s.Weight>=0&&s.MaximumWeight>=s.Weight&&s.Items is not null&&s.Items.Length==(s.HasExtension?5:3)&&
        MobileRootWeaponInventoryCatalog.CompleteInitialSet(s.Items.Select(i=>i.Type),s.HasExtension)&&s.Items.All(i=>ValidItem(i,character,s.HasExtension))&&
        s.Items.Select(i=>i.Type).Distinct().Count()==s.Items.Length&&s.Items.Select(i=>(i.Storage,i.Slot)).Distinct().Count()==s.Items.Length&&
        (s.ContactToken==""?s.ContactExpiresMs==0:s.ContactToken.Length==64&&s.ContactToken.All(char.IsAsciiHexDigit)&&s.ContactExpiresMs>0&&s.NpcCreation>0)&&
        (!s.CanGrant||!s.HasExtension&&!s.Busy&&s.ContactToken.Length==64&&s.FreeCells>=2&&s.MaximumWeight-s.Weight>=70);
    public static bool ValidGrant(MobileRootWeaponSupplyGrant? g,uint character)=>g is not null&&Hash(g.OperationId)&&Hash(g.RequestHash)&&g.AcceptedMs>=0&&
        g.OwnerRevisionBefore>0&&g.OwnerRevisionAfter==g.OwnerRevisionBefore+1&&g.PlayerRevisionBefore>0&&g.PlayerRevisionAfter==g.PlayerRevisionBefore+1&&g.ActorRevision>0&&
        g.Items is{Length:2}&&g.Items.All(i=>ValidItem(i,character,true)&&i.Storage==1)&&g.Items.Select(i=>i.Type).Order().SequenceEqual(new uint[]{1006,1009})&&g.Items[0].Slot!=g.Items[1].Slot;
}
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record MobileRootWeaponSupplyRequest:Versioned
{
    [JsonRequired] public string PolicyId{get;init;}=MobileRootWeaponSupplyContract.PolicyId;
    [JsonRequired] public int PolicyVersion{get;init;}=1;
    [JsonRequired] public string CapabilitySha256{get;init;}=MobileRootWeaponSupplyContract.Sha256;
    [JsonRequired] public uint CharacterId{get;init;}
    [JsonRequired] public int Generation{get;init;}
    [JsonRequired] public string MovementSession{get;init;}="";
    [JsonRequired] public int MapId{get;init;}
    [JsonRequired] public uint TargetNpc{get;init;}=MobileRootWeaponSupplyContract.Supplier;
    [JsonRequired] public string Action{get;init;}="";
    [JsonRequired] public long ExpectedOwnerRevision{get;init;}
    [JsonRequired] public long ExpectedPlayerRevision{get;init;}
    [JsonRequired] public long ExpectedActorRevision{get;init;}
    [JsonRequired] public long ExpectedStateSequence{get;init;}
    [JsonRequired] public string ContactToken{get;init;}="";
}
public sealed record MobileRootWeaponSupplyItem(long SourceInstanceId,int SourceGeneration,uint Type,uint WireGuid,uint Serial,int Storage,uint Slot);
public sealed record MobileRootWeaponSupplyGrant(string OperationId,string RequestHash,long AcceptedMs,long OwnerRevisionBefore,long OwnerRevisionAfter,
    long PlayerRevisionBefore,long PlayerRevisionAfter,long ActorRevision,MobileRootWeaponSupplyItem[] Items);
public sealed record MobileRootWeaponSupplyState
{
    public long Sequence{get;init;} public long OwnerRevision{get;init;} public long PlayerRevision{get;init;} public long ActorRevision{get;init;}
    public long NpcCreation{get;init;} public string ContactToken{get;init;}=""; public long ContactExpiresMs{get;init;}
    public bool HasExtension{get;init;} public bool CanGrant{get;init;} public bool Busy{get;init;}
    public int FreeCells{get;init;} public long Weight{get;init;} public int MaximumWeight{get;init;}
    public MobileRootWeaponSupplyItem[] Items{get;init;}=[];
}
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record MobileRootWeaponSupplyReply:Versioned
{
    public string PolicyId{get;init;}=MobileRootWeaponSupplyContract.PolicyId; public int PolicyVersion{get;init;}=1;
    public string CapabilitySha256{get;init;}=MobileRootWeaponSupplyContract.Sha256;
    public ushort RequestOpcode{get;init;} public string Action{get;init;}="";
    public uint CharacterId{get;init;} public int Generation{get;init;} public string MovementSession{get;init;}=""; public int MapId{get;init;}
    public uint TargetNpc{get;init;}=MobileRootWeaponSupplyContract.Supplier;
    public bool Accepted{get;init;} public bool Saved{get;init;} public bool WasReplay{get;init;} public string Code{get;init;}="";
    public MobileRootWeaponSupplyState? State{get;init;} public MobileRootWeaponSupplyGrant? Grant{get;init;}
}
