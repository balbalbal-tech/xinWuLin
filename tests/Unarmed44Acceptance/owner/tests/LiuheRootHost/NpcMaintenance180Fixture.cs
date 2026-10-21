using System.Text.Json;
using System.Text.Json.Nodes;

// Pure observations only. Does not start a Host, manufacture a complete frame,
// replay a source planner, or authorize gameplay from an incomplete prefix.
internal static class NpcMaintenance180Fixture
{
 internal static void Run(string path)
 {
  byte[] bytes=File.ReadAllBytes(path);var rows=new List<JsonElement>();int offset=0;
  while(offset<bytes.Length)
  {
   while(offset<bytes.Length&&char.IsWhiteSpace((char)bytes[offset]))offset++;
   if(offset==bytes.Length)break;
   var reader=new Utf8JsonReader(bytes.AsSpan(offset));if(!reader.Read())throw new InvalidDataException("fixture_json_stream");
   using var doc=JsonDocument.ParseValue(ref reader);rows.Add(doc.RootElement.Clone());offset+=checked((int)reader.BytesConsumed);
  }
  int checks=0;void Check(bool b,string label){if(!b)throw new Exception(label);checks++;Console.WriteLine("PASS MAINTENANCE180_COMPONENT "+label);}
  var terminal=rows.Single(r=>r.GetProperty("phase").GetString()=="at_original_strict_HP_assert");
  var source=terminal.GetProperty("sourceHeartbeat");var m=source.GetProperty("maintenance");var last=terminal.GetProperty("prefixes").EnumerateArray().Last();
  Check(terminal.GetProperty("runtime").GetProperty("LastFrame").GetInt64()==360&&m.GetProperty("traceTruncated").GetBoolean()&&!m.GetProperty("effectsTruncated").GetBoolean()&&m.GetProperty("trace").GetArrayLength()==128&&m.GetProperty("effects").GetArrayLength()==9,"real44 frame360 truncated trace stays truncated, complete9effects");
  Check(NpcSourceHpTailProof.VerifyCapturedMaintenanceHpSubblock(source,360,1365,1440)==2,"only actual captured two-writer HP subblock is proved, not full frame");
  bool originalRejected=false;
  try{NpcSourceHpTailProof.Verify(rows,last.GetProperty("Serial").GetUInt32(),last.GetProperty("Sequence").GetInt64(),28733,3,1365,1123663895,2374930225);}
  catch(InvalidDataException e)when(e.Message=="npc_hp_tail_complete_maintenance"){originalRejected=true;}
  Check(originalRejected,"original378rows still hard-rejected at complete_maintenance, no omitted tail synthesized");
  JsonArray Effects(JsonObject s)=>s["maintenance"]!["effects"]!.AsArray();
  JsonArray Trace(JsonObject s)=>s["maintenance"]!["trace"]!.AsArray();
  JsonArray Tail(JsonObject s)=>s["tail"]!.AsArray();
  JsonObject Hp(JsonObject s,long pc)=>Effects(s).OfType<JsonObject>().Single(e=>e["target"]!.GetValue<string>()=="Attribute"&&e["Index"]!.GetValue<long>()==2&&e["PC"]!.GetValue<long>()==pc);
  bool At(JsonObject e,long pc,string op)=>e["PC"]!.GetValue<long>()==pc&&e["Operation"]!.GetValue<string>()==op;
  void Bad(string label,Action<JsonObject> mutate,long frame=360)
  {
   var s=JsonNode.Parse(source.GetRawText())!.AsObject();mutate(s);bool rejected=false;
   try{NpcSourceHpTailProof.VerifyCapturedMaintenanceHpSubblock(JsonSerializer.SerializeToElement(s),frame,1365,1440);}
   catch(InvalidDataException e)when(e.Message.StartsWith("npc_hp_tail_",StringComparison.Ordinal)){rejected=true;}
   Check(rejected,"reject "+label);
  }
  Bad("non9 frame must have0HP",s=>s["maintenance"]!["Frame"]=359,359);
  Bad("9 not180 frame must have1HP",s=>s["maintenance"]!["Frame"]=369,369);
  Bad("missing180HP",s=>Effects(s).Remove(Hp(s,0x5b1125)));
  Bad("extra180HP",s=>Effects(s).Add(Hp(s,0x5b1125).DeepClone()));
  Bad("reversedHPorder",s=>{var a=Hp(s,0x5b05c5);var b=Hp(s,0x5b1125);a["PC"]=0x5b1125;b["PC"]=0x5b05c5;});
  Bad("unknownHPnoOp",s=>Hp(s,0x5b1125)["PC"]=0x5b1126);
  Bad("modeNotAdd",s=>Hp(s,0x5b1125)["Mode"]=0);
  Bad("nonzeroOperand",s=>Hp(s,0x5b1125)["Operand"]=1);
  Bad("wrongBefore",s=>Hp(s,0x5b1125)["Before"]=1364);
  Bad("wrongAfter",s=>Hp(s,0x5b1125)["After"]=1366);
  Bad("missingA62",s=>Trace(s).Remove(Trace(s).OfType<JsonObject>().Single(e=>At(e,0x5b1125,"read.attribute")&&e["Index"]!.GetValue<long>()==0x62)));
  Bad("nonzeroA62",s=>Trace(s).OfType<JsonObject>().Single(e=>At(e,0x5b1125,"read.attribute")&&e["Index"]!.GetValue<long>()==0x62)["Value"]=1);
  Bad("nonzeroC6",s=>Trace(s).OfType<JsonObject>().First(e=>At(e,0x5b1125,"read.attribute")&&e["Index"]!.GetValue<long>()==0xc6)["Value"]=1);
  Bad("wrong180FrameGate",s=>Trace(s).OfType<JsonObject>().Single(e=>At(e,0x5b0fe1,"call.frame.4d4a8a"))["Value"]=180);
  Bad("nonemptyOriginalTarget",s=>Trace(s).OfType<JsonObject>().First(e=>At(e,0x5e1db8,"read.target"))["Value"]=1);
  Bad("playerOutsideNpcScope",s=>Trace(s).OfType<JsonObject>().Last(e=>At(e,0x4b9eee,"read.flags138"))["Value"]=0x200);
  Bad("wrongWriterOperand",s=>Trace(s).OfType<JsonObject>().Single(e=>At(e,0x5b1125,"call.60abe0"))["Value"]=1);
  Bad("missingPostRead",s=>Trace(s).Remove(Trace(s).OfType<JsonObject>().Last(e=>At(e,0x60abe0,"read.attribute")&&e["Index"]!.GetValue<long>()==0x118)));
  Bad("reversedCallStore",s=>{var a=Trace(s).OfType<JsonObject>().Single(e=>At(e,0x5b1125,"call.60abe0"));var b=Trace(s).OfType<JsonObject>().Single(e=>At(e,0x5b1125,"writer60abe0.logical-store"));a["Operation"]="writer60abe0.logical-store";a["Value"]=1365;b["Operation"]="call.60abe0";b["Value"]=0;});
  Bad("missing180Commit",s=>Tail(s).Remove(Tail(s).OfType<JsonObject>().Single(e=>At(e,0x5b1125,"maintenance.commit"))));
  Bad("reversedCommitOrder",s=>{var a=Tail(s).OfType<JsonObject>().Single(e=>At(e,0x5b05c5,"maintenance.commit"));var b=Tail(s).OfType<JsonObject>().Single(e=>At(e,0x5b1125,"maintenance.commit"));a["PC"]=0x5b1125;b["PC"]=0x5b05c5;});
  Bad("extraTraceHPCall",s=>Trace(s).Add(Trace(s).OfType<JsonObject>().Single(e=>At(e,0x5b1125,"call.60abe0")).DeepClone()));
  Bad("effectsTruncated",s=>s["maintenance"]!["effectsTruncated"]=true);
  Console.WriteLine($"FINALPASS MAINTENANCE180_SUBBLOCK {checks}; actual captured incomplete-prefix component only; full378rows remain rejected; no freshTCP");
 }
}
