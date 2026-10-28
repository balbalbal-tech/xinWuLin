using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
namespace Jianxia2.Shared.ConfiguredWorld;

// Shared client/server handshake identity, not an execution policy. The server
// separately admits exact quest/source NPC/dialogue fields before creating a root.
// Semantic changes produce a new identity; harmless BOM/layout/order/recompression
// do not. No historical raw resource size/digest is an admission gate.
public sealed class NewGenericTalk1204BindingInput
{
 public const string Profile="NEW-source1204-condition-binding-v1";
 readonly byte[] deployment,npc,dialogue;
 public ReadOnlyMemory<byte> DeploymentJson=>deployment.ToArray();
 public ReadOnlyMemory<byte> NpcJson=>npc.ToArray();
 public ReadOnlyMemory<byte> DialogueJson=>dialogue.ToArray();
 public string DeploymentIdentity{get;}public string Identity{get;}
 NewGenericTalk1204BindingInput(byte[] deployment,byte[] npc,byte[] dialogue)
 {this.deployment=deployment;this.npc=npc;this.dialogue=dialogue;DeploymentIdentity=Hash(deployment);Identity=Hash(Encoding.UTF8.GetBytes(Profile+"\n"+DeploymentIdentity+"\n"+NewConfiguredJsonInput.SemanticIdentity(npc,24)+"\n"+NewConfiguredJsonInput.SemanticIdentity(dialogue,24)));}
 public static NewGenericTalk1204BindingInput Compile(ReadOnlyMemory<byte> deploymentInput,ReadOnlyMemory<byte> npcGzipInput,ReadOnlyMemory<byte> dialogueInput)
 {
  byte[] dep=NewConfiguredJsonInput.Snapshot(Owned(deploymentInput,32768)),gzip=Owned(npcGzipInput,1024*1024),text=NewConfiguredJsonInput.Snapshot(Owned(dialogueInput,32768));
  using var document=Object(dep);var root=document.RootElement;
  if(root.GetProperty("quests").GetArrayLength()!=1)throw Bad("single_quest");var row=root.GetProperty("quests")[0];
  if(!NewGenericTalk1204Protocol.Hex(row.GetProperty("sourceSha256").GetString()!))throw Bad("provenance_shape");
  byte[] source=NewConfiguredJsonInput.Snapshot(Encoding.UTF8.GetBytes(row.GetProperty("sourceJson").GetString()??throw Bad("source_json")));
  using var sourceDocument=Object(source);string canonical=NewConfiguredJsonInput.CanonicalText(sourceDocument.RootElement);
  var normalized=JsonNode.Parse(dep)!;normalized["quests"]![0]!["sourceJson"]=canonical;normalized["quests"]![0]!["sourceSha256"]=Hash(Encoding.UTF8.GetBytes(canonical));
  using var normalizedDocument=Object(Encoding.UTF8.GetBytes(normalized.ToJsonString()));byte[] deployment=Encoding.UTF8.GetBytes(NewConfiguredJsonInput.CanonicalText(normalizedDocument.RootElement));
  using var input=new MemoryStream(gzip,false);using var decoder=new GZipStream(input,CompressionMode.Decompress);using var output=new MemoryStream();byte[] buffer=new byte[32768];int n;
  while((n=decoder.Read(buffer))>0){if(output.Length+n>12*1024*1024)throw Bad("npc_decoded_budget");output.Write(buffer,0,n);}
  byte[] npc=NewConfiguredJsonInput.Snapshot(output.ToArray());using var npcDocument=Object(npc);using var textDocument=Object(text);
  return new(deployment,npc,text);
 }
 static byte[] Owned(ReadOnlyMemory<byte> input,int maximum){if(input.Length<1||input.Length>maximum)throw Bad("input_budget");return input.ToArray();}
 static JsonDocument Object(byte[] bytes){var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=24});try{if(doc.RootElement.ValueKind!=JsonValueKind.Object)throw Bad("object");NewConfiguredWorldNavigationPolicy.RejectDuplicateProperties(doc.RootElement);return doc;}catch{doc.Dispose();throw;}}
 static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
 static InvalidDataException Bad(string code)=>new("generic1204_binding_input_"+code);
}
