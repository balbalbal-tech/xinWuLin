using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Weituo;
using Jianxia2.Shared;
internal static class VisualChecks
{
 static int count;
 static void Need(bool ok,string code){count++;if(!ok)throw new Exception("visual: "+code);}
 internal static void Check(CombatTestState before,CombatTestReply reply,CombatTestActionRequest command,CombatTestLearnedExecutionContext? context,IReadOnlyList<CombatTestLearnedExecutionSkill> skills)
 {
  var binding=new CombatTestViewBinding(1,1,before.CharacterId,before.Generation,command.MovementSession,"visual-map",105,10008);
  CombatTestVisualReceipts Fresh(){var r=new CombatTestVisualReceipts();Need(r.Bind(binding),"bind");Need(r.ObserveSnapshot(binding,before),"baseline "+r.Diagnostic);return r;}
  var receipt=Fresh();bool expected=command.SkillId!=46;
  Need((context is not null)==expected,"context "+command.SkillId);
  Need(receipt.TryConsume(binding,reply,command,context,out var batch)==expected,"consume "+command.SkillId+" "+receipt.Diagnostic);
  if(expected){Need(batch.ExecutionKind==skills.Single(x=>x.SkillId==command.SkillId).ExecutionKind,"preserve kind");Need(CombatTestVisualReceipts.AdmittedSingleImpact(batch),"admission");if(command.SkillId!=2376){Need(!CombatTestVisualReceipts.AdmittedSingleImpact(batch with{ExecutionKind="test-proxy-single-impact"}),"source downgrade rejected");Need(!CombatTestVisualReceipts.AdmittedSingleImpact(batch with{}),"copied source proof rejected");Need(!CombatTestVisualReceipts.AdmittedSingleImpact(batch with{TargetId=batch.TargetId+1}),"target proof rejected");Need(!CombatTestVisualReceipts.AdmittedSingleImpact(batch with{SourceClientSkillId=11069}),"identity clone rejected");}}
  Need(!receipt.TryConsume(binding,reply,command,context,out _),"duplicate");
  void Deny(CombatTestReply r,CombatTestActionRequest q,CombatTestLearnedExecutionContext? c,string why){var x=Fresh();Need(!x.TryConsume(binding,r,q,c,out _),why);}
  Deny(reply with{WasReplay=true},command,context,"replay");Deny(reply with{Saved=false},command,context,"unsaved");
  Deny(reply,command with{MovementSession="stale"},context,"session");Deny(reply,command with{TargetGeneration=command.TargetGeneration+1},context,"generation");
  Deny(reply,command with{TargetId=command.TargetId+1},context,"switch target");Deny(reply,command with{OperationId=Guid.NewGuid().ToString("N")},context,"operation");
  Deny(reply,command with{SkillLevel=2},context,"level");Deny(reply,command,null,"missing context");
  if(command.SkillId is 35 or 36 or 38 or 39 or 41){
   Deny(reply with{State=reply.State! with{Level=59}},command,context,"source role");
   Deny(reply with{State=reply.State! with{Potential=1}},command,context,"source potential");
   Deny(reply with{State=reply.State! with{Stamina=reply.State.Stamina+1}},command,context,"source stamina");
   Need(CombatTestLearnedExecutionContext.Capture(before with{Level=1},command.MovementSession,skills,command.SkillId)==null,"source L1 capture");
  }
  var retired=Fresh();retired.Retire();Need(!retired.TryConsume(binding,reply,command,context,out _),"retired");
  var events=reply.State!.Combat!.Events.Select((e,i)=>i==reply.State.Combat.Events.Count-1?e with{ServerTimeMs=e.ServerTimeMs+1}:e).ToArray();
  Deny(reply with{State=reply.State with{Combat=reply.State.Combat with{Events=events}}},command,context,"changed time");
  foreach(var id in new[]{35,36,38,39,41}){var selected=skills.Single(x=>x.SkillId==id);var wrong=skills.Select(x=>x.SkillId==id?x with{SourceClientSkillId=999}:x).ToArray();Need(CombatTestLearnedExecutionContext.Capture(before,command.MovementSession,wrong,id)==null,"wrong mapping "+id);}
  Console.WriteLine("VISUAL saved Service receipt checks "+command.SkillId+" cumulative="+count);
 }
 internal static void Clocks(){
 foreach(int id in new[]{46,2376,0,-1,999999})foreach(int source in new[]{-1,0,11069})Need(!CombatTestVisualReceipts.SourcePrimaryMapping(id,source,1,1,"new-level60-source-type1-primary"),"closed source id "+id+"/"+source);
 foreach(int id in new[]{35,36,38,39,41})Need(!CombatTestVisualReceipts.SourcePrimaryMapping(id,-1,1,1,"new-level60-source-type1-primary"),"negative mapped source "+id);
var z=new Jianxia2.Client.SkillVisual.Zhanmo.ZhanmoPresentationClock(.433);Need(!z.Advance(.432),"41 before");Need(z.Advance(.001),"41 exact433");Need(!z.Advance(.266),"41 once");z=new(.433);Need(!z.Advance(.1),"41 pending");z.Cancel();Need(!z.Advance(.333),"41 cancelled");var c=new WeituoPresentationClock();Need(!c.Advance(.165),"38 before");Need(c.Advance(.001),"38 exact166");Need(!c.Advance(.3),"38 once");c=new();Need(!c.Advance(.1),"38 pending");c.Cancel();Need(!c.Advance(.066),"38 cancelled");Console.WriteLine("VISUAL_CHECKS_PASS "+count);}
}
