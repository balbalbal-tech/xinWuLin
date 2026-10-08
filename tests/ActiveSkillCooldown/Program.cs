using System.Text.Json;
using System.Text;
using System.Security.Cryptography;
using Jianxia2.Client.Business;
using Jianxia2.Shared;

if(args.Length!=3)throw new ArgumentException("ROOT MAPS NEW_REPORT");
var checks=new List<string>();
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks.Add(label);Console.WriteLine("PASS "+label);}
using(var source=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(args[0],"docs/original-skill-state/source-manifest.json"))))
{
 Check(source.RootElement.GetProperty("commit").GetString()=="28a9d045635b830e32b03ef55364de13c1c4f6d8","pinned_original_client_identity");
 foreach(var item in source.RootElement.GetProperty("files").EnumerateArray())
 {
  byte[] bytes=File.ReadAllBytes(Path.Combine(args[0],"docs/original-skill-state/source",item.GetProperty("path").GetString()!));
  byte[] header=Encoding.ASCII.GetBytes("blob "+bytes.Length+"\0");
  Check(Convert.ToHexString(SHA1.HashData(header.Concat(bytes).ToArray())).ToLowerInvariant()==item.GetProperty("sha").GetString()&&Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()==item.GetProperty("sha256").GetString(),"exact_original_blob_"+item.GetProperty("path").GetString());
 }
}
long clock=1000;var gate=new ActiveSkillCooldown(()=>clock);
var sample=new ActiveSkillState{CharacterId=1,Generation=1,Revision=2,ServerTimeMs=10000,CooldownUntilMs=11400};
Check(!gate.Ready,"no_initial_snapshot_no_cast");
Check(gate.Observe(sample)&&gate.RemainingMs==1400&&!gate.Ready,"source_realtime_remaining_projection");
clock+=400;Check(gate.RemainingMs==1000,"monotonic_countdown");
Check(gate.Observe(sample)&&gate.RemainingMs==1000,"duplicate_snapshot_does_not_restart_cooldown");
clock-=100;Check(gate.RemainingMs==1000,"monotonic_regression_does_not_reverse_countdown");
clock+=100;
Check(!gate.Observe(sample with{ServerTimeMs=9999})&&gate.RemainingMs==1000,"stale_timestamp_does_not_shorten_cooldown");
Check(!gate.Observe(sample with{Revision=1})&&!gate.Observe(sample with{CooldownUntilMs=11000}),"stale_revision_and_shorter_deadline_rejected");
Check(!gate.Observe(sample with{CharacterId=2})&&!gate.Observe(sample with{Generation=2}),"owner_change_requires_explicit_retirement");
Check(gate.Observe(sample with{ServerTimeMs=11000})&&gate.RemainingMs==1000,"new_sample_cannot_shorten_existing_monotonic_projection");
clock+=1000;Check(gate.Ready,"expiry_only_opens_gate");
gate.Clear();Check(!gate.Ready,"close_disconnect_retirement_requires_fresh_snapshot");
Check(gate.Observe(sample with{ServerTimeMs=11399})&&gate.RemainingMs==1&&!gate.Ready,"reconnect_remaining_one_ms_still_blocks");
clock++;Check(gate.Ready,"one_ms_boundary");
gate.Clear();Check(gate.Observe(sample with{ServerTimeMs=long.MaxValue-1,CooldownUntilMs=long.MaxValue})&&gate.RemainingMs==1,"int64_boundary_safe");

