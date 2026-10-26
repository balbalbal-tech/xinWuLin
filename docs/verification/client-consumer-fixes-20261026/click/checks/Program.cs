using System.Security.Cryptography;
using System.Text;
using Jianxia2.Client.Business;
using Jianxia2.Shared;
int count=0;
void Check(bool okay,string name){if(!okay)throw new Exception(name);count++;Console.WriteLine("PASS "+name);}
const string owner="1:1:1:1",session="movement-current";
var independent=new CombatTestSkillSyncBuffer();var legacy=new CombatTestSkillPageBuffer();
var raw=CombatTestStaticSkillCatalog.Definitions[38] with{Level=1,Executable=true,ExecutionKind="test-proxy-single-impact",UnavailableCode="",VisualCoverage="unbound",SourceClientSkillId=11072,CooldownMs=0};
var data=CombatTestSkillSyncCodec.Encode(new[]{raw});
var receipt=new CombatTestSkillSyncReply{RequestId=new string('a',32),RequestOpcode=CombatTestSkillSyncOp.Query,Accepted=true,Saved=true,CharacterId=1,Generation=1,SkillSession=new string('b',32),Revision=1,CatalogSha256=CombatTestStaticSkillCatalog.Sha256,ContentSha256=CombatTestSkillSyncCodec.Hash(data),Count=1,Data=data};
Check(independent.Observe(owner,receipt,out var error)&&error==""&&independent.Ready,"real_independent_snapshot_hash_catalog_admitted");
Check(legacy.Complete is null,"independent_does_not_populate_legacy_pages");
var admitted=independent.Skills!.Select(s=>CombatTestSkillBook.FromSnapshot(s,"source-mask")).ToArray();
// Real projection book admission only; no UI nodes or open/close simulation.
var book=new CombatTestSkillBook();
Check(book.Observe(new(1,1,1,receipt.SkillSession,true,0,admitted)),"real_skill_book_accepts_completed_independent_projection");
var dictionary=admitted.ToDictionary(s=>s.SkillId);
var movement=new AdventureMovementState{CharacterId=1,CharacterGeneration=1,Session=session,Saved=true};
int weapon=Enumerable.Range(-1,16).First(w=>CombatTestDefaultAttack.WeaponAllowed(admitted[0].WeaponRequirementMask,w));
IReadOnlyList<CombatTestSkillView>? Select(bool before=false,bool saved=true,string accepted=session,bool legacyMode=false,bool negotiated=true,bool failed=false,string current=owner,CombatTestSkillPageBuffer? pages=null)
 =>before?SourceSelector.Before(saved,accepted,movement,legacyMode,negotiated,failed,independent,owner,current,pages??legacy,dictionary)
 :SourceSelector.After(saved,accepted,movement,legacyMode,negotiated,failed,independent,owner,current,pages??legacy,dictionary);
bool Choose(IReadOnlyList<CombatTestSkillView>? skills,out CombatTestAttackChoice? choice,out string reason)=>CombatTestDefaultAttack.TryChoose(skills,book.Bindings,weapon,out choice,out reason);
Check(!Choose(Select(before:true),out _,out var oldReason)&&oldReason=="等待服务器完整已学技能同步","before_exact_expression_default_independent_reproduces_refusal");
Check(Choose(Select(),out var after,out _)&&after is{SkillId:38,Level:1,Basis:"new_first_compatible_learned_skill"},"after_exact_expression_default_independent_chooses_admitted_skill");
Check(!Choose(Select(negotiated:false),out _,out _),"independent_unnegotiated_refused");
Check(!Choose(Select(failed:true),out _,out _),"independent_failed_refused");
Check(!Choose(Select(saved:false),out _,out _),"unsaved_skill_state_refused");
Check(!Choose(Select(accepted:"movement-retired"),out _,out _),"retired_movement_session_refused");
foreach(var current in new[]{"2:1:1:1","1:2:1:1","1:1:2:1","1:1:1:2",""})
 Check(!Choose(Select(current:current),out _,out _),"owner_change_refused_"+(current.Length==0?"empty":current));
independent.Suspend();
Check(!Choose(Select(),out _,out _),"independent_suspended_keeps_rows_but_refuses_choice");
Check(independent.Observe(owner,receipt,out _)&&Choose(Select(),out _,out _),"validated_resnapshot_restores_choice");
Check(!Choose(Select(legacyMode:true),out _,out _),"legacy_incomplete_never_falls_back_to_independent");
string hash=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("38:1"))).ToLowerInvariant();
Check(legacy.Observe(new(1,1,session,new string('0',64),hash,0,1,1,admitted)),"real_legacy_complete_page_assembly");
Check(Choose(Select(before:true,legacyMode:true),out var beforeLegacy,out _)&&Choose(Select(legacyMode:true),out var afterLegacy,out _)&&beforeLegacy==afterLegacy,"legacy_complete_behavior_identical");
legacy.Clear();Check(!Choose(Select(legacyMode:true),out _,out _),"legacy_clear_still_refuses");
// Existing qualification rules remain authoritative after this source selection.
var chosen=Select()!;
var incompatible=Enumerable.Range(-1,16).FirstOrDefault(w=>!CombatTestDefaultAttack.WeaponAllowed(admitted[0].WeaponRequirementMask,w),-99);
Check(incompatible!=-99&&!CombatTestDefaultAttack.TryChoose(chosen,book.Bindings,incompatible,out _,out _),"weapon_mismatch_still_refused");
Check(!Choose(new[]{admitted[0] with{Passive=true}},out _,out _),"passive_skill_still_refused");
Check(!Choose(new[]{admitted[0] with{Supported=false}},out _,out _),"unsupported_skill_still_refused");
Check(!Choose(new[]{admitted[0] with{ExecutionKind="unknown"}},out _,out _),"unknown_execution_still_refused");
Check(book.Select(38,1)&&book.Bind(0)&&Choose(Select(),out var bound,out _)&&bound!.Basis=="compatible_player_binding","existing_explicit_binding_preference_unchanged");
independent.Clear();dictionary.Clear();Check(!Choose(Select(),out _,out _),"reset_clears_stream_and_admitted_dictionary");
Console.WriteLine($"RESULT PASS {count} source-slice unit checks; no engine, UI, socket, or controller execution");
