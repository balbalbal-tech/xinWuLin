using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Shared;
using Jianxia2.Client.Business;

int checks=0;
void Check(bool condition,string label){if(!condition)throw new InvalidOperationException(label);checks++;Console.WriteLine("PASS "+label);}
bool Shape(string json,out bool enabled){using var d=JsonDocument.Parse(json);return CombatTestWorldContract.TryWorldShape(d.RootElement,out enabled);}
var ordinary=new AdventureWorldState();
string raw=JsonSerializer.Serialize(ordinary,WireJson.Options);
Check(!raw.Contains("combatTestPolicy",StringComparison.Ordinal),"ordinary_serialization_omits_optional_field");
Check(Shape(raw,out bool off)&&!off,"ordinary_shape_does_not_enable_test");
string test=JsonSerializer.Serialize(ordinary with{CombatTestPolicy=CombatTestContract.Policy},WireJson.Options);
Check(Shape(test,out bool on)&&on,"published_exact_test_policy_shape");
var node=JsonNode.Parse(test)!.AsObject();
foreach(var value in new JsonNode?[]{null,JsonValue.Create(""),JsonValue.Create("other"),JsonValue.Create(1),JsonValue.Create(false),new JsonArray(),new JsonObject()})
{
 var changed=JsonNode.Parse(test)!.AsObject();changed["combatTestPolicy"]=value;
 Check(!Shape(changed.ToJsonString(),out _),"wrong_optional_policy_kind_or_value_rejected_"+checks);
}
foreach(string key in node.Select(p=>p.Key).ToArray())
{
 var changed=JsonNode.Parse(test)!.AsObject();changed.Remove(key);
 if(key=="combatTestPolicy")Check(Shape(changed.ToJsonString(),out bool enabled)&&!enabled,"missing_optional_policy_is_ordinary");
 else Check(!Shape(changed.ToJsonString(),out _),"missing_required_field_"+key);
}
foreach(string json in new[]{"null","[]","true","1","\"x\""})Check(!Shape(json,out _),"non_object_rejected_"+checks);
Check(!Shape(test[..^1]+",\"foreign\":0}",out _),"unknown_field_rejected");
Check(!Shape(test[..^1]+",\"combatTestPolicy\":\""+CombatTestContract.Policy+"\"}",out _),"duplicate_test_policy_rejected");
Check(!Shape(test[..^1]+",\"characterId\":0}",out _),"duplicate_owner_field_rejected");
var npc=new AdventureVisibleNpc(CombatTestContract.NpcKey,"战斗测试员","npc_10094",new(76,0,79),180,false,true);
Check(CombatTestWorldContract.IsTestNpc(npc,100,true),"fixed_test_identity_valid_outside_contact");
Check(CombatTestWorldContract.IsTestNpc(npc with{CanContact=true},100,true),"fixed_test_identity_valid_inside_contact");
Check(!CombatTestWorldContract.IsTestNpc(npc,100,false),"ordinary_world_cannot_admit_test_npc");
foreach(int map in new[]{0,105,204,10025})Check(!CombatTestWorldContract.IsTestNpc(npc,map,true),"wrong_gs_map_rejected_"+map);
foreach(var wrong in new AdventureVisibleNpc?[]{null,npc with{Key="yesou"},npc with{Name="野叟"},npc with{ModelResource="npc_10045"},npc with{Position=new(76,0,80)},npc with{Position=new(76,1,79)},npc with{Position=new(float.NaN,0,79)},npc with{Position=new(float.PositiveInfinity,0,79)},npc with{HeadingDegrees=0},npc with{HeadingDegrees=float.NaN},npc with{InteractionImplemented=false}})
 Check(!CombatTestWorldContract.IsTestNpc(wrong,100,true),"modified_test_identity_rejected_"+checks);
Check(CombatTestWorldContract.RequiredTownNpc(null)==FactionTravelContract.Guide,"ordinary_native_ready_requires_original_guide");
Check(CombatTestWorldContract.RequiredTownNpc(CombatTestContract.Policy)==CombatTestContract.NpcKey,"test_native_ready_requires_test_npc");
Check(CombatTestWorldContract.RequiredTownNpc("unknown")==FactionTravelContract.Guide,"unknown_string_does_not_enable_ready_exception");
Check(CombatTestWorldContract.DisplaySourceId==910500,"separate_new_display_identifier");
Check(CombatTestWorldContract.NameRenderPriority==110&&CombatTestWorldContract.NameOutlineRenderPriority==109,"name_priority_contract_matches_existing_native_adapter");
Console.WriteLine("COMBAT_TEST_WORLD_CONTRACT_PASS "+checks);

