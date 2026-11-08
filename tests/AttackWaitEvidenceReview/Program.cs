using Jianxia2.Shared.ConfiguredWorld;
int checks=0;
void Check(string name,bool value){if(!value)throw new Exception(name);Console.WriteLine($"PASS {++checks} {name}");}
var before=new NewConfiguredAll31HealthRow(1,1,"instance:1:1",4,25,100);
var request=new NewConfiguredAll31Attack(1,12,1,3,10,1,1,4){RuntimePoseRevision=5};
var result=new NewConfiguredAll31AttackResult(1,12,1,3,10,"Committed","instance",14,new string('c',64)){SourceDamageOutcome="miss"};
(NewConfiguredAll31HealthPage[] Health,NewOrdinaryMonsterPosePage[] Poses) Frames(int hp,int count=1)
{
 var rows=Enumerable.Range(1,count).Select(i=>i==1?before with{TargetRevision=5,Hp=hp}:new NewConfiguredAll31HealthRow((uint)i,1,$"instance:{i}:1",1,100,100)).ToArray();
 var snap=new NewConfiguredAll31HealthSnapshot(1,1,1000001,3,10,"instance",14,"registry","subset",result.Checkpoint,rows);
 var hash=NewConfiguredAll31CombatProtocol.Hash(snap);int pages=(count+31)/32;
 return(Enumerable.Range(0,pages).Select(i=>new NewConfiguredAll31HealthPage(1,1,1000001,3,10,"instance",14,"registry","subset",result.Checkpoint,hash,i,pages,count,rows.Skip(i*32).Take(32).ToArray())).ToArray(),
 Enumerable.Range(0,pages).Select(i=>new NewOrdinaryMonsterPosePage(1,NewConfiguredOrdinaryPoseProtocol.Mode,"fixture",1,1,1000001,3,10,"instance",14,result.Checkpoint,6,0,true,i,pages,count,rows.Skip(i*32).Take(32).Select(r=>new NewOrdinaryMonsterPoseRow(r.EntityId,r.Generation,r.LifeId,r.TargetRevision,0,0,0,0,false)).ToArray())).ToArray());
}
var miss=Frames(25);var hit=Frames(0);var partialHit=Frames(7);var multi=Frames(25,33);
bool Complete(NewConfiguredAll31AttackResult r,NewConfiguredAll31HealthPage[] h,NewOrdinaryMonsterPosePage[] p)=>AttackWaitEvidence.Complete(request,before,r,h,p);
Check("persisted failure shape now completes miss HP25",Complete(result,miss.Health,miss.Poses));
Check("lethal hit completes HP0",Complete(result with{SourceDamageOutcome="hit"},hit.Health,hit.Poses));
Check("nonfixed source hit completes without hardcoded25",Complete(result with{SourceDamageOutcome="hit"},partialHit.Health,partialHit.Poses));
Check("miss cannot claim damage",!Complete(result,hit.Health,hit.Poses));
Check("hit cannot claim unchanged HP",!Complete(result with{SourceDamageOutcome="hit"},miss.Health,miss.Poses));
Check("full two-page miss accepted",Complete(result,multi.Health,multi.Poses));
Check("incomplete health not accepted",!Complete(result,multi.Health[..1],multi.Poses));
Check("incomplete pose not accepted",!Complete(result,multi.Health,multi.Poses[..1]));
Check("reversed health not accepted",!Complete(result,multi.Health.Reverse().ToArray(),multi.Poses));
Check("reversed pose not accepted",!Complete(result,multi.Health,multi.Poses.Reverse().ToArray()));
foreach(var r in new[]{result with{Version=2},result with{RequestSequence=11},result with{MapId=2},result with{MapEpoch=2},result with{WorldRevision=9},result with{Code="Rejected"},result with{CombatInstanceId="old"},result with{CombatRevision=13},result with{Checkpoint="old"},result with{SourceDamageOutcome=null},result with{SourceDamageOutcome="unknown"}})
 Check("mismatched result rejected "+checks,!Complete(r,miss.Health,miss.Poses));
foreach(var h in new[]{miss.Health[0] with{MapEpoch=2},miss.Health[0] with{RuntimeMapId=1000002},miss.Health[0] with{WorldRevision=9},miss.Health[0] with{CombatRevision=13},miss.Health[0] with{Checkpoint="old"},miss.Health[0] with{SnapshotSha256="corrupt"},miss.Health[0] with{Rows=[before]},miss.Health[0] with{TotalRows=2}})
 Check("stale or invalid health rejected "+checks,!Complete(result,[h],miss.Poses));
foreach(var p in new[]{miss.Poses[0] with{MapEpoch=2},miss.Poses[0] with{PoseRevision=4},miss.Poses[0] with{WorldRevision=9},miss.Poses[0] with{CombatRevision=13},miss.Poses[0] with{Checkpoint="old"},miss.Poses[0] with{Full=false},miss.Poses[0] with{Rows=[miss.Poses[0].Rows[0] with{TargetRevision=4}]},miss.Poses[0] with{Rows=[miss.Poses[0].Rows[0] with{Generation=2}]}})
 Check("stale or invalid pose rejected "+checks,!Complete(result,miss.Health,[p]));
var wrongSecond=(NewConfiguredAll31HealthPage[])multi.Health.Clone();wrongSecond[1]=wrongSecond[1] with{CombatRevision=13};Check("mixed health pages rejected",!Complete(result,wrongSecond,multi.Poses));
var wrongPose=(NewOrdinaryMonsterPosePage[])multi.Poses.Clone();wrongPose[1]=wrongPose[1] with{ConnectionGeneration=2};Check("mixed pose owners rejected",!Complete(result,multi.Health,wrongPose));
Check("request target mismatch rejected",!AttackWaitEvidence.Complete(request with{EntityId=2},before,result,miss.Health,miss.Poses));
Check("missing runtime pose scope rejected",!AttackWaitEvidence.Complete(request with{RuntimePoseRevision=null},before,result,miss.Health,miss.Poses));
Check("dead before target rejected",!AttackWaitEvidence.Complete(request,before with{Hp=0},result,miss.Health,miss.Poses));
Check("no snapshot cannot complete",!Complete(result,[],[]));
Console.WriteLine($"PASS TOTAL {checks} PURE_TEST_WAIT_EVIDENCE_NO_HOST_NO_TCP_NO_STORE_OPEN");
