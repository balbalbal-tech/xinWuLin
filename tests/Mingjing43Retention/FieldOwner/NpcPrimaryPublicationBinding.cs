using System.Text.Json;
using Jianxia2.MobileWorldProtocol;

// Read-only test evidence binding. The real Host hook carries opcode only, NOT
// payload or peer. Exact single-peer FIFO/capture correspondence is therefore a
// precondition, not an assumption that op176 itself means our primary damage.
internal static class NpcPrimaryPublicationBinding
{
 internal sealed record Wire(bool Upload,long Ticks,ushort Opcode,byte[] Payload);
 internal sealed record Identity(uint Serial,long Sequence,uint HeroUid,uint TargetUid,long TargetCreation,uint DisplaySkillId,long Damage,long FinalHp);
 internal sealed record Result(Identity Accepted,long PublicationTicks,long WireTicks,int CallbackCount,int NonPrimaryBasicHurts,bool FreshSingleOwnerScopeVerified)
 {
  internal void Demand(uint serial,long sequence,uint uid,long creation,long hp)
  {Need(Accepted.Serial==serial&&Accepted.Sequence==sequence&&Accepted.TargetUid==uid&&Accepted.TargetCreation==creation&&Accepted.FinalHp==hp,"proof_identity");}
 }
 static long L(JsonElement e,string k)=>e.GetProperty(k).GetInt64();
 static string S(JsonElement e,string k)=>e.GetProperty(k).GetString()!;
 static void Need(bool ok,string why){if(!ok)throw new InvalidDataException("npc_primary_binding_"+why);}
 internal static Result BindLiveSingleOwner(IReadOnlyList<JsonElement> rows,IReadOnlyList<Wire> wire,Identity id,int lost,int errorCount)=>Bind(rows,wire,id,lost,errorCount,true);
 // Old798 did not capture peer-count metadata. This component-only entry cannot
 // prove the fresh single-owner domain; callers must not relabel its result live.
 internal static Result BindArchived798Component(IReadOnlyList<JsonElement> rows,IReadOnlyList<Wire> wire,Identity id,int lost,int errorCount)=>Bind(rows,wire,id,lost,errorCount,false);
 static Result Bind(IReadOnlyList<JsonElement> all,IReadOnlyList<Wire> allWire,Identity id,int lost,int errorCount,bool live)
 {
  Need(lost==0&&errorCount==0,"complete_capture");
  Need(id.Serial>0&&id.Sequence>0&&id.HeroUid>0&&id.TargetUid is 28732 or 28733&&id.TargetCreation>0&&id.DisplaySkillId==11049&&id.Damage>=0&&id.FinalHp>=0,"sealed2367_domain");
  var begin=all.Where(e=>S(e,"phase")=="before_actual187_11049").ToArray();
  var ends=all.Where(e=>S(e,"phase")== (id.FinalHp==0?"at_original_strict_dead_HP_assert":"at_original_strict_HP_assert")).ToArray();
  Need(begin.Length==1&&ends.Length==1,"unique_interval");long from=L(begin[0],"ticks"),to=L(ends[0],"ticks");Need(to>from,"interval_order");
  var rows=all.Where(e=>L(e,"ticks")>=from&&L(e,"ticks")<=to).ToArray();
  Need(rows.Zip(rows.Skip(1)).All(p=>L(p.Second,"ticks")>=L(p.First,"ticks")),"sample_order");
  if(live)
  {
   Need(rows.All(r=>r.TryGetProperty("connectionDomain",out var d)&&d.ValueKind==JsonValueKind.Object),"live_peer_scope_not_captured");
   var first=rows[0].GetProperty("connectionDomain");
   Need(L(first,"peerCount")==1&&L(first,"selectedOwnerCount")==1&&L(first,"character")==id.HeroUid&&L(first,"peerId")>0&&L(first,"selectionEpoch")>0&&L(first,"worldRef")>0&&L(first,"clientScopeEpoch")>0&&L(first,"clientScopeRef")>0,"one_live_owner_scope");
   foreach(var row in rows)Need(row.GetProperty("connectionDomain").GetRawText()==first.GetRawText(),"unchanged_single_owner_scope");
  }
  var wire=allWire.Where(w=>w.Ticks>=from&&w.Ticks<=to).ToArray();
  Need(wire.Length>0&&wire.Zip(wire.Skip(1)).All(p=>p.Second.Ticks>=p.First.Ticks),"wire_order");
  var requests=wire.Where(w=>w.Upload&&w.Opcode==187).ToArray();var accepts=wire.Where(w=>!w.Upload&&w.Opcode==188).ToArray();
  var stages=wire.Where(w=>!w.Upload&&w.Opcode==195).ToArray();var stops=wire.Where(w=>!w.Upload&&w.Opcode==197).ToArray();
  Need(requests.Length==1&&accepts.Length==1&&stages.Length==1&&stops.Length==1,"unique_actual187_188_195_197");
  var req=MobileWorldCodec.DecodeSpellCastRequest(new(187,requests[0].Payload));var accepted=MobileWorldCodec.DecodeSpellCastResponse(new(188,accepts[0].Payload));
  var stage=MobileWorldCodec.DecodeSpellStage(new(195,stages[0].Payload));var stop=MobileWorldCodec.DecodeSpellStop(new(197,stops[0].Payload));
  var hero=ObjGuid.Create(id.HeroUid,11);var target=ObjGuid.Create(id.TargetUid,10);
  Need(req.SpellSerial==id.Serial&&req.SpellId==id.DisplaySkillId&&req.Target==target&&accepted.Error==0&&accepted.SpellSerial==id.Serial&&accepted.InstanceId>0,"actual_request_accept_identity");
  Need(stage.Caster==hero&&stage.Target==target&&stage.SpellId==id.DisplaySkillId&&stage.SpellSerial==id.Serial&&stage.InstanceId==accepted.InstanceId&&stop.Caster==hero&&stop.Target==target&&stop.SpellId==id.DisplaySkillId&&stop.SpellSerial==id.Serial&&stop.InstanceId==accepted.InstanceId&&!stop.IsCanceled,"actual195_197_serial_instance");
  Need(requests[0].Ticks<=accepts[0].Ticks&&accepts[0].Ticks<=stages[0].Ticks&&stages[0].Ticks<=stops[0].Ticks,"actual_stage_order");
  var callbacks=rows.Where(e=>S(e,"phase")=="before_actual_outbound_op176").ToArray();var hurts=wire.Where(w=>!w.Upload&&w.Opcode==176).ToArray();
  Need(callbacks.Length==hurts.Length&&hurts.Length>0,"all176_callback_wire_bijection");
  int primary=-1,basics=0;
  for(int i=0;i<hurts.Length;i++)
  {
   Need(L(callbacks[i],"ticks")<=hurts[i].Ticks,"callback_before_actual_wire");
   var hurt=MobileWorldCodec.DecodeUnitHurt(new(176,hurts[i].Payload));
   if(hurt.Attacker==hero&&hurt.Target==target&&hurt.SpellId==id.DisplaySkillId)
   {
    Need(primary<0&&hurt.Damage==id.Damage&&hurt.FinalHp==id.FinalHp&&stages[0].Ticks<=hurts[i].Ticks&&hurts[i].Ticks<=stops[0].Ticks,"unique_actual_primary_values");primary=i;
   }
   else
   {
    Need(hurt.Attacker==target&&hurt.Target==hero&&hurt.SpellId==0&&hurt.Damage>=0&&hurt.FinalHp>=0,"only_selected_npc_to_same_hero_basic_extra176");basics++;
   }
  }
  Need(primary>=0,"actual_primary_missing");var pub=callbacks[primary];
  var prefixes=pub.GetProperty("prefixes");Need(prefixes.ValueKind==JsonValueKind.Array&&prefixes.GetArrayLength()>0,"committed_prefix_exists");var cast=prefixes.EnumerateArray().Last();
  Need(L(cast,"Serial")==id.Serial&&L(cast,"Sequence")==id.Sequence&&L(cast,"SourceSkillId")==2367&&L(cast,"TargetCreation")==id.TargetCreation&&L(pub,"targetUid")==id.TargetUid&&L(pub,"generation")==id.TargetCreation,"callback_same_actual_receipt_creation");
  var impact=cast.GetProperty("root");Need(impact.ValueKind==JsonValueKind.Object,"primary_must_have_committed_impact");
  Need(L(impact,"Damage")==id.Damage&&L(impact,"HpAfter")==id.FinalHp&&L(impact,"HpBefore")-L(impact,"HpAfter")==id.Damage,"committed_primary_values");
  return new(id,L(pub,"ticks"),hurts[primary].Ticks,hurts.Length,basics,live);
 }
}
