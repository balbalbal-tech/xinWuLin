using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
using U=Jianxia2.Client.UI;
int checks=0;
void Check(bool value,string name){if(!value)throw new Exception(name);Console.WriteLine("PASS "+name);checks++;}
var c=new NewManualClientContext(1,101,1,1,1);
var s=new NewConfiguredManualLevelClientState();
Check(s.DisplayState(c) is null,"unauthenticated_unknown_not_zero");
s.Authenticate(c);Check(s.DisplayState(c) is null,"authenticated_without_reply_unknown");
var q=s.Read(c)!;
var value=new NewManualLevelState(new("career2-test",101,1,1,1,4,new string('a',64)),5,
 NewConfiguredManualLevelProtocol.StorageProfile,NewConfiguredManualLevelProtocol.UiContractId,
 NewConfiguredManualLevelProtocol.Policy,NewConfiguredManualLevelProtocol.TableSha256,1,2,70,10,60,20);
s.Receive(NewConfiguredManualLevelProtocol.State,new(q.RequestId,true,"state",value),c);
Check(s.DisplayState(c)==value,"display_exact_server_snapshot");
Check(s.DisplayState(c)!.Available==60&&s.DisplayState(c)!.Earned==70,"ledger_available_not_earned");
var moved=c with{WorldRevision=2};
Check(s.DisplayState(moved)==value,"same_owner_new_pose_last_confirmed_display");
Check(s.AuthenticatedCharacterId(moved) is null,"display_does_not_grant_current_pose_owner_authority");
Check(s.DisplayState(c with{LocalConnection=2}) is null,"different_local_connection_hidden");
Check(s.DisplayState(c with{ServerConnection=102}) is null,"different_server_connection_hidden");
Check(s.DisplayState(c with{MapId=3}) is null,"different_map_hidden");
Check(s.DisplayState(c with{MapEpoch=2}) is null,"different_map_epoch_hidden");
Check(s.DisplayState(c with{WorldRevision=0}) is null,"invalid_pose_hidden");
var invalidIntent=new U.NewManualLevelIntent(new("career2-test",1,1,1,1,4,new string('a',64)),Guid.NewGuid().ToString("N"));
Check(s.Confirm(moved,invalidIntent) is null,"display_has_no_upgrade_capability");
var read2=s.Read(moved)!;s.Receive(NewConfiguredManualLevelProtocol.State,new(read2.RequestId,false,"world_or_owner",null),moved);
Check(s.DisplayState(moved)==value,"nonfatal_rejected_read_preserves_same_owner_last_confirmed");
Check(s.DisplayState(moved with{MapEpoch=2}) is null,"rejected_read_does_not_preserve_cross_epoch_display");
s.Invalidate();Check(s.DisplayState(c) is null,"disconnect_invalidates_display");
var next=new NewManualClientContext(2,202,1,2,1);s.Authenticate(next);Check(s.DisplayState(next) is null,"new_owner_does_not_inherit_old_ledger");
var nextRead=s.Read(next)!;var other=value with{Scope=new("career3-test",202,1,2,1,1,new string('b',64)),DerivedLevel=1,Earned=0,Spent=0,Available=0,NextCost=10};
s.Receive(NewConfiguredManualLevelProtocol.State,new(nextRead.RequestId,true,"state",other),next);
Check(s.DisplayState(next)==other,"new_owner_real_zero_accepted_not_unsynchronized");
Check(s.DisplayState(c) is null,"old_owner_not_resurrected");
var bad=s.Read(next)!;bool refused=false;
try{s.Receive(NewConfiguredManualLevelProtocol.State,new(bad.RequestId,true,"state",other with{Available=1}),next);}catch(InvalidDataException){refused=true;}
Check(refused,"invalid_ledger_rejected");Check(s.DisplayState(next) is null,"protocol_fault_clears_display");
Console.WriteLine($"RESULT {checks} PASS; actual state source, simulated accepted replies; no Godot/Main/Host execution");
