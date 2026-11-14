using Jianxia2.BusinessHost.ConfiguredWorld;using Jianxia2.Shared.ConfiguredWorld;using XinWuLin.All31Combat;using XinWuLin.All31SourceMonsters;using System.Text;
static class Program
{
 static void A(bool x,string why){if(!x)throw new Exception(why);}
 static string Config(bool on=true)=>"{\"version\":4,\"profile\":\"NEW-map93-owner-patrol-assist-fresh-v1\",\"enabled\":"+(on?"true":"false")+",\"mapId\":93,\"prototypeId\":2009,\"vision\":6,\"intervalMilliseconds\":250,\"patrolRadius\":1,\"patrolIntervalMilliseconds\":250,\"assistRadius\":6,\"maximumAssistants\":2}";
 sealed class H:IDisposable
 {
  internal object Gate=new(),Lease=new();internal ManualTime Time=new();internal WorldCombatCore Core=new();internal NewConfiguredWorldCatalog Nav=new();internal NewFieldAiOwner Frame;internal NewMapScopedFieldAiController Ai;internal long Life=1;
  internal H(bool enabled=true,bool far=false,bool foreign=false)
  {
   var rows=new[]{new MonsterRow(1,2009,0,0),new MonsterRow(2,foreign?1088u:2009u,far?8:1,0),new MonsterRow(3,2009,far?9:2,0),new MonsterRow(4,2009,far?10:3,0)};
   var policy=new NewMapScopedFieldPolicySet();foreach(var row in rows)policy.Actors.Add(row.EntityId,new(row,new(row.PrototypeId,4343),new(row.PrototypeId,4343,"NEW-Chase",2.4,12,new())));
   Core.RuntimePrototypePolicy=new(){SourceEntities=rows,AllowedEntities=rows,FullRosterRules=rows.Select(r=>new FullRule(r.PrototypeId,4343,"NEW-Chase",true,12)).ToArray()};
   Core.State=new("policy","instance","character",93,1000093,1,rows.Select(r=>new TargetState(r,1,1,100)).ToArray());Frame=new(Lease,1,"character",new(93,1000093,1,1,0.5,0),true,true,true,true);
   Ai=new(Gate,Core,new(),Nav,Lease,1,()=>Frame,policy,Time);Ai.EnableWindupImpact(Gate,new(true),()=>Life);
   if(enabled){var c=NewFieldProactiveConfiguration.Parse(Encoding.UTF8.GetBytes(Config()));c.BindBundle(new(){Member=policy},new());Ai.ConfigureProactive(Gate,policy,c.ForMember(policy));}
  }
  internal NewFieldAiPose Pose(uint id)=>Ai.Snapshot().Single(p=>p.EntityId==id);
  internal int Allies=>Ai.Snapshot().Count(p=>p.EntityId!=1&&p.Mode==NewFieldAiMode.Chasing);
  internal AttackOutcome Hit()=>Ai.PlayerAttack(new(1,93,1,Frame.Position.Revision),Pose(1).PoseRevision);
  public void Dispose()=>Ai.Dispose();
 }
 static void Main()
 {
  var off=NewFieldProactiveConfiguration.Parse(Encoding.UTF8.GetBytes(Config(false)));A(!off.Options.Enabled&&!off.Options.CompanionAssist&&off.WrapIdentity("old")=="old","off");A(NewFieldProactiveConfiguration.Parse(Encoding.UTF8.GetBytes(Config())).Canonical==Config(),"v4 exact canonical");
  foreach(var old in new[]{"{\"version\":1,\"profile\":\"NEW-map93-owner-proactive-fresh-v1\",\"enabled\":true,\"mapId\":93,\"prototypeId\":2009,\"vision\":6,\"intervalMilliseconds\":250}","{\"version\":2,\"profile\":\"NEW-map93-owner-proactive-patrol-fresh-v1\",\"enabled\":true,\"mapId\":93,\"prototypeId\":2009,\"vision\":6,\"intervalMilliseconds\":250,\"patrolRadius\":1,\"patrolIntervalMilliseconds\":250}","{\"version\":3,\"profile\":\"NEW-map93-owner-hit-displacement-fresh-v1\",\"enabled\":true,\"mapId\":93,\"prototypeId\":2009,\"vision\":6,\"intervalMilliseconds\":250,\"hitDisplacementDistance\":0.5}"})A(NewFieldProactiveConfiguration.Parse(Encoding.UTF8.GetBytes(old)).Canonical==old,"old canonical");
  using(var h=new H()){A(h.Hit().Code=="Committed"&&h.Allies==2&&h.Pose(2).Mode==NewFieldAiMode.Chasing&&h.Pose(3).Mode==NewFieldAiMode.Chasing&&h.Pose(4).Mode==NewFieldAiMode.Idle,"bounded nearest two");A(h.Core.Calls==1&&h.Core.State.Targets.Skip(1).All(t=>t.Hp==100),"one actual hit no companion damage");var permit=h.Ai.TryIssueStrike(2);A(permit is not null&&h.Ai.TryBeginWindup(permit,(_,_)=>{},out _),"existing permit/windup consumer");h.Time.Now=100;h.Hit();A(h.Ai.PendingWindupIntents().Length==1,"do not cancel existing ally windup");A(h.Ai.TryIssueStrike(2)==null,"no cooldown refund");}
  using(var h=new H(false)){h.Hit();A(h.Allies==0,"default no assist");}
  foreach(var code in new[]{"Rejected","OutcomeUnknown"})using(var h=new H()){h.Core.ResultCode=code;h.Hit();A(h.Allies==0&&h.Core.Calls==1,"noncommitted no assist/retry");}
  foreach(var damage in new[]{0,100})using(var h=new H()){h.Core.Damage=damage;h.Hit();A(h.Allies==0,"zero/lethal no assist");}
  using(var h=new H(far:true)){h.Hit();A(h.Allies==0,"radius");}
  using(var h=new H(foreign:true)){h.Hit();A(h.Pose(2).Mode==NewFieldAiMode.Idle&&h.Allies==2,"same source only");}
  using(var h=new H()){h.Nav.Available=false;A(h.Hit().Code=="Committed"&&h.Allies==0&&h.Core.State.Targets[0].Hp==99,"nav rejection retains hit");}
  using(var h=new H()){h.Core.AfterAttack=()=>h.Life++;h.Hit();A(h.Allies==0,"life after committed changed");}
  using(var h=new H()){h.Nav.OnSegment=()=>{h.Nav.OnSegment=null;h.Frame=h.Frame with{Position=h.Frame.Position with{Revision=2}};};h.Hit();A(h.Allies==0,"exact owner after path");}
  using(var h=new H()){h.Hit();h.Life++;h.Time.Now=1;h.Ai.Tick();A(h.Pose(2).Mode!=NewFieldAiMode.Chasing&&h.Pose(3).Mode!=NewFieldAiMode.Chasing,"assist retired on player life");}
  Console.WriteLine("PASS actual ten-source controller/config with explicit core/nav doubles; bounded assist enters existing permit/windup, old canonical/defaults and lifecycle gates preserved. Not real Store/nav/server.");
 }
}
