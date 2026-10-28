using System.Text;using System.Text.Json;
namespace Jianxia2.Shared.ConfiguredWorld;
// Independently re-decoded original worlddb condition rows; bounded four-task mode only.
// No file digest gate: compare source record semantics and string/group identities.
internal static class NewTalkKillConditionSource
{
 private const string AuditedRows="""
[{"groupId":1204200,"lines":[{"dialogue":{"dialogueId":1204200,"groupId":1204200,"keep":0,"param":0,"title":"1","type":0,"who":0},"stringRow":{"stringCN":"[00fc00]PlayerName[-]：师傅，我已准备妥当了。","stringEN":null,"stringID":137440157672,"stringVN":"[00fc00]PlayerName[-]: Sư phụ, ta đã sẵn sàng."},"text":"[00fc00]PlayerName[-]：师傅，我已准备妥当了。","textSource":{"canonicalRowSha256":"8b0fd46a7adbc31a973f3d70d71993578922a998a527f72d0b623195aaca28dd","field":"stringCN","stringId":"137440157672","table":"string_text_list","textSha256":"9bd866c7a0789892dd5635aba2156b65c4305200498ccab0825627de32042ced"}}],"questId":1204,"sourceCondition":{"conditionArgs":[4,1204200],"conditionFlags":[false,false],"conditionIds":[1003],"conditionNum":1,"conditionType":1,"forNavInfo":{"objID":0,"objType":0}},"sourceQuestSha256":"4e36767a93789c4d8ee8530bb8699b30223c6f67e74d1a50fac28a60e0359f35"},{"groupId":1207200,"lines":[{"dialogue":{"dialogueId":1207200,"groupId":1207200,"keep":0,"param":0,"title":"1","type":0,"who":0},"stringRow":{"stringCN":"[00fc00]PlayerName[-]：师傅，我已准备妥当了。","stringEN":null,"stringID":137440160672,"stringVN":"[00fc00]PlayerName[-]: Sư phụ, ta đã sẵn sàng."},"text":"[00fc00]PlayerName[-]：师傅，我已准备妥当了。","textSource":{"canonicalRowSha256":"90c69c49202855aacd285251e2606137331302abed148af06fbd073c1a9e62fa","field":"stringCN","stringId":"137440160672","table":"string_text_list","textSha256":"9bd866c7a0789892dd5635aba2156b65c4305200498ccab0825627de32042ced"}}],"questId":1207,"sourceCondition":{"conditionArgs":[4,1207200],"conditionFlags":[false,false],"conditionIds":[1004],"conditionNum":1,"conditionType":1,"forNavInfo":{"objID":0,"objType":0}},"sourceQuestSha256":"2ea719e5a755cc1f1c5e858fd5b70cbab9cd94c6e0b11c892d9b8a522a98064c"}]
""";
 internal static void Require(ReadOnlyMemory<byte> packet)
 {
  if(packet.Length is <1 or >512*1024)throw new InvalidDataException("composite_condition_input_budget");
  byte[] owned=NewConfiguredJsonInput.Snapshot(packet.ToArray());NewConfiguredJsonInput.ValidateObject(owned,24);using var actual=JsonDocument.Parse(owned);using var expected=JsonDocument.Parse(AuditedRows);
  var rows=actual.RootElement.GetProperty("entries").EnumerateArray().ToArray();if(rows.Length!=2)throw new InvalidDataException("composite_original_condition_closure");
  foreach(var e in expected.RootElement.EnumerateArray())
  {
   uint id=e.GetProperty("questId").GetUInt32();var matched=rows.Where(r=>r.GetProperty("questId").GetUInt32()==id).ToArray();if(matched.Length!=1)throw new InvalidDataException("composite_original_condition_identity");var row=matched[0];var condition=row.GetProperty("condition");var sourceConditions=row.GetProperty("sourceFields").GetProperty("questConditions");
   if(sourceConditions.GetArrayLength()!=1||NewConfiguredJsonInput.CanonicalText(sourceConditions[0])!=NewConfiguredJsonInput.CanonicalText(e.GetProperty("sourceCondition"))||condition.GetProperty("groupId").GetUInt32()!=e.GetProperty("groupId").GetUInt32()||condition.GetProperty("completeGroupCount").GetInt32()!=1||condition.GetProperty("lines").GetArrayLength()!=1)throw new InvalidDataException("composite_original_condition_scope");
   var line=condition.GetProperty("lines")[0];var original=e.GetProperty("lines")[0];foreach(string field in new[]{"dialogue","textSource","text"})if(NewConfiguredJsonInput.CanonicalText(line.GetProperty(field))!=NewConfiguredJsonInput.CanonicalText(original.GetProperty(field)))throw new InvalidDataException("composite_original_condition_page_"+field);
  }
 }
}
