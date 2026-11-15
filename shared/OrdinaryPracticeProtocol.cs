namespace Jianxia2.Shared;
// NEW basic-only finite training. It does not grant ordinary skill target authority.
public static class OrdinaryPracticeOp { public const ushort Begin=2165,ClaimGrant=2166; }
public sealed record OrdinaryPracticeState(int Version,string PolicyId,int Generation,int CompletedLives,
 long NextRoundUnixMs,bool CanBegin,string Code)
{
 [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public string? BeginRequestSha256{get;init;}
 [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public OrdinaryPracticeGrantView? Grant{get;init;}
 public bool CanBeginSkills{get;init;}
 public string SkillCode{get;init;}="";
}

public sealed record OrdinaryPracticeGrantView(int Version,string PolicyId,long Amount,bool Claimed,bool CanClaim,string Code);
