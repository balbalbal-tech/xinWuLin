using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private PathMovementClientSession? _pathMovement;
    private PathAuthorityCursor? _pathResetCursor;
    private Vector3? _pathFatalPose;
    private PathBinding? _pathPresentationBinding;
    private PathMovementClientSession? _pathRecoveryOwner;
    private AdventureMovementState? _pathRecoveryState;
    private string? _pathRecoveryEpoch;
    private long _pathRecoveryRevision;
    private Vector3? _pathRecoveryPose;
    // NEW fail-closed display policy, separate from the physical socket fatal
    // barrier. A retired route cannot hand the actor back to old snapshots.
    internal void HoldPathAuthorityRecovery(PathMovementClientSession session)
    {
        if(_player is null||_latest is null||session.Recovery!=PathClientRecovery.FreshAuthority||_pathFatalPose is not null)return;
        if(_pathRecoveryOwner is not null&&!ReferenceEquals(_pathRecoveryOwner,session))return;
        if(_pathMovement is not null&&!ReferenceEquals(_pathMovement,session))return;
        if(_pathRecoveryOwner is null)
        {
            _pathRecoveryOwner=session;_pathRecoveryState=_latest;_pathRecoveryEpoch=_pathPresentationBinding?.WorldEpoch;
            _pathRecoveryPose=_player.Position;
            _pathRecoveryRevision=Math.Max(_latest.PositionRevision,Math.Max(session.Authority?.PositionRevision??0,session.ResetCursor?.PositionRevision??0));
        }
        _pathMovement=null;_player.ClearPredictedMotion();
        _player.ConfigureSnapshotMotion((float)_latest.Speed);ApplyPosition(snap:true);
    }
    private static bool SamePathActor(AdventureMovementState a,AdventureMovementState b)=>
        a.CharacterId==b.CharacterId&&a.CharacterGeneration==b.CharacterGeneration&&a.Session==b.Session&&a.GsMap==b.GsMap&&a.ClientMap==b.ClientMap;
    private static bool MatchesPathBinding(AdventureMovementState state,PathBinding binding)=>
        state.CharacterId==binding.CharacterId&&state.CharacterGeneration==binding.Generation&&state.Session==binding.Session&&state.GsMap==binding.GsMap&&state.ClientMap==binding.ClientMap;
    private void ClearPathAuthorityRecovery()
    {_pathRecoveryOwner=null;_pathRecoveryState=null;_pathRecoveryEpoch=null;_pathRecoveryRevision=0;_pathRecoveryPose=null;}
    internal bool ReleasePathAuthorityToLegacy(PathMovementClientSession session)
    {
        if(_pathFatalPose is not null||session.Recovery!=PathClientRecovery.Legacy)return false;
        if(_pathRecoveryOwner is not null&&(!ReferenceEquals(_pathRecoveryOwner,session)||_latest is not{} state||
            _pathRecoveryState is not{} prior||!SamePathActor(state,prior)||!state.Saved||state.PositionRevision<_pathRecoveryRevision))return false;
        ClearPathAuthorityRecovery();_pathPresentationBinding=null;_pathResetCursor=session.ResetCursor;
        DetachPathMovement();ApplyPosition(snap:true);return true;
    }
    internal bool AttachPathMovement(PathMovementClientSession session)
    {
        if(!IsReady||_player is null||_map is null||!session.OwnsPresentation||_pathFatalPose is not null)return false;
        if(_pathRecoveryOwner is not null)
        {
            if(!ReferenceEquals(_pathRecoveryOwner,session)||session.Binding is not{} next||next.WorldEpoch.Length==0||next.WorldEpoch==_pathRecoveryEpoch||
                _latest is not{} state||_pathRecoveryState is not{} prior||!SamePathActor(state,prior)||!MatchesPathBinding(state,next)||
                !state.Saved||state.Moving||state.PositionRevision<_pathRecoveryRevision||session.ActivationAuthority is not{} admitted||
                !SamePathActor(admitted,state)||!admitted.Saved||admitted.Moving||admitted.PositionRevision<_pathRecoveryRevision||
                state.PositionRevision<admitted.PositionRevision||state.Position!=admitted.Position||state.XQ16!=admitted.XQ16||state.YQ16!=admitted.YQ16||state.Speed!=admitted.Speed)return false;
            ClearPathAuthorityRecovery();_pathResetCursor=null;
        }
        if(ReferenceEquals(_pathMovement,session))return true;
        _pathMovement=session;_pathPresentationBinding=session.Binding;var map=_map;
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
        if(_pathRecoveryPose is {} recovery)
        {_player.ConfigureSnapshotMotion((float)state.Speed);_player.UpdateState(recovery,false,_self?.Hp<=0,snap:true);return true;}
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
        _pathFatalPose??=_player.Position;ClearPathAuthorityRecovery();
        DetachPathMovement();
        _player.ConfigureSnapshotMotion((float)(_latest?.Speed??0));
        ApplyPosition(snap:true);
    }
    internal void DetachPathMovement()
    {
        if(_pathMovement is null)return;
        if(_pathMovement.Recovery==PathClientRecovery.FreshAuthority&&_player is not null&&_latest is not null)
        {HoldPathAuthorityRecovery(_pathMovement);return;}
        _pathResetCursor=_pathMovement.ResetCursor;
        if(_pathMovement.Recovery==PathClientRecovery.ConnectionRequired&&_player is not null)_pathFatalPose=_player.Position;
        _pathMovement=null;_player?.ClearPredictedMotion();
        if(_pathFatalPose is not null)_player?.ConfigureSnapshotMotion((float)(_latest?.Speed??0));
        ApplyPosition(snap:true); // Restore exactly one owner using latest authority.
    }
}
