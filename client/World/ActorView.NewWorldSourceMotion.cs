using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual.Unarmed;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.World;
public partial class ActorView
{
    private ZhanmoSourceAnimation? _newWorldUnarmed;
    private string _newWorldTargetClip="";private long _newWorldMotionLife;private readonly NewWorldCorpseWindow _newWorldCorpse=new();
    internal string NewWorldSourceMotionDiagnostic{get;private set;}="not_requested";
    // Only a future explicit NEW motion profile calls this; existing Initialize defaults remain unchanged.
    internal void InitializeNewWorldMotionHero(uint id,string authenticatedTitle,Color nameColor)
    {
        if(string.IsNullOrWhiteSpace(authenticatedTitle))throw new InvalidDataException("new_motion_authenticated_title_required");
        Initialize(id,authenticatedTitle,UnarmedSourceData.ModelPath,nameColor,nativePresentation:true);
        if(_name is not null)throw new InvalidDataException("new_motion_duplicate_name");
        _name=new Label3D{Name="NewWorldMotionHeroName",Text=authenticatedTitle,Font=Jianxia2.Client.UI.SourceFonts.Load("res://assets/fonts/simhei.ttf"),FontSize=36,PixelSize=.007f,Modulate=nameColor,
            Billboard=BaseMaterial3D.BillboardModeEnum.Enabled,NoDepthTest=true,RenderPriority=110,OutlineRenderPriority=109,OutlineSize=8,Position=new Vector3(0,.08f,-1.12f)};
        AddChild(_name); // Same previous label geometry/material order; no additional HP bar or selection ring.
        _configuredHeroArrivalModel=_model;_configuredHeroArrivalPlayer=_anim; // Capture only after explicit hero initialization succeeds.
    }
    internal int NewWorldSourceBoundTrackCount=>_newWorldUnarmed?.BoundTrackCount??0;
    internal double NewWorldSourceAge=>_newWorldUnarmed?.Age??0;
    internal string NewWorldSourceActualClip=>_anim?.CurrentAnimation.ToString()??"";
    internal bool PlayNewWorldUnarmedReceipt(UnarmedSourceData data,NewWorldCombatMotionCue cue)
    {
        if(!NativePresentation||ModelPath!=UnarmedSourceData.ModelPath||Dead||_model is null||!NewWorldSourceMotionAssets.ExactHero(_model)||!TryReserveZhanmoAnimationOwner(out long lease))
        {NewWorldSourceMotionDiagnostic="fallback_no_verified_native_male1011_owner";return false;}
        _newWorldUnarmed?.Stop();if(_newWorldUnarmed is{} old&&GodotObject.IsInstanceValid(old)){old.QueueFree();}_newWorldUnarmed=null;
        var sampler=new ZhanmoSourceAnimation{AutomaticAdvance=true,Name="NewWorldServerReceiptUnarmed"};AddChild(sampler);
        try
        {
            if(!sampler.Initialize(this,ZhanmoSourceData.FromUnarmed(data),lease))
            {sampler.Stop();sampler.QueueFree();NewWorldSourceMotionDiagnostic="fallback_unarmed_binding_unavailable";return false;}
        }
        catch(Exception e)
        {sampler.Stop();sampler.QueueFree();NewWorldSourceMotionDiagnostic="fallback_unarmed_binding_"+e.GetType().Name;return false;}
        _newWorldUnarmed=sampler;RecordNewWorldMotion(cue,"act_k1_m1",sampler.BoundTrackCount);NewWorldSourceMotionDiagnostic="original_act_k1_m1_123tracks_server_receipt_NEW_timing";return true;
    }
    internal bool PlayNewWorldTargetReceipt(NewWorldCombatMotionCue cue)
    {
        if(cue.TargetMotion==NewWorldCombatTargetMotion.None)return false;
        bool death=cue.TargetMotion==NewWorldCombatTargetMotion.Death;
        if(!NativePresentation||ModelPath!=NewWorldSourceMotionAssets.WulaiModel||EntityId!=cue.TargetEntityId||_newConfiguredCombatLife!=cue.TargetGeneration||Dead!=death||_model is null||_anim is null||!IsInsideTree()||!NewWorldSourceMotionAssets.ExactWulai(_model))
        {NewWorldSourceMotionDiagnostic="fallback_target_source_or_life_unavailable";return false;}
        string clip=death?"death":"hurt";string actual=TrainingClip(clip);var animation=_anim.GetAnimation(actual);double length=animation.Length;
        var descriptors=Enumerable.Range(0,animation.GetTrackCount()).Select(i=>new NewWorldImportedMotionContract.Track((int)animation.TrackGetType(i),animation.TrackGetPath(i).ToString(),animation.TrackGetKeyCount(i))).ToArray();
        var times=Enumerable.Range(0,animation.GetTrackCount()).Select(i=>Enumerable.Range(0,animation.TrackGetKeyCount(i)).Select(k=>animation.TrackGetKeyTime(i,k)).ToArray()).ToArray();
        if(!NewWorldImportedMotionContract.Validate(clip,length,descriptors,times))
        {NewWorldSourceMotionDiagnostic="fallback_target_original_tracks_unavailable";return false;}
        // No PlayTrainingClip: that helper writes Dead. Here Dead was already set solely by accepted server HP.
        _newWorldTargetClip=actual;_newWorldMotionLife=cue.TargetGeneration;_newWorldCorpse.Clear();if(death)_newWorldCorpse.Begin(cue.TargetGeneration,length);
        _trainingPlayback=false;_trainingPlaybackOwner="";_actionTime=death?999:length;_playing=clip;_playingSpeed=1;
        WakeConfiguredIdleAnimation();
        animation.LoopMode=Animation.LoopModeEnum.None;_anim.Stop();_anim.Play(actual,0,1);_anim.Advance(0);
        RecordNewWorldMotion(cue,death?"die_267":"hit_181",animation.GetTrackCount());SetMeta("new_world_motion_source_channels",99);
        if(death)Visible=true; // NEW corpse display only; still Dead/non-targetable immediately from server HP0.
        NewWorldSourceMotionDiagnostic=death?"original_die267_source99_import25tracks_NEW_corpse_window":"original_hit181_source99_import22tracks";
        return true;
    }
    internal void TickNewWorldSourceMotion(double delta)
    {
        if(!double.IsFinite(delta)||delta<0||delta>60){CancelNewWorldSourceMotion();return;}
        if(_newWorldUnarmed is{} running&&GodotObject.IsInstanceValid(running))SetMeta("new_world_motion_age",running.Age);
        if(_newWorldUnarmed is{Finished:true} done){if(GodotObject.IsInstanceValid(done))done.QueueFree();_newWorldUnarmed=null;}
        if(!_newWorldCorpse.Active)return;
        bool showCorpse=_newWorldCorpse.Advance(_newConfiguredCombatLife,Dead,delta);
        if(Dead)Visible=showCorpse; // Reapply after unrelated full HP snapshots reset base visibility; same-life budget only.
        if(!showCorpse)NewWorldSourceMotionDiagnostic="server_dead_corpse_window_finished_or_invalidated_no_gameplay_event";
    }
    private void RecordNewWorldMotion(NewWorldCombatMotionCue cue,string clip,int tracks)
    {
        SetMeta("new_world_motion_source",clip);SetMeta("new_world_motion_bound_tracks",tracks);
        SetMeta("new_world_motion_request",cue.RequestSequence);SetMeta("new_world_motion_combat_revision",cue.CombatRevision);
        SetMeta("new_world_motion_target_life",cue.TargetGeneration);SetMeta("new_world_motion_map_epoch",cue.Scope.MapEpoch);
        SetMeta("new_world_motion_connection",cue.Scope.ConnectionGeneration);SetMeta("new_world_motion_cancelled",false);
    }
    internal void CancelNewWorldSourceMotion()
    {
        if(_newWorldUnarmed is{} sampler&&GodotObject.IsInstanceValid(sampler)){sampler.Stop();sampler.QueueFree();}_newWorldUnarmed=null;
        if(_newWorldTargetClip.Length>0&&_anim is not null&&GodotObject.IsInstanceValid(_anim)&&_anim.CurrentAnimation==_newWorldTargetClip&&_newWorldMotionLife==_newConfiguredCombatLife)
        {_anim.Stop();_actionTime=Dead?999:0;_playing="";if(!Dead)Play(_moving?"run":"idle");}
        SetMeta("new_world_motion_cancelled",true);_newWorldTargetClip="";_newWorldCorpse.Clear();Visible=!Dead;NewWorldSourceMotionDiagnostic="cancelled_no_hp_life_or_position_change";
    }
}
