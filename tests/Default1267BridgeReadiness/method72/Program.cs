using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using System.Text.Json;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 internal static async Task<int> RunBridgeCases()
 {
  int checks=0;void Check(bool value,string name){checks++;if(!value)throw new Exception(name);Console.WriteLine("CHECK bridge/"+name);}
  void Reject(Action action,string name){bool rejected=false;try{action();}catch(InvalidDataException){rejected=true;}Check(rejected,name);}
  var agreement=new NewDefault1267Agreement(1,NewDefault1267Protocol.Mode,22,NewDefault1267Protocol.Profile,new string('a',64),new string('b',64));
  var row=new NewCharacterDirectoryRow("slot","character","name",1,"policy");
  var p=new NewConfiguredWorldPosition(1,1,1,1,0,0);
  var n=new NewDefault1267Negotiation(1,agreement.Mode,22,agreement.Profile,agreement.ManifestIdentity,agreement.BindingIdentity,row.CharacterId,2,1);
  var initial=new NewDefault1267RootScope(n,"AwaitingRosterAck",null,null);
  var sut=new NewConfiguredWorldMain{options=new("/config","/population","",9007,QuestPolicy:"/quest",All31CombatEnabled:true,ManualLevelEnabled:true){OrdinaryLobbyEnabled=true,Default1267=agreement},position=p,lobbyAdmittedCharacter=row};
  sut.lobbyTransport=sut.connection;sut.ordinaryLife.State=new(new(row.CharacterId,2));sut.manualLevel.AuthenticatedCharacterId=row.CharacterId;
  sut.CreateDefault1267View(new Godot.CanvasLayer());
  Check(sut.connection.Sent.Count==0,"initialization_no_send");
  Reject(sut.RequireDefault1267BridgeComplete,"disabled_stage");
  Reject(sut.RequireDefault1267DirectJoinAllowed,"direct22_presend");
  Check(sut.connection.Sent.Count==0,"direct22_no_packet");
  var handoff=new NewNamedLobbyHandoff{Character=row};
  sut.BeginLobbyGameplay(handoff);
  var selected=sut.lobbyWire!.Captured!;
  Check(selected.Default1267==agreement,"selected_exact_agreement");
  Check(selected.TrainingEquipmentMode==NewTrainingEquipmentProtocol.Default1267Mode,"selected22_equipment");
  Check(selected.AccessToken==""&&selected.DefaultGenericBindingIdentity==new string('c',64)&&selected.CatalogSha256==sut.catalogHash,"selected_empty_token_separate_generic_binding");
  Check(sut.connection.Sent.Count==1,"selected_one_packet_boundary");
  // The handoff consumer is a capture double: this test does NOT prove server authorization.
  var join=new NewConfiguredWorldJoinResult(true,"ok","catalog",p,GuideConnectionGeneration:2){Default1267=initial};
  Reject(()=>sut.AdmitDefault1267JoinIntent(join with{Default1267=initial with{Negotiation=n with{CharacterId="wrong"}}}),"wrong_join_character");
  Reject(()=>sut.AdmitDefault1267JoinIntent(join with{Default1267=initial with{Negotiation=n with{BindingIdentity=new string('d',64)}}}),"wrong_join_binding");
  Reject(()=>sut.AdmitDefault1267JoinIntent(join with{Default1267=initial with{Negotiation=n with{MapEpoch=2}}}),"wrong_join_epoch");
  sut.AdmitDefault1267JoinIntent(join);sut.CompleteDefault1267Join(join);
  Check(sut.default1267State.Pending is null&&!sut.default1267State.IsOpen&&sut.connection.Sent.Count==1,"admit_no_request");
  var root=new NewDefault1267RootScope(n,"Ready",0,new string('c',64));
  sut.ObserveDefault1267World(new(p){Default1267=root});
  Check(sut.default1267State.Open(7,false),"open_verifier");
  var inspect=sut.default1267State.Request("Inspect")!;
  byte[] Reply(NewDefault1267Request q,string status,string phase,long revision,string hash,string token="",int milliseconds=0)=>NewDefault1267ReplyCodec.Encode(new(1,n.Mode,1267,n.ManifestIdentity,n.BindingIdentity,n.CharacterId,n.ConnectionGeneration,n.MapEpoch,q.RequestId,status,"fixture",revision,hash,phase,phase is "Ready" or "Completed"?1:0,phase=="Completed"?650:0,phase=="Completed"?new string('e',64):"",status=="Committed",token,milliseconds,null),n,q.RequestId);
  var lease=new NewKillTaskInboundLease(sut.connection,1,1);
  sut.ReceiveDefault1267OrOther(lease,new(NewDefault1267Protocol.Response,Reply(inspect,"Snapshot","Ready",0,new string('c',64))));
  var begin=sut.default1267State.Request("BeginSubmit")!;
  sut.ReceiveDefault1267OrOther(lease,new(NewDefault1267Protocol.Response,Reply(begin,"Capability","Ready",0,new string('c',64),new string('f',64),10000)));
  var submit=sut.default1267State.Request("ExecuteSubmit")!;
  await sut.SendDefault1267(submit);
  Check(sut.connection.Sent.Last().Opcode==NewDefault1267Protocol.Request,"real_bridge_63075");
  var before=sut.default1267State.Pending;sut.CloseDefault1267();
  Check(ReferenceEquals(before,sut.default1267State.Pending)&&!sut.default1267State.IsOpen,"close_retains_mutation");
  sut.ClearDefault1267World();Check(ReferenceEquals(before,sut.default1267State.Pending),"clear_scope_retains_flight");
  var committed=new Packet(NewDefault1267Protocol.Response,Reply(submit,"Committed","Completed",1,new string('d',64)));
  sut.ReceiveDefault1267OrOther(lease with{LocalGeneration=0},committed);
  Check(sut.manualLevel.RefreshRequests==0&&sut.default1267State.Pending is not null,"stale_lease_dropped");
  sut.ReceiveDefault1267OrOther(lease,committed);
  Check(sut.manualLevel.RefreshRequests==1&&!sut.default1267State.IsOpen&&sut.default1267State.Pending is null,"late_commit_one_signal_no_reopen");
  Reject(()=>sut.ReceiveDefault1267OrOther(lease,committed),"duplicate_is_unknown_reply_not_ignore");
  Check(sut.manualLevel.RefreshRequests==1,"duplicate_no_second_signal");
  sut.ObserveDefault1267World(new(p){Default1267=root with{RootRevision=1,RootSha256=new string('d',64)}});
  Reject(()=>sut.ObserveDefault1267World(new(p){Default1267=root}),"old_root_fail_closed");
  sut.gracefulExitStarted=true;int count=sut.connection.Sent.Count;sut.RequestDefault1267("Inspect");
  Check(sut.connection.Sent.Count==count&&sut.default1267State.Pending is null,"graceful_no_new_send");
  sut.gracefulExitStarted=false;sut.RetireDefault1267Session();
  Check(sut.admittedDefault1267 is null&&sut.default1267State.Pending is null,"auth_retire");
  return checks;
 }
}
public static class Program
{
 public static async Task Main(){int parser=NewDefault1267LaunchIntentCases.Run();int bridge=await NewConfiguredWorldMain.RunBridgeCases();int manual=NewConfiguredWorldMain.RunManualOwnerCases();Console.WriteLine($"PASS parser={parser} bridge={bridge} manual={manual}");}
}
