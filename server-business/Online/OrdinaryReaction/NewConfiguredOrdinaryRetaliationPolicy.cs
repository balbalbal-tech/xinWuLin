using System.Text.Json;
namespace Jianxia2.BusinessHost.ConfiguredWorld;
// Explicit NEW temporary gameplay; not recovered GS damage, aggro or timing.
internal sealed record NewConfiguredOrdinaryRetaliationPolicy(int Damage,int FirstDelayMilliseconds,int CooldownMilliseconds,double MaximumRange)
{
 internal static readonly NewConfiguredOrdinaryRetaliationPolicy Current=Load();
 static NewConfiguredOrdinaryRetaliationPolicy Load()
 {
  using var stream=typeof(NewConfiguredOrdinaryRetaliationPolicy).Assembly.GetManifestResourceStream("Jianxia2.OrdinaryRetaliation.Policy")??throw new InvalidDataException("ordinary_retaliation_policy_missing");
  using var json=JsonDocument.Parse(stream);var r=json.RootElement;
  if(r.GetProperty("version").GetInt32()!=1||r.GetProperty("mode").GetString()!="NEW-ordinary-close-retaliation-v1")throw new InvalidDataException("ordinary_retaliation_policy_version");
  var p=new NewConfiguredOrdinaryRetaliationPolicy(r.GetProperty("damage").GetInt32(),r.GetProperty("firstDelayMilliseconds").GetInt32(),r.GetProperty("cooldownMilliseconds").GetInt32(),r.GetProperty("maximumRange").GetDouble());
  if(p.Damage is <1 or >100||p.FirstDelayMilliseconds is <1 or >600000||p.CooldownMilliseconds is <1 or >600000||!double.IsFinite(p.MaximumRange)||p.MaximumRange is <=0 or >100)throw new InvalidDataException("ordinary_retaliation_policy_values");return p;
 }
}
internal sealed record NewOrdinaryRetaliationPermit(uint MapId,long MapEpoch,long WorldRevision,string InstanceId,long LifeSequence,uint EntityId,long Generation,long TargetRevision,int Damage,double? DirectionX,double? DirectionZ);
