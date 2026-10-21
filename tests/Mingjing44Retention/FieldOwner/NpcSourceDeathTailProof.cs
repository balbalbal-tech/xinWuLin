using System.Text.Json;
using System.Text.Json.Nodes;

// Test-only causal proof, not a production writer. The actual socket beforeWrite
// callback may follow source death. Commit/source causality and FIFO wire identity
// are independently bound; no synthetic canonical HP0 snapshot is introduced.
internal static class NpcSourceDeathTailProof
{
 internal sealed record DeathWire(long Ticks,uint Uid,int TypeId);
 internal sealed record Result(long ReceiptHp,long ObservedBeforeWriteHp,bool DirectCanonicalZeroObserved,bool PublicationBeforeSourceDeath,long DeadSourceHp,long FirstFrame,long LastFrame,int Frames,long DeathWriteFrame,long DeathNotificationCount);
 static long L(JsonElement e,string k)=>e.GetProperty(k).GetInt64();
 static string S(JsonElement e,string k)=>e.GetProperty(k).GetString()!;
 static bool B(JsonElement e,string k)=>e.GetProperty(k).GetBoolean();
 static void Need(bool ok,string k){if(!ok)throw new InvalidDataException("npc_death_tail_"+k);}
 static JsonElement Cast(JsonElement e)=>e.GetProperty("prefixes").EnumerateArray().Last();
 static bool Selected(JsonElement e,uint serial)=>e.TryGetProperty("canonical",out _)&&e.TryGetProperty("prefixes",out var p)&&p.ValueKind==JsonValueKind.Array&&p.GetArrayLength()>0&&L(p.EnumerateArray().Last(),"Serial")==serial;
 internal static Result Verify(IReadOnlyList<JsonElement> all,IReadOnlyList<DeathWire> wire,NpcPrimaryPublicationBinding.Result publication,uint serial,long sequence,uint uid,long creation,uint probabilitySeed,uint externalSeed,bool standardImplicitTarget=false)
 {
  publication.Demand(serial,sequence,uid,creation,0);
  var selected=all.Where(e=>Selected(e,serial)).ToArray();
  var pubs=selected.Where(e=>S(e,"phase")=="before_actual_outbound_op176"&&L(e,"ticks")==publication.PublicationTicks).ToArray();var ends=selected.Where(e=>S(e,"phase")=="at_original_strict_dead_HP_assert").ToArray();
  Need(pubs.Length==1&&ends.Length==1,"unique_actual_endpoints");var pub=pubs[0];var end=ends[0];long to=L(end,"ticks");
  var impact=Cast(pub).GetProperty("root");long first=L(impact,"Frame"),beforeHp=L(impact,"HpBefore"),damage=L(impact,"Damage"),targetRevision=L(impact,"TargetRevision"),draws=L(impact,"DrawCount");
  Need(beforeHp>0&&beforeHp==damage&&L(impact,"HpAfter")==0&&draws==3&&L(impact,"SeedAfter")==probabilitySeed,"positive_exact_lethal_receipt");
  var committed=selected.Where(e=>L(e,"ticks")<=to&&Cast(e).GetProperty("root").ValueKind==JsonValueKind.Object).ToArray();Need(committed.Length>0,"actual_commit_observed");var initial=committed[0];
  var anchors=selected.Where(e=>L(e,"ticks")<L(initial,"ticks")&&Cast(e).GetProperty("root").ValueKind==JsonValueKind.Null).ToArray();Need(anchors.Length>0,"actual_precommit_anchor");var anchor=anchors[^1];
  var c0=anchor.GetProperty("canonical");var r0=anchor.GetProperty("runtime");var rng0=anchor.GetProperty("probabilityAndExternal");
  long from=L(anchor,"ticks"),root=L(r0,"rootRef"),refid=L(c0,"creationRef"),max=L(c0,"MaxHp"),last=L(end.GetProperty("runtime"),"LastFrame"),deaths=L(r0,"DeathNotifications");string position=c0.GetProperty("Position").GetRawText();
  Need(L(r0,"LastFrame")==first&&L(c0,"Hp")==beforeHp&&L(c0,"Revision")==targetRevision&&!B(c0,"IsDead")&&B(c0,"Live")&&!B(r0,"IsDead")&&r0.GetProperty("Action").GetInt32()==0,"exact_precommit_frame_hp_revision_alive_anchor");
  Need(L(rng0,"ProbabilitySeed")==L(impact,"SeedBefore")&&L(rng0,"ExternalSeed")==externalSeed,"exact_precommit_two_rng_anchor");
  Need(from<L(initial,"ticks")&&L(initial,"ticks")<=publication.PublicationTicks&&publication.PublicationTicks<=publication.WireTicks&&publication.WireTicks<=to&&last>first&&last-first<=180,"actual_commit_wire_terminal_order");
  Need(L(initial.GetProperty("runtime"),"LastFrame") is var initialFrame&&(initialFrame==first||initialFrame==first+1),"bounded_first_commit_observation");
  Need(wire.Count(n=>n.Uid==uid&&n.TypeId==10&&n.Ticks>=publication.WireTicks&&n.Ticks<=to)==1&&wire.Count(n=>n.Uid==uid&&n.TypeId==10&&n.Ticks>=from&&n.Ticks<publication.WireTicks)==0,"exact_actual171_after_primary176");
  var rows=selected.Where(e=>L(e,"ticks")>=from&&L(e,"ticks")<=to).ToArray();long prevTicks=from,prevFrame=first;bool sawCommitted=false;
  foreach(var row in rows)
  {
   var c=row.GetProperty("canonical");var h=row.GetProperty("held");var rt=row.GetProperty("runtime");var rng=row.GetProperty("probabilityAndExternal");var cast=Cast(row);var trace=cast.GetProperty("root");
   Need(L(row,"ticks")>=prevTicks&&L(rt,"LastFrame")>=prevFrame,"ordered_observation");prevTicks=L(row,"ticks");prevFrame=L(rt,"LastFrame");
   Need(L(row,"targetUid")==uid&&L(row,"generation")==creation&&L(c.GetProperty("Guid"),"Uid")==uid&&L(c,"creationRef")==refid&&L(rt,"rootRef")==root,"same_creation_root");
   Need(B(c,"Live")&&B(h,"Live")&&B(h,"sameAsCanonical")&&L(h,"creationRef")==refid&&L(h,"Hp")==L(c,"Hp")&&L(h,"Revision")==L(c,"Revision")&&B(h,"IsDead")==B(c,"IsDead"),"held_canonical_agreement");
   Need(L(c,"MaxHp")==max&&c.GetProperty("Position").GetRawText()==position,"same_bounded_target");
   Need(L(cast,"Sequence")==sequence&&L(cast,"Serial")==serial&&L(cast,"SourceSkillId")==2367&&(standardImplicitTarget?uid==28732&&cast.GetProperty("TargetUid").ValueKind==JsonValueKind.Null:cast.GetProperty("TargetUid").ValueKind==JsonValueKind.Number&&L(cast,"TargetUid")==uid)&&L(cast,"TargetCreation")==creation,"exact_actual_receipt_identity");
   bool isCommitted=trace.ValueKind==JsonValueKind.Object;
   if(isCommitted){Need(trace.GetRawText()==impact.GetRawText(),"one_immutable_committed_impact");sawCommitted=true;}
   else Need(!sawCommitted&&L(rt,"LastFrame")==first&&L(c,"Hp")==beforeHp&&L(c,"Revision")==targetRevision&&!B(c,"IsDead"),"precommit_only_same_original_frame");
   Need(L(rng,"InitialProbabilitySeed")==L(rng0,"InitialProbabilitySeed")&&L(rng,"InitialExternalSeed")==L(rng0,"InitialExternalSeed")&&L(rng,"ProbabilitySeed")== (isCommitted?probabilitySeed:L(impact,"SeedBefore"))&&L(rng,"DrawCount")==L(rng0,"DrawCount")+(isCommitted?draws:0)&&L(rng,"ExternalSeed")==externalSeed&&L(rng,"ExternalDrawCount")==L(rng0,"ExternalDrawCount"),"unique_receipt_two_rng_progression");
   if(isCommitted&&L(rt,"LastFrame")==first)Need(L(c,"Hp")==0&&L(c,"Revision")==targetRevision+1&&!B(c,"IsDead")&&!B(rt,"IsDead")&&L(rt,"DeathNotifications")==deaths,"direct_commit_zero_if_observed");
  }
  long deathFrame=-1,priorSourceRevision=-1;int frames=0;
  for(long f=first+1;f<=last;f++)
  {
   var frame=rows.Where(e=>L(e.GetProperty("runtime"),"LastFrame")==f).ToArray();Need(frame.Length>0,"missing_source_frame");var s=frame[0].GetProperty("sourceHeartbeat");
   Need(S(s,"disposition")=="SourceReturned"&&L(s,"BoundaryPc")==0x5aaec4&&!B(s,"tailTruncated")&&!B(s,"prefixTruncated")&&frame.All(e=>e.GetProperty("sourceHeartbeat").GetRawText()==s.GetRawText()),"exact_source_return");
   Need(L(s,"RootRevision")>priorSourceRevision,"source_revision_order");priorSourceRevision=L(s,"RootRevision");
   var p=s.GetProperty("prefixTrace").EnumerateArray().ToArray();var writes=p.Where(e=>S(e,"Operation").StartsWith("Write",StringComparison.Ordinal)&&e.GetProperty("Offset").ValueKind==JsonValueKind.Number&&L(e,"Offset")==0x1c8).ToArray();
   if(f==first+1)
   {
    Need(p.Count(e=>L(e,"PC")==0x5aa980&&S(e,"Operation")=="Read"&&L(e,"Offset")==0x1c8&&L(e,"Bits")==0)==1,"actual_source_hp0_read_after_lethal_commit");
    Need(writes.Length==1&&L(writes[0],"PC")==0x5b85c8&&S(writes[0],"Operation")=="Write.HP1.dead-remains-set"&&L(writes[0],"Offset")==0x1c8&&L(writes[0],"Bits")==1,"one_exact_death_hp_writer");
    int read=Array.FindIndex(p,e=>L(e,"PC")==0x5aa980&&S(e,"Operation")=="Read"&&L(e,"Offset")==0x1c8);
    int install=Array.FindIndex(p,e=>L(e,"PC")==0x5b6ee6&&S(e,"Operation")=="Install.action5"&&L(e,"Bits")==5);
    int hp=Array.FindIndex(p,e=>L(e,"PC")==0x5b85c8&&S(e,"Operation")=="Write.HP1.dead-remains-set");
    int notify=Array.FindIndex(p,e=>L(e,"PC")==0x5afb01&&S(e,"Operation")=="PC26.command8.success-notification"&&L(e,"Bits")==8);
    Need(read>=0&&read<install&&install<hp&&hp<notify,"source_read0_action5_hp1_notification_order");deathFrame=f;
   }
   else Need(writes.Length==0,"unexpected_later_hp_writer");
   Need(L(s,"flags138")==2&&(L(s,"flags1448")&0x80)==0x80&&L(s,"hp")==1&&L(s,"maxHp")==max,"dead_flag_not_revived");
   Need(s.GetProperty("idle").ValueKind==JsonValueKind.Null&&s.GetProperty("maintenance").ValueKind==JsonValueKind.Null&&s.GetProperty("tail").EnumerateArray().Any(e=>L(e,"PC")==0x5aaada&&S(e,"Operation")=="source.flag80.skip-maintenance"),"actual_dead_skip_maintenance");
   Need(frame.All(e=>B(e.GetProperty("canonical"),"IsDead")&&L(e.GetProperty("canonical"),"Hp")==1&&L(e.GetProperty("canonical"),"Revision")==targetRevision+2&&B(e.GetProperty("runtime"),"IsDead")&&L(e.GetProperty("runtime"),"DeathNotifications")==deaths+1&&L(e.GetProperty("runtime"),"Action") is 5 or 6),"exact_dead_source_conservation");frames++;
  }
  Need(deathFrame==first+1,"actual_death_not_observed");
  bool zero=rows.Any(e=>Cast(e).GetProperty("root").ValueKind==JsonValueKind.Object&&L(e.GetProperty("runtime"),"LastFrame")==first&&L(e.GetProperty("canonical"),"Hp")==0);
  return new(0,L(pub.GetProperty("canonical"),"Hp"),zero,L(pub.GetProperty("runtime"),"LastFrame")==first,1,first,last,frames,deathFrame,deaths+1);
 }
 internal static int VerifyNegativeCopies(IReadOnlyList<JsonElement> all,IReadOnlyList<DeathWire> wire,NpcPrimaryPublicationBinding.Result publication,uint serial,long seq,uint uid,long creation,uint probability,uint external,bool standardImplicitTarget=false)
 {
  var original=new JsonArray(all.Select(e=>JsonNode.Parse(e.GetRawText())).ToArray());int count=0;
  void Bad(string label,Action<JsonArray> mutate,bool remove171=false)
  {
   var copy=original.DeepClone().AsArray();mutate(copy);bool rejected=false;
   try{Verify(copy.Select(n=>JsonSerializer.SerializeToElement(n)).ToArray(),remove171?Array.Empty<DeathWire>():wire,publication,serial,seq,uid,creation,probability,external,standardImplicitTarget);}catch(InvalidDataException){rejected=true;}
   if(!rejected)throw new InvalidDataException("accepted_death_copy_"+label);count++;Console.WriteLine("PASS DEATH_PROOF_REJECT "+label);
  }
  IEnumerable<JsonObject> Traces(JsonArray a)=>a.OfType<JsonObject>().Where(n=>n["sourceHeartbeat"]?["prefixTrace"] is JsonArray).SelectMany(n=>n["sourceHeartbeat"]!["prefixTrace"]!.AsArray().OfType<JsonObject>()).Where(e=>e["Operation"]!.GetValue<string>()=="Write.HP1.dead-remains-set");
  Bad("wrong_pc",a=>{foreach(var e in Traces(a))e["PC"]=0x5b85c9;});
  Bad("wrong_bits",a=>{foreach(var e in Traces(a))e["Bits"]=2;});
  Bad("extra_hp_write",a=>{foreach(var n in a.OfType<JsonObject>()){if(n["sourceHeartbeat"]?["prefixTrace"] is not JsonArray p)continue;var e=p.OfType<JsonObject>().FirstOrDefault(e=>e["Operation"]!.GetValue<string>()=="Write.HP1.dead-remains-set");if(e is not null){var x=e.DeepClone().AsObject();x["PC"]=0x5b85c9;x["Operation"]="Write.HP2.unknown";p.Add(x);}}});
  Bad("wrong_creation",a=>{foreach(var n in a.OfType<JsonObject>().Where(n=>n["canonical"] is not null))n["generation"]=creation+1;});
  Bad("missing171",_=>{},true);return count;
 }
}
