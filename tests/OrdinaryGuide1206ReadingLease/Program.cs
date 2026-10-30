using System.Collections.Immutable;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
using G=XinWuLin.GenericNewQuest;
static class Program
{
 static NewGuide1206Binding binding=null!;static int checks;
 static void Check(bool yes,string text){if(!yes)throw new Exception(text);Console.WriteLine($"PASS {++checks} {text}");}
 static string Hex(char c)=>new(c,64);
 static void Main(string[] args)
 {
  string cfg=Path.GetFullPath(args.Single());binding=NewDefaultGenericQuestStartup.LoadGuide1206(cfg,Path.Combine(cfg,"npc-readonly-source.v1.json.gz")).GuideBinding!;
  Check(NewConfiguredGuide1206.LifetimeMilliseconds==10000&&NewConfiguredGuide1206.ReadingLifetimeMilliseconds==300000,"short mutation/pending10s distinct from absolute reading300s");
  using(var f=new Fixture())
  {
   var p=f.Begin();Check(p.Page!.RemainingMilliseconds==300000&&f.Back.Prepares==1&&f.Back.Cancels>=1&&!f.Back.HasCapability&&f.Back.Confirms==0,"Execute cancels short Core cap and starts readonly first page");
   var original=f.Back.Observation;f.Clock.Value=12000;p=f.Ack(p);Check(p.Status=="Page"&&p.Page!.RemainingMilliseconds==288000&&f.Back.Prepares==1,"page0 ACK after12s is readonly and does not renew deadline");
   f.Clock.Value=24000;while(p.Page!.Index<6)p=f.Ack(p);Check(p.Page.RemainingMilliseconds==276000&&f.Back.Prepares==1&&f.Back.Confirms==0,"six source ACKs still no mutation or extra Prepare");
   f.Clock.Value=36000;var accepted=f.Ack(p);Check(accepted.Status=="Committed"&&accepted.Snapshot!.Phase=="Active"&&accepted.Snapshot.RootExperience==270,"final explicit ACK after36s accepts once with zeroXP");
   Check(f.Back.Prepares==2&&f.Back.Confirms==1&&ReferenceEquals(f.Back.LastPreparedObservation,original)&&f.Back.LastPreparedAt==36000,"fresh short cap uses exact original immutable Before, not refreshed root");
   Check(f.Ack(p).Status=="Rejected"&&f.Back.Confirms==1,"old last page cannot accept twice");
  }
  using(var f=new Fixture()){var p=f.Begin();f.Clock.Value=299999;var last=f.Last(p);Check(f.Ack(last).Status=="Committed","final exact ACK strictly before300s accepted");}
  using(var f=new Fixture()){var p=f.Last(f.Begin());f.Clock.Value=300000;Check(f.Ack(p).Status=="Rejected"&&f.Back.Prepares==1&&f.Back.Confirms==0,"final ACK exactly300s rejected without fresh Prepare");}
  using(var f=new Fixture()){var p=f.Begin();f.Clock.Value=299000;p=f.Ack(p);Check(p.Page!.RemainingMilliseconds==1000,"late earlier page has only remaining1s, not a new300s");f.Clock.Value=300000;Check(f.Ack(p).Status=="Rejected","next page cannot renew expired reading deadline");}
  using(var f=new Fixture()){var offer=f.Inspect();f.Clock.Value=10000;Check(f.Execute(offer).Status=="Rejected"&&f.Back.Confirms==0,"initial mutation capability still expires exactly10s");}
  using(var f=new Fixture()){var p=f.Begin();var bad=p with{Page=p.Page! with{CompletionNonce=Hex('0')}};Check(f.Ack(bad).Status=="Rejected"&&f.Back.Prepares==1&&f.Back.Confirms==0,"wrong nonce cannot create fresh mutation capability");}
  using(var f=new Fixture()){var p=f.Begin();var bad=p with{Page=p.Page! with{DialogueId=p.Page.DialogueId+1}};Check(f.Ack(bad).Status=="Rejected"&&f.Back.Confirms==0,"wrong original dialogue ID rejected");}
  using(var f=new Fixture()){var p=f.Begin();f.Cancel(p);Check(f.Ack(p).Status=="Rejected"&&f.Back.Confirms==0,"Cancel invalidates readonly delivery and old ACK");}
  using(var f=new Fixture()){var old=f.Begin();_=f.Begin();Check(f.Ack(old).Status=="Rejected"&&f.Back.Confirms==0,"new delivery cannot reuse prior delivery ID or nonce");}
  using(var f=new Fixture()){var p=f.Last(f.Begin());f.Back.Observation=f.Back.Observation with{RootRevision=11,RootSha256=Hex('b')};Check(f.Ack(p).Status=="Rejected"&&f.Back.Prepares==1&&f.Back.Confirms==0,"same pose but different root SHA/revision rejected before fresh Prepare");}
  using(var f=new Fixture()){var p=f.Last(f.Begin());f.Back.Observation=f.Back.Observation with{RootExperience=269};Check(f.Ack(p).Status=="Rejected"&&f.Back.Prepares==1&&f.Back.Confirms==0,"backend receives original Before and refuses changed non-scope observation");}
  using(var f=new Fixture()){var p=f.Begin();f.Back.Observation=f.Back.Observation with{World=f.Back.Observation.World with{PoseRevision=2}};Check(f.Ack(p).Status=="Rejected"&&f.Back.Confirms==0,"moved world revision retires original page");}
  using(var f=new Fixture()){var p=f.Begin();f.Back.Contact=false;Check(f.Ack(p).Status=="Rejected"&&f.Back.Confirms==0,"contact or NPC generation loss refuses page");}
  using(var f=new Fixture()){var p=f.Begin();f.Back.Observation=f.Back.Observation with{World=f.Back.Observation.World with{Alive=false}};Check(f.Ack(p).Status=="Rejected"&&f.Back.Confirms==0,"dead owner cannot finish reading");}
  using(var f=new Fixture()){var p=f.Begin();f.Back.Observation=f.Back.Observation with{World=f.Back.Observation.World with{Connection=2}};Check(f.Ack(p).Status=="Rejected"&&f.Back.Confirms==0,"new connection cannot reuse old delivery");}
  using(var f=new Fixture()){var p=f.Last(f.Begin());f.Back.FailConfirm=true;var r=f.Ack(p);Check(r.Status=="Rejected"&&r.Code=="outcome_unknown_locked"&&f.Session.Faulted,"uncertain final mutation remains locked");}
  using(var f=new Fixture()){var p=f.Begin();Check(NewConfiguredGuide1206.ReplyShape(p),"Page300s valid on paired wire");Check(!NewConfiguredGuide1206.ReplyShape(p with{Page=p.Page! with{RemainingMilliseconds=300001}}),"Page over300s rejected by wire");var c=f.Inspect();Check(!NewConfiguredGuide1206.ReplyShape(c with{Capability=c.Capability! with{RemainingMilliseconds=10001}}),"capability over10s still rejected by wire");}
  Console.WriteLine($"PASS TOTAL {checks} ACTUAL_HOST_GUIDE_SESSION_SYNTHETIC_BACKEND_CLOCK_NOT_STORE_OR_MAIN");
 }
 sealed class Clock:G.IMonotonicClock{public long Value;public long Milliseconds=>Value;}
 sealed class Backend:INewTalkFamilyBackend
 {
  readonly Clock clock;public NewTalkFamilyObservation Observation;object? capability;long expiry;public int Prepares,Cancels,Confirms;public bool Contact=true,FailConfirm;public long LastPreparedAt;public NewTalkFamilyObservation? LastPreparedObservation;public bool HasCapability=>capability is not null;
  public Backend(Clock c){clock=c;var w=new G.WorldContext("fixture",1,1,1,1,2,2,0,0,0,true);var q=binding.Deployment.Get(1205);var a=new G.Aggregate("fixture",binding.Deployment.Sha256,3,w,[new(1205,q.SourceSha256,G.QuestPhase.Completed,3,new string('1',32),0)],[],[new(1205,new string('1',32),q.SourceSha256,200,Hex('d'))]);Observation=new(w,a,10,Hex('a'),270,true,true);}
  public NewTalkFamilyObservation Read()=>Observation;
  public bool IsCurrentNpcContact(NewTalkFamilyObservation o,NewTalkFamilyNpc npc,long generation)=>Contact&&generation==1&&o==Observation;
  public object Prepare(NewTalkFamilyObservation before,uint quest,G.ActionKind action,G.NpcIdentity npc){if(G.Policy.Hash(before)!=G.Policy.Hash(Observation))throw new InvalidOperationException("fixture_full_original_root_mismatch");Prepares++;LastPreparedObservation=before;LastPreparedAt=clock.Value;expiry=clock.Value+10000;return capability=new();}
  public NewTalkFamilyCommit Confirm(NewTalkFamilyObservation before,object cap){if(FailConfirm)throw new IOException("fixture_unknown");if(!ReferenceEquals(cap,capability)||clock.Value>=expiry||G.Policy.Hash(before)!=G.Policy.Hash(Observation))throw new InvalidOperationException("fixture_shortcap_or_original_root");capability=null;Confirms++;var q=binding.Deployment.Get(1206);var a=before.Generic with{Revision=before.Generic.Revision+1,Quests=before.Generic.Quests.Add(new(1206,q.SourceSha256,G.QuestPhase.Active,0,new string('2',32),10))};Observation=before with{Generic=a,RootRevision=before.RootRevision+1,RootSha256=Hex('c')};return new("Applied",Observation,null,true);}
  public void CancelContact(){capability=null;Cancels++;}
 }
 sealed class Fixture:IDisposable
 {
  public readonly Clock Clock=new();public readonly Backend Back;public readonly NewGuide1206Session Session;long sequence;
  public Fixture(){Back=new(Clock);Session=new(new object(),binding,Back,Clock);}
  public NewGuide1206Reply Inspect(){var n=binding.Get(1206).Publisher.Identity;var w=Back.Observation.World;return Session.Handle(new(1,NewConfiguredGuide1206.Mode,binding.Identity,1206,++sequence,NewGuide1206Operation.Inspect,new(1206,w.CharacterId,w.Connection,w.MapId,w.Epoch,w.PoseRevision,(uint)n.EntityId,n.SpawnId,n.PrototypeId,1,n.SourceSha256,-1,"")));}
  public NewGuide1206Reply Execute(NewGuide1206Reply offer)=>Session.Handle(new(1,NewConfiguredGuide1206.Mode,binding.Identity,1206,++sequence,NewGuide1206Operation.Execute,offer.Scope!,"Accept",offer.Capability!.Token));
  public NewGuide1206Reply Begin()=>Execute(Inspect());
  public NewGuide1206Reply Ack(NewGuide1206Reply shown){var p=shown.Page!;return Session.Handle(new(1,NewConfiguredGuide1206.Mode,binding.Identity,1206,++sequence,NewGuide1206Operation.Acknowledge,shown.Scope!,"Accept",DeliveryId:p.DeliveryId,ConditionIndex:p.ConditionIndex,GroupId:p.GroupId,DialogueId:p.DialogueId,PageIndex:p.Index,CompletionNonce:p.CompletionNonce));}
  public NewGuide1206Reply Last(NewGuide1206Reply p){while(p.Page!.Index<6)p=Ack(p);return p;}
  public void Cancel(NewGuide1206Reply p)=>Session.Handle(new(1,NewConfiguredGuide1206.Mode,binding.Identity,1206,++sequence,NewGuide1206Operation.Cancel,p.Scope!,CancelThroughRequestId:sequence-1));
  public void Dispose()=>Session.Dispose();
 }
}
