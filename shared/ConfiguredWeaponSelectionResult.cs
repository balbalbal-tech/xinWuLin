using System.Text.Json;
namespace Jianxia2.Shared;
// Strict extension of only successful CharacterSelect Result. Legacy Ping/Result
// parser remains untouched. Identity validation occurs after request correlation.
public static class ConfiguredWeaponSelectionResult
{
 private static readonly string[] Envelope=["version","requestId","requestOpcode","success","error","message","configuredEquipment"];
 private static readonly string[] View=["version","capabilitySha256","character","generation","revision","items"];
 private static readonly string[] Item=["templateKey","definitionSha256","type","guid","serial","instance","generation","bagSlot","name","detail","particular","weight","requiredLevel","durability","physicalPacked","magicPacked","series","visualAlias","combatEnabled"];
 private static readonly string[] ItemV3=[..Item,"sourceBinding"];
 private static readonly string[] Binding=["version","sourceSha256","rowSha256"];
 private static bool Exact(JsonElement value,string[] fields)
 {
  if(value.ValueKind!=JsonValueKind.Object)return false;var keys=new HashSet<string>(StringComparer.Ordinal);
  foreach(var field in value.EnumerateObject())if(!keys.Add(field.Name)||!fields.Contains(field.Name,StringComparer.Ordinal))return false;
  return keys.Count==fields.Length;
 }
 public static bool TryDecode(Packet packet,out ActionResult result,bool allowV3=false)
 {
  result=null!;if(packet.Opcode!=Op.Result||packet.Payload.Length>131072)return false;
  try
  {
   using var document=JsonDocument.Parse(packet.Payload,new JsonDocumentOptions{MaxDepth=5});var root=document.RootElement;
   if(!Exact(root,Envelope)||root.GetProperty("version").GetInt32()!=1||root.GetProperty("requestOpcode").GetUInt16()!=Op.CharacterSelect||!root.GetProperty("success").GetBoolean())return false;
   var view=root.GetProperty("configuredEquipment");if(!Exact(view,View))return false;
   var items=view.GetProperty("items");if(items.ValueKind!=JsonValueKind.Array||items.GetArrayLength() is<1 or>64)return false;
   int version=view.GetProperty("version").GetInt32();if(version!=2&&!(allowV3&&version==3))return false;
   foreach(var item in items.EnumerateArray())
   {
    if(version==3&&item.TryGetProperty("sourceBinding",out var binding)){if(!Exact(item,ItemV3)||!Exact(binding,Binding))return false;}
    else if(!Exact(item,Item))return false;
   }
   var parsed=JsonSerializer.Deserialize<ActionResult>(packet.Payload,WireJson.Options);
   if(parsed is null||parsed.ConfiguredEquipment is null||parsed.RequestId is not{Length:>=1 and<=64}||parsed.Error is not{Length:<=128}||parsed.Message is not{Length:<=512})return false;
   result=parsed;return true;
  }
  catch(Exception error)when(error is JsonException or InvalidOperationException or FormatException or OverflowException){return false;}
 }
}
