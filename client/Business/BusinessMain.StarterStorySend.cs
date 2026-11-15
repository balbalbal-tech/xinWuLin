using Jianxia2.Shared;
using Jianxia2.Client.Networking;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private sealed record StarterStorySendFence(GameConnection Transport,long Connection,long Authentication,
        long Epoch,uint Character,int? Generation,AdventureMovementState? Movement,StarterStoryReply? Reply,
        string View,string Intent,ushort Opcode,Versioned Request)
    {public StarterStoryPending? Pending {get;set;} public BusinessMain.Pending? Owner {get;set;}}
    private StarterStorySendFence CaptureStarterStorySend(ushort opcode,Versioned request)=>new(
        _connection,_connectionGeneration,_authenticationGeneration,_starterStoryEpoch,_selected,
        _cachedBusinessState?.Generation,_adventureMovement,_starterStoryReply,_starterStoryView,_starterNpcIntent,opcode,request);
    private bool StarterStorySendViewCurrent(StarterStorySendFence fence)=>
        ReferenceEquals(fence.Transport,_connection)&&fence.Transport.Connected&&
        fence.Connection==_connectionGeneration&&fence.Authentication==_authenticationGeneration&&
        fence.Epoch==_starterStoryEpoch&&fence.Character==_selected&&fence.Generation==_cachedBusinessState?.Generation&&
        _authenticated&&!_leaving&&_inAdventure&&_ui.Page=="adventure"&&
        ReferenceEquals(fence.Reply,_starterStoryReply)&&
        fence.View==_starterStoryView&&fence.Intent==_starterNpcIntent;
    private bool StarterStorySendCurrent(StarterStorySendFence fence)
    {
        // Read/Open acquire fresh state/contact. Accept/Finish and other mutations retain
        // their original command; this pre-send fence does not retry or reinterpret either.
        // Do not call CanSend here: Track has installed this send's own pending record.
        var request=fence.Request;
        return StarterStorySendViewCurrent(fence)&&ReferenceEquals(fence.Movement,_adventureMovement)&&QuanzhouGameplayReady&&!_combatTestMode&&
            _adventureMovement is{Saved:true,Moving:false} movement&&_pendingAdventureMovement is null&&
            _pendingQuest283 is null&&_pendingStarterTraining is null&&_pendingNoviceHunting is null&&
            fence.Pending is{} pending&&ReferenceEquals(pending,_pendingStarterStory)&&
            pending.Id==request.RequestId&&pending.Opcode==fence.Opcode&&StarterStoryOwnerCurrent(pending)&&
            pending.MovementSession==movement.Session&&pending.PositionRevision==movement.PositionRevision&&
            pending.Revision==(request is StarterStoryCommand command?command.ExpectedRevision:
                request is StarterStoryOpenRequest open?open.ExpectedRevision:request is StarterTownTeamRequest team?team.ExpectedRevision:0)&&
            pending.Token==(request is StarterStoryCommand token?token.Session:"")&&
            pending.NpcKey==(request is StarterStoryOpenRequest npc?npc.NpcKey:fence.Reply?.Menu?.NpcKey??"")&&
            pending.ItemInstanceId==(request is StarterStoryEquipmentRequest item?item.InstanceId:0)&&
            pending.ItemGeneration==(request is StarterStoryEquipmentRequest generation?generation.ItemGeneration:0)&&
            Match(request.RequestId,fence.Opcode,out var owner)&&ReferenceEquals(owner,fence.Owner)&&owner.Character==fence.Character;
    }
    private void RetireUnsentStarterStory(StarterStorySendFence fence)
    {
        // Only call before SendAsync. An already sent mutation remains unknown on close;
        // no result, nonce retry, or server cancellation is manufactured here.
        bool retired=fence.Pending is{} pending&&ReferenceEquals(pending,_pendingStarterStory)&&pending.Id==fence.Request.RequestId;
        if(retired)_pendingStarterStory=null;
        if(_pending.TryGetValue(fence.Request.RequestId,out var owner)&&ReferenceEquals(owner,fence.Owner))
            _pending.Remove(fence.Request.RequestId);
        // No periodic story busy refresh exists. Release only this still-current view,
        // never a newer pending or owner; the UI setter is the final operation.
        if(retired&&_pendingStarterStory is null&&StarterStorySendViewCurrent(fence))_ui.SetStarterStoryBusy(false);
    }
}
