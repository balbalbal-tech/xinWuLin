using Godot;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private ActiveSkillVisualAdapter? _activeSkillVisual;
    private bool _activeOrdinaryPresentation,_activeOrdinarySelected;
    private ActorView? _activeSkillMonster;
    private Label? _activeSkillMonsterLabel;
    private CanvasLayer? _activeSkillLabelCanvas;
    private SkillVisualFence _activeSkillFence;
    private long _activeSkillSelectionEpoch;
    private SkillVisualActor _activeCasterKey,_activeTargetKey;
    // NEW review framing keeps both real actors in view without altering source model scale.
    private Vector3 ActiveSkillCameraFocus(Vector3 player)=>ActiveSkillReady&&!_activeOrdinaryPresentation ? (player+_activeSkillMonster!.Position)*.5f : player;
    internal string ActiveSkillDiagnostic {get;private set;}="inactive";
    internal ActorView? ActiveSkillMonster=>_activeSkillMonster;
    internal ActiveSkillVisualAdapter? ActiveSkillVisual=>_activeSkillVisual;
    internal bool ActiveSkillReady=>IsReady&&_activeSkillVisual is not null&&_activeSkillMonster is not null;
    internal bool PrepareActiveSkill(ActiveSkillState state)
    {
        if(!IsReady||_binding is null||_held is null||_map is null||_player is null||state.CharacterId!=_binding.Character||state.Generation!=_binding.Generation||state.Target is not{} target||!state.Enabled)
        {ActiveSkillDiagnostic="active_view_owner_not_ready";return false;}
        if(!state.IsolatedQaProfile&&(!ActiveSkillEnvelope.Ordinary(state)||state.MovementSession!=_binding.Session)){ActiveSkillDiagnostic="ordinary_active_owner_not_ready";return false;}
        if(_player.ModelPath!=TrainingAssets.Model){ActiveSkillDiagnostic="active_original_male1_clip_only";return false;}
        var casterKey=new SkillVisualActor(state.CharacterId,state.Generation);var targetKey=new SkillVisualActor(checked((uint)target.EntityId),target.Generation);
        if(_activeSkillVisual is not null&&_activeCasterKey==casterKey&&_activeTargetKey==targetKey)return true;
        ClearActiveSkill();
        try
        {
            _activeOrdinaryPresentation=!state.IsolatedQaProfile;
            ActiveSkillMonsterAssets.Verify();
            var monster=new ActorView();_held.AddChild(monster);_activeSkillMonster=monster;
            monster.Initialize(targetKey.EntityId,"",ActiveSkillMonsterAssets.Model,Colors.White,true);
            ActiveSkillMonsterAssets.VerifyLoaded(monster);
            monster.UpdateState(_map.RenderActorPosition(target.Position),false,false,true);
            monster.ReconcileActiveSkillLife(target.Lifecycle=="dead");
            monster.FacePoint(_player.Position);
            _activeSkillLabelCanvas=new CanvasLayer{Name="ActiveSkillTargetStatus",Layer=0};_held.AddChild(_activeSkillLabelCanvas);
            _activeSkillMonsterLabel=new Label{Name="ActiveSkillMonsterHp",HorizontalAlignment=HorizontalAlignment.Center,MouseFilter=Control.MouseFilterEnum.Ignore,Size=new Vector2(240,60)};
            _activeSkillMonsterLabel.AddThemeFontOverride("font",Jianxia2.Client.UI.SourceFonts.Load(TrainingAssets.Font));
            _activeSkillMonsterLabel.AddThemeFontSizeOverride("font_size",20);_activeSkillMonsterLabel.AddThemeConstantOverride("outline_size",5);_activeSkillMonsterLabel.AddThemeColorOverride("font_outline_color",Colors.Black);
            _activeSkillLabelCanvas.AddChild(_activeSkillMonsterLabel);
            _activeSkillVisual=new ActiveSkillVisualAdapter { ImpactPlacement=LuohanImpactPlacement.FromProject() };_held.AddChild(_activeSkillVisual);
            _activeSkillFence=new(state.CharacterId,++_activeSkillSelectionEpoch,state.Generation);
            if(!_activeSkillVisual.Activate(_activeSkillFence)||!_activeSkillVisual.BindActor(casterKey,_player)||!_activeSkillVisual.BindActor(targetKey,monster))throw new InvalidDataException(_activeSkillVisual.Diagnostic);
            _activeCasterKey=casterKey;_activeTargetKey=targetKey;ActiveSkillDiagnostic="ready";return true;
        }
        catch(Exception error)
        {ClearActiveSkill();ActiveSkillDiagnostic="original_active_view_failed:"+error.Message;GD.PrintErr("ACTIVE_SKILL_VIEW_FAILED "+error.Message);return false;}
    }
    internal bool SeedActiveSkillPending(ActiveSkillEvent e,IReadOnlyList<ActiveSkillEvent> history)
    {
        if(!ActiveSkillReady)return false;
        bool accepted=_activeSkillVisual!.SeedPendingCast(ToActiveSkillVisual(e),history.Where(p=>p.Kind is not("FetterApplied" or "FetterExpired")).Select(ToActiveSkillVisual).ToArray());
        ActiveSkillDiagnostic=_activeSkillVisual.Diagnostic;return accepted;
    }
    internal bool ApplyActiveSkillEvent(ActiveSkillEvent e)
    {
        if(!ActiveSkillReady)return false;
        if((e.Kind is "Miss" or "Interrupted")&&!ActiveSkillEnvelope.Whole(e.CompatibilityPolicy)) {_activeSkillVisual!.CancelCast(e.CastId);ActiveSkillDiagnostic=e.Kind;return true;}
        if(e.Kind is "FetterApplied" or "FetterExpired")return true;
        bool result=_activeSkillVisual!.Apply(ToActiveSkillVisual(e));
        ActiveSkillDiagnostic=_activeSkillVisual.Diagnostic;return result;
    }
    private ActiveSkillVisualEvent ToActiveSkillVisual(ActiveSkillEvent e)
    {
        ActiveSkillVisualPhase phase=e.Kind switch
        {
            "Cast"=>ActiveSkillVisualPhase.CastAccepted,"Damage"=>ActiveSkillVisualPhase.DamageApplied,"Hurt"=>ActiveSkillVisualPhase.TargetHurt,"Death"=>ActiveSkillVisualPhase.TargetDied,
            "StageDispatched"=>ActiveSkillVisualPhase.LogicalStage,"StageRejected"=>ActiveSkillVisualPhase.StageRejected,"Miss"=>ActiveSkillVisualPhase.CastMissed,
            "Interrupted"=>ActiveSkillVisualPhase.CastInterrupted,"Completed"=>ActiveSkillVisualPhase.CastCompleted,_=>throw new InvalidDataException("active_visual_phase")
        };
        return new(_activeSkillFence,e.CastId,e.EventId,e.RootSkillId,e.StageSkillId,e.SourcePresentationId,e.CompatibilityPolicy,new(e.CasterId,e.CasterGeneration),new(checked((uint)e.TargetId),e.TargetGeneration),phase,e.ImpactId,e.StageSlot,e.HpAfter==0);
    }
    internal void SyncActiveSkillSnapshot(ActiveSkillState state,bool reconcilePose)
    {
        if(!ActiveSkillReady||_map is null||state.Target is not{} t)return;
        _activeSkillMonsterLabel!.Text=$"{(_activeOrdinaryPresentation?"练习目标（NEW）":"试炼怪物")} · {t.Hp}/{t.MaxHp}"+(t.Lifecycle=="despawned"?"\n已离场":t.Lifecycle=="dead"?"\n已击倒":t.FetterCount>0?"\n定身":"");
        if(_activeOrdinaryPresentation&&_activeOrdinarySelected&&t.Lifecycle=="alive")_activeSkillMonsterLabel.Text+="\n已选中";
        _activeSkillMonsterLabel.Modulate=t.Lifecycle=="dead"?Colors.LightGray:_activeOrdinarySelected?Colors.Gold:Colors.LightGreen;
        _activeSkillMonster!.Visible=t.Lifecycle!="despawned";
        if(reconcilePose||t.Lifecycle=="dead"&&!_activeSkillMonster.Dead)
        {
            if(t.Lifecycle!="dead")_activeSkillMonster!.UpdateState(_map.RenderActorPosition(t.Position),false,false,true);
            _activeSkillMonster!.ReconcileActiveSkillLife(t.Lifecycle=="dead");
        }
    }
    internal void SetOrdinaryActiveSkillSelection(bool selected)
    {
        _activeOrdinarySelected=selected;
        if(_activeOrdinaryPresentation&&_activeSkillMonsterLabel is {} label)
        {
            label.Text=label.Text.Replace("\n已选中","");if(selected)label.Text+="\n已选中";
            label.Modulate=selected?Colors.Gold:_activeSkillMonster?.Dead==true?Colors.LightGray:Colors.LightGreen;
        }
    }
    internal bool TryOrdinaryActiveSkillTarget(Vector2 screen)
    {
        if(!_activeOrdinaryPresentation||!ActiveSkillReady||_camera is null||_activeSkillMonster is not {Visible:true,Dead:false} target)return false;
        Vector2 feet=_camera.UnprojectPosition(target.GlobalPosition),head=_camera.UnprojectPosition(target.GlobalPosition+new Vector3(0,.08f,-1.1f));
        return new Rect2(Math.Min(feet.X,head.X)-32,Math.Min(feet.Y,head.Y)-12,Math.Abs(feet.X-head.X)+64,Math.Abs(feet.Y-head.Y)+24).HasPoint(screen);
    }
    internal Vector2? OrdinaryActiveSkillScreenPoint=>_activeOrdinaryPresentation&&_camera is not null&&_activeSkillMonster is {} target?
        _camera.UnprojectPosition(target.GlobalPosition+new Vector3(0,.04f,-.55f)):null;
    private void UpdateActiveSkillLabelPosition()
    {
        if(_camera is null||_activeSkillMonster is null||_activeSkillMonsterLabel is null)return;
        _activeSkillMonsterLabel.Position=_camera.UnprojectPosition(_activeSkillMonster.GlobalPosition+new Vector3(0,.08f,-1.1f))-new Vector2(120,35);
    }
    internal void ClearActiveSkill()
    {
        if(_activeSkillVisual is not null&&GodotObject.IsInstanceValid(_activeSkillVisual)){_activeSkillVisual.Invalidate();_activeSkillVisual.GetParent()?.RemoveChild(_activeSkillVisual);_activeSkillVisual.QueueFree();}
        _activeSkillVisual=null;
        if(_activeSkillMonster is not null)ReleaseScene(_activeSkillMonster);
        if(_activeSkillLabelCanvas is not null&&GodotObject.IsInstanceValid(_activeSkillLabelCanvas)){_activeSkillLabelCanvas.GetParent()?.RemoveChild(_activeSkillLabelCanvas);_activeSkillLabelCanvas.QueueFree();}
        _activeOrdinaryPresentation=_activeOrdinarySelected=false;
        _activeSkillLabelCanvas=null;_activeSkillMonster=null;_activeSkillMonsterLabel=null;ActiveSkillDiagnostic="inactive";
    }
}
