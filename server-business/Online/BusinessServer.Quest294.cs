using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.FactionTravel;
using Jianxia2.BusinessHost.Quest294Transactions;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private Quest294Transaction? _quest294;
    private bool _quest294Enabled;
    private static bool Quest294Opcode(ushort op)=>op is OrdinaryQuest294Op.Read or OrdinaryQuest294Op.Commit;
    private string? Quest294Authority(Peer peer,uint id,bool full)
    {
        // Existing current selection/session/acknowledged map and activity gates
        // remain the sole authority, not a record of a previously Ready task.
        var denied=Quest293Authority(peer,id,full);
        if(denied is not null)return denied;
        if(!_quest294Enabled||_quest294 is null)return "quest294_disabled";
        return _store.State.AdventurePlayers[id].Quest293Birth is not null?null:"quest294_fresh_character_required";
    }
    private string? Quest294Contact(uint id,OrdinaryQuest294Action action)
    {
        var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];
        if(p.Position.Map!=204||a.Map!=204||a.Travel is not {FightState:1}||!FactionTravelPolicy.Away(p)||
            !FactionTravelPolicy.CurrentBindingValid(p))return "quest294_shaolin_required";
        bool contact=action==OrdinaryQuest294Action.Accept?_adventureMaps?.CanContactXuanming(p.Position)==true:
            action==OrdinaryQuest294Action.Finish&&_adventureMaps?.CanContactHuogong(p.Position)==true;
        return contact?null:"quest294_contact_required";
    }
    private void HandleQuest294(Peer peer,uint id,Packet packet,string requestId)
    {
        if(packet.Opcode==OrdinaryQuest294Op.Read)
        {
            Read<OrdinaryQuest294ReadRequest>(packet);
            string? denied=Quest294Authority(peer,id,false);
            if(denied is not null)
            {Send(peer,OrdinaryQuest294Op.State,new OrdinaryQuest294State{RequestId=requestId,Code=denied,Saved=AllBusinessSaved});return;}
            var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];
            Send(peer,OrdinaryQuest294Op.State,new OrdinaryQuest294State{RequestId=requestId,CharacterId=id,Generation=p.CharacterGeneration,
                ActorRevision=a.Revision,PlayerRevision=p.Revision,Identity=p.Quest293Birth!.Identity,
                Completion293Sha256=p.Quest293?.Completion?.Sha256,AcceptanceSha256=p.Quest294?.Acceptance.Sha256,
                CompletionSha256=p.Quest294?.Completion?.Sha256,Saved=AllBusinessSaved});return;
        }
        var wire=Read<OrdinaryQuest294WireCommand>(packet);
        if(wire.Command is null){Result(peer,packet.Opcode,requestId,false,"quest294_request_invalid");return;}
        var command=wire.Command;
        var result=_quest294 is null?new Quest294Result(false,true,"quest294_disabled"):
            _quest294.Apply(new(id,command.Generation,peer.Account!,peer.Id),wire.Action,command);
        bool saved=result.Saved&&AllBusinessSaved;
        var outcome=!saved?OrdinaryQuest294Outcome.OutcomeUnknown:result.Accepted?
            OrdinaryQuest294Outcome.Committed:OrdinaryQuest294Outcome.NotCommitted;
        Send(peer,OrdinaryQuest294Op.Reply,new OrdinaryQuest294WireReply{RequestId=requestId,
            Reply=new(command,wire.Action,outcome,result.Code,result.Receipt?.Sha256,
                result.Receipt?.Data.ActorRevision??0,result.Receipt?.Data.PlayerRevision??0)});
    }
}
