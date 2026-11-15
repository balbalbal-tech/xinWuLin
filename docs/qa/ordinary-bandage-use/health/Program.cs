using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryHealth;
using Jianxia2.BusinessHost.OrdinarySparring;
using Jianxia2.BusinessHost.OrdinaryBandageUse;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;
internal static class HealthChecks
{
 static readonly LearningActor Actor=new(){Revision=14};
 static void Check(bool ok,string label){if(!ok)throw new Exception(label);Console.WriteLine(label);}
 static void Reject(Action action,string label){try{action();}catch(InvalidDataException){Console.WriteLine(label);return;}throw new Exception(label);}
 static StoredAdventurePlayer Sample()
 {
  var q=new OrdinarySparringRequest();var position=new AdventurePosition(100,0,0,0);
  var enrollment=new OrdinarySparringEnrollment("begin","hash",q,1,1,"creation","life",0,0,100,100,9,10,10,100,position);
  var hit1=new OrdinarySparringHit("hit1","hash",q,"life",1,11,11,100,position,50,40,100,95,5);
  var hit2=new OrdinarySparringHit("hit2","hash",q,"life",2,13,13,200,position,40,30,100,95,5);
  var command=new OrdinaryBandageUseCommand(1,"session",12,12,12,0,1,1,0,95,100);
  var use=new BandageUseReceipt("use","hash",command,new StoredAdventureItem(),"craft",100,100,5);
  return new(){Revision=14,Hp=95,MaxHp=100,OrdinarySparring=new(){Enrollment=enrollment,Hits=[hit1,hit2]},BandageUses=new(){Receipts=[use]}};
 }
 static void Main()
 {
  var p=Sample();OrdinaryHealthHistory.Validate(p,Actor);Check(p.Hp==95,"hit-use-hit-same-millisecond");
  Check(OrdinaryHealthHistory.HpAt(p,11)==100&&OrdinaryHealthHistory.HpAt(p,12)==95&&OrdinaryHealthHistory.HpAt(p,13)==100&&OrdinaryHealthHistory.HpAt(p,14)==95,"exact-before-after-cuts");
  Check(OrdinaryHealthHistory.RecoveredHpTotal(p)==5,"derived-recovery-total");
  p=Sample();var u=p.BandageUses!.Receipts[0];p.BandageUses.Receipts[0]=u with{Command=u.Command with{ExpectedPlayerRevision=11}};
  Reject(()=>OrdinaryHealthHistory.Validate(p,Actor),"reject-player-cut-collision");
  p=Sample();u=p.BandageUses!.Receipts[0];p.BandageUses.Receipts[0]=u with{Command=u.Command with{ExpectedActorRevision=11}};
  Reject(()=>OrdinaryHealthHistory.Validate(p,Actor),"reject-actor-cut-collision");
  p=Sample();u=p.BandageUses!.Receipts[0];p.BandageUses.Receipts[0]=u with{AcceptedUnixMs=99};
  Reject(()=>OrdinaryHealthHistory.Validate(p,Actor),"reject-backward-time");
  p=Sample();u=p.BandageUses!.Receipts[0];p.OrdinarySparring!.Hits.Clear();p.Hp=100;p.BandageUses.Receipts[0]=u with{Command=u.Command with{HpBefore=100},HpAfter=100,Restored=0};
  Reject(()=>OrdinaryHealthHistory.Validate(p,Actor),"reject-full-health-use");
  p=Sample();p.Hp=94;Reject(()=>OrdinaryHealthHistory.Validate(p,Actor),"reject-wrong-current-hp");
 }
}
