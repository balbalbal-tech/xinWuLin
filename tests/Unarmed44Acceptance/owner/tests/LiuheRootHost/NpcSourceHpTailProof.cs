using System.Text.Json;

// Test-only proof over copied real observation values, never an HP/RNG writer.
// Narrow stationary, alive target domain. Unknown effects or frame gaps reject.
internal static class NpcSourceHpTailProof
{
 internal sealed record Result(long PublicationHp,long FinalHp,long ExactSourceDelta,long FirstFrame,long LastFrame,int Frames,int SourceHpWrites,int MaintenanceHpNoopWrites);
 static long L(JsonElement e,string key)=>e.GetProperty(key).GetInt64();
 static string S(JsonElement e,string key)=>e.GetProperty(key).GetString()!;
 static bool B(JsonElement e,string key)=>e.GetProperty(key).GetBoolean();
 static void Need(bool ok,string why){if(!ok)throw new InvalidDataException("npc_hp_tail_"+why);}
 static JsonElement Last(JsonElement e)=>e.GetProperty("prefixes").EnumerateArray().Last();
 static bool IsSerial(JsonElement e,uint serial)=>e.TryGetProperty("canonical",out _)&&e.TryGetProperty("prefixes",out var p)&&p.ValueKind==JsonValueKind.Array&&p.GetArrayLength()>0&&L(p.EnumerateArray().Last(),"Serial")==serial;
 internal static Result Verify(IReadOnlyList<JsonElement> all,uint serial,long sequence,uint uid,long creation,long receiptHp,uint probabilitySeed,uint externalSeed)
 {
  var selected=all.Where(e=>IsSerial(e,serial)).ToArray();
  var pubs=selected.Where(e=>S(e,"phase")=="before_actual_outbound_op176").ToArray();Need(pubs.Length==1,"one_actual_publication");
  var ends=selected.Where(e=>S(e,"phase")=="at_original_strict_HP_assert").ToArray();Need(ends.Length==1,"one_actual_terminal_observation");
  var pub=pubs[0];var end=ends[0];long startTicks=L(pub,"ticks"),endTicks=L(end,"ticks");Need(endTicks>=startTicks,"timestamp_order");
  var observed=selected.Where(e=>L(e,"ticks")>=startTicks&&L(e,"ticks")<=endTicks).ToArray();Need(observed.Length>=2,"observed_interval");
  var pc=pub.GetProperty("canonical");var pr=pub.GetProperty("runtime");var rng=pub.GetProperty("probabilityAndExternal");
  long root=L(pr,"rootRef"),refId=L(pc,"creationRef"),max=L(pc,"MaxHp"),firstFrame=L(pr,"LastFrame"),lastFrame=L(end.GetProperty("runtime"),"LastFrame"),revision=L(pc,"Revision");
  long probabilityDraws=L(rng,"DrawCount"),externalDraws=L(rng,"ExternalDrawCount");string position=pc.GetProperty("Position").GetRawText();
  Need(receiptHp>0&&max>=receiptHp&&L(pc,"Hp")==receiptHp,"publication_exact_hp");Need(lastFrame>=firstFrame&&lastFrame-firstFrame<=180,"bounded_source_frames");
  long previousFrame=firstFrame,previousTicks=startTicks;
  foreach(var row in observed)
  {
   var c=row.GetProperty("canonical");var h=row.GetProperty("held");var rt=row.GetProperty("runtime");var rr=row.GetProperty("probabilityAndExternal");var cast=Last(row);
   Need(L(row,"ticks")>=previousTicks&&L(rt,"LastFrame")>=previousFrame,"ordered_samples");previousTicks=L(row,"ticks");previousFrame=L(rt,"LastFrame");
   Need(L(row,"targetUid")==uid&&L(row,"generation")==creation&&L(c.GetProperty("Guid"),"Uid")==uid&&L(c,"creationRef")==refId&&L(rt,"rootRef")==root,"same_live_creation");
   Need(B(c,"Live")&&!B(c,"IsDead")&&B(h,"Live")&&!B(h,"IsDead")&&B(h,"sameAsCanonical")&&L(h,"creationRef")==refId&&L(h,"Hp")==L(c,"Hp")&&L(h,"Revision")==L(c,"Revision"),"held_canonical_agreement");
   Need(L(c,"MaxHp")==max&&c.GetProperty("Position").GetRawText()==position,"stationary_domain");
   Need(L(cast,"Sequence")==sequence&&L(cast,"Serial")==serial&&L(cast,"TargetUid")==uid&&L(cast,"TargetCreation")==creation&&L(cast.GetProperty("root"),"HpAfter")==receiptHp,"exact_receipt_prefix");
   Need(L(rr,"ProbabilitySeed")==probabilitySeed&&L(rr,"ExternalSeed")==externalSeed&&L(rr,"DrawCount")==probabilityDraws&&L(rr,"ExternalDrawCount")==externalDraws,"unchanged_two_rng_streams");
  }
  Need(observed.Where(e=>L(e.GetProperty("runtime"),"LastFrame")==firstFrame).All(e=>L(e.GetProperty("canonical"),"Hp")==receiptHp&&L(e.GetProperty("canonical"),"Revision")==revision),"same_frame_exact_publication");
  long hp=receiptHp,priorSourceRevision=-1;int writes=0,frames=0,maintenanceNoops=0;
  for(long frame=firstFrame+1;frame<=lastFrame;frame++)
  {
   var rows=observed.Where(e=>L(e.GetProperty("runtime"),"LastFrame")==frame).ToArray();Need(rows.Length>0,"missing_source_frame");
   var source=rows[0].GetProperty("sourceHeartbeat");Need(source.ValueKind==JsonValueKind.Object&&S(source,"disposition")=="SourceReturned"&&L(source,"BoundaryPc")==0x5aaec4,"actual_source_return");
   Need(!B(source,"tailTruncated")&&rows.All(e=>e.GetProperty("sourceHeartbeat").GetRawText()==source.GetRawText()),"unambiguous_source_snapshot");
   long sourceRevision=L(source,"RootRevision");Need(sourceRevision>priorSourceRevision,"source_revision_order");priorSourceRevision=sourceRevision;
   long before=hp;var idle=source.GetProperty("idle");
   if(idle.ValueKind==JsonValueKind.Object)
   {
    Need(B(idle,"CanApply")&&!B(idle,"effectsTruncated")&&L(idle,"expectedHp")==hp&&L(idle,"expectedMaxHp")==max,"idle_exact_before");
    var effects=idle.GetProperty("attributeEffects").EnumerateArray().Where(e=>S(e,"slot")=="Hp").ToArray();
    Need(effects.Length<=2,"bounded_hp_effects");
    if(effects.Length>0)Need(idle.GetProperty("counterEffects").EnumerateArray().Any(e=>L(e,"PC")==0x5bcaf3&&L(e,"Before")>180&&L(e,"After")==0),"actual_idle_counter_reset");
    foreach(var effect in effects)
    {
     Need(B(idle,"Regenerated")&&L(effect,"Before")==hp,"source_hp_effect_chain");uint effectPc=checked((uint)L(effect,"PC"));
     Need(source.GetProperty("tail").EnumerateArray().Count(e=>L(e,"PC")==effectPc&&S(e,"Operation")=="idle.commit")==1,"actual_committed_effect_pc");
     if(effectPc==0x5bc94f)Need(S(effect,"mode")=="SaturatingAdd"&&L(effect,"Argument")==1&&L(effect,"After")==checked(hp+1),"exact_source_hp_add1");
     else if(effectPc==0x5bc9be)Need(S(effect,"mode")=="Assign"&&hp>max&&L(effect,"Argument")==max&&L(effect,"After")==max,"exact_source_hp_cap");
     else Need(false,"unknown_source_hp_pc");
     hp=L(effect,"After");writes++;
    }
   }
   var maintenance=source.GetProperty("maintenance");
   if(maintenance.ValueKind==JsonValueKind.Object)
   {
    Need(!B(maintenance,"effectsTruncated")&&!B(maintenance,"traceTruncated"),"complete_maintenance");
    Need(L(maintenance,"Frame")==frame,"maintenance_actual_frame");
    if(maintenance.TryGetProperty("effectsCount",out var ec))Need(ec.GetInt64()==maintenance.GetProperty("effects").GetArrayLength(),"maintenance_effect_count");
    if(maintenance.TryGetProperty("traceCount",out var tc))Need(tc.GetInt64()==maintenance.GetProperty("trace").GetArrayLength(),"maintenance_trace_count");
    maintenanceNoops+=VerifyCapturedMaintenanceHpSubblock(source,frame,hp,max);
    Need(L(maintenance,"finalHp")==hp&&L(maintenance,"finalMaxHp")==max,"maintenance_exact_hp");
   }
   Need(L(source,"hp")==hp&&L(source,"maxHp")==max,"source_snapshot_exact_hp");if(hp!=before)revision++;
   Need(rows.All(e=>L(e.GetProperty("canonical"),"Hp")==hp&&L(e.GetProperty("canonical"),"Revision")==revision),"canonical_source_conservation");frames++;
  }
  Need(L(end.GetProperty("canonical"),"Hp")==hp&&L(end.GetProperty("canonical"),"Revision")==revision,"terminal_exact_conservation");
  return new(receiptHp,hp,hp-receiptHp,firstFrame,lastFrame,frames,writes,maintenanceNoops);
 }

