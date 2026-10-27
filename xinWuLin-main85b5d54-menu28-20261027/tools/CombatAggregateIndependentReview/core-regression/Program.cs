using System.Text.Json;
using XinWuLin.NewWorldCombat;
var registry=VerifiedMonsterRegistry.Load(File.ReadAllBytes(args[0]));var results=new List<object>();int failures=0;
void Test(string name,Action test){try{test();results.Add(new{name,passed=true});}catch(Exception e){failures++;results.Add(new{name,passed=false,error=e.GetType().Name,detail=e.Message});}}
void Need(bool b,string reason="assertion"){if(!b)throw new InvalidOperationException(reason);}
Fixture New()=>new(registry);
Test("no_null_authentication_bypass",()=>{using var f=New();Need(!f.Core.UpdateOwner(null!,1,5,1,f.Target.X,f.Target.Z,true),"UpdateOwner(null) accepted without authentication");Need(f.Core.Attack(null!,f.Intent()).Code.StartsWith("Rejected"));Need(f.Core.Snapshot().Targets[0].Hp==100);});
Test("unbound_null_attack_rejected",()=>{using var f=New();Need(f.Core.Attack(null!,f.Intent()).Code.StartsWith("Rejected"));});
Test("one_valid_attack_server_damage_only",()=>{using var f=New();f.Bind();var r=f.Hit();Need(r.Code=="Committed"&&r.Damage==25&&r.Target!.Hp==75&&r.Death is null);});
Test("foreign_owner_binding_rejected",()=>{using var f=New();try{f.Core.BindAuthenticatedOwner("foreign");throw new Exception("accepted");}catch(InvalidDataException){}Need(f.Core.Snapshot().Targets[0].Hp==100);});
Test("foreign_handle_rejected",()=>{using var f=New();using var g=New();f.Bind();g.Bind();Need(!f.Core.UpdateOwner(g.Owner!,1,5,2,f.Target.X,f.Target.Z,true));Need(f.Core.Attack(g.Owner!,f.Intent()).Code=="Rejected:owner");});
Test("rebinding_retires_old_handle",()=>{using var f=New();f.Bind();var old=f.Owner;f.Bind();Need(f.Core.Attack(old!,f.Intent()).Code=="Rejected:owner");});
Test("owner_alive_required",()=>{using var f=New();f.Bind();Need(f.Core.UpdateOwner(f.Owner!,1,5,2,f.Target.X,f.Target.Z,false));Need(f.Core.Attack(f.Owner!,f.Intent()with{WorldRevision=2}).Code=="Rejected:owner");});
Test("strict_world_revision",()=>{using var f=New();f.Bind();Need(f.Core.Attack(f.Owner!,f.Intent()with{WorldRevision=2}).Code=="Rejected:scope");Need(!f.Core.UpdateOwner(f.Owner!,1,5,1,f.Target.X,f.Target.Z,true));});
Test("wrong_epoch_rejected",()=>{using var f=New();f.Bind();Need(f.Core.Attack(f.Owner!,f.Intent()with{MapEpoch=6}).Code=="Rejected:scope");});
Test("portal1087_collision_rejected",()=>{using var f=New();f.Bind();Need(f.Core.Attack(f.Owner!,f.Intent()with{EntityId=200000201}).Code=="Rejected:source_target");});
Test("npc_target_rejected",()=>{using var f=New();f.Bind();Need(f.Core.Attack(f.Owner!,f.Intent()with{EntityId=100013420}).Code=="Rejected:source_target");});
Test("wrong_generation_rejected",()=>{using var f=New();f.Bind();Need(f.Core.Attack(f.Owner!,f.Intent()with{Generation=2}).Code=="Rejected:life_revision");});
Test("wrong_target_revision_rejected",()=>{using var f=New();f.Bind();Need(f.Core.Attack(f.Owner!,f.Intent()with{TargetRevision=2}).Code=="Rejected:life_revision");});
Test("range_boundary_admitted",()=>{using var f=New();f.Bind(1.5);Need(f.Hit().Code=="Committed");});
Test("range_above_boundary_rejected",()=>{using var f=New();f.Bind(1.50001);Need(f.Hit().Code=="Rejected:range");Need(f.Journal.Mutations.Count==1);});
Test("nan_owner_rejected",()=>{using var f=New();f.Bind();Need(!f.Core.UpdateOwner(f.Owner!,1,5,2,double.NaN,f.Target.Z,true));});
Test("infinite_owner_rejected",()=>{using var f=New();f.Bind();Need(!f.Core.UpdateOwner(f.Owner!,1,5,2,f.Target.X,double.PositiveInfinity,true));});
Test("wrong_owner_map_rejected",()=>{using var f=New();f.Bind();Need(!f.Core.UpdateOwner(f.Owner!,3,5,2,f.Target.X,f.Target.Z,true));});
Test("cooldown_749_reject_750_accept",()=>{using var f=New();f.Bind();Need(f.Hit().Code=="Committed");f.Time.Now+=749;Need(f.Hit().Code=="Rejected:cooldown");f.Time.Now++;Need(f.Hit().Code=="Committed");});
Test("same_sequence_never_double_damage",()=>{using var f=New();f.Bind();var q=f.Intent();Need(f.Core.Attack(f.Owner!,q).Code=="Committed");f.Time.Now+=750;Need(f.Core.Attack(f.Owner!,q).Code=="Rejected:sequence");Need(f.Core.Snapshot().Targets[0].Hp==75);});
Test("stale_target_revision_after_damage",()=>{using var f=New();f.Bind();var q=f.Intent();Need(f.Core.Attack(f.Owner!,q).Code=="Committed");f.Time.Now+=750;Need(f.Core.Attack(f.Owner!,q with{RequestSequence=2}).Code=="Rejected:life_revision");});
Test("negative_and_zero_sequence_rejected",()=>{using var f=New();f.Bind();foreach(long i in new long[]{0,-1,long.MinValue})Need(f.Core.Attack(f.Owner!,f.Intent()with{RequestSequence=i}).Code=="Rejected:sequence");});
Test("geometry_rejection_no_mutation",()=>{using var f=New();f.Bind();f.Geometry.Callback=_=>false;string before=f.Core.Checkpoint;Need(f.Hit().Code=="Rejected:geometry");Need(f.Core.Checkpoint==before&&f.Journal.Mutations.Count==1);});
Test("geometry_exception_no_mutation",()=>{using var f=New();f.Bind();f.Geometry.Callback=_=>throw new Exception("expected");Need(f.Hit().Code=="Rejected:geometry");Need(f.Core.Snapshot().Targets[0].Hp==100&&!f.Core.IsFaulted);});
Test("geometry_reentrant_attack_rejected",()=>{using var f=New();f.Bind();AttackOutcome? inner=null;f.Geometry.Callback=_=>{inner=f.Core.Attack(f.Owner!,f.Intent());return true;};Need(f.Hit().Code=="Committed");Need(inner!.Code=="Rejected:closed_or_reentrant"&&f.Core.Snapshot().Targets[0].Hp==75);});
Test("journal_reject_leaves_state_and_sequence",()=>{using var f=New();f.Bind();f.Journal.Reply=p=>new(JournalStatus.Rejected,p.MutationSha256,p.AfterCheckpoint);var q=f.Intent();Need(f.Core.Attack(f.Owner!,q).Code=="Rejected:commit");Need(f.Core.Snapshot().Targets[0].Hp==100&&!f.Core.IsFaulted);f.Journal.Reply=null;Need(f.Core.Attack(f.Owner!,q).Code=="Committed");});
Test("journal_unknown_faults_no_success",()=>{using var f=New();f.Bind();f.Journal.Reply=p=>new(JournalStatus.OutcomeUnknown,p.MutationSha256,p.AfterCheckpoint);Need(f.Hit().Code=="CommitOutcomeUnknown");Need(f.Core.IsFaulted&&f.Core.Snapshot().Targets[0].Hp==100);Need(f.Hit().Code=="CommitOutcomeUnknown");});
Test("journal_throw_faults_no_retry",()=>{using var f=New();f.Bind();f.Journal.Reply=_=>throw new IOException("expected");Need(f.Hit().Code=="CommitOutcomeUnknown"&&f.Core.IsFaulted);});
Test("journal_wrong_hash_faults",()=>{using var f=New();f.Bind();f.Journal.Reply=p=>new(JournalStatus.Committed,new string('0',64),p.AfterCheckpoint);Need(f.Hit().Code=="CommitOutcomeUnknown"&&f.Core.IsFaulted);});
Test("journal_wrong_checkpoint_faults",()=>{using var f=New();f.Bind();f.Journal.Reply=p=>new(JournalStatus.Committed,p.MutationSha256,new string('0',64));Need(f.Hit().Code=="CommitOutcomeUnknown"&&f.Core.IsFaulted);});
Test("death_exact_zero_crossing_once",()=>{using var f=New();f.Bind();WorldCombatCore.DeathReceipt? d=null;for(int i=0;i<4;i++){var r=f.Hit();Need(r.Code=="Committed");if(i<3)Need(r.Death is null);else d=r.Death;f.Time.Now+=750;}Need(d is not null&&d.HpBefore==25&&d.HpAfter==0&&f.Core.OwnsDeath(d));Need(f.Hit().Code=="Rejected:dead");Need(f.Journal.Mutations.Count(x=>x.DeathId is not null)==1);});
Test("foreign_core_receipt_rejected",()=>{using var f=New();using var g=New();f.Bind();WorldCombatCore.DeathReceipt? d=null;for(int i=0;i<4;i++){d=f.Hit().Death;f.Time.Now+=750;}Need(f.Core.OwnsDeath(d)&&!g.Core.OwnsDeath(d)&&!g.Core.OwnsDeath(null));});
Test("failed_death_commit_issues_no_receipt",()=>{using var f=New();f.Bind();for(int i=0;i<3;i++){Need(f.Hit().Code=="Committed");f.Time.Now+=750;}f.Journal.Reply=p=>new(JournalStatus.Rejected,p.MutationSha256,p.AfterCheckpoint);var r=f.Hit();Need(r.Code=="Rejected:commit"&&r.Death is null&&f.Core.Snapshot().Targets[0].Hp==25);});
Test("respawn_boundary_and_new_generation",()=>{using var f=New();f.Bind();WorldCombatCore.DeathReceipt? old=null;for(int i=0;i<4;i++){old=f.Hit().Death;if(i<3)f.Time.Now+=750;}var dead=f.Core.Snapshot().Targets[0];f.Time.Now+=29999;Need(f.Core.Tick(5).Code=="NoChange");f.Time.Now++;Need(f.Core.Tick(5).Count==1);var t=f.Core.Snapshot().Targets[0];Need(t.Hp==100&&t.Generation==2&&t.Revision==dead.Revision+1);Need(f.Core.Attack(f.Owner!,f.Intent()with{Generation=1}).Code=="Rejected:life_revision");Need(f.Core.OwnsDeath(old));});
Test("respawn_reject_atomic",()=>{using var f=New();f.Bind();for(int i=0;i<4;i++){f.Hit();f.Time.Now+=750;}f.Time.Now+=30000;f.Journal.Reply=p=>new(JournalStatus.Rejected,p.MutationSha256,p.AfterCheckpoint);Need(f.Core.Tick(5).Code=="Rejected:commit"&&f.Core.Snapshot().Targets[0].Generation==1&&f.Core.Snapshot().Targets[0].Hp==0);});
Test("wrong_tick_epoch_no_write",()=>{using var f=New();Need(f.Core.Tick(6).Code=="Rejected:scope"&&f.Journal.Mutations.Count==1);});
Test("clock_rollback_rejected",()=>{using var f=New();f.Bind();f.Time.Now=1000;Need(f.Hit().Code=="Committed");f.Time.Now=999;Need(f.Hit().Code=="Rejected:clock");});
Test("dispose_retires_authority",()=>{var f=New();f.Bind();var q=f.Intent();f.Core.Dispose();Need(f.Core.Attack(f.Owner!,q).Code=="Rejected:closed_or_reentrant");Need(!f.Core.UpdateOwner(f.Owner!,1,5,2,0,0,true));});
Test("instance_identity_unique",()=>{using var f=New();using var g=New();Need(f.Core.Snapshot().InstanceId!=g.Core.Snapshot().InstanceId);});

