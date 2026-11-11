using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;

// Agreement is intent only. The authenticated Host derives the actual owner/epoch.
public sealed record NewDefault1267Agreement(int Version,string Mode,int Schema,string Profile,string ManifestIdentity,string BindingIdentity)
{
 public static bool Shape(NewDefault1267Agreement? a)=>a is not null&&a.Version==NewDefault1267Protocol.Version&&a.Mode==NewDefault1267Protocol.Mode&&a.Schema==22&&a.Profile==NewDefault1267Protocol.Profile&&NewDefault1267Protocol.Hex(a.ManifestIdentity,64)&&NewDefault1267Protocol.Hex(a.BindingIdentity,64);
 public bool Matches(NewDefault1267Negotiation n)=>Shape(this)&&NewDefault1267Protocol.NegotiationShape(n)&&Version==n.Version&&Mode==n.Mode&&Schema==n.Schema&&Profile==n.Profile&&ManifestIdentity==n.ManifestIdentity&&BindingIdentity==n.BindingIdentity;
}
public sealed record NewDefault1267RootScope(
 [property:JsonRequired]NewDefault1267Negotiation Negotiation,
 [property:JsonRequired]string State,
 [property:JsonRequired]long? RootRevision,
 [property:JsonRequired]string? RootSha256)
{
 public static bool Shape(NewDefault1267RootScope? s)=>s is not null&&NewDefault1267Protocol.NegotiationShape(s.Negotiation)&&(s.State=="Ready"?s.RootRevision is >=0&&NewDefault1267Protocol.Hex(s.RootSha256,64):s.State is "AwaitingRosterAck" or "Moving" or "ReadOnly"&&s.RootRevision is null&&s.RootSha256 is null);
}
public static class NewDefault1267Ledger
{
 public const string UiContract="NEW-default1267-training-manual-level-ledger-v1";
 public const string Notice="NEW测试规则：schema22同一角色存档的已确认任务经验可手动逐级扣除；训练装备与1267奖励共用真实存档根，不改HP/属性，不导入旧存档。";
}
public static class NewDefault1267Launch
{
 public const string ModeOption="--configured-world-default1267",DeploymentOption="--configured-world-default1267-deployment",ManifestOption="--configured-world-default1267-manifest",BindingOption="--configured-world-default1267-binding";
}
