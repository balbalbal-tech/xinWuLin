using System.Net;
using System.Net.Sockets;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.BusinessHost.SourceItems;
using G=XinWuLin.GenericNewQuest;
internal static class WireChecks
{
 internal static async Task Run(NewCombinedCharacterWorldRootFactory factory,string path,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population)
 {
  int checks=0;void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS combined_wire_"+label);}
  var valid=new NewCombinedEquipmentRequest(1,NewCombinedEquipmentProtocol.Mode,1,NewCombinedOperation.Cancel,NewCombinedAction.None,-1,"","",0,Guid.Empty);
  var canonical=NewCombinedEquipmentProtocol.Encode(valid);Check(NewCombinedEquipmentProtocol.Decode(canonical)==valid,"canonical_request_roundtrip");
  foreach(var invalid in new[]{System.Text.Encoding.UTF8.GetBytes(" "+System.Text.Encoding.UTF8.GetString(canonical)),System.Text.Encoding.UTF8.GetBytes(System.Text.Encoding.UTF8.GetString(canonical).Replace("combined","multipart")),new byte[769],System.Text.Encoding.UTF8.GetBytes("{}")})
  {bool rejected=false;try{_=NewCombinedEquipmentProtocol.Decode(invalid);}catch(Exception e)when(e is InvalidDataException or System.Text.Json.JsonException){rejected=true;}Check(rejected,"malformed_request_rejected");}
  Check(!NewCombinedEquipmentProtocol.Shape(new(1,NewCombinedEquipmentProtocol.Mode,1,NewCombinedOperation.Prepare,NewCombinedAction.Claim,1,new string('a',64),new string('b',64),1,Guid.Empty)),"claim_cannot_supply_item_identity");
  // A wrong profile identity is rejected before the selection can authorize a root.
  foreach(bool wrongIdentity in new[]{true,false})
  {
   using var directory=NewOrdinaryCharacterDirectory.Open(path,factory);using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(25));
   using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();var accepting=listener.AcceptTcpClientAsync(stop.Token);using var client=new TcpClient();await client.ConnectAsync(IPAddress.Loopback,((IPEndPoint)listener.LocalEndpoint).Port,stop.Token);using var server=await accepting;
   var stream=client.GetStream();var hostStream=server.GetStream();
   async Task Serve()
   {
    using var selected=await NewCombinedLobbySelection.AcceptAsync(hostStream,directory,factory,stop.Token)??throw new Exception("selected_root_missing");
    var save=selected.Game.WorldSave;var before=save.Aggregate.Read();var position=save.Position with{MapEpoch=save.Position.MapEpoch+1,Revision=save.Position.Revision+1};object gate=new();
    using var route=await CombinedSelectedFrameRoute.AcceptSelectedAsync(hostStream,save,selected.Authorization,gate,catalog,population,()=>position,()=>true,stop.Token);
    if(wrongIdentity){Check(route is null&&save.OwnerLease is null&&save.Aggregate.Read().AggregateSha256==before.AggregateSha256,"wrong_identity_no_entry");return;}
    if(route is null)throw new Exception("wire_route_missing");
    var entered=save.Aggregate.Read();
    while(await route.ProcessNextAsync(stop.Token)){}
    var final=save.Aggregate.Read();
    Check(final.MultiEquipment!.Locations[0]=="bag:0"&&final.MultiEquipment.Moves!.Value.Length==2,"actual_store_two_atomic_moves");
    Check(final.TotalExperience==entered.TotalExperience&&G.Policy.Hash(final.ReviewedGuides1267)==G.Policy.Hash(entered.ReviewedGuides1267)&&G.Policy.Hash(final.GenericRoot)==G.Policy.Hash(entered.GenericRoot),"shared_root_other_partitions_unchanged");
   }
   var serving=Serve();
   async Task<NewCharacterLobbyResult> Lobby(NewCharacterLobbyRequest request)
   {await FrameCodec.WriteJsonAsync(stream,NewOrdinaryCharacterLobbyProtocol.Request,request,stop.Token);var packet=await FrameCodec.ReadAsync(stream,stop.Token);return NewOrdinaryCharacterLobbyProtocol.DecodeResult(packet!.Payload);}
   var auth=await Lobby(new(1,NewOrdinaryCharacterLobbyProtocol.Mode,1,NewCharacterLobbyOperation.Authenticate,Credential:new string('a',64)));var listing=auth.Listing!;
   var selectedReply=await Lobby(new(1,NewOrdinaryCharacterLobbyProtocol.Mode,2,NewCharacterLobbyOperation.Select,SessionId:auth.SessionId,DirectoryId:listing.DirectoryId,DirectoryRevision:listing.Revision,SlotId:listing.Rows.Single().SlotId));
   var join=new NewCombinedSelectionJoin(1,NewCombinedEquipmentProtocol.Mode,wrongIdentity?MultiPartEquipmentSessionFactory.IdentitySha256:CombinedSelectedFrameRoute.IdentitySha256,selectedReply.Selection!.SelectionId);
   var encoded=NewCombinedEquipmentProtocol.EncodeJoin(join);
   bool rejectedOld=false;try{_=NewMultiPartEquipmentProtocol.DecodeJoin(encoded);}catch(Exception e)when(e is InvalidDataException or System.Text.Json.JsonException){rejectedOld=true;}Check(rejectedOld,"old15_codec_rejects_new_mode");
   await FrameCodec.WriteAsync(stream,NewCombinedEquipmentTransport.Join,encoded,stop.Token);var joinedPacket=await FrameCodec.ReadAsync(stream,stop.Token);Check(joinedPacket!.Opcode==NewCombinedEquipmentTransport.JoinReply,"dedicated_join_reply_opcode");var joined=NewCombinedEquipmentProtocol.DecodeJoinReply(joinedPacket.Payload);
   if(wrongIdentity){Check(joined.Code==NewCombinedJoinCode.Rejected&&joined.State is null,"wrong_identity_rejected_reply");await serving;continue;}
   Check(joined.Code==NewCombinedJoinCode.Accepted&&joined.State?.Equipment is{Location:"bag:0"},"real_join_owned_weapon_view");var view=joined.State!.Equipment!;long sequence=0;
   async Task<NewCombinedEquipmentReply> Round(NewCombinedEquipmentRequest request)
   {await FrameCodec.WriteAsync(stream,NewCombinedEquipmentTransport.Request,NewCombinedEquipmentProtocol.Encode(request),stop.Token);var reply=await FrameCodec.ReadAsync(stream,stop.Token);Check(reply!.Opcode==NewCombinedEquipmentTransport.Reply,"dedicated_movement_reply_opcode");return NewCombinedEquipmentProtocol.DecodeReply(reply.Payload);}
   NewCombinedEquipmentRequest Prepare(NewCombinedAction action)=>new(1,NewCombinedEquipmentProtocol.Mode,++sequence,NewCombinedOperation.Prepare,action,view.StoreRevision,view.AggregateSha256,view.InstanceId,view.Generation,Guid.Empty);
   NewCombinedEquipmentRequest Confirm(Guid ticket)=>new(1,NewCombinedEquipmentProtocol.Mode,++sequence,NewCombinedOperation.Confirm,NewCombinedAction.None,-1,"","",0,ticket);
   var prepared=await Round(Prepare(NewCombinedAction.Equip));Check(prepared.Code==NewCombinedReplyCode.Prepared,"prepare_equip");var equipped=await Round(Confirm(prepared.Ticket));Check(equipped.Code==NewCombinedReplyCode.Committed&&equipped.State?.Location=="worn:2","commit_equip");
   var replay=await Round(Confirm(prepared.Ticket));Check(replay.Code==NewCombinedReplyCode.Rejected,"ticket_replay_rejected");
   var stale=await Round(Prepare(NewCombinedAction.Equip));Check(stale.Code==NewCombinedReplyCode.Rejected,"stale_root_rejected");view=equipped.State!;
   var takeoff=await Round(Prepare(NewCombinedAction.Unequip));Check(takeoff.Code==NewCombinedReplyCode.Prepared,"prepare_unequip");var bag=await Round(Confirm(takeoff.Ticket));Check(bag.Code==NewCombinedReplyCode.Committed&&bag.State?.Location=="bag:0"&&bag.State.InstanceId==view.InstanceId&&bag.State.Generation==view.Generation,"commit_unequip_instance_conserved");
   view=bag.State!;var repeatClaim=await Round(new(1,NewCombinedEquipmentProtocol.Mode,++sequence,NewCombinedOperation.Prepare,NewCombinedAction.Claim,view.StoreRevision,view.AggregateSha256,"",0,Guid.Empty));Check(repeatClaim.Code==NewCombinedReplyCode.Rejected,"second_claim_rejected_authoritatively");
   client.Close();await serving;
  }
  using var cold=NewOrdinaryCharacterDirectory.Open(path,factory);var owner=cold.Authenticate(new string('a',64));var l=cold.List(owner);using var game=cold.OpenGameplay(owner,cold.Select(owner,l.Revision,l.Rows.Single().SlotId));var root=game.WorldSave.Aggregate.Read();Check(root.MultiEquipment!.Moves!.Value.Length==2&&root.MultiEquipment.Locations[0]=="bag:0","cold_store_preserves_wire_moves");
  Console.WriteLine($"COMBINED_WIRE {checks} checks passed");
 }
}