RuntimeMonsterObservation[] Roster()=>registry.Monsters.Values.OrderBy(x=>x.EntityId).Select(x=>new RuntimeMonsterObservation(x.EntityId,x.SpawnId,x.MapId,x.PrototypeId,x.Role,x.SourceTable,x.BinarySpawnRowSha256,x.X,x.Y,x.Z,1,true)).ToArray();
void RejectRoster(Func<RuntimeMonsterObservation[],RuntimeMonsterObservation[]> mutate){var j=new Journal();bool rejected=false;try{using var c=WorldCombatCore.CreateFresh(registry,mutate(Roster()),5,"test-character",j,new Geometry(),new Clock());}catch(InvalidDataException){rejected=true;}catch(ArgumentException){rejected=true;}Need(rejected&&j.Mutations.Count==0);}
Test("roster_missing_target_rejected_before_genesis",()=>RejectRoster(x=>x.Skip(1).ToArray()));
Test("roster_duplicate_entity_rejected_before_genesis",()=>RejectRoster(x=>{x[1]=x[0];return x;}));
Test("roster_portal_role_rejected_before_genesis",()=>RejectRoster(x=>{x[0]=x[0]with{Role="Portal"};return x;}));
Test("roster_staticobject_table_rejected_before_genesis",()=>RejectRoster(x=>{x[0]=x[0]with{SourceTable="staticobject_spawn"};return x;}));
Test("roster_canonical_hash_cannot_replace_binary",()=>RejectRoster(x=>{x[0]=x[0]with{BinarySpawnRowSha256=registry.Monsters[x[0].EntityId].CanonicalDecodedSpawnSha256};return x;}));
Test("roster_wrong_spawn_rejected_before_genesis",()=>RejectRoster(x=>{x[0]=x[0]with{SpawnId=201};return x;}));
Test("roster_wrong_map_rejected_before_genesis",()=>RejectRoster(x=>{x[0]=x[0]with{MapId=3};return x;}));
Test("roster_wrong_position_rejected_before_genesis",()=>RejectRoster(x=>{x[0]=x[0]with{X=x[0].X+0.01};return x;}));
Test("roster_dead_rejected_before_genesis",()=>RejectRoster(x=>{x[0]=x[0]with{Alive=false};return x;}));
Test("roster_nonfresh_generation_rejected_before_genesis",()=>RejectRoster(x=>{x[0]=x[0]with{Generation=2};return x;}));
Test("registry_byte_mutation_refused",()=>{var b=File.ReadAllBytes(args[0]);b[^2]^=1;bool rejected=false;try{VerifiedMonsterRegistry.Load(b);}catch(InvalidDataException){rejected=true;}Need(rejected);});
Test("null_geometry_no_default_allow",()=>{bool rejected=false;try{WorldCombatCore.CreateFresh(registry,Roster(),5,"test-character",new Journal(),null!,new Clock());}catch(ArgumentNullException){rejected=true;}Need(rejected);});
Test("null_journal_no_inmemory_default",()=>{bool rejected=false;try{WorldCombatCore.CreateFresh(registry,Roster(),5,"test-character",null!,new Geometry(),new Clock());}catch(ArgumentNullException){rejected=true;}Need(rejected);});
Test("unpaired_surrogate_character_id_refused",()=>{var j=new Journal();bool rejected=false;try{using var c=WorldCombatCore.CreateFresh(registry,Roster(),5,new string((char)0xd800,1),j,new Geometry(),new Clock());}catch(InvalidDataException){rejected=true;}catch(ArgumentException){rejected=true;}Need(rejected&&j.Mutations.Count==0,"non-scalar UTF16 reached serialized identity");});

