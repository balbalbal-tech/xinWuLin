extern alias legacy;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
using OldRequest=legacy::Jianxia2.Shared.ActiveSkillCastRequest;
using OldEvent=legacy::Jianxia2.Shared.ActiveSkillEvent;

int assertions=0;List<object> vectors=[];
void Check(bool value,string label){assertions++;if(!value)throw new InvalidOperationException(label);}
void Compare<TNew,TOld>(string payload,string label)
{
    var current=JsonSerializer.Deserialize<TNew>(payload)!;var old=JsonSerializer.Deserialize<TOld>(payload)!;
    byte[] a=JsonSerializer.SerializeToUtf8Bytes(current),b=JsonSerializer.SerializeToUtf8Bytes(old);
    Check(a.SequenceEqual(b),label+" exact frozen original byte equality");
    string hash=Convert.ToHexString(SHA256.HashData(a)).ToLowerInvariant();
    Check(hash==Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant(),label+" exact fingerprint");
    vectors.Add(new{label,sha256=hash,bytes=a.Length});
}
Check(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes("tests/LiveRabbitLegacyWire/Frozen/ActiveSkillProtocol.cs"))).ToLowerInvariant()=="18705aec354015fd24d04bfa9ae23610db2313e9b7a8ecf7c3f794f750428d13","exact pinned frozen original protocol source");
foreach(bool ordinary in new[]{false,true})
{
    var request=new ActiveSkillCastRequest{CastSequence=3,ExpectedRevision=8,CasterGeneration=1,TargetId=3500000001L,
        TargetGeneration=1,TargetRevision=4,SkillId=35,SkillLevel=1,
        MovementSession=ordinary?new string('a',32):null,PositionRevision=ordinary?125:0};
    Compare<ActiveSkillCastRequest,OldRequest>(JsonSerializer.Serialize(request),ordinary?"ordinary-v1-request":"qa-v1-request");
}
var ev=new ActiveSkillEvent(7,"35-1-1-3","Damage",35,35,1,11069,1,1,3500000001L,1,9,"alive",12000,
    49,120,71,8,7,0,0,0,OrdinaryCombatContract.Policy){ImpactId="35-1-1-3:1",StageSlot=1};
Compare<ActiveSkillEvent,OldEvent>(JsonSerializer.Serialize(ev),"v1-event");
string report=JsonSerializer.Serialize(new{passed=true,assertions,vectors,proof="Frozen original protocol source compiled under an assembly alias; no absent-field inference."},new JsonSerializerOptions{WriteIndented=true});
if(args.Length>0){if(File.Exists(args[0]))throw new InvalidOperationException("fresh_report_required");File.WriteAllText(args[0],report);}
Console.WriteLine("LIVE_RABBIT_LEGACY_BYTES_PASS "+assertions);Console.WriteLine(report);
