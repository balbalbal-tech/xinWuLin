using System.Net;
using System.Net.Sockets;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.BusinessHost.ConfiguredWorld;
internal static class NativeLobbyCreationChecks
{
 internal static async Task Run(NewMultiPartCharacterWorldRootFactory factory,string parent)
 {
  string credential=new('a',64);using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(25));
  foreach(bool fault in new[]{false,true})
  {
   string path=Path.Combine(parent,fault?"create-fault":"create-idempotent");Guid op=Guid.NewGuid();NewCharacterCreationOutcome? committed=null;
   using(var directory=NewOrdinaryCharacterDirectory.CreateFresh(path,factory,credential,faults:fault?p=>{if(p==NewCharacterDirectoryFaultPoint.AfterRootBeforeReceipt)throw new IOException("test_injected_after_root");}:null))
   {
    var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
    try
    {
     var accepting=listener.AcceptTcpClientAsync(stop.Token);using var client=new TcpClient();await client.ConnectAsync(IPAddress.Loopback,((IPEndPoint)listener.LocalEndpoint).Port,stop.Token);using var server=await accepting;
     var serving=NewMultiPartLobbySelection.AcceptAsync(server.GetStream(),directory,factory,stop.Token);long sequence=0;string? session=null;string? id=null;long revision=0;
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
      var denied=await Round(NewCharacterLobbyOperation.ConfirmCreate,Guid.NewGuid(),"职业测试",3);if(denied.Accepted||denied.Code!="create_rejected")throw new InvalidDataException("schema15_career3_must_reject");
      Console.WriteLine("PASS actual_gateway_keeps_schema15_career_scope");
     }
     var created=await Round(NewCharacterLobbyOperation.ConfirmCreate,op,"幂等创建",2);
     if(fault)
     {
      if(created.Accepted||created.Code!="outcome_unknown"||!directory.RequiresColdReopen)throw new InvalidDataException("creation_fault_not_unknown");
      bool stopped=false;try{_=await serving;}catch(IOException){stopped=true;}if(!stopped)throw new InvalidDataException("creation_fault_session_continued");
      using(var unread=new MemoryStream())
      {
       bool blocked=false;try{_=await NewMultiPartLobbySelection.AcceptAsync(unread,directory,factory,stop.Token);}catch(IOException){blocked=true;}
       if(!blocked||unread.Position!=0)throw new InvalidDataException("faulted_directory_reused");
      }
      Console.WriteLine("PASS actual_gateway_unknown_write_requires_cold_reopen");
     }
     else
     {
      committed=created.Creation;if(!created.Accepted||committed?.State!="Committed")throw new InvalidDataException("creation_not_committed");
      var replay=await Round(NewCharacterLobbyOperation.ConfirmCreate,op,"幂等创建",2);if(!replay.Accepted||replay.Creation!=committed)throw new InvalidDataException("creation_replay_changed_receipt");
      var changed=await Round(NewCharacterLobbyOperation.ConfirmCreate,op,"另一名字",2);if(changed.Accepted)throw new InvalidDataException("creation_replay_changed_payload");
      var outcome=await Round(NewCharacterLobbyOperation.Outcome,op);if(!outcome.Accepted||outcome.Creation!=committed)throw new InvalidDataException("creation_outcome_changed");
      var list=await Round(NewCharacterLobbyOperation.List);if(list.Listing?.Rows.Length!=1||list.Listing.Revision!=committed.Revision)throw new InvalidDataException("creation_duplicate_root");
      client.Close();if(await serving is not null)throw new InvalidDataException("unexpected_selected_root");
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
