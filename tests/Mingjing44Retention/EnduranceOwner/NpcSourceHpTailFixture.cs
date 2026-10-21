using System.Text.Json;
using System.Text.Json.Nodes;
internal static class NpcSourceHpTailFixture
{
 internal static void Run(string path)
 {
  var original=JsonNode.Parse(File.ReadAllText(path))!.AsArray();int checks=0;
  NpcSourceHpTailProof.Result Verify(JsonArray rows)=>NpcSourceHpTailProof.Verify(rows.Select(n=>JsonSerializer.SerializeToElement(n)).ToArray(),8,6,28733,3,900,2572826740,789553850);
  var good=Verify(original);if(good.FinalHp!=901||good.ExactSourceDelta!=1||good.SourceHpWrites!=1||good.MaintenanceHpNoopWrites!=2||good.Frames<1)throw new Exception("captured_source_proof");checks++;
  void Bad(string label,Action<JsonArray> mutate)
  {
   var rows=original.DeepClone().AsArray();mutate(rows);bool denied=false;
   try{Verify(rows);}catch(Exception e)when(e is InvalidDataException or KeyNotFoundException){denied=true;}
   if(!denied)throw new Exception("accepted_tamper_"+label);checks++;Console.WriteLine("PASS HP_PROOF_REJECT "+label);
  }
  IEnumerable<JsonObject> Frame(JsonArray rows,long frame)=>rows.OfType<JsonObject>().Where(x=>x["runtime"]?["LastFrame"]?.GetValue<long>()==frame);
  Bad("missing445",rows=>{foreach(var n in Frame(rows,445).ToArray())rows.Remove(n);});
  Bad("wrong_hp_pc",rows=>{foreach(var n in Frame(rows,445))foreach(var e in n["sourceHeartbeat"]!["idle"]!["attributeEffects"]!.AsArray().OfType<JsonObject>().Where(e=>e["slot"]!.GetValue<string>()=="Hp"))e["PC"]=0x5bc950;});
  Bad("invented_delta2",rows=>{foreach(var n in Frame(rows,445))foreach(var e in n["sourceHeartbeat"]!["idle"]!["attributeEffects"]!.AsArray().OfType<JsonObject>().Where(e=>e["slot"]!.GetValue<string>()=="Hp"))e["Argument"]=2;});
  Bad("changed_creation",rows=>{foreach(var n in Frame(rows,445))n["generation"]=4;});
  Bad("changed_rng",rows=>{foreach(var n in Frame(rows,445))n["probabilityAndExternal"]!["ProbabilitySeed"]=123;});
  Bad("changed_external_rng",rows=>{foreach(var n in Frame(rows,445))n["probabilityAndExternal"]!["ExternalSeed"]=123;});
  Bad("unproven_terminal902",rows=>{var n=rows.OfType<JsonObject>().Last(x=>x["phase"]!.GetValue<string>()=="at_original_strict_HP_assert");n["canonical"]!["Hp"]=902;n["held"]!["Hp"]=902;});
  Bad("missing_commit_pc",rows=>{foreach(var n in Frame(rows,445)){var tail=n["sourceHeartbeat"]!["tail"]!.AsArray();foreach(var e in tail.OfType<JsonObject>().Where(e=>e["PC"]!.GetValue<long>()==0x5bc94f).ToArray())tail.Remove(e);}});
  Bad("missing_publication",rows=>{foreach(var n in rows.OfType<JsonObject>().Where(x=>x["phase"]!.GetValue<string>()=="before_actual_outbound_op176").ToArray())rows.Remove(n);});
  Bad("maintenance_unknown_pc",rows=>{foreach(var n in Frame(rows,441))foreach(var e in n["sourceHeartbeat"]!["maintenance"]!["effects"]!.AsArray().OfType<JsonObject>().Where(e=>e["Index"]!.GetValue<long>()==2))e["PC"]=0x5b05c6;});
  Bad("maintenance_nonzero_operand",rows=>{foreach(var n in Frame(rows,441))foreach(var e in n["sourceHeartbeat"]!["maintenance"]!["effects"]!.AsArray().OfType<JsonObject>().Where(e=>e["Index"]!.GetValue<long>()==2))e["Operand"]=1;});
  Bad("maintenance_missing_zero_read",rows=>{foreach(var n in Frame(rows,441)){var t=n["sourceHeartbeat"]!["maintenance"]!["trace"]!.AsArray();foreach(var e in t.OfType<JsonObject>().Where(e=>e["PC"]!.GetValue<long>()==0x5b0479&&e["Index"]?.GetValue<long>()==0x8d).ToArray())t.Remove(e);}});
  Bad("maintenance_missing_commit",rows=>{foreach(var n in Frame(rows,441)){var t=n["sourceHeartbeat"]!["tail"]!.AsArray();foreach(var e in t.OfType<JsonObject>().Where(e=>e["PC"]!.GetValue<long>()==0x5b05c5&&e["Operation"]!.GetValue<string>()=="maintenance.commit").ToArray())t.Remove(e);}});
  Console.WriteLine($"FINALPASS NPC_SOURCE_HP_TAIL_PROOF {checks} actual captured positive plus explicit malformed copies, not a new TCP result");
 }
}
