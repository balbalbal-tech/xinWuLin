using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

// NEW exact typed branch on the existing2432/2433/2434 control envelope.
// This is never decoded as the legacy35/36 lesson and never as an active cast.
public static class MobileChanyuanLearningContract
{
    public const ushort Open=2432,Learn=2433,Reply=2434;
    public const int Version=1;
    public const string Rules="NEW-chanyuan45-learning-v10|v1|op2432=state,open;op2433=learn;op2434=typed-reply|"+
        "scope=character,generation,movementSession,map25|teacherSource24849,type10,live-known-creation,actual2m|"+
        "explicit-policy-version-sha|view-sequence-and-owner-revision|60s-contact|replay-before-fresh-gates|"+
        "grant-one-metric-and-root-revision|root1010-owner|no187-193-194-195-197-176|auth-login-register-resume-exact-clear";
    public static string CapabilitySha256{get;}=Digest(MobileChanyuanContract.PolicySha256+"|"+Rules);
    public static string Digest(string text)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))).ToLowerInvariant();
    public static bool Capability(string? policy,int version,string? sha)=>policy==MobileChanyuanContract.PolicyId&&version==Version&&sha==CapabilitySha256;
    public static bool Hex(string? value,int length)=>value is not null&&value.Length==length&&value.All(char.IsAsciiHexDigit);
    public static bool Scope(uint character,int generation,string? session,int map)=>character is>0 and<=0xffffff&&generation>0&&Hex(session,32)&&map==25;
    public static bool Request(ushort opcode,MobileChanyuanLearningRequest r)=>r.Version==1&&
        r.RequestId is{Length:>=1 and<=64}&&r.RequestId.All(c=>char.IsAsciiLetterOrDigit(c)||c is '_' or '-' or '.')&&
        Capability(r.PolicyId,r.PolicyVersion,r.CapabilitySha256)&&Scope(r.CharacterId,r.Generation,r.MovementSession,r.MapId)&&
        r.SkillId==45&&r.TargetSourceUid==24849&&r.ExpectedEquipmentRevision>0&&r.ExpectedPlayerRevision>0&&r.ExpectedActorRevision>0&&
        r.ExpectedStateSequence>=0&&(opcode==Open&&r.Action is "state" or "open"&&r.ContactToken==""||
        opcode==Learn&&r.Action=="learn"&&r.ExpectedStateSequence>0&&Hex(r.ContactToken,64));
    public static bool ValidState(MobileChanyuanLearningState? s)=>s is not null&&s.Sequence>0&&s.EquipmentRevision>0&&
        s.PlayerRevision>0&&s.ActorRevision>0&&s.MetricRevision>=0&&s.CompletedWindows>=0&&s.CompletedWindows<=MobileChanyuanContract.MaximumTicks&&
        s.CollectedMs is>=0 and<=MobileChanyuanContract.WindowMs&&(s.Learned||s.CompletedWindows==0&&s.CollectedMs==0)&&
        s.Status is ("unlearned" or "learned" or "interrupted" or "recovered" or "collecting" or "due" or "sample_capacity" or "capacity" or "dead" or "weapon_required" or "busy" or "full" or "moving")&&
        (s.ContactToken==""?s.ContactExpiresMs==0&&s.TeacherCreation==0:Hex(s.ContactToken,64)&&s.ContactExpiresMs>0&&s.TeacherCreation>0)&&
        (!s.CanLearn||!s.Learned&&!s.Busy&&s.ContactToken!=""&&s.Status=="unlearned");
    public static bool ValidReply(MobileChanyuanLearningReply? r)=>r is not null&&r.Version==1&&
        r.RequestId is{Length:>=1 and<=64}&&Capability(r.PolicyId,r.PolicyVersion,r.CapabilitySha256)&&
        Scope(r.CharacterId,r.Generation,r.MovementSession,r.MapId)&&
        (r.RequestOpcode==Open&&r.Action is "state" or "open"||r.RequestOpcode==Learn&&r.Action=="learn")&&
        r.Code is{Length:<=256}&&(!r.Accepted||r.Saved&&r.Code=="")&&ValidState(r.State);
    public static string RequestHash(MobileChanyuanLearningRequest r)=>Convert.ToHexString(SHA256.HashData(WireJson.Encode(r))).ToLowerInvariant();
    public static string OperationId(MobileChanyuanLearningRequest r)=>Digest(MobileChanyuanContract.PolicyId+"|"+r.MovementSession+"|"+r.RequestId)[..32];
}
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record MobileChanyuanLearningRequest:Versioned
{
    [JsonRequired] public string PolicyId{get;init;}=MobileChanyuanContract.PolicyId;
    [JsonRequired] public int PolicyVersion{get;init;}=MobileChanyuanLearningContract.Version;
    [JsonRequired] public string CapabilitySha256{get;init;}=MobileChanyuanLearningContract.CapabilitySha256;
    [JsonRequired] public int SkillId{get;init;}=45;
    [JsonRequired] public uint CharacterId{get;init;}
    [JsonRequired] public int Generation{get;init;}
    [JsonRequired] public string MovementSession{get;init;}="";
    [JsonRequired] public int MapId{get;init;}
    [JsonRequired] public uint TargetSourceUid{get;init;}=24849;
    [JsonRequired] public string Action{get;init;}="";
    [JsonRequired] public long ExpectedEquipmentRevision{get;init;}
    [JsonRequired] public long ExpectedPlayerRevision{get;init;}
    [JsonRequired] public long ExpectedActorRevision{get;init;}
    [JsonRequired] public long ExpectedStateSequence{get;init;}
    [JsonRequired] public string ContactToken{get;init;}="";
}
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record MobileChanyuanLearningState
{
    [JsonRequired] public long Sequence{get;init;}
    [JsonRequired] public long EquipmentRevision{get;init;}
    [JsonRequired] public long PlayerRevision{get;init;}
    [JsonRequired] public long ActorRevision{get;init;}
    [JsonRequired] public long MetricRevision{get;init;}
    [JsonRequired] public bool Learned{get;init;}
    [JsonRequired] public bool CanLearn{get;init;}
    [JsonRequired] public bool Busy{get;init;}
    [JsonRequired] public string Status{get;init;}="";
    [JsonRequired] public string ContactToken{get;init;}="";
    [JsonRequired] public long ContactExpiresMs{get;init;}
    [JsonRequired] public long TeacherCreation{get;init;}
    [JsonRequired] public long CompletedWindows{get;init;}
    [JsonRequired] public int CollectedMs{get;init;}
}
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record MobileChanyuanLearningReply:Versioned
{
    [JsonRequired] public string PolicyId{get;init;}=MobileChanyuanContract.PolicyId;
    [JsonRequired] public int PolicyVersion{get;init;}=MobileChanyuanLearningContract.Version;
    [JsonRequired] public string CapabilitySha256{get;init;}=MobileChanyuanLearningContract.CapabilitySha256;
    [JsonRequired] public ushort RequestOpcode{get;init;}
    [JsonRequired] public string Action{get;init;}="";
    [JsonRequired] public uint CharacterId{get;init;}
    [JsonRequired] public int Generation{get;init;}
    [JsonRequired] public string MovementSession{get;init;}="";
    [JsonRequired] public int MapId{get;init;}
    [JsonRequired] public bool Accepted{get;init;}
    [JsonRequired] public bool Saved{get;init;}
    [JsonRequired] public bool WasReplay{get;init;}
    [JsonRequired] public string Code{get;init;}="";
    [JsonRequired] public MobileChanyuanLearningState? State{get;init;}
}
