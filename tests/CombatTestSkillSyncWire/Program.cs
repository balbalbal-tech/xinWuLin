using Jianxia2.Shared;
using Jianxia2.Client.Business;
using System.Buffers.Binary;
static void Require(bool x,string label){if(!x)throw new Exception(label);}
static void Reject(Action a,string label){try{a();}catch(InvalidDataException){return;}throw new Exception("accepted_"+label);}
CombatTestSkillSnapshot Row(int id,int level=1)=>new(){SkillId=id,Level=level,Executable=true,ExecutionKind="test-proxy-single-impact",UnavailableCode="",VisualCoverage="unbound",SourceClientSkillId=int.MaxValue,CooldownMs=int.MaxValue};
foreach(int count in new[]{0,1245,2048})
{
 var rows=Enumerable.Range(1,count).Select(i=>Row(i,ushort.MaxValue)).ToArray();var data=CombatTestSkillSyncCodec.Encode(rows);
 var dto=new CombatTestSkillSyncReply{Version=1,RequestId=new('f',64),RequestOpcode=2705,Accepted=true,Saved=true,Code=new('x',64),CharacterId=uint.MaxValue,Generation=int.MaxValue,SkillSession=new('f',32),Revision=long.MaxValue,BaseRevision=long.MaxValue-1,CatalogSha256=new('f',64),ContentSha256=CombatTestSkillSyncCodec.Hash(data),BaseHash=new('f',64),Count=count,Mode="snapshot",Data=data};
 var payload=WireJson.Encode(dto);var frame=FrameCodec.EncodeJson(2706,dto);Require(payload.Length<FrameCodec.MaxPayload,"frame");Require(CombatTestSkillSyncCodec.Decode(WireJson.Decode<CombatTestSkillSyncReply>(payload).Data,count).Count==count,"roundtrip");
 Console.WriteLine($"wire count={count} raw={data.Length} payload={payload.Length} frame={frame.Length}");
}
var before=CombatTestSkillSyncCodec.Encode(new[]{Row(1),Row(2)});var after=CombatTestSkillSyncCodec.Encode(new[]{Row(1,2),Row(3)});var delta=CombatTestSkillSyncCodec.Diff(before,after);Require(CombatTestSkillSyncCodec.Apply(before,delta).SequenceEqual(after),"add_upgrade_delete");
Require(CombatTestSkillSyncCodec.Diff(before,before).Length==0,"unchanged");
Reject(()=>CombatTestSkillSyncCodec.Decode(before,2049),"count");Reject(()=>CombatTestSkillSyncCodec.Decode(before[..^1],2),"length");
var duplicate=before.ToArray();BinaryPrimitives.WriteInt32LittleEndian(duplicate.AsSpan(16),1);Reject(()=>CombatTestSkillSyncCodec.Decode(duplicate,2),"duplicate");
var unknown=before.ToArray();unknown[6]=255;Reject(()=>CombatTestSkillSyncCodec.Decode(unknown,2),"cap");unknown=before.ToArray();unknown[7]=255;Reject(()=>CombatTestSkillSyncCodec.Decode(unknown,2),"visual");
var badCooldown=before.ToArray();BinaryPrimitives.WriteInt32LittleEndian(badCooldown.AsSpan(12),-2);Reject(()=>CombatTestSkillSyncCodec.Decode(badCooldown,2),"cooldown");
Reject(()=>CombatTestSkillSyncCodec.Encode(new[]{Row(1) with{VisualCoverage="future"}}),"unknown_visual_encode");
Reject(()=>CombatTestSkillSyncCodec.Encode(new[]{Row(1,-1)}),"negative_level");
Reject(()=>CombatTestSkillSyncCodec.Encode(new[]{Row(1) with{SourceClientSkillId=-1}}),"negative_source");
Reject(()=>CombatTestSkillSyncCodec.Encode(new[]{Row(1) with{Executable=false}}),"capability_mismatch");
var full=CombatTestSkillSyncCodec.Encode(Enumerable.Range(1,2048).Select(x=>Row(x)).ToArray());
Reject(()=>CombatTestSkillSyncCodec.Apply(full,CombatTestSkillSyncCodec.Encode(new[]{Row(3000)})),"apply_over_capacity");
var other=CombatTestSkillSyncCodec.Encode(Enumerable.Range(3000,2048).Select(x=>Row(x)).ToArray());
Reject(()=>CombatTestSkillSyncCodec.Diff(full,other),"delta_over_capacity");
Require(CombatTestStaticSkillCatalog.Definitions.Count==1245,"static_count");Require(CombatTestStaticSkillCatalog.Definitions.Values.All(x=>x.Level==0&&!x.Executable),"static_no_authority");
Console.WriteLine("PASS wire bounds, codec roundtrip, add/upgrade/delete, malformed, static 1245");
