using System.Reflection;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using WirePacket = Jianxia2.Shared.Packet;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;

// Actual production facade/receivers with an admitted-owner fixture. Outgoing187
// uses real loopback framing. Incoming samples are synthetic protocol inputs via
// the exact production receivers, not evidence of a Host battle or Godot render.
int checks = 0;
void Check(bool value, string label) { if (!value) throw new Exception("FAIL " + label); checks++; Console.WriteLine("PASS " + label); }
void Field(MobileBootstrapClient c, string name, object? value) => typeof(MobileBootstrapClient).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(c, value);
object? Invoke(MobileBootstrapClient c, string name, params object[] values)
{
    try { return typeof(MobileBootstrapClient).GetMethod(name, BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(c, values); }
    catch (TargetInvocationException e) when (e.InnerException is not null) { System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw(); throw; }
}
void Reject(Action action, string code, string label)
{ bool caught = false; try { action(); } catch (InvalidDataException e) { caught = e.Message == code; } Check(caught, label); }
Check(!MobileCombatBasicAttackLaunchOptions.Parse([],true,true),"default_false");
Check(MobileCombatBasicAttackLaunchOptions.Parse(["--mobile-combat-basic-attack","true"],true,true),"practice_only_no_learned_skill_cap");
Reject(()=>MobileCombatBasicAttackLaunchOptions.Parse(["--mobile-combat-basic-attack","true"],true,false),"mobile_combat_basic_attack_profile_conflict","parent_required");
Reject(()=>MobileCombatBasicAttackLaunchOptions.Parse(["--mobile-combat-basic-attack-x","true"],true,true),"mobile_combat_basic_attack_flag_invalid","lookalike_rejected");
Reject(()=>MobileCombatBasicAttackLaunchOptions.Parse(["--mobile-combat-basic-attack","True"],true,true),"mobile_combat_basic_attack_boolean_required","strict_bool");
Check(!Encoding.UTF8.GetString(WireJson.Encode(new AuthRequest())).Contains("CombatBasicAttack",StringComparison.OrdinalIgnoreCase)&&
 !Encoding.UTF8.GetString(WireJson.Encode(new ResumeRequest())).Contains("CombatBasicAttack",StringComparison.OrdinalIgnoreCase)&&
 !Encoding.UTF8.GetString(WireJson.Encode(new AuthResult())).Contains("CombatBasicAttack",StringComparison.OrdinalIgnoreCase),"legacy_false_omitted");
var click=new ExtractedClick();var clickOwner=new ExtractedClick.Owner();var clickScope=new ExtractedClick.Scope();var clickEntry=new ExtractedClick.Entry();
var selected=new ExtractedClick.MobileCombatSelection(clickOwner,clickScope,clickEntry,clickEntry.Creation,clickEntry.Death);
Check(!click.Click(selected)&&clickOwner.Calls==0,"actual_first_click_only_selects");
Check(click.Click(selected)&&clickOwner.Requests==1&&click.Prominent,"actual_second_same_creation_calls_once_and_visible_feedback");
Check(!click.Click(selected)&&clickOwner.Requests==1,"pending_click_no_second_request");
clickOwner.Pending=false;clickEntry.Creation=new();var replacement=selected with{Creation=clickEntry.Creation};
Check(!click.Click(selected)&&!click.Click(replacement)&&clickOwner.Requests==1,"old_creation_ignored_and_replacement_first_click_selects");
clickOwner.CanUseCombatBasicAttack=false;Check(!click.Click(replacement)&&click.Notice.Contains("未协商")&&clickOwner.Requests==1,"unnegotiated_click_truthful_no_request");
clickOwner.CanUseCombatBasicAttack=true;var otherScope=replacement with{Scope=new ExtractedClick.Scope()};
Check(!click.Click(otherScope)&&clickOwner.Requests==1,"new_scope_requires_selection_click");
clickEntry.Alive=false;Check(!click.Click(otherScope)&&clickOwner.Requests==1,"dead_current_selection_does_not_request");
long clock=0;
using var client=new MobileBootstrapClient(requireGodotPresentation:true,monotonicMilliseconds:()=>clock,
 enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,
 enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatBasicAttack:true);
var auth=(AuthRequest)Invoke(client,"PrepareCombatPracticeAuthentication",Op.AuthLogin,new AuthRequest())!;
var resume=(ResumeRequest)Invoke(client,"PrepareCombatPracticeAuthentication",Op.AuthResume,new ResumeRequest())!;
Check(auth.CombatBasicAttack&&resume.CombatBasicAttack&&!auth.CombatFuhu&&!auth.CombatSecond,"actual_auth_resume_independent_cap");
using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();var accepting=listener.AcceptTcpClientAsync();
Check(await client.Connection.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port),"loopback_connected");
using var peer=await accepting;var stream=peer.GetStream();
async Task<WirePacket> Read(){using var timeout=new CancellationTokenSource(3000);return await FrameCodec.ReadAsync(stream,timeout.Token)??throw new IOException("closed");}
var hero=ObjGuid.Create(42,11);var npc=ObjGuid.Create(28732,10);var map=InstGuid.Create(1,8,1);
var scope=new New_OrdinaryRenderScope(hero,map,2,OrdinaryAdmissionPolicy.CanonicalCreatureV1,crossMapEntries:true,allowCombatNpc:true);
MobilePacket Create(){var d=MobileOrdinaryDefinitions.ForMap(8,true,includeCombatNpc:true).Single(d=>d.SpawnId==npc.Uid);
 var b=new CreatureCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=map,Position=new(d.X,d.Y,d.Z),Direction=new(-1,0,0),ModelId=d.ModelId,LifeTimeMilliseconds=-1},Unit=new(){CharPrototypeId=d.PrototypeId},Creature=new(){SpawnId=npc.Uid,NameOverride=d.Name}};
 b.Values32[4]=1;b.Values64[3]=b.Values64[4]=144;return MobileWorldCodec.EncodeCreateObject(new(npc,b),hero);}
