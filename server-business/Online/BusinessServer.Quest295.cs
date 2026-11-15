using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.FactionTravel;
using Jianxia2.BusinessHost.Quest295Transactions;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private Quest295Transaction? _quest295;
    private bool _quest295Enabled;
    private static bool Quest295Opcode(ushort op)=>op is OrdinaryQuest295Op.Read or OrdinaryQuest295Op.Commit;
    private string? Quest295Authority(Peer peer,uint id,bool full)
    {
        // Existing current selection/session/acknowledged map and activity gates
        // remain the sole authority, not a record of a previously Ready task.
        var denied=Quest294Authority(peer,id,full);
        if(denied is not null)return denied;
        if(!_quest295Enabled||_quest295 is null)return "quest295_disabled";
        return _store.State.AdventurePlayers[id].Quest293Birth is not null?null:"quest295_fresh_character_required";
    }
    private string? Quest295Contact(uint id,OrdinaryQuest295Action action)
    {
        var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];
        if(p.Position.Map!=204||a.Map!=204||a.Travel is not {FightState:1}||!FactionTravelPolicy.Away(p)||
            !FactionTravelPolicy.CurrentBindingValid(p))return "quest295_shaolin_required";
        bool contact=action==OrdinaryQuest295Action.Accept?_adventureMaps?.CanContactHuogong(p.Position)==true:
            action==OrdinaryQuest295Action.Finish&&_adventureMaps?.CanContactXuanming(p.Position)==true;
        return contact?null:"quest295_contact_required";
    }
    private void HandleQuest295(Peer peer,uint id,Packet packet,string requestId)
    {
        if(packet.Opcode==OrdinaryQuest295Op.Read)
        {
            Read<OrdinaryQuest295ReadRequest>(packet);
            string? denied=Quest295Authority(peer,id,false);
            if(denied is not null)
            {Send(peer,OrdinaryQuest295Op.State,new OrdinaryQuest295State{RequestId=requestId,Code=denied,Saved=AllBusinessSaved});return;}
            var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];
            Send(peer,OrdinaryQuest295Op.State,new OrdinaryQuest295State{RequestId=requestId,CharacterId=id,Generation=p.CharacterGeneration,
                ActorRevision=a.Revision,PlayerRevision=p.Revision,Identity=p.Quest293Birth!.Identity,
                Completion294Sha256=p.Quest294?.Completion?.Sha256,AcceptanceSha256=p.Quest295?.Acceptance.Sha256,
                CompletionSha256=p.Quest295?.Completion?.Sha256,Saved=AllBusinessSaved});return;
        }
        var wire=Read<OrdinaryQuest295WireCommand>(packet);
        if(wire.Command is null){Result(peer,packet.Opcode,requestId,false,"quest295_request_invalid");return;}
        var command=wire.Command;
        var result=_quest295 is null?new Quest295Result(false,true,"quest295_disabled"):
            _quest295.Apply(new(id,command.Generation,peer.Account!,peer.Id),wire.Action,command);
        bool saved=result.Saved&&AllBusinessSaved;
        var outcome=!saved?OrdinaryQuest295Outcome.OutcomeUnknown:result.Accepted?
            OrdinaryQuest295Outcome.Committed:OrdinaryQuest295Outcome.NotCommitted;
        Send(peer,OrdinaryQuest295Op.Reply,new OrdinaryQuest295WireReply{RequestId=requestId,
            Reply=new(command,wire.Action,outcome,result.Code,result.Receipt?.Sha256,
                result.Receipt?.Data.ActorRevision??0,result.Receipt?.Data.PlayerRevision??0)});
    }
}