// Synthetic wire unit cases through the FULL production decoder. These are not
// live server Worlds, scene-resource loads, current-connection admission or pixels.
var profile=AdventureMapProfiles.Quanzhou;
var position=new Vec3((float)profile.AnchorX,0,(float)profile.AnchorZ);
var movement=new AdventureMovementState{CharacterId=7,CharacterGeneration=2,PositionRevision=3,Session=new string('1',32),LastSequence=4,
    PolicyId=profile.Policy,PolicyVersion=profile.Version,NavigationSha256=profile.NavigationHash,GsMap=100,ClientMap=10025,
    XQ16=1607L*65536,YQ16=2970L*65536,Position=position,Destination=position,Moving=false,Saved=true,Speed=4};
var self=new AdventurePlayerSummary{CharacterId=7,CharacterGeneration=2,Revision=3,AppearanceId=1011,Gender="male",Hp=100,MaxHp=100,
    PolicyId=AdventureEnvelope.CreationPolicy,PolicyVersion=1,PolicySha256=new string('a',64)};
var yesou=new AdventureVisibleNpc("yesou","野叟","npc_10045",new(74.41600036621094f,0,79.4822998046875f),270,false,false);
var valid=new AdventureWorldState{RequestId=new string('2',32),CharacterId=7,CharacterGeneration=2,Sequence=5,PolicyId=profile.Policy,
    PolicyVersion=profile.Version,NavigationSha256=profile.NavigationHash,GsMap=100,ClientMap=10025,MapName=profile.Name,Saved=true,
    Self=self,Movement=movement,Npcs=[yesou]};
bool Decode(AdventureWorldState state,out AdventureWorldState accepted)=>AdventureEnvelope.TryWorld(new Packet(AdventureOp.World,WireJson.Encode(state)),out accepted);
bool DecodeJson(JsonObject state)=>AdventureEnvelope.TryWorld(new Packet(AdventureOp.World,System.Text.Encoding.UTF8.GetBytes(state.ToJsonString())),out _);
Check(Decode(valid,out var admitted)&&admitted.Npcs.Count==1,"full_decoder_ordinary_legacy_shape");
var testWorld=valid with{CombatTestPolicy=CombatTestContract.Policy,Npcs=[yesou,npc]};
Check(Decode(testWorld,out var testAdmitted)&&testAdmitted.CombatTestPolicy==CombatTestContract.Policy,"full_decoder_same_world_test_identity");
Check(!Decode(testWorld with{CombatTestPolicy=null},out _),"full_decoder_ordinary_test_npc_rejected");
Check(!Decode(testWorld with{CombatTestPolicy="unknown"},out _),"full_decoder_unknown_policy_rejected");
Check(!Decode(testWorld with{CombatTestPolicy=""},out _),"full_decoder_empty_explicit_policy_rejected");
foreach(var wrong in new[]{npc with{Name="test"},npc with{Key="test-other"},npc with{ModelResource="npc_10045"},npc with{Position=new(76,0,78)},npc with{HeadingDegrees=0},npc with{InteractionImplemented=false}})
 Check(!Decode(testWorld with{Npcs=[yesou,wrong]},out _),"full_decoder_test_identity_variant_"+checks);
Check(!Decode(testWorld with{Npcs=[yesou,npc,npc]},out _),"full_decoder_duplicate_test_npc_rejected");
Check(!Decode(testWorld with{Npcs=[npc,null!]},out _),"full_decoder_null_npc_element_rejected_without_throw");
Check(!Decode(testWorld with{Players=[null!]},out _),"full_decoder_null_player_element_rejected_without_throw");
Check(!Decode(testWorld with{Npcs=null!},out _),"full_decoder_null_npc_array_rejected_without_throw");
Check(!Decode(testWorld with{Self=null!},out _),"full_decoder_null_self_rejected_without_throw");
Check(!Decode(testWorld with{Movement=null},out _),"full_decoder_null_movement_rejected_without_throw");
Check(!Decode(testWorld with{Self=self with{CharacterGeneration=3}},out _),"full_decoder_internal_self_generation_mismatch");
Check(!Decode(testWorld with{Movement=movement with{CharacterId=8}},out _),"full_decoder_internal_movement_owner_mismatch");
Check(!Decode(testWorld with{Movement=movement with{Session="bad"}},out _),"full_decoder_bad_session_shape");
Check(!Decode(testWorld with{Movement=movement with{PositionRevision=0}},out _),"full_decoder_bad_movement_revision");
Check(!Decode(testWorld with{Sequence=0},out _),"full_decoder_bad_world_sequence");
Check(!Decode(testWorld with{Self=self with{Hp=101}},out _),"full_decoder_hp_bounds_preserved");
Check(!Decode(testWorld with{NavigationSha256=new string('b',64)},out _),"full_decoder_map_navigation_binding_preserved");
Check(!Decode(testWorld with{MapName="other"},out _),"full_decoder_map_name_binding_preserved");
foreach(string key in new[]{"combatTestPolicy","npcs","self","movement"})
{
 var obj=JsonNode.Parse(WireJson.Encode(testWorld))!.AsObject();obj[key]=null;
 Check(!DecodeJson(obj),"full_decoder_null_required_test_shape_"+key);
}
var wrongShape=JsonNode.Parse(WireJson.Encode(testWorld))!.AsObject();wrongShape["combatTestPolicy"]=true;
Check(!DecodeJson(wrongShape),"full_decoder_policy_boolean_rejected");
wrongShape=JsonNode.Parse(WireJson.Encode(testWorld))!.AsObject();wrongShape["extra"]=true;
Check(!DecodeJson(wrongShape),"full_decoder_extra_world_field_rejected");
Check(Decode(testWorld with{Npcs=[]},out _),"shape_can_describe_missing_npc_native_ready_must_separately_reject");
Check(Decode(valid with{Movement=movement with{Session=new string('9',32)}},out _),"decoder_session_shape_is_not_current_session_authority");
Console.WriteLine("COMBAT_TEST_WORLD_DECODER_PASS "+checks);

