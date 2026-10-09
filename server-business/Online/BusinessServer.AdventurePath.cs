using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private AdventurePathHandler? _adventurePath;
    internal Action? AfterPathCommandForTest {get;set;}
    // A durable but unpublished proposal makes the live snapshot untrustworthy,
    // even if all legacy IsSaved flags happen to be true. Path never publishes it.
    private bool PathAuthorityFaulted=>_store.WholeTransitionUnpublished||_store.SecondLessonUnpublished||
        _store.HasUnpublishedDurableSnapshot?.Invoke()==true||_ordinaryCombatFaulted||_activeSkills?.WholeProposalFaulted==true||
        _ordinaryGrowth?.Faulted==true||_ordinaryCrafting?.Faulted==true||_starterStory?.Faulted==true||_ordinaryStorage?.Faulted==true;
    private static bool PathClientOpcode(ushort op)=>op is PathMovementOp.Negotiate or PathMovementOp.Intent or PathMovementOp.Stop or PathMovementOp.Heartbeat;
    private void InitializeAdventurePath(string navigationFile,bool enabled)
    {
        using var document=JsonDocument.Parse(NavigationMesh.DecodePayload(File.ReadAllBytes(navigationFile),true));
        _adventurePath=new(_adventureMovement!,NavigationSemantics.Describe(document.RootElement),enabled,_time,
            (id,owner,request)=>ExecuteAdventureMovement(_peers[owner],id,request,AdventureMovementOp.Move),
            (id,owner,request)=>ExecuteAdventureMovement(_peers[owner],id,request,AdventureMovementOp.Stop));
    }
    private static void SendPath(Peer peer,PathWireMessage message)
    {
        var packet=PathMovementCodec.Encode(message);byte[] frame=FrameCodec.Encode(packet.Opcode,packet.Payload);
        peer.Enqueue(frame);peer.Capture?.Add(frame);
    }
    private void HandleAdventurePath(Peer peer,uint id,Packet packet)
    {
        if(_adventurePath is null)throw new InvalidOperationException("adventure_character_required");
        var message=PathMovementCodec.DecodeClientCommand(packet);
        switch(message)
        {
            case PathNegotiate negotiate:
                if(!AllBusinessSaved)throw new InvalidOperationException("world_save_pending");
                SendPath(peer,_adventurePath.Negotiate(id,peer.Id,negotiate));
                PublishAdventureMovementEffects(peer,AdventureMovementOp.Stop,true);break;
            case PathIntent intent:
                var accepted=_adventurePath.Intent(id,peer.Id,intent);
                AfterPathCommandForTest?.Invoke();
                // Staged cancellation can make a durable proposal unpublished
                // during this command, after the entry/cache gate was checked.
                if(PathAuthorityFaulted){TryResetAdventurePath(peer,id,"path_authority_unpublished",intent.RequestId);return;}
                SendPath(peer,accepted);
                PublishAdventureMovementEffects(peer,AdventureMovementOp.Move,accepted is PathAccepted);break;
            case PathStop stop:
                SendPath(peer,_adventurePath.Stop(id,peer.Id,stop));
                PublishAdventureMovementEffects(peer,AdventureMovementOp.Stop,true);break;
            case PathHeartbeat heartbeat:SendPath(peer,_adventurePath.Heartbeat(id,peer.Id,heartbeat));break;
        }
    }
    private void ReleasePathForLegacy(Peer peer,uint id)
    {if(PathAuthorityFaulted){TryResetAdventurePath(peer,id,"path_authority_unpublished");return;}
        if(_adventurePath?.ReleaseToLegacy(id,peer.Id) is {} reset)SendPath(peer,reset);}
    private bool TryResetAdventurePath(Peer peer,uint id,string code,string? requestId=null)
    {
        bool unavailable=PathAuthorityFaulted;
        var reset=_adventurePath?.Reset(id,peer.Id,unavailable?"path_authority_unpublished":code,requestId,authorityUnavailable:unavailable);
        if(reset is null)return false;
        SendPath(peer,reset);if(!unavailable)PublishAdventureMovementEffects(peer,AdventureMovementOp.Stop,true);return true;
    }
    private void SweepAdventurePaths()
    {
        if(_adventurePath is null)return;
        foreach(var(id,owner) in _adventurePath.Sessions())
        {
            if(!_peers.TryGetValue(owner,out var peer)||peer.Character!=id){_adventurePath.Forget(id,owner);continue;}
            bool expired=_adventurePath.Expired(id,owner);
            if(PathAuthorityFaulted||expired||_adventurePath.Poll(id,owner).MustReset)
                TryResetAdventurePath(peer,id,expired?"path_lease_expired":"path_authority_changed");
        }
    }
    private void PublishAdventurePaths()
    {
        if(_adventurePath is null)return;
        foreach(var(id,owner) in _adventurePath.Sessions())
        {
            if(!_peers.TryGetValue(owner,out var peer)||peer.Character!=id)continue;
            if(PathAuthorityFaulted){TryResetAdventurePath(peer,id,"path_authority_unpublished");continue;}
            var update=_adventurePath.Poll(id,owner);
            if(update.MustReset){TryResetAdventurePath(peer,id,"path_authority_changed");continue;}
            if(update.Correction is not null)SendPath(peer,update.Correction);
        }
    }
}
