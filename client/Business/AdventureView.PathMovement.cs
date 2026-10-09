using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private PathMovementClientSession? _pathMovement;
    private PathAuthorityCursor? _pathResetCursor;
    private Vector3? _pathFatalPose;
    internal bool AttachPathMovement(PathMovementClientSession session)
    {
        if(!IsReady||_player is null||_map is null||!session.OwnsPresentation)return false;
        if(ReferenceEquals(_pathMovement,session))return true;
        _pathMovement=session;var map=_map;
        _player.ConfigurePredictedMotion((delta,frame)=>
        {
            if(_self?.Hp<=0)session.Invalidate("actor_dead");
            var point=session.Step(delta,frame);var direction=session.Direction;
            // Exact existing Unity X/Z -> Godot ground projection, then the
            // existing priority-100 camera follows this frame's actor transform.
            return new(map.RenderActorPosition(new Vec3(point.X,0,point.Z)),new(direction.X,0,-direction.Z),session.WantsLocomotion);
        });
        return true;
    }
    // An ordered reset may arrive one frame before its legacy World snapshot.
    // Preserve that newer authority instead of snapping back to stale _latest.
    private bool HoldPathResetPosition(AdventureMovementState state)
    {
        if(_player is null||_map is null||_camera is null)return false;
        if(_pathFatalPose is {} held)
        {_player.UpdateState(held,false,_self?.Hp<=0,snap:true);return true;}
        if(_pathResetCursor is not {} cursor)return false;
        if(state.PositionRevision>cursor.PositionRevision||state.PositionRevision==cursor.PositionRevision&&state.XQ16==cursor.XQ16&&state.YQ16==cursor.YQ16)
        {_pathResetCursor=null;return false;}
        _player.ConfigureSnapshotMotion((float)cursor.Speed);
        _player.UpdateState(_map.RenderActorPosition(new((float)cursor.Position.X,0,(float)cursor.Position.Z)),false,_self?.Hp<=0,snap:true);
        Vector3 focus=ActiveSkillCameraFocus(_player.Position);_camera.Position=new(focus.X,focus.Y+14.001f,focus.Z);
        return true;
    }
    internal void HoldPathConnectionRecovery()
    {
        if(_player is null)return;
        _pathFatalPose??=_player.Position;
        DetachPathMovement();
        _player.ConfigureSnapshotMotion((float)(_latest?.Speed??0));
        ApplyPosition(snap:true);
    }
    internal void DetachPathMovement()
    {
        if(_pathMovement is null)return;
        _pathResetCursor=_pathMovement.ResetCursor;
        if(_pathMovement.Recovery==PathClientRecovery.ConnectionRequired&&_player is not null)_pathFatalPose=_player.Position;
        _pathMovement=null;_player?.ClearPredictedMotion();
        if(_pathFatalPose is not null)_player?.ConfigureSnapshotMotion((float)(_latest?.Speed??0));
        ApplyPosition(snap:true); // Restore exactly one owner using latest authority.
    }
}