string temp=Path.Combine(Path.GetTempPath(),"skill-cooldown-"+Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(temp);
try
{
 await using var f=new ActiveHostFixture(Path.GetFullPath(args[0]),args[1],temp,seed:1);await f.Host.StartAsync();
 var auth=ActiveHostFixture.Credentials();await using var c=await f.Register(auth);
 var created=await ActiveHostFixture.Create(c,ActiveHostFixture.Intent("冷却回包验证"));
 Check(created.Accepted&&created.Saved,"real_ordinary_creation");await ActiveHostFixture.Select(c,created.CharacterId);
 async Task<ActiveSkillState> View(ActiveHostWire peer)=>(await peer.Call(ActiveSkillOp.StateRequest,new EmptyRequest())).Json<ActiveSkillState>();
 ActiveSkillCastRequest Intent(ActiveSkillState s)=>new(){CastSequence=s.NextCastSequence,ExpectedRevision=s.Revision,CasterGeneration=s.Generation,TargetId=s.Target!.EntityId,TargetGeneration=s.Target.Generation,TargetRevision=s.Target.Revision,SkillId=35,SkillLevel=1};
 Check(!(await View(c)).Enabled,"ordinary_character_has_no_skill_grant");
 string ping=Guid.NewGuid().ToString("N");f.Host.BeforeHandle=p=>{if(p.Opcode!=Op.Ping||p.Json<EmptyRequest>().RequestId!=ping)return;f.Host.BeforeHandle=null;f.Host.ActiveSkills!.PrepareIsolatedQa(created.CharacterId,10);};
 await c.Call(Op.Ping,new EmptyRequest{RequestId=ping});
 gate.Clear();clock=0;var state=await View(c);Check(gate.Observe(state)&&gate.Ready,"actual_tcp_initial_authority");
 var intent=Intent(state) with{RequestId="cooldown-accepted"};var accepted=(await c.Call(ActiveSkillOp.Cast,intent)).Json<ActiveSkillReply>();
 Check(accepted.Accepted&&gate.Observe(accepted.State!)&&!gate.Ready&&gate.RemainingMs==1400,"actual_tcp_accepted_cast_seeds_existing_host_cooldown");
 var replay=(await c.Call(ActiveSkillOp.Cast,intent)).Json<ActiveSkillReply>();
 clock=100;Check(replay.WasReplay&&gate.Observe(replay.State!)&&gate.RemainingMs==1300&&replay.State!.Gas==9,"actual_duplicate_accepted_reply_no_restart_or_debit");
 f.Clock.Advance(TimeSpan.FromMilliseconds(400));clock=400;
 for(int i=0;i<100;i++){state=await View(c);if(state.PendingCastId.Length==0)break;await Task.Delay(20);}
 Check(state.PendingCastId.Length==0&&state.Target!.Hp==71&&gate.Observe(state)&&gate.RemainingMs==1000,"actual_impact_does_not_finish_cooldown");
 var refusedIntent=Intent(state) with{RequestId="cooldown-refused"};var denied=(await c.Call(ActiveSkillOp.Cast,refusedIntent)).Json<ActiveSkillReply>();
 Check(!denied.Accepted&&denied.Code=="active_cooldown"&&gate.Observe(denied.State!)&&gate.RemainingMs==1000,"actual_refused_cast_preserves_cooldown_and_authority");
 await c.Call(Op.Logout,new EmptyRequest());gate.Clear();Check(!gate.Ready,"logout_clears_gate_without_allowing_cast");
 await using var resumed=await f.Login(auth);await ActiveHostFixture.Select(resumed,created.CharacterId);
 state=await View(resumed);Check(gate.Observe(state)&&!gate.Ready&&gate.RemainingMs==1000,"real_relogin_restores_remaining_server_cooldown");
 f.Clock.Advance(TimeSpan.FromMilliseconds(999));clock=1399;Check(!gate.Ready&&gate.RemainingMs==1,"real_cooldown_last_ms_blocks_input");
 var boundary=(await resumed.Call(ActiveSkillOp.Cast,Intent(state))).Json<ActiveSkillReply>();Check(!boundary.Accepted&&boundary.Code=="active_cooldown","server_still_rejects_last_ms_even_if_client_bypassed");
 f.Clock.Advance(TimeSpan.FromMilliseconds(1));clock=1400;Check(gate.Ready,"input_unblocks_at_projected_boundary");
 state=await View(resumed);var next=(await resumed.Call(ActiveSkillOp.Cast,Intent(state))).Json<ActiveSkillReply>();
 Check(next.Accepted&&next.State!.Gas==8&&gate.Observe(next.State)&&!gate.Ready,"new_explicit_input_casts_once_then_relocks");
 Check(!gate.Observe(accepted.State!)&&!gate.Ready,"prior_cast_snapshot_cannot_shorten_new_cooldown");
 // Walk away through the actual click-movement protocol; no direct actor or
 // target positioning is used to manufacture the out-of-range rejection.
 f.Clock.Advance(TimeSpan.FromMilliseconds(1400));clock=2800;
 for(int i=0;i<100;i++){state=await View(resumed);if(state.PendingCastId.Length==0)break;await Task.Delay(20);}
 var movement=await ActiveHostFixture.State(resumed);
 var walked=(await resumed.Call(AdventureMovementOp.Move,ActiveHostFixture.Move(movement,ActiveHostFixture.Target("weapons")))).Json<AdventureMovementReply>();
 Check(walked.Accepted,"real_click_movement_after_cast");movement=walked.State!;
 for(int i=0;i<100&&Vec3.Distance(movement.Position,state.Target!.Position)<=6;i++)movement=await f.Step(resumed,movement);
 Check(Vec3.Distance(movement.Position,state.Target!.Position)>6,"real_authoritative_movement_leaves_target_range");
 var stopped=(await resumed.Call(AdventureMovementOp.Stop,ActiveHostFixture.Stop(movement))).Json<AdventureMovementReply>();
 Check(stopped.Accepted&&!stopped.State!.Moving,"real_click_movement_stop");
 gate.Clear();Check(!gate.Ready,"movement_local_retirement_does_not_keep_cast_intent");
 state=await View(resumed);Check(gate.Observe(state)&&gate.Ready,"fresh_movement_snapshot_reconciles_expired_cooldown");
 var outside=(await resumed.Call(ActiveSkillOp.Cast,Intent(state))).Json<ActiveSkillReply>();
 Check(!outside.Accepted&&outside.Code=="active_new_target_range_policy"&&outside.State!.Gas==state.Gas&&outside.State.Target!.Hp==state.Target!.Hp,"actual_tcp_out_of_range_rejection_without_debit_or_damage");

}
finally{Directory.Delete(temp,true);}
Directory.CreateDirectory(args[2]);File.WriteAllText(Path.Combine(args[2],"report.json"),JsonSerializer.Serialize(new{passed=true,count=checks.Count,checks,transport="Actual authenticated production BusinessServer TCP",originalGsExecuted=false,ordinarySkillAcquisition=false},new JsonSerializerOptions{WriteIndented=true}));
