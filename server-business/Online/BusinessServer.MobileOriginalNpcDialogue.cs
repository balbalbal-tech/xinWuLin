using Jianxia2.BusinessScripts;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using LegacyPacket=Jianxia2.Shared.Packet;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // NEW explicit integration installation. These references are borrowed from
    // the already constructed real services, and are validated on every request.
    private sealed record MobileOriginalNpcService(IsolatePreExportScope Scope,
        VerifiedNpcScriptIdentity Script,string MissionDirectory);
    private sealed record MobileOriginalNpcRequest(Peer Peer,ulong Sequence,
        MobileNpcDialogueProof Proof,MobileOriginalNpcService Service);
    private sealed record MobileOriginalNpcMenu(MobileNpcDialogueProof Proof,
        NewMobileRuntimeRegistry.PlayerIssuedSayMenu Issued,VerifiedNpcScriptIdentity Script);
    private MobileOriginalNpcService? _mobileOriginalNpcService;
    private MobileOriginalNpcRequest? _mobileOriginalNpcRequest;
    private readonly Dictionary<long,MobileOriginalNpcMenu> _mobileOriginalNpcMenus=[];

    internal void InstallMobileOriginalNpcDialogue(IsolatePreExportScope scope,
        VerifiedNpcScriptIdentity script,string missionDirectory)
    {
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed,this);
            if(_mobileOptions?.EnableNpcDialogueTest!=true||!MobileBoundedPortalLifetimeEnabled||
                _mobileOriginalNpcService is not null||!ReferenceEquals(scope,_mobileTaskEventScope))
                throw new InvalidOperationException("mobile_original_npc_install_domain");
            scope.RequireOriginalNpcTalkPrepared();script.ValidateLive();
            _=(_mobileNpcTalkSubsystemSwitch??throw new InvalidOperationException("mobile_original_npc_switch_missing")).Read(22);
            BindMobileNpcTalkMissionOwner(scope,missionDirectory);
            _mobileOriginalNpcService=new(scope,script,missionDirectory);
        }
    }
    private void ValidateMobileOriginalNpcRequest(MobileOriginalNpcRequest request)
    {
        if(!Monitor.IsEntered(_gate)||_disposed||!ReferenceEquals(request,_mobileOriginalNpcRequest)||
            !ReferenceEquals(request.Service,_mobileOriginalNpcService)||request.Peer.MobileNpcRpcSequence!=request.Sequence)
            throw new InvalidOperationException("mobile_original_npc_request_changed");
        var proof=ResolveMobileNpcDialogueTarget(request.Peer,request.Proof.Target);
        if(!request.Proof.SameInteractionOwner(proof))throw new InvalidOperationException("mobile_original_npc_request_owner_changed");
        request.Service.Script.ValidateLive();
    }
    private void IssueMobileOriginalNpcSay(IsolatePreExportScope scope,MobilePlayerSenderLease lease,
        NpcTalkTargetLease target,ReadOnlyMemory<byte> title,IReadOnlyList<ReadOnlyMemory<byte>> options)
    {
        var request=_mobileOriginalNpcRequest??throw new NotSupportedException("mobile_original_npc_rpc_request_required");
        ValidateMobileOriginalNpcRequest(request);
        if(!ReferenceEquals(scope,request.Service.Scope)||!ReferenceEquals(lease,request.Proof.PlayerLease))
            throw new InvalidOperationException("mobile_original_npc_say_owner_changed");
        int index=lease.Registry.InspectPlayerBacking(lease.Runtime).PlayerPoolIndex;
        _=scope.RequireNpcTalkOutputPlayer(index);
        // Source menu commit precedes publication. Its saved records survive
        // source-compatible P875 restoration and are never replaced by UI tokens.
        var issued=lease.Registry.IssuePlayerSayMenu(lease.Runtime,title,options);
        SendMobileOriginalSayMenu(lease,target,issued,()=>ValidateMobileOriginalNpcRequest(request));
        _mobileOriginalNpcMenus[request.Peer.Id]=new(request.Proof,issued,request.Service.Script);
    }
    private bool HandleMobileOriginalNpcDialogue(Peer peer,LegacyPacket packet)
    {
        ulong sequence=0;
        try
        {
            if(!Monitor.IsEntered(_gate)||_mobileOriginalNpcRequest is not null)
                throw new InvalidOperationException("mobile_original_npc_request_reentry");
            var service=_mobileOriginalNpcService??throw new InvalidOperationException("mobile_original_npc_not_installed");
            ObjGuid target;int index=-1;
            if(packet.Opcode==241)
            {var r=MobileWorldCodec.DecodeNpcMainRequest(new(241,packet.Payload));sequence=r.Sequence;target=r.Guid;}
            else
            {var r=MobileWorldCodec.DecodeNpcReplyRequest(new(240,packet.Payload));sequence=r.Sequence;index=r.ChoiceIndex;target=ObjGuid.Create(24860,10);}
            if(sequence==0||sequence<=peer.MobileNpcRpcSequence)throw new ProtocolException("mobile_dialogue_rpc_replay");
            peer.MobileNpcRpcSequence=sequence;
            var proof=ResolveMobileNpcDialogueTarget(peer,target);
            _mobileOriginalNpcRequest=new(peer,sequence,proof,service);
            if(packet.Opcode==241)
            {
                RetireMobileNpcDialogue(peer);
                ExecuteMobileOriginalNpcTalk(proof.PlayerLease.Character,target,service.Scope,service.Script,service.MissionDirectory);
            }
            else
            {
                if(!_mobileOriginalNpcMenus.TryGetValue(peer.Id,out var menu)||!menu.Proof.SameInteractionOwner(proof)||
                    !ReferenceEquals(menu.Script,service.Script))throw new InvalidOperationException("mobile_original_npc_choice_stale");
                _mobileOriginalNpcMenus.Remove(peer.Id);
                ExecuteMobileOriginalNpcChoice(proof,service.Scope,service.Script,menu.Issued,index);
                if(!_mobileOriginalNpcMenus.ContainsKey(peer.Id))
                    SendMobile(peer,MobileWorldCodec.EncodeNpcMenuCommand(new(242)));
            }
            ValidateMobileOriginalNpcRequest(_mobileOriginalNpcRequest);
            SendMobile(peer,MobileWorldCodec.EncodeRpcResponse(new([],sequence,0,true)));
        }
        catch(ProtocolException)
        {RetireMobileNpcDialogue(peer);peer.Close(MobileCloseReason.ProtocolInvalid);}
        catch(Exception error) when(error is InvalidOperationException or NotSupportedException)
        {
            RetireMobileNpcDialogue(peer);
            if(!_unpublishedRecoveryRequired&&sequence!=0)SendNpcFailure(peer,sequence,error.Message);
        }
        finally{_mobileOriginalNpcRequest=null;}
        return true;
    }
}
