using System.Text.Json;
using System.Text.Json.Nodes;
internal static class StandardTargetProofFixture
{
 internal static void Run(string path)
 {
  var original=new JsonArray(File.ReadLines(path).Select(l=>JsonNode.Parse(l)).ToArray());int checks=0;
  NpcSourceHpTailProof.Result Verify(JsonArray a,bool standard=true,uint uid=28732)=>NpcSourceHpTailProof.Verify(a.Select(n=>JsonSerializer.SerializeToElement(n)).ToArray(),3,1,uid,2,25,3490003619,91963243,standard);
  var result=Verify(original);if(result.PublicationHp!=25||result.FinalHp!=25||result.ExactSourceDelta!=0)throw new Exception("actual_standard759_hp");checks++;
  void Bad(string label,Action<JsonArray> edit,bool standard=true,uint uid=28732)
  {var a=original.DeepClone().AsArray();edit(a);bool denied=false;try{Verify(a,standard,uid);}catch(InvalidDataException){denied=true;}if(!denied)throw new Exception("accepted_standard_shape_"+label);checks++;Console.WriteLine("PASS STANDARD_TARGET_REJECT "+label);}
  IEnumerable<JsonObject> Casts(JsonArray a)=>a.OfType<JsonObject>().Where(n=>n["prefixes"] is JsonArray).SelectMany(n=>n["prefixes"]!.AsArray().OfType<JsonObject>());
  Bad("explicit_uid_for_standard",a=>{foreach(var c in Casts(a))c["TargetUid"]=28732;});
  Bad("null_for_selected_mode",_=>{},false);
  Bad("implicit_other_actual_uid",_=>{},true,28733);
  Bad("zero_instead_of_null",a=>{foreach(var c in Casts(a))c["TargetUid"]=0;});
  Bad("wrong_creation",a=>{foreach(var c in Casts(a))c["TargetCreation"]=3;});
  Console.WriteLine($"FINALPASS STANDARD_TARGET_PROOF {checks} actual759 captured standard null semantics plus malformed copies, not fresh TCP");
 }
}