Test("valid_unicode_identity_lossless",()=>{var j=new Journal();using var c=WorldCombatCore.CreateFresh(registry,Roster(),5,"侠客😀é",j,new Geometry(),new Clock());Need(c.Snapshot().CharacterId=="侠客😀é"&&JsonSerializer.Deserialize<CombatSnapshot>(JsonSerializer.Serialize(c.Snapshot()))!.CharacterId=="侠客😀é");});
Test("forged_identical_receipt_not_owned",()=>{using var f=New();f.Bind();WorldCombatCore.DeathReceipt? original=null;for(int i=0;i<4;i++){original=f.Hit().Death;f.Time.Now+=750;}var m=f.Journal.Mutations.Last();var forged=new WorldCombatCore.DeathReceipt(m,25);Need(original is not null&&original.DeathId==forged.DeathId&&f.Core.OwnsDeath(original)&&!f.Core.OwnsDeath(forged));});
Test("observed_commit_time_is_server_time",()=>{using var f=New();Need(f.Journal.Mutations[0].ObservedAtMilliseconds==0);f.Bind();f.Time.Now=1234;Need(f.Hit().Code=="Committed");var m=f.Journal.Mutations[^1];Need(m.ObservedAtMilliseconds==1234&&m.After.LastAcceptedAttackAtMilliseconds==1234);Need(NewCombatPolicy.Hash(m with{MutationSha256=""})==m.MutationSha256);});
Console.WriteLine(JsonSerializer.Serialize(new{status=failures==0?"PASS":"FAIL",passed=results.Count-failures,failed=failures,tests=results,scope="Independent in-process core tests using fake journal and fake geometry; not real persistence or native geometry"},new JsonSerializerOptions{WriteIndented=true}));return failures==0?0:1;
sealed class Clock:TimeProvider{public long Now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>Now;}
sealed class Geometry:IServerHitGeometry{public Func<HitSegment,bool>? Callback;public bool Admits(HitSegment s)=>Callback?.Invoke(s)??true;}
sealed class Journal:ICombatJournal{public List<CombatMutation> Mutations=new();public Func<CombatMutation,JournalAcknowledgement>? Reply;public JournalAcknowledgement Commit(CombatMutation p){var r=Reply?.Invoke(p)??new(JournalStatus.Committed,p.MutationSha256,p.AfterCheckpoint);if(r.Status==JournalStatus.Committed)Mutations.Add(p);return r;}}
sealed class Fixture:IDisposable
{
 public readonly Clock Time=new();public readonly Journal Journal=new();public readonly Geometry Geometry=new();public readonly WorldCombatCore Core;public readonly MonsterIdentity Target;public WorldCombatCore.OwnerHandle? Owner;long seq;
 public Fixture(VerifiedMonsterRegistry registry){Target=registry.Monsters.Values.OrderBy(x=>x.EntityId).First();var roster=registry.Monsters.Values.Select(x=>new RuntimeMonsterObservation(x.EntityId,x.SpawnId,x.MapId,x.PrototypeId,x.Role,x.SourceTable,x.BinarySpawnRowSha256,x.X,x.Y,x.Z,1,true)).ToArray();Core=WorldCombatCore.CreateFresh(registry,roster,5,"test-character",Journal,Geometry,Time);}
 public void Bind(double offset=0){Owner=Core.BindAuthenticatedOwner("test-character");if(!Core.UpdateOwner(Owner,1,5,1,Target.X+offset,Target.Z,true))throw new Exception("bindupdate");}
 public AttackIntent Intent(){var t=Core.Snapshot().Targets[0];return new(++seq,5,1,Target.EntityId,t.Generation,t.Revision);}
 public AttackOutcome Hit()=>Core.Attack(Owner!,Intent());public void Dispose()=>Core.Dispose();
}
