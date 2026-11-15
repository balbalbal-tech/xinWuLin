using Godot;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private ActiveSkillVisualAdapter? _activeSkillVisual;
    private bool _activeOrdinaryPresentation,_activeOrdinarySelected,_activeSkillBorrowsRabbit,_activeRabbitLiveCast;
    // The practice presentation is owned here. Existing novice actors are only borrowed.
    private ActorView? _activeSkillMonster,_activeSkillPracticeMonster;
    private OwnedRabbitTargetRef? _activeSkillRabbit;
    private PracticeTargetRef? _activeSkillPractice;
    private int ActiveBorrowedLocalId=>_activeSkillPractice?.LocalId??_activeSkillRabbit?.LocalId??0;
    private bool CurrentBorrowedLife(int id)=>_rabbitTraining?.Targets.SingleOrDefault(t=>t.TargetId==id) is{} shown&&
        (_activeSkillPractice is{} practice?shown.PracticeTarget==practice&&shown.Generation==practice.RoundGeneration:
         _activeSkillRabbit is{} rabbit&&shown.PracticeTarget is null&&shown.Generation==rabbit.TargetGeneration)&&
        _rabbitTargets.TryGetValue(id,out var actor)&&ReferenceEquals(actor.Actor,_activeSkillMonster);
    private ActiveSkillTarget? _activeSkillSnapshotTarget;
    private long _activeSkillRabbitPlayerRevision;
    private Label? _activeSkillMonsterLabel;
    private CanvasLayer? _activeSkillLabelCanvas;
    private SkillVisualFence _activeSkillFence;
    private long _activeSkillSelectionEpoch;
    private SkillVisualActor _activeCasterKey,_activeTargetKey;
    private Vector3 ActiveSkillCameraFocus(Vector3 player)=>ActiveSkillReady&&!_activeOrdinaryPresentation?(player+_activeSkillMonster!.Position)*.5f:player;
    internal string ActiveSkillDiagnostic {get;private set;}="inactive";
    internal ActorView? ActiveSkillMonster=>_activeSkillMonster;
    internal ActiveSkillVisualAdapter? ActiveSkillVisual=>_activeSkillVisual;
    internal bool ActiveSkillReady=>IsReady&&_activeSkillVisual is not null&&_activeSkillMonster is not null&&GodotObject.IsInstanceValid(_activeSkillMonster)&&!_activeSkillMonster.IsQueuedForDeletion();
    internal bool PrepareActiveSkill(ActiveSkillState state,OwnedRabbitTargetRef? selectedRabbit=null,PracticeTargetRef? selectedPractice=null)
    {
        if(selectedRabbit is not null&&selectedPractice is not null){ActiveSkillDiagnostic="ambiguous_target_domain";return false;}
        var target=ActiveSkillEnvelope.TargetFor(state,selectedRabbit,selectedPractice);
        if(!IsReady||_binding is null||_held is null||_map is null||_player is null||state.CharacterId!=_binding.Character||state.Generation!=_binding.Generation||target is null||!state.Enabled)
        {ActiveSkillDiagnostic="active_view_owner_not_ready";return false;}
        if(!state.IsolatedQaProfile&&(!ActiveSkillEnvelope.Ordinary(state)||state.MovementSession!=_binding.Session)){ActiveSkillDiagnostic="ordinary_active_owner_not_ready";return false;}
        if(_player.ModelPath!=TrainingAssets.Model){ActiveSkillDiagnostic="active_original_male1_clip_only";return false;}
        ActorView? borrowed=null;
        if(selectedRabbit is {} rabbit)
        {
            if(!ActiveSkillEnvelope.ValidRabbitReference(rabbit)||rabbit.CharacterId!=_binding.Character||rabbit.CharacterGeneration!=_binding.Generation||
                _latest is not {GsMap:100,ClientMap:10025}||_rabbitTraining is not {Adopted:true} hunting||hunting.CharacterId!=rabbit.CharacterId||
                hunting.CharacterGeneration!=rabbit.CharacterGeneration||hunting.MovementSession!=state.MovementSession||
                hunting.Admission279Revision>0&&hunting.Admission279Revision!=rabbit.Admission279Revision||
                !_rabbitTargets.TryGetValue(rabbit.LocalId,out var shown)||shown.Actor.EntityId!=ActiveSkillEnvelope.RenderId(target)||shown.Actor.ModelPath!=NoviceHuntingAssets.Model)
            {ActiveSkillDiagnostic="owned_rabbit_actor_not_admitted";return false;}
            if(hunting.Targets.SingleOrDefault(t=>t.TargetId==rabbit.LocalId) is not{} admitted||admitted.PracticeTarget is not null||admitted.Generation!=rabbit.TargetGeneration)
            {ActiveSkillDiagnostic="owned_rabbit_life_not_admitted";return false;}
            borrowed=shown.Actor;
        }
        if(selectedPractice is{} practiceRef)
        {
            if(!ActiveSkillEnvelope.ValidPracticeReference(practiceRef)||practiceRef.CharacterId!=state.CharacterId||practiceRef.CharacterGeneration!=state.Generation||
                _latest is not {GsMap:100,ClientMap:10025}||_rabbitTraining is not {Adopted:true} hunting||
                hunting.CharacterId!=state.CharacterId||hunting.CharacterGeneration!=state.Generation||hunting.MovementSession!=state.MovementSession||
                hunting.Targets.SingleOrDefault(t=>t.TargetId==practiceRef.LocalId) is not{} admitted||
                admitted.PracticeTarget!=practiceRef||admitted.Generation!=practiceRef.RoundGeneration||target.PracticeTarget!=practiceRef||
                target.Generation!=admitted.Generation||target.Position!=admitted.Position||
                !_rabbitTargets.TryGetValue(practiceRef.LocalId,out var shown)||shown.Actor.EntityId!=ActiveSkillEnvelope.RenderId(target)||shown.Actor.ModelPath!=NoviceHuntingAssets.Model)
            {ActiveSkillDiagnostic="practice_rabbit_actor_not_admitted";return false;}
            borrowed=shown.Actor;
        }
        var casterKey=new SkillVisualActor(state.CharacterId,state.Generation);var targetKey=new SkillVisualActor(ActiveSkillEnvelope.RenderId(target),target.Generation);
        if(_activeSkillVisual is not null&&_activeCasterKey==casterKey&&_activeTargetKey==targetKey&&_activeSkillRabbit==selectedRabbit&&_activeSkillPractice==selectedPractice&&
            (!_activeSkillBorrowsRabbit||ReferenceEquals(_activeSkillMonster,borrowed)))return true;
        ClearActiveSkillVisual();
        try
        {
            _activeOrdinaryPresentation=!state.IsolatedQaProfile;
            if(_activeSkillPracticeMonster is null)
            {
                var practice=state.Target??throw new InvalidDataException("practice_authority_missing");
                ActiveSkillMonsterAssets.Verify();
                var monster=new ActorView();_held.AddChild(monster);_activeSkillPracticeMonster=monster;
                monster.Initialize(checked((uint)practice.EntityId),"",ActiveSkillMonsterAssets.Model,Colors.White,true);
                ActiveSkillMonsterAssets.VerifyLoaded(monster);
                monster.UpdateState(_map.RenderActorPosition(practice.Position),false,false,true);
                monster.ReconcileActiveSkillLife(practice.Lifecycle=="dead");monster.FacePoint(_player.Position);
                _activeSkillLabelCanvas=new CanvasLayer{Name="ActiveSkillTargetStatus",Layer=0};_held.AddChild(_activeSkillLabelCanvas);
                _activeSkillMonsterLabel=new Label{Name="ActiveSkillMonsterHp",HorizontalAlignment=HorizontalAlignment.Center,MouseFilter=Control.MouseFilterEnum.Ignore,Size=new Vector2(240,60)};
                _activeSkillMonsterLabel.AddThemeFontOverride("font",Jianxia2.Client.UI.SourceFonts.Load(TrainingAssets.Font));
                _activeSkillMonsterLabel.AddThemeFontSizeOverride("font_size",20);_activeSkillMonsterLabel.AddThemeConstantOverride("outline_size",5);_activeSkillMonsterLabel.AddThemeColorOverride("font_outline_color",Colors.Black);
                _activeSkillLabelCanvas.AddChild(_activeSkillMonsterLabel);
            }
            _activeSkillBorrowsRabbit=borrowed is not null;_activeSkillMonster=borrowed??_activeSkillPracticeMonster;_activeSkillRabbit=selectedRabbit;_activeSkillPractice=selectedPractice;
            if(borrowed is not null)
            {
                NoviceHuntingAssets.VerifyLoaded(borrowed,false);
                if(borrowed.ResolveSourceSocket(LuohanSourceData.HitSocket) is null)throw new InvalidDataException("original_rabbit_hit_socket_missing");
                borrowed.TrainingClipLength("hurt");borrowed.TrainingClipLength("death");
            }
            // Rabbit uses its separate NEW socket placement; never the model10001 body correction.
            _activeSkillVisual=new ActiveSkillVisualAdapter {ImpactPlacement=_activeSkillBorrowsRabbit?LuohanImpactPlacement.ForRabbit():LuohanImpactPlacement.FromProject()};_held.AddChild(_activeSkillVisual);
            _activeSkillFence=new(state.CharacterId,++_activeSkillSelectionEpoch,state.Generation);
            if(!_activeSkillVisual.Activate(_activeSkillFence)||!_activeSkillVisual.BindActor(casterKey,_player)||!_activeSkillVisual.BindActor(targetKey,_activeSkillMonster!))throw new InvalidDataException(_activeSkillVisual.Diagnostic);
            _activeCasterKey=casterKey;_activeTargetKey=targetKey;_activeSkillSnapshotTarget=target;_activeSkillRabbitPlayerRevision=state.PlayerRevision;
            ActiveSkillDiagnostic="ready";return true;
        }
        catch(Exception error)
        {ClearActiveSkill();ActiveSkillDiagnostic="original_active_view_failed:"+error.Message;GD.PrintErr("ACTIVE_SKILL_VIEW_FAILED "+error.Message);return false;}
    }
    private bool ActiveEventMatches(ActiveSkillEvent e)=>ActiveSkillReady&&e.CasterId==_activeCasterKey.EntityId&&e.CasterGeneration==_activeCasterKey.Generation&&
        e.RabbitTarget==_activeSkillRabbit&&e.PracticeTarget==_activeSkillPractice&&
        (!_activeSkillBorrowsRabbit||CurrentBorrowedLife(ActiveBorrowedLocalId))&&_activeSkillSnapshotTarget is {} target&&ActiveSkillEnvelope.SameTarget(e,target);
    internal bool SeedActiveSkillPending(ActiveSkillEvent e,IReadOnlyList<ActiveSkillEvent> history)
    {
        if(!ActiveEventMatches(e))return false;
        bool accepted=_activeSkillVisual!.SeedPendingCast(ToActiveSkillVisual(e),history.Where(p=>ActiveEventMatches(p)&&p.Kind is not("FetterApplied" or "FetterExpired")).Select(ToActiveSkillVisual).ToArray());
        _activeRabbitLiveCast=accepted&&_activeSkillBorrowsRabbit;ActiveSkillDiagnostic=_activeSkillVisual.Diagnostic;return accepted;
    }
    internal bool ApplyActiveSkillEvent(ActiveSkillEvent e)
    {
        if(!ActiveEventMatches(e))return false;
        if((e.Kind is "Miss" or "Interrupted")&&!ActiveSkillEnvelope.Whole(e.CompatibilityPolicy)){_activeSkillVisual!.CancelCast(e.CastId);ActiveSkillDiagnostic=e.Kind;return true;}
        if(e.Kind is "FetterApplied" or "FetterExpired")return true;
        if(e.Kind=="Cast"&&_activeSkillBorrowsRabbit){CancelNoviceHuntingAttack();_rabbitHurtTimers.Remove(ActiveBorrowedLocalId);_activeSkillMonster!.EndTrainingPlayback("novice-hunting-target");}
        bool result=_activeSkillVisual!.Apply(ToActiveSkillVisual(e));
        if(result&&(e.Kind=="Damage"||_activeOrdinaryPresentation&&e.Kind=="Miss"&&ActiveSkillEnvelope.Whole(e.CompatibilityPolicy)))ObserveActiveSkillCombatNumber(e);
        if(result&&e.Kind=="Cast")_activeRabbitLiveCast=_activeSkillBorrowsRabbit;
        if(result&&e.Kind is "Completed" or "Interrupted")_activeRabbitLiveCast=false;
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
        // IDs in the presentation adapter identify loaded actors, never server targets.
        return new(_activeSkillFence,e.CastId,e.EventId,e.RootSkillId,e.StageSkillId,e.SourcePresentationId,e.CompatibilityPolicy,new(e.CasterId,e.CasterGeneration),_activeTargetKey,phase,e.ImpactId,e.StageSlot,e.HpAfter==0);
    }
    internal void SyncActiveSkillSnapshot(ActiveSkillState state,bool reconcilePose)
    {
        if(!ActiveSkillReady||_map is null||state.Target is not {} practice||ActiveSkillEnvelope.TargetFor(state,_activeSkillRabbit,_activeSkillPractice) is not {} target)return;
        if(target.PracticeTarget!=_activeSkillPractice||target.RabbitTarget!=_activeSkillRabbit||target.Generation!=_activeTargetKey.Generation||
            _activeSkillBorrowsRabbit&&!CurrentBorrowedLife(ActiveBorrowedLocalId))return;
        _activeSkillSnapshotTarget=target;_activeSkillRabbitPlayerRevision=state.PlayerRevision;
        _activeRabbitLiveCast=_activeSkillBorrowsRabbit&&state.PendingCastId.Length>0;
        _activeSkillMonsterLabel!.Text=$"{(_activeOrdinaryPresentation?"练习目标（NEW）":"试炼怪物")} · {practice.Hp}/{practice.MaxHp}"+(practice.Lifecycle=="despawned"?"\n已离场":practice.Lifecycle=="dead"?"\n已击倒":practice.FetterCount>0?"\n定身":"");
        _activeSkillPracticeMonster!.Visible=practice.Lifecycle!="despawned";
        if(reconcilePose||practice.Lifecycle=="dead"&&!_activeSkillPracticeMonster.Dead)
        {
            if(practice.Lifecycle!="dead")_activeSkillPracticeMonster.UpdateState(_map.RenderActorPosition(practice.Position),false,false,true);
            _activeSkillPracticeMonster.ReconcileActiveSkillLife(practice.Lifecycle=="dead");
        }
        if(_activeSkillBorrowsRabbit&&reconcilePose)_activeSkillMonster!.ReconcileActiveSkillLife(target.Lifecycle=="dead");
        if(_activeSkillBorrowsRabbit&&CurrentBorrowedLife(ActiveBorrowedLocalId)&&_rabbitTargets.TryGetValue(ActiveBorrowedLocalId,out var shown))
        {
            var huntingTarget=_rabbitTraining?.Targets.SingleOrDefault(t=>t.TargetId==ActiveBorrowedLocalId);
            string loot=_activeSkillPractice is null&&target.Hp==0&&huntingTarget?.Hp==0?(huntingTarget.LootAvailable?" · 点击拾取兔尾":huntingTarget.PickedUp?" · 已拾取":" · 无掉落"):"";
            shown.Label.Text=$"{huntingTarget?.Name??"小白兔"} {ActiveBorrowedLocalId}\n气血 {target.Hp}/{target.MaxHp}"+loot;
        }
        SetOrdinaryActiveSkillSelection(_activeOrdinarySelected);
    }
    // Both streams carry canonical player revisions. A future hunting snapshot may
    // update labels, but cannot steal the matching live Hurt/Death event's animation.
    private bool HoldRabbitPose(int id,long huntingRevision)=>_activeSkillBorrowsRabbit&&ActiveBorrowedLocalId==id&&CurrentBorrowedLife(id)&&
        (huntingRevision<_activeSkillRabbitPlayerRevision||_activeRabbitLiveCast&&huntingRevision>_activeSkillRabbitPlayerRevision);
    internal void SetOrdinaryActiveSkillSelection(bool selected)
    {
        _activeOrdinarySelected=selected;
        if(_activeOrdinaryPresentation&&_activeSkillMonsterLabel is {} label)
        {
            label.Text=label.Text.Replace("\n已选中","");if(selected&&!_activeSkillBorrowsRabbit)label.Text+="\n已选中";
            label.Modulate=selected&&!_activeSkillBorrowsRabbit?Colors.Gold:_activeSkillPracticeMonster?.Dead==true?Colors.LightGray:Colors.LightGreen;
        }
        foreach(var (id,shown) in _rabbitTargets)
        {
            bool picked=selected&&_activeSkillBorrowsRabbit&&ActiveBorrowedLocalId==id&&CurrentBorrowedLife(id);
            shown.Label.Text=shown.Label.Text.Replace("\n已选中 · 技能栏施放","");if(picked)shown.Label.Text+="\n已选中 · 技能栏施放";
            shown.Label.Modulate=picked?Colors.Gold:shown.Actor.Dead?Colors.LightGray:Colors.LightGreen;
        }
    }
    internal bool TryOrdinaryActiveSkillTarget(Vector2 screen)
    {
        if(!_activeOrdinaryPresentation||_camera is null||_activeSkillPracticeMonster is not {Visible:true,Dead:false} target)return false;
        Vector2 feet=_camera.UnprojectPosition(target.GlobalPosition),head=_camera.UnprojectPosition(target.GlobalPosition+new Vector3(0,.08f,-1.1f));
        return new Rect2(Math.Min(feet.X,head.X)-32,Math.Min(feet.Y,head.Y)-12,Math.Abs(feet.X-head.X)+64,Math.Abs(feet.Y-head.Y)+24).HasPoint(screen);
    }
    internal Vector2? OrdinaryActiveSkillScreenPoint=>_activeOrdinaryPresentation&&_camera is not null&&_activeSkillPracticeMonster is {} target?
        _camera.UnprojectPosition(target.GlobalPosition+new Vector3(0,.04f,-.55f)):null;
    private void UpdateActiveSkillLabelPosition()
    {
        if(_camera is null||_activeSkillPracticeMonster is null||_activeSkillMonsterLabel is null)return;
        _activeSkillMonsterLabel.Position=_camera.UnprojectPosition(_activeSkillPracticeMonster.GlobalPosition+new Vector3(0,.08f,-1.1f))-new Vector2(120,35);
    }
    private void ClearActiveSkillVisual()
    {
        ClearActiveSkillCombatNumbers();
        if(_activeSkillVisual is not null&&GodotObject.IsInstanceValid(_activeSkillVisual)){_activeSkillVisual.Invalidate();_activeSkillVisual.GetParent()?.RemoveChild(_activeSkillVisual);_activeSkillVisual.QueueFree();}
        _activeSkillVisual=null;_activeSkillMonster=null;_activeSkillBorrowsRabbit=_activeRabbitLiveCast=false;_activeSkillRabbit=null;_activeSkillPractice=null;_activeSkillSnapshotTarget=null;_activeSkillRabbitPlayerRevision=0;
    }
    internal void ClearActiveSkill()
    {
        SetOrdinaryActiveSkillSelection(false);ClearActiveSkillVisual();
        // Only this owned actor is released; a borrowed novice actor stays with its owner.
        if(_activeSkillPracticeMonster is not null)ReleaseScene(_activeSkillPracticeMonster);
        if(_activeSkillLabelCanvas is not null&&GodotObject.IsInstanceValid(_activeSkillLabelCanvas)){_activeSkillLabelCanvas.GetParent()?.RemoveChild(_activeSkillLabelCanvas);_activeSkillLabelCanvas.QueueFree();}
        _activeOrdinaryPresentation=_activeOrdinarySelected=false;_activeSkillPracticeMonster=null;
        _activeSkillLabelCanvas=null;_activeSkillMonsterLabel=null;ActiveSkillDiagnostic="inactive";
    }
}
