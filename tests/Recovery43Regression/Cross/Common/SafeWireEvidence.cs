using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;

// Test-only output projection. Actual in-memory wire and production clients
// remain untouched.2961 is a marked JSON derivation, never originalbase64.
internal static class SafeWireEvidence
{
 private static JsonNode? Clean(JsonNode? node)
 {
  if(node is JsonObject obj)
   foreach(var pair in obj.ToArray())
   {
    if(new[]{"token","password","secret"}.Any(k=>pair.Key.Contains(k,StringComparison.OrdinalIgnoreCase)))obj.Remove(pair.Key);
    else Clean(pair.Value);
   }
  else if(node is JsonArray array)foreach(var value in array)Clean(value);
  return node;
 }
 internal static string Serialize(object value)=>Clean(JsonSerializer.SerializeToNode(value,BusinessStore.Json))!.ToJsonString(new JsonSerializerOptions{WriteIndented=true});
 internal static IEnumerable<string> Rows(IEnumerable<BladeRootWireProbe.Observation> observations)
 {
  int line=0;
  foreach(var p in observations)
  {
   line++;int op=p.Packet.Opcode;
   if(op==2961)
   {
    yield return JsonSerializer.Serialize(new{sourceLine=line,p.Upload,p.Timestamp,p.Packet.Opcode,
     originalPayloadSha256=Convert.ToHexString(SHA256.HashData(p.Packet.Payload)).ToLowerInvariant(),
     representation="DERIVED_JSON_CREDENTIAL_KEYS_REMOVED_NOT_ORIGINAL_BYTES",derivedPayload=Clean(JsonNode.Parse(p.Packet.Payload))});
   }
   else if((op==65535&&p.Upload&&p.Packet.Payload.Length==0)||op is 82 or 83 or 84 or 85 or 171 or 176 or 187 or 188 or 193 or 194 or 195 or 197 or 215 or 217 or 2964 or 2965)
    yield return JsonSerializer.Serialize(new{sourceLine=line,p.Upload,p.Timestamp,p.Packet.Opcode,
     originalPayloadSha256=Convert.ToHexString(SHA256.HashData(p.Packet.Payload)).ToLowerInvariant(),
     representation="EXACT_PAYLOAD_COMBAT_CREATE_SPEED_WHITELIST",payloadBase64=Convert.ToBase64String(p.Packet.Payload)});
  }
 }
}