scope.Receive(Create());var target=scope.Registry.FindController(npc)!;
Field(client,"<Phase>k__BackingField",MobileBootstrapPhase.InMap);
Field(client,"<EnteredMap>k__BackingField",new PlayerEnterMap(hero,map,default,new(0,0,1)));
Field(client,"<RepeatedPath>k__BackingField",new MobileRepeatedPathState(hero,default,new(0,0,1)));
Field(client,"<OrdinaryScope>k__BackingField",scope);Field(client,"_selectingCharacter",42u);
Field(client,"<Presentation>k__BackingField",new MobileBootstrapSnapshot(null,true,new MobileHeroPresentation(hero,map,default,1011,"fixture",1,100,100,0,false){Mp=100,MaxMp=100},new Dictionary<ObjGuid,MobileNpcPresentation>()));
var ownerType=typeof(MobileBootstrapClient).GetNestedType("SelectedWorldOwner",BindingFlags.NonPublic)!;
Field(client,"_worldOwner",Activator.CreateInstance(ownerType,client.InstanceId,0L,0L,hero));
foreach(var f in new[]{"_starter261Accepted","_combatPracticeAccepted","_combatHasSpeed"})Field(client,f,true);
Field(client,"_combatState",MobileCombatPracticeLoadState.Ready);
var state=new OrdinaryCombatState{CharacterId=42,Generation=1,Enabled=true,Saved=true,MovementSession="basic-fixture",
 PolicyId="new-mobile-l2-practice-gs35-v1",CombatNamespace="new-mobile-practice/gs35-v1",TargetCreationGeneration=1,Learned=[],Combat=null,
 BasicAttack=new OrdinaryBasicAttackState{PolicyId="new-mobile-innate-unarmed-gs1-v1",Innate=true,Available=true,Revision=1,ServerTimeMs=10000,NextCastSequence=1,PendingCastId="",CooldownUntilMs=0,OccupiedUntilMs=0,Status="ready"}};
