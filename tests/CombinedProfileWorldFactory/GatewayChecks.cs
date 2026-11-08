using System.Net;
using System.Net.Sockets;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.BusinessHost.SourceItems;
internal static class GatewayChecks
{
 internal static async Task Run(NewCombinedCharacterWorldRootFactory factory,NewMultiPartCharacterWorldRootFactory old15,string parent,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population)
 {
  string credential=new('a',64);using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(25));
  using(var denyDirectory=NewOrdinaryCharacterDirectory.CreateFresh(Path.Combine(parent,"denials"),factory,credential))
  {
   using(var unread=new MemoryStream())
   {
    bool rejected=false;try{_=await NewMultiPartLobbySelection.AcceptAsync(unread,denyDirectory,old15,stop.Token);}catch(InvalidDataException){rejected=true;}
    if(!rejected||unread.Position!=0)throw new Exception("old_gateway_profile_gate");
   }
   foreach(bool wrongCredential in new[]{false,true})
   {
    using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();var accept=listener.AcceptTcpClientAsync(stop.Token);using var client=new TcpClient();await client.ConnectAsync(IPAddress.Loopback,((IPEndPoint)listener.LocalEndpoint).Port,stop.Token);using var server=await accept;
    var serving=NewCombinedLobbySelection.AcceptAsync(server.GetStream(),denyDirectory,factory,stop.Token);
    var request=wrongCredential?new NewCharacterLobbyRequest(1,NewOrdinaryCharacterLobbyProtocol.Mode,1,NewCharacterLobbyOperation.Authenticate,Credential:new string('b',64)):new NewCharacterLobbyRequest(1,NewOrdinaryCharacterLobbyProtocol.Mode,1,NewCharacterLobbyOperation.List,SessionId:new string('c',32),DirectoryId:denyDirectory.List(denyDirectory.Authenticate(credential)).DirectoryId);
    await FrameCodec.WriteJsonAsync(client.GetStream(),NewOrdinaryCharacterLobbyProtocol.Request,request,stop.Token);var packet=await FrameCodec.ReadAsync(client.GetStream(),stop.Token);var reply=NewOrdinaryCharacterLobbyProtocol.DecodeResult(packet!.Payload);
    if(reply.Accepted||await serving is not null)throw new Exception("unauthorized_gateway");
    Console.WriteLine("PASS actual_combined_gateway_rejects_"+(wrongCredential?"wrong_credential":"preauth_request"));
   }
  }
  foreach(bool fault in new[]{false,true})
  {
   string path=Path.Combine(parent,fault?"create-fault":"create-idempotent");Guid op=Guid.NewGuid();NewCharacterCreationOutcome? committed=null;
   using(var directory=NewOrdinaryCharacterDirectory.CreateFresh(path,factory,credential,faults:fault?p=>{if(p==NewCharacterDirectoryFaultPoint.AfterRootBeforeReceipt)throw new IOException("test_injected_after_root");}:null))
   {
    var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
    try
    {
     var accepting=listener.AcceptTcpClientAsync(stop.Token);using var client=new TcpClient();await client.ConnectAsync(IPAddress.Loopback,((IPEndPoint)listener.LocalEndpoint).Port,stop.Token);using var server=await accepting;
     var serving=NewCombinedLobbySelection.AcceptAsync(server.GetStream(),directory,factory,stop.Token);
     bool duplicate=false;try{_=await NewCombinedLobbySelection.AcceptAsync(server.GetStream(),directory,factory,stop.Token);}catch(InvalidOperationException){duplicate=true;}if(!duplicate)throw new Exception("duplicate_reader");
     using(var other=NewOrdinaryCharacterDirectory.CreateFresh(Path.Combine(parent,"other"+fault),old15,credential))
     {
      bool cross=false;try{_=await NewMultiPartLobbySelection.AcceptAsync(server.GetStream(),other,old15,stop.Token);}catch(InvalidOperationException){cross=true;}if(!cross)throw new Exception("cross_profile_second_reader");
     }
     Console.WriteLine("PASS actual_gateway_one_reader_across_profiles");
     long sequence=0;string? session=null;string? id=null;long revision=0;
     async Task<NewCharacterLobbyResult> Round(NewCharacterLobbyOperation operation,Guid? operationId=null,string? name=null,int? career=null)
     {
      bool auth=operation==NewCharacterLobbyOperation.Authenticate;
      var request=new NewCharacterLobbyRequest(1,NewOrdinaryCharacterLobbyProtocol.Mode,++sequence,operation,Credential:auth?credential:null,SessionId:auth?null:session,DirectoryId:auth?null:id,DirectoryRevision:operation==NewCharacterLobbyOperation.ConfirmCreate?revision:null,OperationId:operationId,Name:name,Career:career);
      await FrameCodec.WriteJsonAsync(client.GetStream(),NewOrdinaryCharacterLobbyProtocol.Request,request,stop.Token);var packet=await FrameCodec.ReadAsync(client.GetStream(),stop.Token);
      if(packet?.Opcode!=NewOrdinaryCharacterLobbyProtocol.Result)throw new InvalidDataException("creation_test_reply");return NewOrdinaryCharacterLobbyProtocol.DecodeResult(packet.Payload);
     }
     var auth=await Round(NewCharacterLobbyOperation.Authenticate);session=auth.SessionId;id=auth.Listing!.DirectoryId;revision=auth.Listing.Revision;
     if(!fault)
     {
      var denied=await Round(NewCharacterLobbyOperation.ConfirmCreate,Guid.NewGuid(),"职业测试",4);if(denied.Accepted||denied.Code!="create_rejected")throw new InvalidDataException("combined_unknown_career_must_reject");
      Console.WriteLine("PASS actual_gateway_keeps_combined_career_scope");
     }
     var created=await Round(NewCharacterLobbyOperation.ConfirmCreate,op,"幂等创建",3);
     if(fault)
     {
      if(created.Accepted||created.Code!="outcome_unknown"||!directory.RequiresColdReopen)throw new InvalidDataException("creation_fault_not_unknown");
      bool stopped=false;try{_=await serving;}catch(IOException){stopped=true;}if(!stopped)throw new InvalidDataException("creation_fault_session_continued");
      using(var unread=new MemoryStream())
      {
       bool blocked=false;try{_=await NewCombinedLobbySelection.AcceptAsync(unread,directory,factory,stop.Token);}catch(IOException){blocked=true;}
       if(!blocked||unread.Position!=0)throw new InvalidDataException("faulted_directory_reused");
      }
      Console.WriteLine("PASS actual_gateway_unknown_write_requires_cold_reopen");
     }
     else
     {
      committed=created.Creation;if(!created.Accepted||committed?.State!="Committed")throw new InvalidDataException("creation_not_committed");
      var replay=await Round(NewCharacterLobbyOperation.ConfirmCreate,op,"幂等创建",3);if(!replay.Accepted||replay.Creation!=committed)throw new InvalidDataException("creation_replay_changed_receipt");
      var changed=await Round(NewCharacterLobbyOperation.ConfirmCreate,op,"另一名字",3);if(changed.Accepted)throw new InvalidDataException("creation_replay_changed_payload");
      var outcome=await Round(NewCharacterLobbyOperation.Outcome,op);if(!outcome.Accepted||outcome.Creation!=committed)throw new InvalidDataException("creation_outcome_changed");
      var list=await Round(NewCharacterLobbyOperation.List);if(list.Listing?.Rows.Length!=1||list.Listing.Revision!=committed.Revision)throw new InvalidDataException("creation_duplicate_root");
      var row=list.Listing!.Rows.Single();
      await FrameCodec.WriteJsonAsync(client.GetStream(),NewOrdinaryCharacterLobbyProtocol.Request,new NewCharacterLobbyRequest(1,NewOrdinaryCharacterLobbyProtocol.Mode,++sequence,NewCharacterLobbyOperation.Select,SessionId:session,DirectoryId:id,DirectoryRevision:list.Listing.Revision,SlotId:row.SlotId),stop.Token);
      var selectedPacket=await FrameCodec.ReadAsync(client.GetStream(),stop.Token);var selectedReply=NewOrdinaryCharacterLobbyProtocol.DecodeResult(selectedPacket!.Payload);
      using var selected=await serving??throw new Exception("selection_missing");
      var save=selected.Game.WorldSave;var before=save.Aggregate.Read();
      if(!selectedReply.Accepted||selectedReply.Selection!=selected.Authorization.Result||!save.Aggregate.IsCombinedGuideEquipmentProfile||save.OwnerLease is not null)throw new Exception("selection_not_actual_unentered_root");
      var position=save.Position with{MapEpoch=save.Position.MapEpoch+1,Revision=save.Position.Revision+1};bool active=true;object gate=new();
      void Reject(Action action){try{action();}catch(InvalidOperationException){return;}throw new Exception("map_entry_negative_accepted");}
      Reject(()=>CombinedMapEntrySession.Enter(server.GetStream(),save,selected.Authorization,selectedReply.Selection!.SelectionId,MultiPartEquipmentSessionFactory.IdentitySha256,gate,catalog,population,()=>position,()=>active));
      if(save.OwnerLease is not null||save.Aggregate.Read().AggregateSha256!=before.AggregateSha256)throw new Exception("wrong_identity_consumed_authority");
      Reject(()=>CombinedMapEntrySession.Enter(server.GetStream(),save,selected.Authorization,selectedReply.Selection!.SelectionId,CombinedMapEntrySession.IdentitySha256,gate,catalog,population,()=>position with{X=position.X+1},()=>active));
      if(save.OwnerLease is not null)throw new Exception("wrong_pose_consumed_authority");
      using var entered=CombinedMapEntrySession.Enter(server.GetStream(),save,selected.Authorization,selectedReply.Selection!.SelectionId,CombinedMapEntrySession.IdentitySha256,gate,catalog,population,()=>position,()=>active);
      var current=entered.ReadCurrent();
      if(current.StoreRevision<=before.StoreRevision||current.ConnectionGeneration!=save.ConnectionGeneration||current.Position!=NewConfiguredQuest1201Save.Stored(position)||!current.Maps.ContainsKey((uint)position.ClientMapId))throw new Exception("entry_not_committed_actual_map");
      if(current.TotalExperience!=before.TotalExperience||XinWuLin.GenericNewQuest.Policy.Hash(current.MultiEquipment)!=XinWuLin.GenericNewQuest.Policy.Hash(before.MultiEquipment)||XinWuLin.GenericNewQuest.Policy.Hash(current.ReviewedGuides1267)!=XinWuLin.GenericNewQuest.Policy.Hash(before.ReviewedGuides1267))throw new Exception("entry_changed_gameplay_partitions");
      if(save.AuthorizeDirectorySelection(selected.Authorization,server.GetStream(),selectedReply.Selection.SelectionId,""))throw new Exception("selection_replayed");
      _=entered.WithCurrent((store,lease,journal,expected)=>store.ClaimCombinedTrainingWeapon(lease,expected,Guid.NewGuid().ToString("N")));
      Console.WriteLine("PASS trusted_server_claim_before_later_wire_rejoin");
      position=position with{X=position.X+1};Reject(()=>entered.ReadCurrent());position=save.Position;Reject(()=>entered.ReadCurrent());
      active=false;Reject(()=>entered.ReadCurrent());active=true;
      entered.Dispose();Reject(()=>entered.ReadCurrent());
      Console.WriteLine("PASS actual_tcp_selection_actual_map_session_committed_owner_pose_lifetime");
      Console.WriteLine("PASS actual_gateway_create_replay_and_outcome_single_character");
     }
    }
    finally{listener.Stop();}
   }
   using(var cold=NewOrdinaryCharacterDirectory.Open(path,factory))
   {
    var owner=cold.Authenticate(credential);var outcome=cold.Outcome(owner,op);
    if(fault)
    {
     if(outcome.State!="Pending"||cold.List(owner).Rows.Length!=0)throw new InvalidDataException("partial_creation_reported_success");
     Console.WriteLine("PASS actual_cold_pending_does_not_claim_creation_success");
    }
    else
    {
     if(outcome!=committed||cold.List(owner).Rows.Length!=1)throw new InvalidDataException("creation_cold_receipt");
     Console.WriteLine("PASS actual_creation_receipt_survives_cold_open");
    }
   }
  }
 }
}
