using System.Text;
using Jianxia2.BusinessScripts;
using Jianxia2.MobileWorldProtocol;
using LegacyPacket=Jianxia2.Shared.Packet;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // Explicit NEW network-test adaptation of the existing owned LiFengShou Lua.
    // It does not enter event_npc_talk, KMis, native date checks or a generic VM.
    private sealed record MobileNpcSession(MobileNpcDialogueProof Proof,DialogueView View);
    private readonly Dictionary<long,MobileNpcSession> _mobileNpcSessions=[];
    private void RetireMobileNpcDialogue(Peer peer)
    {
        _mobileOriginalNpcMenus.Remove(peer.Id);
        if(_mobileNpcSessions.Remove(peer.Id,out var previous))_npc.Detach(previous.Proof.Actor);
    }
    private static string DecodeNpcText(string base64)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        return Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback).GetString(Convert.FromBase64String(base64));
    }
    private void SendNpcResult(Peer peer,ulong sequence,MobileNpcDialogueProof proof,LearningResult result,long firstSequence)
    {
        if(!result.Saved){EnterMobileGlobalRecovery();return;}
        // All durable service effects precede any success/menu publication.
        var fresh=ResolveMobileNpcDialogueTarget(peer,proof.Target);
        if(!proof.SameInteractionOwner(fresh))throw new InvalidOperationException("mobile_dialogue_owner_changed");
        if(!result.ScriptSucceeded)
        {RetireMobileNpcDialogue(peer);SendNpcFailure(peer,sequence,result.Code);return;}
        SendMobile(peer,MobileWorldCodec.EncodeNpcMenuCommand(new(242)));
        SendMobile(peer,MobileWorldCodec.EncodeNpcMenuCommand(new(230,NpcLearningService.LiFengShou.Name)));
        if(result.Dialogue is {} view)
        {
            _mobileNpcSessions[peer.Id]=new(proof,view);
            SendMobile(peer,MobileWorldCodec.EncodeNpcMenuCommand(new(229,DecodeNpcText(view.TitleBase64))));
            for(int i=0;i<view.Options.Count;i++)
                SendMobile(peer,MobileWorldCodec.EncodeNpcMenuCommand(new(228,DecodeNpcText(view.Options[i].LabelBase64),i)));
        }
        else
        {
            _mobileNpcSessions.Remove(peer.Id);
            // Zero-choice Say has no DialogueView; preserve its actual text too.
            // These are newly produced Lua events, not invented menus.
            var events=_npc.PlayerEvents(proof.Actor).Events.Where(e=>e.Sequence>=firstSequence).ToArray();
            if(events.Any(e=>e.Kind is not ("Say" or "Talk" or "Msg2Player" or "skill-learned")))
                throw new InvalidOperationException("mobile_dialogue_output_event_unsupported");
            // skill-learned is the saved business mutation, not a text packet.
            var texts=events.Where(e=>e.Kind is "Say" or "Talk" or "Msg2Player").Select(e=>DecodeNpcText(e.TextBase64)).ToArray();
            if(texts.Length>0)SendMobile(peer,MobileWorldCodec.EncodeNpcMenuCommand(new(229,string.Join("\n",texts))));
        }
        SendMobile(peer,MobileWorldCodec.EncodeRpcResponse(new([],sequence,0,true)));
    }
    private static void SendNpcFailure(Peer peer,ulong sequence,string reason)
    {
        SendMobile(peer,MobileWorldCodec.EncodeNpcMenuCommand(new(242)));
        SendMobile(peer,MobileWorldCodec.EncodeNpcMenuCommand(new(229,reason)));
        SendMobile(peer,MobileWorldCodec.EncodeRpcResponse(new([],sequence,1,true)));
    }
    private bool HandleMobileNpcDialogue(Peer peer,LegacyPacket packet)
    {
        if(_mobileOriginalNpcService is not null)return HandleMobileOriginalNpcDialogue(peer,packet);
        ulong sequence=0;
        try
        {
            if(!Monitor.IsEntered(_gate)||_mobileOptions?.EnableNpcDialogueTest!=true||!MobileBoundedPortalLifetimeEnabled)
                throw new InvalidOperationException("mobile_dialogue_test_disabled");
            ObjGuid target;int index=-1;
            if(packet.Opcode==241){var request=MobileWorldCodec.DecodeNpcMainRequest(new(241,packet.Payload));sequence=request.Sequence;target=request.Guid;}
            else {var request=MobileWorldCodec.DecodeNpcReplyRequest(new(240,packet.Payload));sequence=request.Sequence;index=request.ChoiceIndex;target=ObjGuid.Create(24860,10);}
            // NEW replay guard, separate from JSON control IDs. Retained across map
            // retirement; a fresh connection owns a fresh sequence domain.
            if(sequence==0||sequence<=peer.MobileNpcRpcSequence)throw new ProtocolException("mobile_dialogue_rpc_replay");
            peer.MobileNpcRpcSequence=sequence;
            var proof=ResolveMobileNpcDialogueTarget(peer,target);
            long first=_npc.PlayerEvents(proof.Actor).Last+1;
            LearningResult result;
            if(packet.Opcode==241)
            {RetireMobileNpcDialogue(peer);result=_npc.Open(proof.Actor,NpcLearningService.LiFengShou.Token);}
            else
            {
                if(!_mobileNpcSessions.TryGetValue(peer.Id,out var session)||!session.Proof.SameInteractionOwner(proof))
                    throw new InvalidOperationException("mobile_dialogue_session_stale");
                if(index<0||index>=session.View.Options.Count)throw new InvalidOperationException("mobile_dialogue_index_not_issued");
                // Preserve original index ordering, including unsupported options.
                result=_npc.ChooseMobileTest(proof.Actor,NpcLearningService.LiFengShou.Token,session.View.Session,session.View.Revision,session.View.Options[index].Token);
            }
            SendNpcResult(peer,sequence,proof,result,first);
        }
        catch(ProtocolException){RetireMobileNpcDialogue(peer);peer.Close(MobileCloseReason.ProtocolInvalid);}
        catch(InvalidOperationException error)
        {RetireMobileNpcDialogue(peer);if(!_unpublishedRecoveryRequired&&sequence!=0)SendNpcFailure(peer,sequence,error.Message);}
        return true;
    }
}
