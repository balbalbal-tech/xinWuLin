using Jianxia2.Shared;
using Jianxia2.Client.Business;
static class CreationChecks {
 static void Need(bool value,string label){if(!value)throw new Exception(label);}
 internal static void Run(){
 var r=new AdventureCreateRequest{CreationId=new string('a',32),Name="Test",AppearanceId=1011,Gender="male",PolicyId="test-policy",PolicyVersion=1,RestIntent=OrdinaryRestDefinitions.Identity};
 var a=new OrdinaryRestCreationAttempt();Need(a.Prepare("A",r),"prepare");Need(!a.Blocked,"not attempted");
 Need(a.Prepare("A",r with{Name="Other"}),"unsent change");a.Retire();Need(a.Phase==RestCreationPhase.Empty,"unsent retire");
 Need(a.Prepare("A",r),"prepare original");var wire=r with{RequestId=new string('b',32)};
 Need(a.Track("A",wire,1,1,1),"admitted track");Need(!a.Track("A",wire,1,1,1),"no duplicate attempt");
 Need(!a.Prepare("A",r with{Name="Other"})&&!a.Prepare("B",r),"unknown identity locked");
 Need(!a.MarkUnknown("A",wire.RequestId,2,1,1),"old context ignored");Need(a.MarkUnknown("A",wire.RequestId,1,1,1),"unknown");
 var result=new AdventureCreateResult{RequestOpcode=OrdinaryRestOp.CreateCharacter,RequestId=wire.RequestId,Accepted=true,Saved=true,CharacterId=7,CreatedRestIdentity=OrdinaryRestDefinitions.Identity,Characters=new[]{new CharacterSummary{Id=7,Name="Test",AppearanceId=1011,Gender="male"}}};
 Need(a.TrySettle(result with{Saved=false},"A",1,1,1)==RestCreationSettlement.Unknown,"unsaved unknown");
 a.Retire();Need(a.Blocked&&a.Intent!.CreationId==r.CreationId,"close keeps nonce");
 Need(a.TrySettle(result,"A",1,1,1)==RestCreationSettlement.Ignored,"retired wire ignored");
 var retry=r with{RequestId=new string('c',32)};Need(a.Track("A",retry,2,2,3),"same nonce retry");
 Need(a.TrySettle(result,"A",2,2,3)==RestCreationSettlement.Ignored,"old response ignored");
 result=result with{RequestId=retry.RequestId};
 Need(a.TrySettle(result with{Code="nonce_conflict"},"A",2,2,3)==RestCreationSettlement.Unknown,"conflict locked");
 Need(a.TrySettle(result with{CreatedRestIdentity=null},"A",2,2,3)==RestCreationSettlement.Unknown,"missing identity");
 Need(a.TrySettle(result,"B",2,2,3)==RestCreationSettlement.Ignored,"account isolation");
 Need(a.TrySettle(result with{Code="contradiction"},"A",2,2,3)==RestCreationSettlement.Unknown,"accepted error code");
 Need(a.TrySettle(result,"A",2,2,3)==RestCreationSettlement.Accepted&&!a.Blocked,"exact accepted");
 Need(a.Prepare("A",r)&&a.Track("A",wire,3,3,4),"new after settled");
 Need(a.TrySettle(result with{RequestId=wire.RequestId,Accepted=false,Saved=false,Code="adventure_character_name_taken"},"A",3,3,4)==RestCreationSettlement.Unknown,"unsaved gate not proof");
 Need(a.TrySettle(result with{RequestId=wire.RequestId,Accepted=false,Saved=true,Code="adventure_character_name_taken"},"A",3,3,4)==RestCreationSettlement.Unknown,"contradictory reject identity");
 var rejected=result with{RequestId=wire.RequestId,Accepted=false,Saved=true,CharacterId=0,CreatedRestIdentity=null,WasReplay=false,Code="adventure_character_name_taken"};
 Need(a.TrySettle(rejected with{WasReplay=true},"A",3,3,4)==RestCreationSettlement.Unknown,"reject replay contradiction");
 Need(a.TrySettle(rejected,"A",3,3,4)==RestCreationSettlement.KnownRejected&&!a.Blocked,"finite prehandoff gate");
 Console.WriteLine("PASS: prepared/admitted, immutable unknown and exact correlated settlement");
 }
}
