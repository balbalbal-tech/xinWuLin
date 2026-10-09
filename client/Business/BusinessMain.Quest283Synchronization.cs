using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // NEW bounded fact barrier: a2454 may precede Business/World after learning.
    // It never sets local movement, opens a window, acknowledges a write, or
    // relaxes the exact revision boundary. One candidate expires after5seconds.
    private sealed record Quest283AwaitedChanged(Quest283State State,long Connection,long Authentication,
        long AdventureEpoch,long Epoch,Vec3 Position,long Sequence,ulong Deadline);
    private Quest283AwaitedChanged? _quest283AwaitedChanged;
    private bool Quest283ChangedAuthorityProves(Quest283State state) => Quest283RevisionsReady(state) &&
        _adventureWorld is {Saved:true,Self.Hp:>0,Movement:{Saved:true,Moving:false}} world &&
        world.Movement.PositionRevision==state.PositionRevision && world.Movement.Position==_adventureMovement!.Position &&
        world.Movement.LastSequence==_adventureMovement.LastSequence && world.Self.Experience==state.Experience && world.Self.Sect==state.Sect &&
        _cachedBusinessState!.Adventure is {} actor && actor.Revision==state.PlayerRevision && actor.Experience==state.Experience && actor.Sect==state.Sect;
    private void DeferQuest283Changed(Quest283State state)
    {
        if(!Quest283SessionOwner||_adventureWorld is not{Saved:true,Self.Hp:>0}||!state.Saved||state.Menu is not null||_adventureMovement is not{Saved:true,Moving:false} movement||
            !Quest283Envelope.Matches(state,movement,_travelState!.MapEpoch)||state.PositionRevision!=state.PlayerRevision||
            state.PositionRevision<movement.PositionRevision||state.ActorRevision<_cachedBusinessState!.Revision||state.PlayerRevision<_adventureWorld!.Self.Revision||
            state.PositionRevision==movement.PositionRevision&&state.ActorRevision==_cachedBusinessState.Revision&&state.PlayerRevision==_adventureWorld.Self.Revision||
            _quest283AwaitedChanged is{} previous&&!Quest283Monotonic(previous.State,state))return;
        ulong deadline=_quest283AwaitedChanged?.Deadline??Time.GetTicksMsec()+Quest283Contract.RpcTimeoutMilliseconds;
        if(_quest283View.Length>0)CloseQuest283();
        _quest283AwaitedChanged=new(state,_connectionGeneration,_authenticationGeneration,_adventureEpoch,_quest283Epoch,movement.Position,movement.LastSequence,deadline);
    }
    private void ReconcileQuest283Changed()
    {
        if(_quest283AwaitedChanged is not{} held)return;var state=held.State;
        bool owner=held.Connection==_connectionGeneration&&held.Authentication==_authenticationGeneration&&held.AdventureEpoch==_adventureEpoch&&
            held.Epoch==_quest283Epoch&&Time.GetTicksMsec()<held.Deadline&&Quest283SessionOwner&&_adventureWorld is{Saved:true,Self.Hp:>0}&&
            _adventureMovement is{Saved:true,Moving:false} movement&&Quest283Envelope.Matches(state,movement,_travelState!.MapEpoch)&&
            movement.Position==held.Position&&movement.LastSequence==held.Sequence&&movement.PositionRevision<=state.PositionRevision&&
            _cachedBusinessState!.Revision<=state.ActorRevision&&_adventureWorld!.Self.Revision<=state.PlayerRevision&&
            _quest283State is{} prior&&Quest283Monotonic(prior,state);
        if(!owner){_quest283AwaitedChanged=null;return;}
        if(_pendingQuest283 is null&&Quest283ChangedAuthorityProves(state))
        {_quest283AwaitedChanged=null;ObserveQuest283(state);ReplayQuest283DeferredStory();}
    }

    private sealed record Quest283StarterRefresh(long Connection,long Authentication,long Adventure,long StoryEpoch,string Token,long Revision);
    private Quest283StarterRefresh? _quest283StarterRefreshTarget;
    private string _quest283StarterRefreshRpc="";
    private bool Quest283StarterRefreshCurrent(Quest283StarterRefresh? target) => target is not null&&
        target.Connection==_connectionGeneration&&target.Authentication==_authenticationGeneration&&target.Adventure==_adventureEpoch&&target.StoryEpoch==_starterStoryEpoch&&
        _starterStoryView=="npc"&&_pendingStarterStory is null&&_starterStoryReply is{Accepted:true,Saved:true,Menu:{NpcKey:Quest283Contract.Yesou} menu}&&
        menu.Session==target.Token&&menu.Revision==target.Revision&&menu.CharacterId==_selected&&menu.Generation==_cachedBusinessState?.Generation&&
        menu.ExpiresUnixMs>DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()&&menu.Revision==_adventureWorld?.Self.Revision&&
        Quest283Envelope.NpcContact(_adventureWorld,_adventureMovement,Quest283Contract.Yesou);
    private void RequestQuest283StarterRefresh()
    {
        if(_starterStoryReply?.Menu is not{} menu)return;
        var target=new Quest283StarterRefresh(_connectionGeneration,_authenticationGeneration,_adventureEpoch,_starterStoryEpoch,menu.Session,menu.Revision);
        if(target==_quest283StarterRefreshTarget||!Quest283StarterRefreshCurrent(target))return;
        if(RequestQuest283State())
        {_quest283StarterRefreshTarget=target;_quest283StarterRefreshRpc=_pendingQuest283!.Request.RequestId;}
    }
}
