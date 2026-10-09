using Godot;
using Jianxia2.Shared;
using System.Text.Json.Nodes;
using System.Net;
using System.Net.Sockets;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    internal async Task RunOrdinaryStorageControllerAcceptance()
    {
        int checks=0;void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);checks++;GD.Print("PASS STORAGE_BOUNDARY "+name);}
        var item=new OrdinaryStorageItem(1001,1,"窝头",0,1){Genre=1,Detail=1,Particular=1,Quantity=1,SourceCatalogSha256="fb57dbbf33fe4364a89ce5d1aafbe5b54b053436767a09b65c4a6b8904014812"};
        var before=new OrdinaryStorageState(4,2,30,30,OrdinaryStorageEnvelope.Policy,new string('a',32),24,true,[],[item]){BagItems=[item]};
        var after=before with{ActorRevision=31,PlayerRevision=31,Stored=[item],Depositable=[],BagItems=[]};
        var request=new OrdinaryStorageRequest{RequestId="owned",Session=before.Session,Generation=2,ExpectedActorRevision=30,ExpectedPlayerRevision=30,InstanceId=item.InstanceId,ItemGeneration=1,Quantity=1,Deposit=true};
        var reply=new OrdinaryStorageReply{RequestId="owned",RequestOpcode=OrdinaryStorageOp.Transfer,Accepted=true,Saved=true,State=after};
        void Setup()
        {
            RetireOrdinaryStorage();_pending.Clear();_selected=4;_authenticated=true;_inAdventure=true;_leaving=false;
            _cachedBusinessState=new(){CharacterId=4,Generation=2,Revision=30,Level=1};_ui.ShowAdventureWorld(_cachedBusinessState);
            _ordinaryGrowthCharacter=4;_ordinaryGrowthGeneration=2;_ordinaryGrowthConnection=_connectionGeneration;_ordinaryGrowthAuthentication=_authenticationGeneration;
            _ordinaryGrowthActorRevision=30;_ordinaryGrowthPlayerRevision=30;
            _adventureMovement=new(){CharacterId=4,CharacterGeneration=2,Session="movement",PositionRevision=8,Moving=false,Saved=true};
            _adventureWorld=new(){Npcs=[new("storage","物品保管人","",new Vec3(0,0,0),0,true,true)]};
            _storageMovementSession="movement";_storagePosition=_adventureMovement;_ui.OpenOrdinaryStorage();_storageOpen=true;_ordinaryStorageState=before;_storageConfirmed=true;
            _pendingOrdinaryStorage=new("owned",OrdinaryStorageOp.Transfer,_storageEpoch,_connectionGeneration,_authenticationGeneration,4,2,request,Time.GetTicksMsec());
            _pending.Add("owned",new(OrdinaryStorageOp.Transfer,_connectionGeneration,_authenticationGeneration,4));
        }
        bool Matches(OrdinaryStorageState expected)=>_ordinaryStorageState is {} actual&&actual.ActorRevision==expected.ActorRevision&&actual.PlayerRevision==expected.PlayerRevision&&actual.Session==expected.Session&&OrdinaryStorageEnvelope.SameContents(actual,expected);
        void Inject(OrdinaryStorageReply r)=>HandleOrdinaryStoragePacket(new(OrdinaryStorageOp.Reply,WireJson.Encode(r)));
        Setup();_storageNpcKey=OrdinaryStorageNpcIdentity.NorthKey;
        _adventureWorld=new(){Npcs=[new(OrdinaryStorageNpcIdentity.NorthKey,OrdinaryStorageNpcIdentity.NorthName,OrdinaryStorageNpcIdentity.Model,OrdinaryStorageNpcIdentity.NorthPosition,180,true,true)]};
        Check(StorageContact,"north_open_view_uses_exact_keeper_contact");
        Inject(reply);Check(Matches(after)&&StorageFresh,"north_owned_saved_reply_commits_snapshot");
        Setup();_storageNpcKey=OrdinaryStorageNpcIdentity.NorthKey;
        Check(!StorageContact,"north_open_view_cannot_borrow_west_contact");
        Inject(reply with{WasReplay=true,State=after with{Session=new string('b',32)}});
        Check(_ordinaryStorageState==before,"north_replay_without_north_contact_rejected");
        Setup();_storageNpcKey=OrdinaryStorageNpcIdentity.NorthKey;RetireOrdinaryStorage();
        Check(_storageNpcKey.Length==0,"closing_north_view_retires_keeper_identity");
        Setup();_storageNpcKey=OrdinaryStorageNpcIdentity.EastKey;
        _adventureWorld=new(){Npcs=[new(OrdinaryStorageNpcIdentity.EastKey,OrdinaryStorageNpcIdentity.EastName,OrdinaryStorageNpcIdentity.Model,OrdinaryStorageNpcIdentity.EastPosition,180,true,true)]};
        Check(StorageContact,"east_open_view_uses_exact_keeper_contact");
        Inject(reply);Check(Matches(after)&&StorageFresh,"east_owned_saved_reply_commits_snapshot");
        Setup();_storageNpcKey=OrdinaryStorageNpcIdentity.EastKey;
        Check(!StorageContact,"east_open_view_cannot_borrow_west_contact");
        _adventureWorld=new(){Npcs=[new(OrdinaryStorageNpcIdentity.NorthKey,OrdinaryStorageNpcIdentity.NorthName,OrdinaryStorageNpcIdentity.Model,OrdinaryStorageNpcIdentity.NorthPosition,180,true,true)]};
        Check(!StorageContact,"east_open_view_cannot_borrow_north_contact");
        Inject(reply with{WasReplay=true,State=after with{Session=new string('b',32)}});
        Check(_ordinaryStorageState==before,"east_replay_without_east_contact_rejected");
        RetireOrdinaryStorage();Check(_storageNpcKey.Length==0,"closing_east_view_retires_keeper_identity");
        Setup();var held=_pendingOrdinaryStorage;TransferOrdinaryStorage(before,item,true);TransferOrdinaryStorage(before,item,false);Check(ReferenceEquals(held,_pendingOrdinaryStorage)&&_pending.Count==1,"repeat_clicks_never_queue_extra_intents");
        Setup();Inject(reply);Check(Matches(after)&&_pendingOrdinaryStorage is null&&StorageFresh,"owned_saved_reply_commits_snapshot");
        Inject(reply);Check(Matches(after)&&_pendingOrdinaryStorage is null,"duplicate_reply_cannot_reacquire");
        foreach(var bad in new[]{reply with{RequestId="foreign"},reply with{RequestOpcode=OrdinaryStorageOp.Open},reply with{State=after with{CharacterId=8}},reply with{State=after with{Generation=3}},reply with{State=after with{Session=new string('b',32)}}})
        {Setup();Inject(bad);Check(_ordinaryStorageState==before&&_pendingOrdinaryStorage is not null,"foreign_identity_rejected_"+checks);}
        Setup();var renewed=after with{Session=new string('b',32)};Inject(reply with{WasReplay=true,State=renewed});Check(Matches(renewed)&&StorageFresh,"owned_durable_replay_accepts_fresh_server_session");
        Setup();_adventureWorld=_adventureWorld! with{Npcs=[]};Inject(reply with{WasReplay=true,State=renewed});Check(_ordinaryStorageState==before,"renewed_replay_without_contact_rejected");
        Setup();_pendingOrdinaryStorage=_pendingOrdinaryStorage! with{Opcode=OrdinaryStorageOp.Open,Request=new EmptyRequest{RequestId="owned"}};_pending["owned"]=new(OrdinaryStorageOp.Open,_connectionGeneration,_authenticationGeneration,4);
        var contradictory=before with{Depositable=[item with{Name="wrong"}],BagItems=[item with{Name="wrong"}]};
        Inject(reply with{RequestOpcode=OrdinaryStorageOp.Open,State=contradictory});Check(_ordinaryStorageState==before&&_pendingOrdinaryStorage is not null,"same_revision_inventory_contradiction_rejected");
        var reopened=before with{Session=new string('c',32)};Inject(reply with{RequestOpcode=OrdinaryStorageOp.Open,State=reopened});Check(Matches(reopened)&&_pendingOrdinaryStorage is null,"fresh_open_can_rotate_ephemeral_token");
        Setup();_connectionGeneration++;Inject(reply);Check(_ordinaryStorageState==before&&_pendingOrdinaryStorage is not null,"old_connection_rejected");
        Setup();_adventureMovement=_adventureMovement! with{PositionRevision=31};Inject(reply);Check(Matches(after)&&_storageOpen,"transfer_revision_does_not_masquerade_as_movement");
        Setup();_authenticationGeneration++;Inject(reply);Check(_ordinaryStorageState==before,"old_authentication_rejected");
        Setup();_storageEpoch++;Inject(reply);Check(_ordinaryStorageState==before,"old_modal_epoch_rejected");
        Setup();_adventureMovement=_adventureMovement! with{XQ16=100};Inject(reply);Check(_ordinaryStorageState==before,"moved_position_rejected");
        Setup();_adventureMovement=_adventureMovement! with{Session="newmovement"};Inject(reply);Check(_ordinaryStorageState==before,"new_movement_session_rejected");
        Setup();_ordinaryGrowthActorRevision=32;_ordinaryGrowthPlayerRevision=32;Inject(reply);Check(_ordinaryStorageState==before&&_pendingOrdinaryStorage is null&&!StorageFresh,"matching_stale_reply_retires_without_rollback");
        Setup();Inject(reply with{State=before with{Stored=[item],Depositable=[],BagItems=[]}});Check(_ordinaryStorageState==before&&_pendingOrdinaryStorage is not null,"nonadvancing_transfer_rejected");
        Setup();Inject(reply with{Saved=false});Check(Matches(after)&&!StorageFresh,"unsaved_snapshot_never_enables_transfers");
        Setup();OrdinaryStorageInput(new InputEventKey{Keycode=Key.Escape,Pressed=true});Inject(reply);Check(_ordinaryStorageState is null&&_pendingOrdinaryStorage is null&&!_storageOpen,"close_retires_token_and_late_reply");
        Setup();RetireAdventure();Inject(reply);Check(_ordinaryStorageState is null&&_pendingOrdinaryStorage is null,"retired_scene_stays_retired");
        Setup();RetireOrdinaryStorage();_ui.OpenOrdinaryStorage();_storageOpen=true;Inject(reply);Check(_ordinaryStorageState is null,"reopen_does_not_acquire_old_result");
        Setup();
        using(var listener=new TcpListener(IPAddress.Loopback,0))
        {
            listener.Start();var accepted=listener.AcceptTcpClientAsync();
            Check(await _connection.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port),"retry_fixture_real_tcp_connected");
            using var peer=await accepted;using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(5));
            for(int attempt=0;attempt<2;attempt++)
            {
                _pendingOrdinaryStorage=_pendingOrdinaryStorage! with{Sent=unchecked(Time.GetTicksMsec()-4000)};ProcessOrdinaryStorage();
                var actual=await FrameCodec.ReadAsync(peer.GetStream(),timeout.Token);
                Check(actual is not null&&actual.Opcode==OrdinaryStorageOp.Transfer&&actual.Payload.SequenceEqual(WireJson.Encode(request)),"timeout_retry_keeps_exact_request_bytes_"+attempt);
            }
            _connection.Disconnect(false);
        }
        Check(OrdinaryStorageEnvelope.Valid(before with{BagItems=[item with{Quantity=2}],Depositable=[]}),"unsupported_stack_remains_readonly_bag_item");
        var invalid=new[]{before with{Capacity=35},before with{Session=""},before with{PolicyId="unknown"},before with{Depositable=[item,item]},before with{Stored=[item]},before with{Depositable=[item with{Quantity=2}]},before with{Stored=[item with{Slot=24}],Depositable=[]}};
        foreach(var state in invalid)Check(!OrdinaryStorageEnvelope.Valid(state),"invalid_state_rejected_"+checks);
        Check(OrdinaryStorageEnvelope.Valid(before with{Depositable=[item with{Slot=63}],BagItems=[item with{Slot=63}]}),"canonical_last_bag_slot_admitted");
        string json=System.Text.Encoding.UTF8.GetString(WireJson.Encode(reply));
        foreach(string malformed in new[]{json.Replace("\"capacity\":24,",""),json.Replace("\"capacity\":24","\"capacity\":24,\"capacity\":24"),json.Replace("\"capacity\":24","\"capacity\":24,\"injected\":true"),json.Replace("\"quantity\":1,","")})
            Check(!OrdinaryStorageEnvelope.TryReply(new(OrdinaryStorageOp.Reply,System.Text.Encoding.UTF8.GetBytes(malformed)),out _),"missing_duplicate_unknown_fields_rejected_"+checks);
        Check(!OrdinaryStorageEnvelope.TryReply(new(OrdinaryStorageOp.Open,WireJson.Encode(reply)),out _),"wrong_frame_opcode_rejected");
        RetireOrdinaryStorage();GD.Print("STORAGE_BOUNDARY_PASS checks="+checks);
    }
}