// NEW C finite GS105 profile and full World/Travel decoder boundaries. These
// synthetic DTOs do not establish a current network owner or native Ready.
var fieldProfile=AdventureMapProfiles.CombatTest;
var fieldPosition=new Vec3((float)fieldProfile.AnchorX,0,(float)fieldProfile.AnchorZ);
var fieldMovement=movement with{GsMap=105,ClientMap=10008,PolicyId=fieldProfile.Policy,PolicyVersion=fieldProfile.Version,
 NavigationSha256=fieldProfile.NavigationHash,XQ16=1000L*65536,YQ16=1000L*65536,Position=fieldPosition,Destination=fieldPosition};
var fieldWorld=testWorld with{GsMap=105,ClientMap=10008,PolicyId=fieldProfile.Policy,PolicyVersion=fieldProfile.Version,
 NavigationSha256=fieldProfile.NavigationHash,MapName=fieldProfile.Name,Movement=fieldMovement,Npcs=[]};
Check(Decode(fieldWorld,out var decodedField)&&decodedField.Npcs.Count==0,"field_exact_policy_and_finite_profile_accept_zero_ordinary_npcs");
Check(!Decode(fieldWorld with{CombatTestPolicy=null},out _),"ordinary_world_cannot_use_test_field_profile");
Check(!Decode(fieldWorld with{CombatTestPolicy="unknown"},out _),"unknown_policy_cannot_use_field_profile");
Check(!Decode(fieldWorld with{Npcs=[npc]},out _),"town_test_npc_not_allowed_in_field");
Check(!Decode(fieldWorld with{Npcs=[yesou]},out _),"ordinary_npc_not_allowed_in_field");
Check(!Decode(fieldWorld with{ClientMap=10025},out _),"field_client_map_binding_rejected");
Check(!Decode(fieldWorld with{Movement=fieldMovement with{XQ16=1001L*65536}},out _),"field_projection_mismatch_rejected");
Check(AdventureMapProfiles.Find(105,10008)==fieldProfile&&AdventureMapProfiles.Find(105,10025) is null,"finite_field_profile_does_not_alias_town");
string fieldEpoch=new('c',64);
var fieldTravel=new FactionTravelState{CharacterId=7,Generation=2,ActorRevision=2,PlayerRevision=3,Saved=true,Enabled=true,Phase="loading",GsMap=105,ClientMap=10008,
 MovementSession=fieldMovement.Session,MapEpoch=fieldEpoch,LastReceiptSha256=fieldEpoch,MapLoadToken=new string('d',64),
 ProfileId=fieldProfile.Policy,ProfileRevision=fieldProfile.Version,NavigationSha256=fieldProfile.NavigationHash,
 ProfileSemanticSha256=AdventureMapProfiles.CombatTestSemanticSha256};
Check(FactionTravelEnvelope.StateValid(fieldTravel),"field_loading_semantic_and_receipt_shape");
Check(FactionTravelEnvelope.StateValid(fieldTravel with{Phase="ready"}),"field_ready_semantic_shape_is_not_native_ready_authority");
Check(!FactionTravelEnvelope.StateValid(fieldTravel with{ProfileSemanticSha256=FactionTravelContract.QuanzhouSemanticSha256}),"field_rejects_town_semantic_hash");
Check(!FactionTravelEnvelope.StateValid(fieldTravel with{LastReceiptSha256=new string('e',64)}),"field_map_epoch_must_equal_current_receipt_hash");
Check(!FactionTravelEnvelope.StateValid(fieldTravel with{Away=true}),"field_does_not_impersonate_ordinary_shaolin_away_journal");
Console.WriteLine("COMBAT_TEST_C_WORLD_DECODER_PASS "+checks);
