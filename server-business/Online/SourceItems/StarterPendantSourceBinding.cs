using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace Jianxia2.BusinessHost.SourceItems;

// Immutable source evidence and candidate-plan preconditions only. This is not an
// item instance, completed quest proof, owner lease, grant or Store mutation API.
public sealed class StarterPendantSourceBinding
{
 public const int PhysicalLine=61,PrizeLine=185,PrizeId=254,NativePosition=4;
 public const string TableSha256="a20dd1585d628da9c5a3eb7ac571a4231221d71338df3e8c821790bba33fd448";
 public const string RowSha256="5cfb5f0d36b46f50d787cfaa72b46efb95caae38f7b556021472ca4e3d3803e5";
 public const string PrizeTableSha256="2d0886728481f1f28d62b1bb35b8ca5f523c975e0767b7e5edfaa85fa951680f";
 public const string PrizeValue="0,102,45,1,1,-1,-1,-1,-1,-1,-1";
 public OriginalEquipmentRow Definition{get;}
 public string IdentitySha256{get;}
 StarterPendantSourceBinding(OriginalEquipmentRow definition)
 {
  Definition=definition;
  IdentitySha256=Hash(JsonSerializer.SerializeToUtf8Bytes(new{Version=1,Source=OriginalEquipmentSource.SourceCommit,TableSha256,PhysicalLine,RowSha256,PrizeTableSha256,PrizeLine,PrizeId,PrizeValue,PositionSource=OriginalEquipmentPositions.SourceSha256,NativePosition,Level=1,Effect="none-inferred",Authority="candidate-only-no-quest-or-instance-proof"}));
 }
 public static StarterPendantSourceBinding Read(ReadOnlySpan<byte> ringTable,ReadOnlySpan<byte> prizeTable,ReadOnlySpan<byte> positionSource)
 {
  var positions=OriginalEquipmentPositions.Read(positionSource);
  var row=OriginalEquipmentSource.Read(OriginalEquipmentFamily.Ring,ringTable,PhysicalLine,102,45);
  if(row.SourceSha256!=TableSha256||Hash(Line(ringTable,PhysicalLine))!=RowSha256||row.Name!="新手玉佩"||row.RequiredLevel!=1||positions.Find(row.Detail)!=NativePosition||new[]{row.RequiredGender,row.RequiredBody,row.RequiredFaction,row.RequiredSchool}.Any(x=>x.Length!=0))throw Bad("definition");
  if(prizeTable.Length is <1 or >4*1024*1024||Hash(prizeTable)!=PrizeTableSha256)throw Bad("prize_source");
  Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
  var cells=Encoding.GetEncoding("gb18030",EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback).GetString(Line(prizeTable,PrizeLine)).Split('\t');
  if(cells.Length<4||cells[0]!="254"||cells[1]!="Item"||cells[2]!=PrizeValue||cells[3]!=row.Name)throw Bad("prize_binding");
  return new(row);
 }
 // The future authority must first prove the existing instance came from this
 // complete quest reward. This validates only an explicitly labelled candidate.
 // It never creates an instance or adds to the immutable owned-instance set.
 public EquipmentLocationPlan ProposeCandidateEquip(EquipmentPlanState state,string owner,long revision,string instance,int generation,int sourceCell,string? expectedTarget,int actorLevel)
 {
  if(actorLevel<Definition.RequiredLevel)throw Bad("level");
  EquipmentLocationPlanner.Validate(state);
  if(!state.Instances.TryGetValue(instance,out var existing)||existing.NativePosition!=NativePosition)throw Bad("candidate_source_slot");
  return EquipmentLocationPlanner.Equip(state,owner,revision,instance,generation,sourceCell,expectedTarget);
 }
 static ReadOnlySpan<byte> Line(ReadOnlySpan<byte> bytes,int physicalLine)
 {
  for(int n=1;n<physicalLine;n++){int end=bytes.IndexOf((byte)'\n');if(end<0)throw Bad("line");bytes=bytes[(end+1)..];}
  int last=bytes.IndexOf((byte)'\n');if(last>=0)bytes=bytes[..last];if(!bytes.IsEmpty&&bytes[^1]=='\r')bytes=bytes[..^1];return bytes;
 }
 static string Hash(ReadOnlySpan<byte> bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
 static InvalidDataException Bad(string reason)=>new("starter_pendant_"+reason);
}
