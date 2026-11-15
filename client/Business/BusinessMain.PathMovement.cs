using System.Text.Json;
using Godot;
using NavigationMesh = Jianxia2.Shared.NavigationMesh;
using Jianxia2.Client.World;
using Jianxia2.Client.Networking;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // Deliberately not exported, environment-controlled, command-line enabled or
    // set by any shipped scene. Only an in-assembly integration probe can opt in.
    internal bool PathMovementEnabledForQa {get;set;}
    private PathMovementClientSession? _pathClient;
    private GameConnection? _pathFaultedConnection;
    private bool PathConnectionFaulted=>ReferenceEquals(_pathFaultedConnection,_connection);
    private bool _pathUnavailable,_pathAwaitingWorld,_pathRecoveryShown;
    private AdventureWorldState? _pathRetiredWorld;
    private bool PathOwnsInput=>PathConnectionFaulted||_pathClient is {Phase:PathClientPhase.Active or PathClientPhase.Negotiating} or {Phase:PathClientPhase.NeedsAuthority,Recovery:not PathClientRecovery.Legacy}||_pathAwaitingWorld;
    private void RetirePathMovement()
    {
        // A view/character lifecycle is not a recovered transport boundary.
        if(_pathClient?.Recovery==PathClientRecovery.ConnectionRequired)_pathFaultedConnection=_connection;
        _pathClient?.Invalidate("client_lifecycle_retired");_pathClient=null;
        _pathUnavailable=_pathAwaitingWorld=_pathRecoveryShown=false;_pathRetiredWorld=null;_adventure?.DetachPathMovement();
    }
    private bool TryPathMove(Vec3 destination)
    {
        CancelOrdinarySkillPreinput("新的路径移动意图");
        if(!PathOwnsInput)return false;
        if(PathConnectionFaulted||CombatTestMutationPending)return true;
        if(AdventureGameplayReady&&destination.IsFinite&&_authenticated&&!_leaving&&_inAdventure&&_adventure.IsReady&&_adventureWorld?.Self.Hp>0)
            _pathClient?.Click(new(){X=destination.X,Z=destination.Z});
        return true;
    }
    private bool TryPathStop()
    {CancelOrdinarySkillPreinput("显式路径停止");if(!PathOwnsInput)return false;if(!PathConnectionFaulted&&AdventureWorldScopeReady)_pathClient?.Stop();return true;}
    private void SendPathMovement(PathWireMessage command)
    {
        if (!LegacyGameplayEnabled) return;
        if(!_connection.Connected){_pathClient?.Invalidate("connection_closed");return;}
        if(command is PathIntent)
        {
            // Same client-side UI invalidations as legacy movement dispatch.
            InvalidateOrdinaryCombat();CloseStarterStory();InvalidateStarterTraining();InvalidateNoviceHunting();CloseActiveSkills();
        }
        _=_connection.SendPathAsync(command);
    }
    private void CapturePathConnectionFault()
    {
        if(_pathClient?.Recovery!=PathClientRecovery.ConnectionRequired)return;
        _pathFaultedConnection=_connection;
        _adventure?.HoldPathConnectionRecovery();
    }
    private void CapturePathAuthorityRecovery()
    {if(!PathConnectionFaulted&&_pathClient is{Recovery:PathClientRecovery.FreshAuthority} session)_adventure?.HoldPathAuthorityRecovery(session);}
    private bool HandlePathMovement(Packet packet)
    {
        if(packet.Opcode==Op.Result&&PathMovementEnabledForQa&&_pathClient is not null&&_authenticated&&!_leaving&&
            TryDecodeWantedLifecycleAction(packet,out var failure)&&_pathClient.ReceiveFailure(failure))
        {CapturePathConnectionFault();CapturePathAuthorityRecovery();return true;}
        if(packet.Opcode is <PathMovementOp.Negotiate or >PathMovementOp.HeartbeatAck)return false;
        if(!PathMovementEnabledForQa||_pathClient is null||!_authenticated||_leaving||!_inAdventure)return true;
        if(_pathClient.Receive(packet))
        {CapturePathConnectionFault();CapturePathAuthorityRecovery();
            if(_pathClient.OwnsPresentation&&!_adventure.AttachPathMovement(_pathClient))
            {_pathClient.Invalidate("presentation_authority_mismatch");CapturePathAuthorityRecovery();}}
        return true;
    }
    private void ProcessPathMovement()
    {
        if(!PathMovementEnabledForQa){if(_pathClient is not null)RetirePathMovement();return;}
        CapturePathConnectionFault();
        if(PathConnectionFaulted)
        {
            _adventure.HoldPathConnectionRecovery();
            if(!_pathRecoveryShown){_pathRecoveryShown=true;_ui.SetAdventureNotice("服务端权威状态恢复中，请等待服务端恢复后重新登录");}
            return;
        }
        _pathFaultedConnection=null;
        if (_adventureMovement is { } mapState && (mapState.GsMap != 100 || mapState.ClientMap != 10025))
        { if (_pathClient is not null) RetirePathMovement(); return; }
        if(!AdventureGameplayReady||_pathUnavailable||!_inAdventure||!_authenticated||_leaving||!_adventure.IsReady)return;
        if(_adventureMovement is not {} state||_adventureWorld is not {} world||world.Self.Hp<=0)
        {_pathClient?.Invalidate("authority_unavailable");_adventure.DetachPathMovement();return;}
        if(_pathClient is {} current)
        {
            current.Poll();
            if(current.Phase==PathClientPhase.Active)
            {
                if(!state.Saved)current.Invalidate("authority_not_saved");
                else if(_adventure.AttachPathMovement(current))return;
                else current.Invalidate("presentation_authority_mismatch");
            }
            if(current.Phase==PathClientPhase.Negotiating)return;
            if(current.Phase==PathClientPhase.NeedsAuthority&&!_pathAwaitingWorld)
            {
                CapturePathAuthorityRecovery();_adventure.DetachPathMovement();
                if(current.Recovery==PathClientRecovery.ConnectionRequired)
                {
                    if(!_pathRecoveryShown){_pathRecoveryShown=true;_ui.SetAdventureNotice("服务端权威状态恢复中，请等待服务端恢复后重新登录");}
                    return;
                }
                // A server which declined the feature remains on legacy for this
                // character visit. Never auto-enable after a late negotiation.
                if(current.Recovery==PathClientRecovery.Legacy)
                {
                    if(!_adventure.ReleasePathAuthorityToLegacy(current))return;
                    _pathUnavailable=true;_pathClient=null;return;
                }
                _pathAwaitingWorld=true;_pathRetiredWorld=world;RequestAdventureWorld();return;
            }
        }
        if(_pathAwaitingWorld&&ReferenceEquals(world,_pathRetiredWorld))return;
        if(_pendingAdventureMovement is not null||!state.Saved||state.Moving||world.Movement is not {} observed||
            observed.Session!=state.Session||observed.PositionRevision!=state.PositionRevision||observed.Position!=state.Position||!observed.Saved||observed.Moving)return;
        if(_pathClient is null)
        {
            const string path="res://assets/maps/10025_quanzhou/navigation.json.gz";
            using var doc=JsonDocument.Parse(NavigationMesh.DecodePayload(Godot.FileAccess.GetFileAsBytes(path),true));
            _pathClient=new(NavigationMesh.FromJson(doc.RootElement.GetProperty("navigation")),NavigationSemantics.Describe(doc.RootElement),
                SendPathMovement,()=>checked((long)Time.GetTicksMsec()),enabled:true);
        }
        if(_pathClient.Begin(state)){_pathAwaitingWorld=false;_pathRetiredWorld=null;}
    }
}
