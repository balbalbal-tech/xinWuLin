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
 internal static Result Verify(IReadOnlyList<JsonElement> all,NpcPrimaryPublicationBinding.Result publication,uint serial,long sequence,uint uid,long creation,long receiptHp,uint probabilitySeed,uint externalSeed,bool standardImplicitTarget=false)
 {
  publication.Demand(serial,sequence,uid,creation,receiptHp);
  var selected=all.Where(e=>IsSerial(e,serial)).ToArray();
  var pubs=selected.Where(e=>S(e,"phase")=="before_actual_outbound_op176"&&L(e,"ticks")==publication.PublicationTicks).ToArray();Need(pubs.Length==1,"one_actual_publication");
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
   Need(L(cast,"Sequence")==sequence&&L(cast,"Serial")==serial&&(standardImplicitTarget?uid==28732&&cast.GetProperty("TargetUid").ValueKind==JsonValueKind.Null:cast.GetProperty("TargetUid").ValueKind==JsonValueKind.Number&&L(cast,"TargetUid")==uid)&&L(cast,"TargetCreation")==creation&&L(cast.GetProperty("root"),"HpAfter")==receiptHp,"exact_receipt_prefix");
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
    var maintenanceHpEffects=maintenance.GetProperty("effects").EnumerateArray().Where(e=>S(e,"target")=="Attribute"&&L(e,"Index")==2).ToArray();
    Need(maintenanceHpEffects.Length<=1,"one_maintenance_nine_hp_writer");
    foreach(var effect in maintenanceHpEffects)
    {
     // FiniteMaintenance.Nine source0x5b05c5 always writes the calculated amount,
     // including a real add-zero logical write. This is not a general no-op gate.
     Need(frame%9==0&&L(effect,"PC")==0x5b05c5&&L(effect,"Mode")==1&&L(effect,"Operand")==0&&L(effect,"Before")==hp&&L(effect,"After")==hp,"exact_maintenance_nine_add_zero");
     var mt=maintenance.GetProperty("trace").EnumerateArray().ToArray();
     bool One(uint pc,string op,long index,long value)=>mt.Count(e=>L(e,"PC")==pc&&S(e,"Operation")==op&&e.GetProperty("Index").ValueKind==JsonValueKind.Number&&L(e,"Index")==index&&e.GetProperty("Value").ValueKind==JsonValueKind.Number&&L(e,"Value")==value)==1;
     Need(One(0x5b0479,"read.attribute",1,max)&&One(0x5b0479,"read.attribute",0x8d,0)&&One(0x5b0479,"read.attribute",0xb,0),"maintenance_source_zero_inputs");
     Need(One(0x5b05c5,"call.60abe0",2,0)&&One(0x5b05c5,"writer60abe0.logical-store",2,hp),"maintenance_exact_writer_trace");
     int callIndex=Array.FindIndex(mt,e=>L(e,"PC")==0x5b05c5&&S(e,"Operation")=="call.60abe0");
     int storeIndex=Array.FindIndex(mt,e=>L(e,"PC")==0x5b05c5&&S(e,"Operation")=="writer60abe0.logical-store");
     Need(callIndex<storeIndex&&mt.Take(callIndex).Count(e=>L(e,"PC")==0x5b0479&&S(e,"Operation")=="read.attribute")==3,"maintenance_exact_trace_order");
     var actualTail=source.GetProperty("tail").EnumerateArray().ToArray();
     int commitIndex=Array.FindIndex(actualTail,e=>L(e,"PC")==0x5b05c5&&S(e,"Operation")=="maintenance.commit");
     Need(!actualTail.Skip(commitIndex+1).Any(e=>S(e,"Operation")=="idle.commit"),"actual_idle_before_maintenance_order");
     Need(source.GetProperty("tail").EnumerateArray().Count(e=>L(e,"PC")==0x5b05c5&&S(e,"Operation")=="maintenance.commit"&&L(e,"Offset")==2&&L(e,"Value")==hp)==1,"maintenance_exact_commit");
     maintenanceNoops++;
    }
    Need(L(maintenance,"finalHp")==hp&&L(maintenance,"finalMaxHp")==max,"maintenance_exact_hp");
   }
   Need(L(source,"hp")==hp&&L(source,"maxHp")==max,"source_snapshot_exact_hp");if(hp!=before)revision++;
   Need(rows.All(e=>L(e.GetProperty("canonical"),"Hp")==hp&&L(e.GetProperty("canonical"),"Revision")==revision),"canonical_source_conservation");frames++;
  }
  Need(L(end.GetProperty("canonical"),"Hp")==hp&&L(end.GetProperty("canonical"),"Revision")==revision,"terminal_exact_conservation");
  return new(receiptHp,hp,hp-receiptHp,firstFrame,lastFrame,frames,writes,maintenanceNoops);
 }
}
