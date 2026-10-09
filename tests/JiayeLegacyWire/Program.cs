extern alias legacy;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
int assertions=0;List<object> vectors=[];
void Check(bool condition,string label){assertions++;if(!condition)throw new InvalidOperationException(label);}
void Compare<TNew,TOld>(TNew value,string label)
{
    byte[] current=JsonSerializer.SerializeToUtf8Bytes(value),old=JsonSerializer.SerializeToUtf8Bytes(JsonSerializer.Deserialize<TOld>(current));
    Check(current.SequenceEqual(old),label+" old exact bytes/fingerprint");
    vectors.Add(new{label,sha256=Convert.ToHexString(SHA256.HashData(current)).ToLowerInvariant(),bytes=current.Length});
}
var dir=Path.Combine("tests","JiayeLegacyWire");
foreach(var entry in JsonSerializer.Deserialize<Dictionary<string,string>>(File.ReadAllText(Path.Combine(dir,"frozen-source-sha256.json")))!)
    Check(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(dir,"Frozen",entry.Key)))).ToLowerInvariant()==entry.Value,"frozen original source "+entry.Key);
Compare<OrdinaryCombatOpenRequest,legacy::Jianxia2.Shared.OrdinaryCombatOpenRequest>(new(){Generation=1,MovementSession=new string('a',32),PositionRevision=100},"v1-original35-open");
Compare<OrdinaryCombatLearnRequest,legacy::Jianxia2.Shared.OrdinaryCombatLearnRequest>(new(){Generation=1,MovementSession=new string('b',32),PositionRevision=100,LearningToken=new string('c',64),ExpectedActorRevision=90,ExpectedPlayerRevision=100},"v1-original35-learn");
foreach(bool rabbit in new[]{false,true})
{
    var target=rabbit?new OwnedRabbitTargetRef("new-owned-gs35-novice-rabbit-v1","owned-novice-rabbit",1,1,120,2,1,100,10025):null;
    Compare<ActiveSkillCastRequest,legacy::Jianxia2.Shared.ActiveSkillCastRequest>(new(){CastSequence=3,ExpectedRevision=8,CasterGeneration=1,TargetId=rabbit?2:3500000001L,TargetGeneration=1,TargetRevision=4,SkillId=35,SkillLevel=1,MovementSession=new string('a',32),PositionRevision=125,RabbitTarget=target},rabbit?"v2-35-rabbit-request":"v1-35-practice-request");
    Compare<ActiveSkillEvent,legacy::Jianxia2.Shared.ActiveSkillEvent>(new(7,"35-1-1-3","Damage",35,35,1,11069,1,1,rabbit?2:3500000001L,1,9,"alive",12000,49,rabbit?50:120,rabbit?1:71,8,7,0,0,0,OrdinaryCombatContract.Policy){ImpactId="35-1-1-3:1",StageSlot=1,RabbitTarget=target,PlayerRevision=rabbit?126:0},rabbit?"v2-35-rabbit-event":"v1-35-practice-event");
}
Compare<ActiveSkillState,legacy::Jianxia2.Shared.ActiveSkillState>(new(){SkillId=35,SkillLevel=1,Gas=8,MaxGas=10},"old35-active-state-null-addition-omission");
Compare<OrdinaryCombatState,legacy::Jianxia2.Shared.OrdinaryCombatState>(new(){PolicyId=OrdinaryCombatContract.Policy},"old-lesson-state-null-addition-omission");
string report=JsonSerializer.Serialize(new{passed=true,assertions,vectors,proof="Exact frozen live-rabbit protocol files compiled under assembly alias; old request/event/state bytes are compared, not inferred."},new JsonSerializerOptions{WriteIndented=true});
if(args.Length>0){if(File.Exists(args[0]))throw new InvalidOperationException("fresh_report_required");File.WriteAllText(args[0],report);}Console.WriteLine(report);
