using Jianxia2.BusinessHost.ConfiguredWorld;using Jianxia2.Shared.ConfiguredWorld;using XinWuLin.All31Combat;using XinWuLin.All31SourceMonsters;
static class Program {
 sealed class Harness:IDisposable {
  internal readonly object Gate=new(),Lease=new();internal readonly ManualTime Time=new();internal readonly WorldCombatCore Core=new();internal readonly NewConfiguredWorldCatalog Nav=new();internal NewFieldAiOwner Frame;internal long Life=1;internal readonly NewMapScopedFieldAiController Ai;
  internal Harness(){var row=new MonsterRow(1,2009,0,0);var policy=new NewMapScopedFieldPolicySet();policy.Actors.Add(1,new(row,new(2009,4343),new(2009,4343,"NEW-Chase",2.4,12,new())));Core.RuntimePrototypePolicy=new(){SourceEntities=[row],AllowedEntities=[row],FullRosterRules=[new(2009,4343,"NEW-Chase",true,12)]};Core.State=new("policy","instance","character",93,1000093,1,[new(row,1,1,100)]);Frame=new(Lease,1,"character",new(93,1000093,1,1,1,0),true,true,true,true);Ai=new(Gate,Core,new(),Nav,Lease,1,()=>Frame,policy,Time);Ai.EnableWindupImpact(Gate,new(true,true),()=>Life);}
  internal NewMapScopedFieldAiController.WindupIntent Begin(){A(Ai.PlayerAttack(new(1,93,1,Frame.Position.Revision),Ai.Snapshot()[0].PoseRevision).Code=="Committed","real PlayerAttack entry");var permit=Ai.TryIssueStrike(1);A(permit is not null,"issued");A(Ai.TryBeginWindup(permit!,(_,_)=>{},out var intent)&&intent is not null,"real consumed windup");A(Ai.TryObserveWindupPresentation(out var rows)&&rows.Length==1,"presentation sees pending intent");return intent!;}
  internal void At(long n)=>Time.Now=n;internal void Move(double x)=>Frame=Frame with{Position=Frame.Position with{Revision=Frame.Position.Revision+1,X=x}};
  public void Dispose()=>Ai.Dispose();
 }
 static void A(bool v,string text){if(!v)throw new Exception(text);}
 static void Main(){
 using(var h=new Harness()){var w=h.Begin();h.At(100);h.Frame=h.Frame with{Alive=false};h.Ai.Tick();A(h.Ai.PendingWindupIntents().Length==0&&!h.Ai.TryImpact(w,(_,_)=>throw new Exception("death impact")),"dead player clears intent");A(!h.Ai.TryObserveWindupPresentation(out _),"death observation not empty-success");}
 using(var h=new Harness()){var w=h.Begin();h.Frame=h.Frame with{LeaseCurrent=false};h.At(100);h.Ai.Tick();A(h.Ai.IsRetired&&h.Ai.PendingWindupIntents().Length==0&&!h.Ai.TryImpact(w,(_,_)=>{}),"invalid owner retires");}
 using(var h=new Harness()){var w=h.Begin();h.Core.State=h.Core.State with{Targets=[]};h.At(100);h.Ai.Tick();A(h.Ai.IsRetired&&!h.Ai.TryImpact(w,(_,_)=>{}),"missing target retires");}
 using(var h=new Harness()){var w=h.Begin();var t=h.Core.State.Targets[0];h.Core.State=h.Core.State with{Targets=[t with{Generation=2,Revision=t.Revision+1,Hp=100}]};h.At(100);h.Ai.Tick();var p=h.Ai.Snapshot()[0];A(p.Generation==2&&p.Mode==NewFieldAiMode.Idle&&p.X==0&&p.Z==0&&h.Ai.PendingWindupIntents().Length==0&&!h.Ai.TryImpact(w,(_,_)=>{}),"new monster life resets and denies old intent");}
 using(var h=new Harness()){var w=h.Begin();h.Move(13);h.At(100);h.Ai.Tick();A(h.Ai.PendingWindupIntents().Length==0&&!h.Ai.TryImpact(w,(_,_)=>{}),"leash cancels");h.Move(1);h.At(200);h.Ai.PlayerAttack(new(1,93,1,h.Frame.Position.Revision),h.Ai.Snapshot()[0].PoseRevision);h.At(1499);A(h.Ai.TryIssueStrike(1) is null,"cancellation does not refund cooldown");h.At(1500);A(h.Ai.TryIssueStrike(1) is not null,"original cooldown boundary");}
 using(var h=new Harness()){var w=h.Begin();h.At(500);int hits=0;A(h.Ai.TryImpact(w,(_,_)=>hits++)&&hits==1&&!h.Ai.TryImpact(w,(_,_)=>hits++),"valid due impact exactly once control");}
 using(var h=new Harness()){var w=h.Begin();h.At(751);bool hit=false;A(!h.Ai.TryImpact(w,(_,_)=>hit=true)&&!hit&&h.Ai.PendingWindupIntents().Length==0,"expired due+251 cannot impact");}
 Console.WriteLine("PASS actual V4 cross-partial lifecycle: death, invalid owner/target, monster life, leash/cooldown and expired impact. Exterior core/nav are controlled substitutes.");
 }
}
