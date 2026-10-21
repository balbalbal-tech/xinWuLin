using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.MobileWorldProtocol;
internal static class NpcPrimaryPublicationFixture
{
 internal static void Run(string path)
 {
  var input=JsonNode.Parse(File.ReadAllText(path))!.AsObject();var original=input["rows"]!.AsArray();var expected=input["expected"]!;string caseName=input["caseName"]!.GetValue<string>();bool capturedPeer=input["actualPeerDomainCaptured"]!.GetValue<bool>();
  long from=original.OfType<JsonObject>().Single(n=>n["phase"]!.GetValue<string>()=="before_actual187_11049")["ticks"]!.GetValue<long>();
  long to=original.OfType<JsonObject>().Single(n=>n["phase"]!.GetValue<string>()=="at_original_strict_dead_HP_assert")["ticks"]!.GetValue<long>();
  var wire=input["wire"]!.AsArray().Select(n=>new NpcPrimaryPublicationBinding.Wire(n!["Upload"]!.GetValue<bool>(),n["Timestamp"]!.GetValue<long>(),n["Opcode"]!.GetValue<ushort>(),Convert.FromBase64String(n["payloadBase64"]!.GetValue<string>()))).Where(w=>w.Ticks>=from&&w.Ticks<=to).ToList();
  var id=new NpcPrimaryPublicationBinding.Identity(4,2,1,28732,2,11049,69,0);int checks=0;
  JsonElement[] Elements(JsonArray a)=>a.Select(n=>JsonSerializer.SerializeToElement(n)).ToArray();
  NpcPrimaryPublicationBinding.Result Bind(JsonArray a,IReadOnlyList<NpcPrimaryPublicationBinding.Wire> w,int lost=0)=>NpcPrimaryPublicationBinding.BindArchived798Component(Elements(a),w,id,lost,0);
  var binding=Bind(original,wire);
  if(binding.FreshSingleOwnerScopeVerified||binding.PublicationTicks!=expected["publicationTicks"]!.GetValue<long>()||binding.CallbackCount!=2||binding.NonPrimaryBasicHurts!=1)throw new InvalidDataException("captured798_actual_primary_binding");checks++;
  Console.WriteLine("PASS archived "+caseName+" actual full176 FIFO identity; no fresh TCP inference from replay");
  var terminal=original.OfType<JsonObject>().Single(n=>n["phase"]!.GetValue<string>()=="at_original_strict_dead_HP_assert");var rng=terminal["probabilityAndExternal"]!;
  uint probability=rng["ProbabilitySeed"]!.GetValue<uint>(),external=rng["ExternalSeed"]!.GetValue<uint>();
  var deathWire=wire.Where(w=>!w.Upload&&w.Opcode==171).Select(w=>{var g=new PacketReader(w.Payload).Guid();return new NpcSourceDeathTailProof.DeathWire(w.Ticks,g.Uid,g.TypeId);}).ToArray();
  var proof=NpcSourceDeathTailProof.Verify(Elements(original),deathWire,binding,id.Serial,id.Sequence,id.TargetUid,id.TargetCreation,probability,external,true);
  if(proof.ReceiptHp!=0||proof.ObservedBeforeWriteHp!=expected["observedBeforeWriteHp"]!.GetValue<long>()||proof.DirectCanonicalZeroObserved!=expected["directZeroObserved"]!.GetValue<bool>()||proof.DeadSourceHp!=1||proof.DeathWriteFrame!=expected["deathFrame"]!.GetValue<long>()||proof.FirstFrame!=expected["firstFrame"]!.GetValue<long>()||proof.LastFrame!=expected["lastFrame"]!.GetValue<long>()||proof.Frames!=proof.LastFrame-proof.FirstFrame||proof.DeathNotificationCount!=1)throw new InvalidDataException("captured798_complete_source_death_values");checks++;
  Console.WriteLine("ACTUAL_CAPTURED_DEATH_COMPONENT "+JsonSerializer.Serialize(proof));
  checks+=NpcSourceDeathTailProof.VerifyNegativeCopies(Elements(original),deathWire,binding,id.Serial,id.Sequence,id.TargetUid,id.TargetCreation,probability,external,true);
  void Bad(string label,Action<JsonArray,List<NpcPrimaryPublicationBinding.Wire>> change,bool live=false,int lost=0)
  {
   var a=original.DeepClone().AsArray();var w=wire.ToList();change(a,w);bool denied=false;
   try{if(live)NpcPrimaryPublicationBinding.BindLiveSingleOwner(Elements(a),w,id,lost,0);else Bind(a,w,lost);}catch(InvalidDataException){denied=true;}
   if(!denied)throw new InvalidDataException("accepted_endpoint_mutation_"+label);checks++;Console.WriteLine("PASS ENDPOINT_REJECT "+label);
  }
  int Primary(List<NpcPrimaryPublicationBinding.Wire> w)=>w.FindIndex(f=>!f.Upload&&f.Opcode==176&&MobileWorldCodec.DecodeUnitHurt(new(176,f.Payload)).SpellId==11049);
  int Basic(List<NpcPrimaryPublicationBinding.Wire> w)=>w.FindIndex(f=>!f.Upload&&f.Opcode==176&&MobileWorldCodec.DecodeUnitHurt(new(176,f.Payload)).SpellId==0);
  void ChangeHurt(List<NpcPrimaryPublicationBinding.Wire> w,int i,Func<MobileUnitHurt,MobileUnitHurt> f)=>w[i]=w[i] with{Payload=MobileWorldCodec.EncodeUnitHurt(f(MobileWorldCodec.DecodeUnitHurt(new(176,w[i].Payload)))).Payload};
  JsonObject ActualPub(JsonArray a)=>a.OfType<JsonObject>().Single(n=>n["phase"]!.GetValue<string>()=="before_actual_outbound_op176"&&n["ticks"]!.GetValue<long>()==binding.PublicationTicks);
  Bad("wire176_reordered",(_,w)=>{int a=Primary(w),b=Basic(w);(w[a],w[b])=(w[b],w[a]);});
  Bad("wire176_missing",(_,w)=>w.RemoveAt(Basic(w)));
  Bad("wire176_extra",(_,w)=>{int i=Primary(w);w.Insert(i,w[i]);});
  Bad("callback176_missing",(a,_)=>a.Remove(ActualPub(a)));
  Bad("callback176_extra",(a,_)=>{var n=ActualPub(a);a.Insert(a.IndexOf(n),n.DeepClone());});
  Bad("primary_wrong_actor",(_,w)=>ChangeHurt(w,Primary(w),h=>h with{Attacker=ObjGuid.Create(2,11)}));
  Bad("primary_wrong_target",(_,w)=>ChangeHurt(w,Primary(w),h=>h with{Target=ObjGuid.Create(28733,10)}));
  Bad("primary_wrong_spell",(_,w)=>ChangeHurt(w,Primary(w),h=>h with{SpellId=11048}));
  Bad("primary_wrong_damage",(_,w)=>ChangeHurt(w,Primary(w),h=>h with{Damage=h.Damage+1}));
  Bad("stage195_wrong_serial",(_,w)=>{int i=w.FindIndex(f=>!f.Upload&&f.Opcode==195);var stage=MobileWorldCodec.DecodeSpellStage(new(195,w[i].Payload));w[i]=w[i] with{Payload=MobileWorldCodec.EncodeSpellStage(195,stage with{SpellSerial=stage.SpellSerial+1}).Payload};});
  Bad("stage195_wrong_instance",(_,w)=>{int i=w.FindIndex(f=>!f.Upload&&f.Opcode==195);var stage=MobileWorldCodec.DecodeSpellStage(new(195,w[i].Payload));w[i]=w[i] with{Payload=MobileWorldCodec.EncodeSpellStage(195,stage with{InstanceId=stage.InstanceId+1}).Payload};});
  Bad("stop197_wrong_serial",(_,w)=>{int i=w.FindIndex(f=>!f.Upload&&f.Opcode==197);var stop=MobileWorldCodec.DecodeSpellStop(new(197,w[i].Payload));w[i]=w[i] with{Payload=MobileWorldCodec.EncodeSpellStop(stop with{SpellSerial=stop.SpellSerial+1}).Payload};});
  Bad("primary_uncommitted_root",(a,_)=>ActualPub(a)["prefixes"]!.AsArray().Last()!["root"]=null);
  Bad("primary_wrong_creation",(a,_)=>ActualPub(a)["generation"]=3);
  Bad("unknown_nonprimary176",(_,w)=>ChangeHurt(w,Basic(w),h=>h with{SpellId=11049}));
  Bad("lost_capture",(_,_)=>{},lost:1);
  if(!capturedPeer)Bad("archive_cannot_prove_live_peer_scope",(_,_)=>{},live:true);
  else{var captured=NpcPrimaryPublicationBinding.BindLiveSingleOwner(Elements(original),wire,id,0,0);if(!captured.FreshSingleOwnerScopeVerified)throw new InvalidDataException("late_archive_captured_peer_metadata");checks++;Console.WriteLine("PASS late archive actual single-peer metadata, component replay NOT a new session");}
  void CausalBad(string label,Action<JsonArray> change,bool early171=false)
  {
   var a=original.DeepClone().AsArray();change(a);bool denied=false;
   try{var b=Bind(a,wire);var dw=early171?deathWire.Select(w=>w with{Ticks=b.WireTicks-1}).ToArray():deathWire;NpcSourceDeathTailProof.Verify(Elements(a),dw,b,id.Serial,id.Sequence,id.TargetUid,id.TargetCreation,probability,external,true);}catch(InvalidDataException e){denied=true;Console.WriteLine("REJECT_REASON "+label+" "+e.Message);}
   if(!denied)throw new InvalidDataException("accepted_causal_mutation_"+label);checks++;Console.WriteLine("PASS CAUSAL_REJECT "+label);
  }
  IEnumerable<JsonObject> Current(JsonArray a)=>a.OfType<JsonObject>().Where(n=>n["prefixes"] is JsonArray p&&p.Count>0&&p.Last()!["Serial"]!.GetValue<uint>()==id.Serial);
  JsonObject Anchor(JsonArray a){var c=Current(a).ToArray();long firstCommit=c.First(n=>n["prefixes"]!.AsArray().Last()!["root"] is JsonObject)["ticks"]!.GetValue<long>();return c.Last(n=>n["ticks"]!.GetValue<long>()<firstCommit&&n["prefixes"]!.AsArray().Last()!["root"] is null);}
  IEnumerable<JsonObject> Committed(JsonArray a)=>Current(a).Where(n=>n["prefixes"]!.AsArray().Last()!["root"] is JsonObject);
  CausalBad("anchor_hp",a=>Anchor(a)["canonical"]!["Hp"]=70);
  CausalBad("anchor_revision",a=>Anchor(a)["canonical"]!["Revision"]=3);
  CausalBad("anchor_frame",a=>Anchor(a)["runtime"]!["LastFrame"]=expected["firstFrame"]!.GetValue<long>()-1);
  CausalBad("receipt_frame",a=>{foreach(var n in Committed(a))n["prefixes"]!.AsArray().Last()!["root"]!["Frame"]=expected["firstFrame"]!.GetValue<long>()+1;});
  CausalBad("receipt_target_revision",a=>{foreach(var n in Committed(a))n["prefixes"]!.AsArray().Last()!["root"]!["TargetRevision"]=3;});
  CausalBad("receipt_damage",a=>{foreach(var n in Committed(a))n["prefixes"]!.AsArray().Last()!["root"]!["Damage"]=70;});
  CausalBad("anchor_probability_seed",a=>{var n=Anchor(a)["probabilityAndExternal"]!;n["ProbabilitySeed"]=n["ProbabilitySeed"]!.GetValue<uint>()+1;});
  CausalBad("receipt_draw_progression",a=>{foreach(var n in Committed(a))n["probabilityAndExternal"]!["DrawCount"]=7;});
  CausalBad("external_seed_progression",a=>{foreach(var n in Committed(a))n["probabilityAndExternal"]!["ExternalSeed"]=external+1;});
  CausalBad("missing_source_death_frame",a=>{foreach(var n in Current(a).Where(n=>n["runtime"]!["LastFrame"]!.GetValue<long>()==expected["deathFrame"]!.GetValue<long>()).ToArray())a.Remove(n);});
  CausalBad("source_read_not_zero",a=>{foreach(var n in Current(a)){if(n["runtime"]!["LastFrame"]!.GetValue<long>()!=expected["deathFrame"]!.GetValue<long>())continue;foreach(var e in n["sourceHeartbeat"]!["prefixTrace"]!.AsArray().OfType<JsonObject>().Where(e=>e["PC"]!.GetValue<long>()==0x5aa980&&e["Offset"]!.GetValue<long>()==0x1c8))e["Bits"]=1;}});
  CausalBad("death_notification_count",a=>{foreach(var n in Current(a).Where(n=>n["canonical"]!["IsDead"]!.GetValue<bool>()))n["runtime"]!["DeathNotifications"]=2;});
  CausalBad("post_death_hp2",a=>{foreach(var n in Current(a).Where(n=>n["canonical"]!["IsDead"]!.GetValue<bool>())){n["canonical"]!["Hp"]=2;n["held"]!["Hp"]=2;}});
  CausalBad("171_before_actual_primary_wire",_=>{},early171:true);
  Console.WriteLine($"FINALPASS PRIMARY_BINDING_CAUSAL_{caseName} {checks} archived actual data only; no freshTCP or original136/137 upgrade");
 }
}
