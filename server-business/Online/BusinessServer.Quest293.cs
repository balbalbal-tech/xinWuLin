using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.FactionTravel;
using Jianxia2.BusinessHost.Quest293Transactions;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private Quest293Transaction? _quest293;
    private bool _quest293Enabled;
    private static bool Quest293Opcode(ushort op)=>op is OrdinaryQuest293Op.Read or OrdinaryQuest293Op.Commit;
    private string? Quest293Authority(Peer peer,uint id,bool full)
    {
        // Existing current selection/session/acknowledged map and activity gates
        // remain the sole authority, not a record of a previously Ready task.
        var denied=Quest283Authority(peer,id,full);
        if(denied is not null)return denied;
        if(!_quest293Enabled||_quest293 is null)return "quest293_disabled";
        return _store.State.AdventurePlayers[id].Quest293Birth is not null?null:"quest293_fresh_character_required";
    }
    private string? Quest293Contact(uint id,OrdinaryQuest293Action action)
    {
        var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];
        if(p.Position.Map!=204||a.Map!=204||a.Travel is not {FightState:1}||!FactionTravelPolicy.Away(p)||
            !FactionTravelPolicy.CurrentBindingValid(p))return "quest293_shaolin_required";
        bool contact=action==OrdinaryQuest293Action.Accept?_adventureMaps?.CanContactXuanci(p.Position)==true:
            action==OrdinaryQuest293Action.Finish&&_adventureMaps?.CanContactXuanming(p.Position)==true;
        return contact?null:"quest293_contact_required";
    }
    private void HandleQuest293(Peer peer,uint id,Packet packet,string requestId)
    {
        if(packet.Opcode==OrdinaryQuest293Op.Read)
        {
            Read<OrdinaryQuest293ReadRequest>(packet);
            string? denied=Quest293Authority(peer,id,false);
            if(denied is not null)
            {Send(peer,OrdinaryQuest293Op.State,new OrdinaryQuest293State{RequestId=requestId,Code=denied,Saved=AllBusinessSaved});return;}
            var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];
            Send(peer,OrdinaryQuest293Op.State,new OrdinaryQuest293State{RequestId=requestId,CharacterId=id,Generation=p.CharacterGeneration,
                ActorRevision=a.Revision,PlayerRevision=p.Revision,Identity=p.Quest293Birth!.Identity,
                Completion283Sha256=p.Quest283?.Completion?.Sha256,AcceptanceSha256=p.Quest293?.Acceptance.Sha256,
                CompletionSha256=p.Quest293?.Completion?.Sha256,Saved=AllBusinessSaved});return;
        }
        var wire=Read<OrdinaryQuest293WireCommand>(packet);
        if(wire.Command is null){Result(peer,packet.Opcode,requestId,false,"quest293_request_invalid");return;}
        var command=wire.Command;
        var result=_quest293 is null?new Quest293Result(false,true,"quest293_disabled"):
            _quest293.Apply(new(id,command.Generation,peer.Account!,peer.Id),wire.Action,command);
        bool saved=result.Saved&&AllBusinessSaved;
        var outcome=!saved?OrdinaryQuest293Outcome.OutcomeUnknown:result.Accepted?
            OrdinaryQuest293Outcome.Committed:OrdinaryQuest293Outcome.NotCommitted;
        Send(peer,OrdinaryQuest293Op.Reply,new OrdinaryQuest293WireReply{RequestId=requestId,
            Reply=new(command,wire.Action,outcome,result.Code,result.Receipt?.Sha256,
                result.Receipt?.Data.ActorRevision??0,result.Receipt?.Data.PlayerRevision??0)});
    }
    private void CreateQuest293Adventure(Peer peer,OrdinaryQuest293CreateRequest request,string requestId)
    {
        string code=_adventureCreation is null?"adventure_not_enabled":peer.Character is not null?"leave_character_first":
            !AllBusinessSaved?"world_save_pending":"";
        var result=code.Length!=0?new AdventureCreationResult(false,AllBusinessSaved,code):
            _adventureCreation!.CreateQuest293(peer.Account!,request.CreationId,request.Name,request.AppearanceId,request.Gender,
                request.PolicyId,request.PolicyVersion,request.Identity,_quest293Enabled&&request.Gender=="male");
        var identity=result.Accepted&&_store.State.AdventurePlayers.TryGetValue(result.CharacterId,out var created)?created.Quest293Birth?.Identity:null;
        Send(peer,OrdinaryQuest293Op.CreateResult,new OrdinaryQuest293CreateResult{RequestId=requestId,CreationId=request.CreationId,
            Accepted=result.Accepted,Saved=result.Saved&&AllBusinessSaved,Code=result.Code,CharacterId=result.CharacterId,
            CreatedIdentity=identity,Characters=Characters(peer.Account!)});
    }
}
