using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

// Read-only, unregistered protocol. No opcode, authentication or task capability.
public sealed record NewGsPrerequisiteReadRequest(int Version,string Mode,string Identity,long RequestId,string CharacterId,long RootRevision,string RootSha256,int TaskId);
public sealed record NewGsPrerequisiteReadReply(int Version,string Mode,string Identity,long RequestId,string CharacterId,long RootRevision,string RootSha256,int TaskId,string Admission,bool ExecutionEnabled,bool CanAccept,bool CanFinish,int SourceSex,int RequiredSourceSex,bool SexMatches,int PrerequisiteTaskId,string PrerequisiteStatus);
public static class NewGsPrerequisiteReadProtocol
{
 public const string Mode="NEW-gs17-prerequisite-read-only-v1";
 static readonly JsonSerializerOptions Json=new(){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,PropertyNameCaseInsensitive=false,MaxDepth=8};
 public static byte[] Encode(NewGsPrerequisiteReadRequest r){Validate(r);return JsonSerializer.SerializeToUtf8Bytes(r,Json);}
 public static byte[] Encode(NewGsPrerequisiteReadReply r){Validate(r);return JsonSerializer.SerializeToUtf8Bytes(r,Json);}
 public static NewGsPrerequisiteReadRequest DecodeRequest(ReadOnlySpan<byte> bytes){var r=Decode<NewGsPrerequisiteReadRequest>(bytes);if(!bytes.SequenceEqual(Encode(r)))throw Bad("canonical");return r;}
 public static NewGsPrerequisiteReadReply DecodeReply(ReadOnlySpan<byte> bytes){var r=Decode<NewGsPrerequisiteReadReply>(bytes);if(!bytes.SequenceEqual(Encode(r)))throw Bad("canonical");return r;}
 static T Decode<T>(ReadOnlySpan<byte> bytes)
 {if(bytes.IsEmpty||bytes.Length>4096)throw Bad("budget");try{return JsonSerializer.Deserialize<T>(bytes,Json)??throw Bad("null");}catch(JsonException){throw Bad("json");}}
 static void Common(int v,string mode,string identity,long id,string character,long revision,string hash,int task)
 {if(v!=1||mode!=Mode||!Hex(identity,64)||id<=0||!Hex(character,32)||revision!=0||!Hex(hash,64)||task is <261 or >265)throw Bad("scope");}
 static void Validate(NewGsPrerequisiteReadRequest r)
 {if(r is null)throw Bad("null");Common(r.Version,r.Mode,r.Identity,r.RequestId,r.CharacterId,r.RootRevision,r.RootSha256,r.TaskId);}
 static void Validate(NewGsPrerequisiteReadReply r)
 {
  if(r is null)throw Bad("null");Common(r.Version,r.Mode,r.Identity,r.RequestId,r.CharacterId,r.RootRevision,r.RootSha256,r.TaskId);
  int sex=r.TaskId==264?1:r.TaskId==265?2:0,task=r.TaskId is 264 or 265?263:0;
  if(r.Admission!="disabled"||r.ExecutionEnabled||r.CanAccept||r.CanFinish||r.SourceSex is not(1 or 2)||r.RequiredSourceSex!=sex||r.SexMatches!=(sex==0||r.SourceSex==sex)||r.PrerequisiteTaskId!=task||r.PrerequisiteStatus!=(task==0?"not-evaluated":"known-incomplete"))throw Bad("not_a_grant");
 }
 static bool Hex(string? v,int length)=>v is not null&&v.Length==length&&v.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 static InvalidDataException Bad(string reason)=>new("gs_prerequisite_read_"+reason);
}