Field(client,"_combatLesson",state with{BasicAttack=null});
void Changed(OrdinaryCombatState value)=>Invoke(client,"ReceiveCombatPracticeControl",new WirePacket(OrdinaryCombatOp.Changed,WireJson.Encode(value)));
void World(MobilePacket value)=>Invoke(client,"ReceiveCombatPracticeWorld",value);
Reject(()=>Changed(state),"mobile_basic_attack_unnegotiated_state","server_state_cannot_grant_unaccepted_cap");
Field(client,"_combatBasicAttackAccepted",true);Changed(state);
Check(client.CanUseCombatBasicAttack&&client.CombatPractice.Lesson is{Learned.Count:0,Combat:null},"innate_state_valid_without_learn35");
Check(!client.CanCastCombatBasicAttack(target),"unknown_equipment_rejected");
var body=new HeroCreateBody();body.Hero.Inventory.BagCapacity=64;uint[] types=[1001,1010,2249,2171,2177,7595];
for(uint i=0;i<6;i++)body.Hero.Inventory.Bag.Add(new(){Slot=i,Item=new(){Guid=i+1,SerialNumber=i+1,TypeId=types[i],Count=1,Owner=42,Creator=42}});
body.Hero.Inventory.Bag[0].Item.TypeId=999999;
Reject(()=>new MobileEquipmentState(hero,body),"equipment_item_domain","unknown_equipment_type_rejected_not_barehanded");body.Hero.Inventory.Bag[0].Item.TypeId=1001;
var retired=new MobileEquipmentState(hero,body);retired.Retire();Field(client,"<EquipmentState>k__BackingField",retired);
Check(retired.HasEquippedWeapon is null&&!client.CanCastCombatBasicAttack(target),"retired_inventory_unknown_not_unarmed");
var equipment=new MobileEquipmentState(hero,body,allowIronSpear:true,allowWeaponSupply:true);Field(client,"<EquipmentState>k__BackingField",equipment);
for(uint slot=0;slot<5;slot++)
{
 equipment.ApplySwap(new(1,slot,0,10));
 Check(equipment.HasEquippedWeapon==true&&!client.CanCastCombatBasicAttack(target)&&client.CombatBasicAttackUnavailableReason(target).Contains("武器"),"actual_old_weapon_"+types[slot]+"_blocks_while_appearance_stale");
 equipment.ApplySwap(new(0,10,1,slot));
}
equipment.ApplySwap(new(1,5,0,2));Check(equipment.HasEquippedWeapon==false&&client.CanCastCombatBasicAttack(target),"mobile_armor_slot2_is_not_GS_weapon_slot2");equipment.ApplySwap(new(0,2,1,5));
foreach(var weapon in new[]{(Type:1006u,Slot:8u,Guid:0x4000002au),(Type:1008u,Slot:9u,Guid:MobileWeaponSupplyCatalog.WireGuid(42,1))})
{
 equipment.ApplyCreate(new(1,new(){Slot=weapon.Slot,Item=new(){Guid=weapon.Guid,SerialNumber=weapon.Guid,TypeId=weapon.Type,Count=1,Owner=42,Creator=42}}));
 equipment.ApplySwap(new(1,weapon.Slot,0,10));Check(equipment.HasEquippedWeapon==true&&!client.CanCastCombatBasicAttack(target),"actual_new_weapon_"+weapon.Type+"_blocks_unarmed");equipment.ApplySwap(new(0,10,1,weapon.Slot));
}
Check(client.TryCastCombatBasicAttack(target),"unarmed_L1_without_learning_sends_once");
var p=await Read();var cast=MobileWorldCodec.DecodeSpellCastRequest(new(p.Opcode,p.Payload));
Check(p.Opcode==187&&cast.SpellId==11001&&client.CombatPracticeEvents.Count==0,"actual187_correct_display_no_predicted_action");
Check(!client.TryCastCombatBasicAttack(target),"single_pending_blocks_repeat");
Changed(state);Check(!client.TryCastCombatBasicAttack(target),"old_empty_snapshot_before188_cannot_release_request");
MobileSpellStage Stage(uint serial,ulong instance,uint duration)=>new(hero,default,new(0,0,1),instance,11001,1,npc,default,serial,0,duration,0,1);
void Emit(ushort op,uint serial,ulong instance,uint duration)=>World(MobileWorldCodec.EncodeSpellStage(op,Stage(serial,instance,duration)));
Reject(()=>Emit(193,cast.SpellSerial,77,0),"mobile_basic_attack_root_owner","193_requires_nonzero188");
Reject(()=>World(MobileWorldCodec.EncodeSpellCastResponse(new(0,77,0))),"mobile_basic_attack_response_owner","zero_or_foreign188_serial_cannot_accept_pending");
World(MobileWorldCodec.EncodeSpellCastResponse(new(cast.SpellSerial,77,0)));
Reject(()=>World(MobileWorldCodec.EncodeSpellCastResponse(new(cast.SpellSerial,77,0))),"mobile_combat_cast_response","duplicate188_rejected");
Reject(()=>Emit(194,cast.SpellSerial,77,667),"mobile_basic_attack_stage_order","194_before193_rejected");
Emit(193,cast.SpellSerial,77,0);Emit(194,cast.SpellSerial,77,667);
Reject(()=>Emit(194,cast.SpellSerial,77,667),"mobile_basic_attack_stage_order","duplicate194_rejected");
var pending=state with{BasicAttack=state.BasicAttack! with{Available=false,Status="pending",PendingCastId="root1",NextCastSequence=2,Revision=2,OccupiedUntilMs=11067}};
Changed(pending);clock=2000;Check(!client.CanCastCombatBasicAttack(target)&&client.CombatBasicAttackOccupiedRemainingMs==0,"elapsed_occupancy_does_not_unlock_server_pending");
Reject(()=>World(MobileWorldCodec.EncodeUnitHurt(new(npc,hero,2,0,144,11001))),"mobile_basic_attack_hurt_authorization","176_requires_actual_authorization");
var item=new OrdinaryCombatMissileImpact(74,6,1,npc.Uid,1,0,144,2);
Changed(pending with{MissileImpacts=new(cast.SpellSerial,77,1,"basic-fixture",11001,[item])});
World(MobileWorldCodec.EncodeUnitHurt(new(npc,hero,2,0,144,11001)));
Check(client.CombatPracticeEvents[^1] is{Kind:MobileCombatPracticeEventKind.Hurt,Damage:0}&&client.CombatPracticeEvents.All(e=>e.Kind!=MobileCombatPracticeEventKind.Cast),"actual_zero176_can_precede195_and_is_consumed");
Reject(()=>World(MobileWorldCodec.EncodeUnitHurt(new(npc,hero,2,0,144,11001))),"mobile_basic_attack_hurt_authorization","duplicate176_rejected");
scope.ApplyDead(npc,true);Emit(195,cast.SpellSerial,77,400);
Check(client.CombatPracticeEvents[^1].Kind==MobileCombatPracticeEventKind.Cast,"same_creation_dead_target_preserves_later195");
Reject(()=>Emit(195,cast.SpellSerial,77,400),"mobile_basic_attack_stage_order","duplicate195_rejected");
state=state with{BasicAttack=state.BasicAttack! with{NextCastSequence=2,Revision=3,ServerTimeMs=12000}};
Changed(state);Check(client.CombatPracticeEvents.All(e=>e.Kind!=MobileCombatPracticeEventKind.ChantCancelled),"actual_zero_hurt_normal_terminal_not_cancel");
scope.ApplyDead(npc,false);Check(client.TryCastCombatBasicAttack(target),"next_explicit_request_after_server_ready");p=await Read();cast=MobileWorldCodec.DecodeSpellCastRequest(new(p.Opcode,p.Payload));
World(MobileWorldCodec.EncodeSpellCastResponse(new(cast.SpellSerial,78,0)));Emit(193,cast.SpellSerial,78,0);Emit(194,cast.SpellSerial,78,667);
state=state with{BasicAttack=state.BasicAttack! with{NextCastSequence=3,Revision=4,ServerTimeMs=12001}};Changed(state);
Check(client.CombatPracticeEvents[^1].Kind==MobileCombatPracticeEventKind.ChantCancelled,"accepted_cancel_before_any176_stops_action");
Reject(()=>Changed(state with{BasicAttack=state.BasicAttack! with{NextCastSequence=2}}),"mobile_basic_attack_state_regression","same_revision_cannot_regress_innate_sequence");
int before=client.CombatPracticeEvents.Count;Changed(state);Check(client.CombatPracticeEvents.Count==before,"duplicate_terminal_no_cancel_loop");
Check(client.TryCastCombatBasicAttack(target),"request_for_explicit_rejection");p=await Read();cast=MobileWorldCodec.DecodeSpellCastRequest(new(p.Opcode,p.Payload));
World(MobileWorldCodec.EncodeSpellCastResponse(new(cast.SpellSerial,0,1)));
Check(client.CombatPractice.State==MobileCombatPracticeLoadState.Error&&!client.TryCastCombatBasicAttack(target),"matching_basic_error188_clears_pending_but_waits_fresh_state");
Changed(state);Check(client.TryCastCombatBasicAttack(target),"fresh_server_state_restores_admission");p=await Read();cast=MobileWorldCodec.DecodeSpellCastRequest(new(p.Opcode,p.Payload));
World(MobileWorldCodec.EncodeSpellCastResponse(new(cast.SpellSerial,80,0)));Emit(193,cast.SpellSerial,80,0);
scope.Receive(MobileWorldCodec.EncodeRemoveObject(npc));scope.Receive(Create());
Reject(()=>Emit(194,cast.SpellSerial,80,667),"mobile_combat_target_owner","same_GUID_new_creation_cannot_inherit_old_root");
Invoke(client,"RetireCombatPractice");Check(client.CombatPracticeEvents.Count==0&&client.CombatBasicAttackOccupiedRemainingMs is null,"scope_retirement_clears_root_and_time");
Console.WriteLine($"FINALPASS {checks} production_receiver_and_extracted_click_checks; synthetic_inbound_and_UI_doubles; no_Host_battle_or_render_claim");
