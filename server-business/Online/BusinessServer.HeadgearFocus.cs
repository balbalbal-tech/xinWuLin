using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.HeadgearFocus;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private HeadgearFocusTransaction? _headgearFocus;
    private bool _headgearFocusEnabled;
    private static bool HeadgearFocusOpcode(ushort opcode)=>opcode is OrdinaryHeadgearFocusOp.Read or OrdinaryHeadgearFocusOp.Change;
    private string? HeadgearFocusAuthority(HeadgearFocusCaller caller,bool full)
    {
        if(!_headgearFocusEnabled||_headgearFocus is null)return "headgear_disabled";
        if(!_peers.TryGetValue(caller.OwnerToken,out var peer)||peer.TravelTerminal||peer.MobileBootstrap)return "headgear_ordinary_owner_required";
        string? denied=CraftAdmission(new(caller.CharacterId,caller.Generation,caller.Account,caller.OwnerToken),full);
        if(denied is not null)return denied;
        var player=_store.State.AdventurePlayers[caller.CharacterId];
        if(!HeadgearBirthPolicy.Authorised(_store.State,player))return "headgear_fresh_character_required";
        if(_travelSelections.TryGetValue(peer.Id,out var selection)&&(!selection.Ready||selection.Generation!=caller.Generation))return "map_loading";
        return null;
    }
    private OrdinaryHeadgearFocusView HeadgearFocusView(Peer peer,uint id,string code="")
    {
        var c=CraftCaller(peer);if(c is null||c.CharacterId!=id||HeadgearFocusAuthority(new(id,c.Generation,c.Account,c.OwnerToken),false) is{} denied)
            return new(0,0,0,0,null,0,0,false,null,null,AllBusinessSaved,code.Length>0?code:"headgear_unavailable");
        var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];
        var item=p.HeadgearUse is{} issued&&p.Inventory.Items.TryGetValue(issued.GrantedInstanceId,out var cap)?cap:null;
        var last=p.HeadgearFocus?.Receipts.LastOrDefault();
        bool equipped=item is not null&&p.Inventory.Equipment.TryGetValue(OrdinaryHeadgearFocusDefinitions.EquipmentLocation,out long located)&&located==item.InstanceId;
        return new(id,p.CharacterGeneration,a.Revision,p.Revision,p.HeadgearFocusBirth!.Intent.Headgear,item?.InstanceId??0,item?.Generation??0,
            equipped,last?.Command.OperationId,last?.ReceiptSha256,AllBusinessSaved,code);
    }
    private void HandleHeadgearFocus(Peer peer,uint id,Packet packet,string requestId)
    {
        if(packet.Opcode==OrdinaryHeadgearFocusOp.Read)
        {
            Read<OrdinaryHeadgearFocusReadRequest>(packet);
            Send(peer,OrdinaryHeadgearFocusOp.State,new OrdinaryHeadgearFocusWireState{RequestId=requestId,State=HeadgearFocusView(peer,id)});return;
        }
        var wire=Read<OrdinaryHeadgearFocusChangeRequest>(packet);
        if(wire.Command is null){Result(peer,packet.Opcode,requestId,false,"headgear_request_invalid");return;}
        var result=_headgearFocus is null?new HeadgearFocusResult(OrdinaryHeadgearFocusOutcome.OutcomeUnknown,"headgear_disabled"):
            _headgearFocus.Apply(new(id,wire.Command.Generation,peer.Account!,peer.Id),wire.Command);
        var view=HeadgearFocusView(peer,id);
        var outcome=view.Saved?result.Outcome:OrdinaryHeadgearFocusOutcome.OutcomeUnknown;
        Send(peer,OrdinaryHeadgearFocusOp.Reply,new OrdinaryHeadgearFocusWireReply{RequestId=requestId,
            Reply=new(wire.Command,outcome,result.Code,result.Receipt?.ReceiptSha256,view)});
        if(outcome==OrdinaryHeadgearFocusOutcome.Committed&&!result.Replay)PublishCraftMutation(peer);
    }
    private bool ReplayHeadgearFocus(Peer peer,Packet packet,string requestId)
    {
        if(!HeadgearFocusOpcode(packet.Opcode))return false;
        if(peer.Character is not uint id||!_selected.TryGetValue(id,out long owner)||owner!=peer.Id)
        {Result(peer,packet.Opcode,requestId,false,"character_required");return true;}
        HandleHeadgearFocus(peer,id,packet,requestId);return true;
    }
    private void CreateHeadgearFocusAdventure(Peer peer,OrdinaryHeadgearFocusCreateRequest request,string requestId)
    {
        string code=request.Intent is null?"headgear_creation_intent":_adventureCreation is null?"adventure_not_enabled":peer.Character is not null?"leave_character_first":!AllBusinessSaved?"world_save_pending":"";
        var result=code.Length>0?new AdventureCreationResult(false,AllBusinessSaved,code):
            _adventureCreation!.CreateHeadgearFocus(peer.Account!,request.CreationId,request.Name,request.AppearanceId,request.Gender,request.PolicyId,
                request.PolicyVersion,request.Intent,_headgearFocusEnabled&&!peer.MobileBootstrap);
        var intent=result.Accepted&&_store.State.AdventurePlayers.TryGetValue(result.CharacterId,out var created)?created.HeadgearFocusBirth?.Intent:null;
        Send(peer,OrdinaryHeadgearFocusOp.CreateResult,new OrdinaryHeadgearFocusCreateResult{RequestId=requestId,CreationId=request.CreationId,
            Accepted=result.Accepted,Saved=result.Saved&&AllBusinessSaved,Code=result.Code,CharacterId=result.CharacterId,CreatedIntent=intent,Characters=Characters(peer.Account!)});
    }
}
