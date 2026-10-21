using System.Text.Json;
using Jianxia2.Shared;
using Packet=Jianxia2.Shared.Packet;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    // Exact identity routes this NEW envelope before the old lesson schema/cache.
    // Unknown/wrong capability never falls back to granting legacy lesson35/36.
    private static bool IsChanyuanTypedEnvelope(Packet packet)
    {
        if(packet.Opcode is not (MobileChanyuanLearningContract.Open or MobileChanyuanLearningContract.Learn))return false;
        try{using var doc=JsonDocument.Parse(packet.Payload);return doc.RootElement.ValueKind==JsonValueKind.Object&&doc.RootElement.TryGetProperty("policyId",out _);}
        catch(JsonException){return false;}
    }
    private bool TryHandleMobileChanyuan(Peer peer,Packet packet,string requestId)
    {
        if(!IsChanyuanTypedEnvelope(packet))return false;
        if(!peer.ChanyuanAccepted){peer.Close(MobileCloseReason.ProtocolInvalid);return true;}
        HandleMobileChanyuan(peer,packet,requestId);return true;
    }
    private MobileChanyuanLearningReply ChanyuanReply(Peer peer,ushort op,MobileChanyuanLearningRequest r,bool accepted,string code="",bool replay=false)=>new()
    {
        RequestId=r.RequestId,RequestOpcode=op,Action=r.Action,CharacterId=r.CharacterId,Generation=r.Generation,
        MovementSession=r.MovementSession,MapId=r.MapId,Accepted=accepted,Saved=AllBusinessSaved,WasReplay=replay,Code=code,
        State=MobileChanyuanView(peer)
    };
    private void SendChanyuanReply(Peer peer,MobileChanyuanLearningReply reply)
    {
        if(!MobileChanyuanLearningContract.ValidReply(reply))throw new InvalidDataException("chanyuan_reply_shape");
        // Private typed queue permission, never widening the global2434 whitelist.
        if(!peer.Enqueue(FrameCodec.EncodeJson(MobileChanyuanLearningContract.Reply,reply),chanyuanTyped:true))
            throw new InvalidOperationException("chanyuan_reply_publication_failed");
    }
    private void RequireChanyuanPublished(Peer peer,ChanyuanRuntimeSession session,MobileChanyuanLearningRequest r)
    {
        var scope=session.Scope;var player=_store.State.AdventurePlayers[scope.Character];var actor=_store.State.Gameplay.Actors[scope.Character];
        var equipment=MobileTumoEquipmentPolicy.Find(_store.State,scope.Character)!;
        if(r.ExpectedEquipmentRevision!=equipment.Revision||r.ExpectedPlayerRevision>player.Revision||r.ExpectedActorRevision!=actor.Revision||
            !session.Views.TryGetValue(r.ExpectedStateSequence,out var view)||view.Equipment!=r.ExpectedEquipmentRevision||
            view.Player!=r.ExpectedPlayerRevision||view.Actor!=r.ExpectedActorRevision||!ReferenceEquals(view.Lease,scope.PlayerConnection)||
            !ReferenceEquals(view.Runtime,scope.Runtime)||_time.GetElapsedTime(view.Started,_time.GetTimestamp()).TotalSeconds is <0 or >=60||
            view.Fingerprint!=RootPublishedSemanticFingerprint(_store.State,scope.Character))
            throw new InvalidOperationException("chanyuan_published_view_stale");
    }
    private void HandleMobileChanyuan(Peer peer,Packet packet,string requestId)
    {
        MobileChanyuanLearningRequest? request=null;ChanyuanRuntimeSession? session=null;bool committed=false;string hash="";
        try
        {
            request=Read<MobileChanyuanLearningRequest>(packet);
            if(!MobileChanyuanLearningContract.Request(packet.Opcode,request)||request.RequestId!=requestId)
                throw new InvalidDataException("chanyuan_request_shape");
            if(!ChanyuanOwner(peer,out var scope))throw new InvalidOperationException("chanyuan_owner_required");
            session=ChanyuanSessionFor(peer,scope);var m=_store.State.MobileMetricRecords[scope.Character];
            if(request.CharacterId!=scope.Character||request.Generation!=m.CharacterGeneration||request.MapId!=scope.Map.MobileMapId||
                request.MovementSession!=TumoSessionFor(peer).Token)throw new InvalidOperationException("chanyuan_request_scope");
            hash=MobileChanyuanLearningContract.RequestHash(request);string operation=MobileChanyuanLearningContract.OperationId(request);
            // Durable replay precedes all fresh busy/contact/equipment/view gates.
            if(packet.Opcode==MobileChanyuanLearningContract.Learn&&m.Chanyuan?.Grant is{} old&&old.OperationId==operation)
            {
                if(old.RequestSha256!=hash)throw new InvalidOperationException("chanyuan_replay_conflict");
                session.Contact=null;SendChanyuanReply(peer,ChanyuanReply(peer,packet.Opcode,request,true,replay:true));return;
            }
            if(session.Requests.TryGetValue(requestId,out var cached))
            {
                if(cached.Hash!=hash)throw new InvalidOperationException("chanyuan_request_conflict");
                session.Contact=null;bool reopen=request.Action=="open";
                SendChanyuanReply(peer,cached.Reply with{WasReplay=true,Accepted=cached.Reply.Accepted&&!reopen,
                    Code=reopen?"chanyuan_reopen_required":cached.Reply.Code,State=MobileChanyuanView(peer)});return;
            }
            if(session.Requests.Count>=512)throw new InvalidOperationException("chanyuan_request_capacity");
            MobileChanyuanLearningReply reply;
            if(request.Action=="state")
            {session.Contact=null;reply=ChanyuanReply(peer,packet.Opcode,request,true);}
            else
            {
                if(ChanyuanBusyState(peer,scope)!=ChanyuanBusy.None||!TumoIdle(scope))throw new InvalidOperationException("chanyuan_busy");
                if(MobileTumoEquipmentPolicy.View(_store.State,scope.Character) is not{Approved:true,Type:1010})throw new InvalidOperationException("chanyuan_weapon_required");
                RequireChanyuanPublished(peer,session,request);
                if(m.Chanyuan is not null)throw new InvalidOperationException("chanyuan_already_learned");
                if(request.Action=="open")
                {session.Contact=null;session.Contact=ResolveChanyuanContact(peer,session);reply=ChanyuanReply(peer,packet.Opcode,request,true);}
                else
                {
                    var contact=session.Contact??throw new InvalidOperationException("chanyuan_contact_required");
                    if(contact.Token!=request.ContactToken)throw new InvalidOperationException("chanyuan_contact_token");
                    ValidateChanyuanContact(peer,session,contact,true);
                    var runtime=scope.Runtime!;var metric=scope.Registry.CaptureMetric(runtime);
                    var binding=CaptureChanyuanBinding(scope,session,metric,out var source);
                    var grant=new ChanyuanGrant(MobileChanyuanContract.PolicyId,MobileChanyuanContract.Version,MobileChanyuanContract.PolicySha256,
                        operation,hash,binding,Now,m.Revision,checked(m.Revision+1),metric.RootRevision,checked(metric.RootRevision+1),
                        24849,10,PracticeCreation(contact.Creation),contact.Player.X,contact.Player.Z,contact.Teacher.X,contact.Teacher.Z);
                    var proposal=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(_store.State,BusinessStore.Json),BusinessStore.Json)!;
                    var transition=MobileChanyuanStorePolicy.StageGrant(proposal,scope.Character,grant);BusinessStore.Validate(proposal);
                    if(!MobileChanyuanStorePolicy.HasSnapshotRoom(proposal))
                    {session.Live.CapacityRefused();session.DisplayStatus="capacity";throw new InvalidOperationException("chanyuan_snapshot_capacity");}
                    var validateOwner=CaptureChanyuanCommitOwner(peer,scope,runtime,source);
                    var prepared=scope.Registry.PrepareChanyuanLearning(runtime,metric.RootRevision);
                    _store.CommitMobileChanyuanProposal(scope.Character,proposal,transition,
                        ()=>{validateOwner();ValidateChanyuanContact(peer,session,contact,true);scope.Registry.ValidateChanyuanLearning(prepared);},
                        ()=>scope.Registry.ApplyChanyuanLearning(prepared));
                    committed=true;InterruptMobileChanyuan(peer);session.DisplayStatus="learned";
                    PublishMobileTumoState(peer);reply=ChanyuanReply(peer,packet.Opcode,request,true);
                }
            }
            session.Requests.Add(requestId,(hash,reply));SendChanyuanReply(peer,reply);
        }
        catch(Exception error)when(error is InvalidOperationException or InvalidDataException or OverflowException or IOException or JsonException)
        {
            if(session is not null)session.Contact=null;
            if(committed||_store.WholeTransitionUnpublished||_store.WholeTransitionReplacementAttempted){EnterMobileGlobalRecovery();return;}
            // Malformed/unscoped requests are not reflected into a typed owner reply.
            if(request is null||!MobileChanyuanLearningContract.Request(packet.Opcode,request)||!ChanyuanOwner(peer,out var scope)||
                request.CharacterId!=scope.Character||request.Generation!=_store.State.MobileMetricRecords[scope.Character].CharacterGeneration||
                request.MovementSession!=TumoSessionFor(peer).Token||request.MapId!=scope.Map.MobileMapId)
            {peer.Close(MobileCloseReason.ProtocolInvalid);return;}
            var reply=ChanyuanReply(peer,packet.Opcode,request,false,error is IOException?"chanyuan_save_failed":error.Message);
            if(session is not null&&hash.Length>0&&session.Requests.Count<512&&!session.Requests.ContainsKey(requestId))session.Requests.Add(requestId,(hash,reply));
            SendChanyuanReply(peer,reply);
        }
    }
}
