using Godot;
using Jianxia2.Client.Business.FieldAi;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.World;

public partial class ActorView
{
    private NewFieldAiClientScope? _fieldAiScope,_fieldAiRememberedScope;
    private long _fieldAiGeneration,_fieldAiTargetRevision,_fieldAiPoseRevision,_fieldAiCue;
    private string _fieldAiAttackClip="";
    internal string NewFieldAiDiagnostic{get;private set;}="disabled";
    // Called only for a batch admitted by NewFieldAiPresentationState and the canonical1183 source resolver.
    // This is a runtime transform; immutable population/source spawn records are never changed.
    internal bool ApplyNewFieldAiPose(NewFieldAiClientScope scope,NewFieldAiPose pose,Vector3 renderedPosition)
    {
        if(!NativePresentation||ModelPath!=NewWorldSourceMotionAssets.WulaiModel||EntityId!=pose.EntityId||pose.PrototypeId!=1183||_newConfiguredCombatLife!=pose.Generation||Dead||_overheadHealth?.State is not{} health||health.Generation!=pose.Generation||health.Revision!=pose.TargetRevision||health.Hp<=0||!renderedPosition.IsFinite()||!IsInsideTree()||IsQueuedForDeletion())return false;
        if(_fieldAiScope!=scope||_fieldAiGeneration!=pose.Generation)CancelNewFieldAiPresentation();
        if(_fieldAiScope==scope&&_fieldAiGeneration==pose.Generation&&pose.PoseRevision<_fieldAiPoseRevision)return false;
        if(_fieldAiRememberedScope!=scope){_fieldAiCue=0;_fieldAiRememberedScope=scope;}
        _fieldAiScope=scope;_fieldAiGeneration=pose.Generation;_fieldAiTargetRevision=pose.TargetRevision;_fieldAiPoseRevision=pose.PoseRevision;
        // NEW bounded snapshots snap to the authoritative mapped point; no invented chord/path through walls.
        if(pose.Moving||Position!=renderedPosition)WakeConfiguredIdleAnimation();
        if(pose.Moving)FacePoint(renderedPosition);
        UpdateState(renderedPosition,pose.Moving,dead:false,snap:true);
        SetMeta("new_field_ai_runtime_pose_revision",pose.PoseRevision);
        return true;
    }
    internal bool PlayNewFieldAiAttack(NewFieldAiClientScope scope,NewFieldAiAttackCue cue,Vector3 renderedTarget)
    {
        if(!renderedTarget.IsFinite()||_fieldAiScope!=scope||_fieldAiGeneration!=cue.Generation||_newConfiguredCombatLife!=cue.Generation||_fieldAiTargetRevision!=cue.TargetRevision||_fieldAiPoseRevision!=cue.PoseRevision||cue.EntityId!=EntityId||cue.Sequence<=_fieldAiCue||cue.DisplaySpellId!=11971||cue.SourceLevelRecordId!=11989||cue.Animation!="act"||Dead||_overheadHealth?.State is not{} health||health.Generation!=cue.Generation||health.Revision!=cue.TargetRevision||health.Hp<=0||!Visible||!IsInsideTree()||IsQueuedForDeletion()||_model is null||_anim is null||!NewWorldSourceMotionAssets.ExactWulai(_model))return false;
        _fieldAiCue=cue.Sequence;FacePoint(renderedTarget);
        // The retained Wulai prefab's act maps to converted attack (act_274.anim), not a generic model fallback.
        // No PlayTrainingClip: it writes Dead. No timer/signal calls gameplay or applies health/MP.
        string actual=TrainingClip("attack");var animation=_anim.GetAnimation(actual);
        if(!double.IsFinite(animation.Length)||animation.Length is <=0 or >30||animation.GetTrackCount() is <1 or >512)
        {NewFieldAiDiagnostic="fallback_invalid_attack_animation_structure";return false;}
        for(int i=0;i<animation.GetTrackCount();i++)
            if(animation.TrackGetType(i) is not (Animation.TrackType.Position3D or Animation.TrackType.Rotation3D or Animation.TrackType.Scale3D)||animation.TrackGetKeyCount(i) is <1 or >10000)
            {NewFieldAiDiagnostic="fallback_unsafe_attack_track";return false;}
        WakeConfiguredIdleAnimation(); // Resume only the published idle-budget pause owned by this actor.
        _fieldAiAttackClip=actual;_trainingPlayback=false;_trainingPlaybackOwner="";_actionTime=animation.Length;_playing="attack";_playingSpeed=1;
        animation.LoopMode=Animation.LoopModeEnum.None;_anim.Stop();_anim.Play(actual,0,1);_anim.Advance(0);
        SetMeta("new_field_ai_source_animation","act_274");SetMeta("new_field_ai_display_spell",11971);SetMeta("new_field_ai_cue_sequence",cue.Sequence);SetMeta("new_field_ai_health_mutation",false);
        NewFieldAiDiagnostic="NEW_permit_cue_original_act274_no_skill_level_no_damage";return true;
    }
    internal void ReconcileNewFieldAiHealth(NewFieldAiClientScope scope,long generation,long revision,bool alive)
    {
        if(_fieldAiScope is not null&&(_fieldAiScope!=scope||_fieldAiGeneration!=generation||_fieldAiTargetRevision!=revision||!alive))CancelNewFieldAiPresentation();
    }
    // Owner invokes before accepted health/life changes, actor replacement, map/connection change or teardown.
    internal void CancelNewFieldAiPresentation()
    {
        if(_fieldAiAttackClip.Length>0&&_anim is not null&&GodotObject.IsInstanceValid(_anim)&&_anim.CurrentAnimation==_fieldAiAttackClip)
        {WakeConfiguredIdleAnimation();_anim.Stop();_actionTime=Dead?999:0;_playing="";if(!Dead)Play(_moving?"run":"idle");}
        if(_fieldAiScope is not null)UpdateState(Position,moving:false,dead:Dead,snap:true);
        _fieldAiScope=null;_fieldAiGeneration=_fieldAiTargetRevision=_fieldAiPoseRevision=0;_fieldAiAttackClip="";
        // Do not reset the cue high-water mark on a same-actor cancellation.
        NewFieldAiDiagnostic="cancelled_no_gameplay_write";
    }
}