 // Subblock checker is deliberately not a complete-source proof. Pure regression
 // may inspect the already captured HP prefix of a truncated historical frame;
 // Verify above still rejects that exact frame before reaching this method.
 internal static int VerifyCapturedMaintenanceHpSubblock(JsonElement source,long frame,long hp,long max)
 {
  var m=source.GetProperty("maintenance");Need(m.ValueKind==JsonValueKind.Object&&L(m,"Frame")==frame,"maintenance_actual_frame");
  Need(!B(m,"effectsTruncated"),"maintenance_effects_complete");
  var effects=m.GetProperty("effects").EnumerateArray().Where(e=>S(e,"target")=="Attribute"&&L(e,"Index")==2).ToArray();
  uint[] expected=frame%180==0?[0x5b05c5u,0x5b1125u]:frame%9==0?[0x5b05c5u]:[];
  Need(effects.Length==expected.Length,"maintenance_hp_exact_cardinality");
  var mt=m.GetProperty("trace").EnumerateArray().ToArray();var tail=source.GetProperty("tail").EnumerateArray().ToArray();
  bool At(JsonElement e,uint pc,string op,long? index,long? value)=>L(e,"PC")==pc&&S(e,"Operation")==op&&
   (index.HasValue?e.GetProperty("Index").ValueKind==JsonValueKind.Number&&L(e,"Index")==index.Value:e.GetProperty("Index").ValueKind==JsonValueKind.Null)&&
   (value.HasValue?e.GetProperty("Value").ValueKind==JsonValueKind.Number&&L(e,"Value")==value.Value:e.GetProperty("Value").ValueKind==JsonValueKind.Null);
  int One(uint pc,string op,long? index,long? value,string reason)
  {var found=mt.Select((e,i)=>(e,i)).Where(v=>At(v.e,pc,op,index,value)).Select(v=>v.i).ToArray();Need(found.Length==1,reason);return found[0];}
  bool IsHpTrace(JsonElement e,string op)=>S(e,"Operation")==op&&e.GetProperty("Index").ValueKind==JsonValueKind.Number&&L(e,"Index")==2;
  Need(mt.Where(e=>IsHpTrace(e,"call.60abe0")).Select(e=>checked((uint)L(e,"PC"))).SequenceEqual(expected)&&
       mt.Where(e=>IsHpTrace(e,"writer60abe0.logical-store")).Select(e=>checked((uint)L(e,"PC"))).SequenceEqual(expected),"maintenance_hp_writer_trace_cardinality_order");
  var commits=tail.Select((e,i)=>(e,i)).Where(v=>S(v.e,"Operation")=="maintenance.commit"&&L(v.e,"Offset")==2).ToArray();
  Need(commits.Length==expected.Length&&commits.Select(v=>checked((uint)L(v.e,"PC"))).SequenceEqual(expected),"maintenance_hp_commit_cardinality_order");
  if(expected.Length>0)Need(!tail.Skip(commits[0].i+1).Any(e=>S(e,"Operation")=="idle.commit"),"actual_idle_before_maintenance_order");
  int priorStore=-1;
  for(int i=0;i<expected.Length;i++)
  {
   uint pc=expected[i];var e=effects[i];
   Need(L(e,"PC")==pc&&L(e,"Mode")==1&&L(e,"Operand")==0&&L(e,"Before")==hp&&L(e,"After")==hp,"maintenance_exact_zero_effect");
   int call=One(pc,"call.60abe0",2,0,"maintenance_exact_writer_call"),store=One(pc,"writer60abe0.logical-store",2,hp,"maintenance_exact_writer_store");
   Need(call>priorStore&&store==call+1,"maintenance_exact_writer_order");priorStore=store;
   // Source StoreAttr(HP) always reads all four zero attributes immediately
   // after the logical store. Unknown/missing/changed reads are not no-ops.
   int[] post=[0x188,0x189,0x117,0x118];Need(store+4<mt.Length,"maintenance_post_reads_present");
   for(int k=0;k<4;k++)Need(At(mt[store+1+k],0x60abe0,"read.attribute",post[k],0),"maintenance_exact_post_reads");
   Need(L(commits[i].e,"Value")==hp,"maintenance_exact_commit_value");
   if(pc==0x5b05c5)
   {
    int gate=One(0x5b0445,"call.frame.4d4a8a",null,frame,"maintenance_nine_actual_frame_gate");
    Need(frame%9==0&&call>=3&&gate<call-3&&At(mt[call-3],0x5b0479,"read.attribute",1,max)&&At(mt[call-2],0x5b0479,"read.attribute",0x8d,0)&&At(mt[call-1],0x5b0479,"read.attribute",0xb,0),"maintenance_nine_exact_zero_inputs");
    Need(mt.Count(t=>L(t,"PC")==0x5b0479&&S(t,"Operation")=="read.attribute")==3,"maintenance_nine_input_cardinality");
    long amount=max>200000?(max/10000)*0+0:(max*0)/10000+0;Need(amount==L(e,"Operand"),"maintenance_nine_source_arithmetic");
   }
   else
   {
    int gate=One(0x5b0fe1,"call.frame.4d4a8a",null,frame,"maintenance_180_actual_frame_gate");
    int scan=One(0x5e1db8,"call.child1240.empty-target-scan",null,null,"maintenance_180_empty_target_scan");
    Need(frame%180==0&&scan==gate+1&&scan+4<mt.Length,"maintenance_180_branch_order");
    int[] targets=[0x12b8,0x12bc,0x12c0];for(int k=0;k<3;k++)Need(At(mt[scan+1+k],0x5e1db8,"read.target",targets[k],0),"maintenance_180_empty_targets");
    // This proof is NPC-only. Original player branches remain outside its scope.
    Need(At(mt[scan+4],0x4b9eee,"read.flags138",null,0),"maintenance_180_npc_branch");
    Need(call==scan+7&&At(mt[call-2],0x5b1125,"read.attribute",0xc6,0)&&At(mt[call-1],0x5b1125,"read.attribute",0x62,0),"maintenance_180_exact_zero_inputs");
    Need(mt.Count(t=>At(t,0x5b1125,"read.attribute",0x62,0))==1,"maintenance_180_input_cardinality");
    // OneEighty passes A[0x62] directly to add-mode StoreAttr; the captured
    // value is exactly0, not a generic unchanged-HP justification.
    Need(L(mt[call-1],"Value")==L(e,"Operand"),"maintenance_180_source_arithmetic");
   }
  }
  Need(L(m,"finalHp")==hp&&L(m,"finalMaxHp")==max,"maintenance_exact_hp");return expected.Length;
 }
}
