using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Shared;

// This executes only the linked production pure lifetime policy with DTO inputs.
// It does not instantiate the network facade, engine, server, or save owner.
int checks=0;
var names=new List<string>();
void Check(bool condition,string name)
{if(!condition)throw new InvalidOperationException(name);checks++;names.Add(name);}
const long expires=2_000_000_060_000;
var task=new StarterStoryTaskState(261,"fixture","yesou","yesou",false,false,true,true,false,"","starter_task_not_accepted",[],[]);
var menu=new StarterStoryMenu(new string('a',64),1,1,1,"yesou","fixture",24849,1,expires,[task]);
var inventory=new StarterStoryInventoryContext(new string('b',64),1,1,1,expires);
var reply=new StarterStoryReply{TaskFlowVersion=MobileTaskFlowContract.Version,Menu=menu};
bool Retires(StarterStoryReply? value,bool source,bool pending,long now)=>MobileStarter261SessionLifetime.ShouldRetire(value,source,pending,now);
byte[] before=WireJson.Encode(reply);
foreach(bool source in new[]{false,true})
{
 string profile=source?"source_world":"standard_mobile_v4";
 Check(!Retires(null,source,false,expires),profile+"_null_reply_no_expiry");
 Check(!Retires(new(),source,false,expires),profile+"_no_menu_no_inventory_no_expiry");
 Check(!Retires(reply,source,false,expires-1),profile+"_ready_one_ms_before");
 Check(Retires(reply,source,false,expires),profile+"_ready_at_exact_expiry");
 Check(Retires(reply,source,false,expires+1),profile+"_ready_after_expiry");
 Check(!Retires(reply,source,false,expires-1)&&Retires(reply,source,false,expires),profile+"_render_then_submit_boundary");
 Check(!Retires(reply,source,true,expires),profile+"_inflight_old_menu_does_not_retire_request");
 Check(!Retires(reply with{InventoryContext=inventory},source,true,expires+1),profile+"_inflight_old_menu_inventory_does_not_retire_request");
 var acknowledged=reply with{RequestId="correlated-fixture-input",RequestOpcode=StarterStoryOp.Accept,
     Menu=menu with{Session=new string('c',64),Revision=2,ExpiresUnixMs=expires+60_000}};
 Check(!Retires(acknowledged,source,false,expires+1),profile+"_new_receipt_menu_survives_old_expiry");
 Check(Retires(acknowledged,source,false,expires+60_000),profile+"_new_menu_owns_its_own_expiry");
 Check(!Retires(reply with{Menu=null},source,false,expires+1),profile+"_closed_snapshot_has_no_old_lease");
 Check(!Retires(reply with{Menu=menu with{Session=new string('d',64),ExpiresUnixMs=expires+120_000}},source,false,expires+60_000),profile+"_reopen_uses_new_expiry_not_old");
 Check(!Retires(reply with{Menu=menu with{ExpiresUnixMs=long.MaxValue}},source,false,long.MaxValue-1),profile+"_large_time_no_arithmetic_overflow");
 Check(Retires(reply with{Menu=menu with{ExpiresUnixMs=0}},source,false,expires),profile+"_zero_expiry_fails_closed");
}
Check(!Retires(reply,false,false,expires-1),"ordinary_v4_absent_inventory_does_not_expire_early");
Check(!Retires(reply with{Menu=null,InventoryContext=inventory},false,false,expires),"inventory_only_scope_not_extended_to_standard_mobile");
Check(Retires(reply with{Menu=null,InventoryContext=inventory},true,false,expires),"source_world_inventory_only_expiry_preserved");
Check(!Retires(reply with{Menu=null,InventoryContext=inventory},true,true,expires),"source_world_pending_inventory_does_not_retire_request");
Check(!Retires(reply with{InventoryContext=inventory with{ExpiresUnixMs=expires-10}},false,false,expires-1),"standard_mobile_future_menu_ignores_separate_inventory_lease");
Check(Retires(reply with{InventoryContext=inventory with{ExpiresUnixMs=expires-10}},true,false,expires-1),"source_world_future_menu_expired_inventory_retires");
Check(Retires(reply with{TaskFlowVersion=0},false,false,expires),"legacy_261_finite_menu_also_expires");
Check(!Retires(reply with{TaskFlowVersion=0},false,true,expires),"legacy_261_pending_also_preserved");
Check(MobileStarter261SessionLifetime.HasRequiredSnapshot(StarterStoryOp.StateRequest,null),"explicit_state_query_can_recover_without_snapshot");
foreach(ushort opcode in new[]{StarterStoryOp.Open,StarterStoryOp.Accept,StarterStoryOp.Finish,StarterStoryOp.Equip,StarterStoryOp.Unequip,StarterStoryOp.Close})
{
 Check(!MobileStarter261SessionLifetime.HasRequiredSnapshot(opcode,null),"second_tick_retired_snapshot_blocks_opcode_"+opcode);
 Check(MobileStarter261SessionLifetime.HasRequiredSnapshot(opcode,reply),"current_snapshot_does_not_add_opcode_gate_"+opcode);
}
Check(before.SequenceEqual(WireJson.Encode(reply)),"policy_does_not_mutate_reply_or_tasks");
Console.WriteLine(JsonSerializer.Serialize(new{status="MOBILE_TASK_MENU_LIFETIME_PURE_PASS",checks,names,
 sharedAssemblySha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(typeof(StarterStoryReply).Assembly.Location))).ToLowerInvariant(),
 actualFacadeExecuted=false,engineStarted=false,networkStarted=false,hostStarted=false,grantExecuted=false,saveExecuted=false}));
