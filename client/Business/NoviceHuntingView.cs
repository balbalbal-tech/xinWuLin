using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private NoviceHuntingState? _rabbitTraining;
    private readonly Dictionary<int,(ActorView Actor,Label Label)> _rabbitTargets=[];
    private double _rabbitAttackRemaining;
    private readonly Dictionary<int,double> _rabbitHurtTimers=[];
    private CanvasLayer? _rabbitTargetCanvas;
    internal int NoviceHuntingHitEffects {get;private set;}
    internal IReadOnlyDictionary<int,ActorView> NoviceHuntingActors => _rabbitTargets.ToDictionary(p=>p.Key,p=>p.Value.Actor);
    internal void SetNoviceHuntingLabelsVisible(bool visible)
    {foreach(var shown in _rabbitTargets.Values)shown.Label.Visible=visible;}
    internal bool NoviceHuntingLabelsVisible=>_rabbitTargets.Values.Any(t=>t.Label.IsVisibleInTree());
    internal void ApplyNoviceHunting(NoviceHuntingState state,int attackTarget=0)
    {
        if (_binding is null || state.CharacterId!=_binding.Character || state.CharacterGeneration!=_binding.Generation || state.MovementSession!=_binding.Session) return;
        if(_rabbitTraining is{} previous&&((previous.Practice?.Generation??1)!=(state.Practice?.Generation??1)||
            previous.Targets.Count!=state.Targets.Count||previous.Targets.Any(old=>!state.Targets.Any(fresh=>
                fresh.TargetId==old.TargetId&&fresh.Generation==old.Generation&&fresh.PracticeTarget==old.PracticeTarget))))ClearNoviceHunting();
        _rabbitTraining=state;
        try { SyncNoviceHunting(attackTarget); }
        catch(Exception error)
        {
            ClearNoviceHunting();Changed?.Invoke("ready","小白兔原资源加载失败，请返回角色列表重试");
            GD.PrintErr("STARTER_TRAINING_PRESENTATION_FAILED "+error.GetType().Name+" "+error.Message);return;
        }
        if(attackTarget==0 || !IsReady || _player is null || _map is null || !_rabbitTargets.TryGetValue(attackTarget,out var target)) return;
        _player.FacePoint(target.Actor.Position);
        // Original act_j1_m1 / act_j1_w1 clips, explicitly NEW selection for
        // this adapter. No original weapon/skill-selection rule is claimed.
        _rabbitAttackRemaining=_player.TrainingClipLength("attack");
        _player.PlayTrainingClip("attack","novice-hunting");
        if(target.Actor is {} hitActor && state.Targets.Single(t=>t.TargetId==attackTarget).Hp>0){hitActor.PlayTrainingClip("hurt","novice-hunting-target");_rabbitHurtTimers[attackTarget]=hitActor.TrainingClipLength("hurt");}
        NoviceHuntingHitEffects++;
    }
    private void SyncNoviceHunting(int liveBasicTarget=0)
    {
        if(!IsReady || _held is null || _map is null)return;
        var state=_rabbitTraining;
        if(state is null || !state.Adopted)
        {
            if(_ordinaryCombatAvatarOwner=="novice-hunting" && _binding?.Gender=="female" && _player?.ModelPath==StarterTrainingAssets.FemaleModel)ReplaceNoviceHuntingAvatar(AdventureAvatarAssets.FemaleModel);
            ClearNoviceHunting();return;
        }
        if(_rabbitTargets.Count==0)NoviceHuntingAssets.Verify(ProjectSettings.GlobalizePath("res://"),default);
        if(_binding?.Gender=="female" && _player is {} current && current.ModelPath!=StarterTrainingAssets.FemaleModel)
            ReplaceNoviceHuntingAvatar(StarterTrainingAssets.FemaleModel);
        if(_binding?.Gender=="female")_ordinaryCombatAvatarOwner="novice-hunting";
        foreach(var target in state.Targets)
        {
            if(!_rabbitTargets.TryGetValue(target.TargetId,out var shown))
            {
                var actor=new ActorView();_held.AddChild(actor);
                try
                {
                    actor.Initialize((uint)(910000+target.TargetId),target.Name,NoviceHuntingAssets.Model,Colors.White,nativePresentation:true);
                    NoviceHuntingAssets.VerifyLoaded(actor,false);
                }
                catch {ReleaseScene(actor);throw;}
                if(_rabbitTargetCanvas is null){_rabbitTargetCanvas=new CanvasLayer{Name="NoviceHuntingLabels",Layer=0};_held.AddChild(_rabbitTargetCanvas);}
                var label=new Label{Name="StarterTargetStatus"+target.TargetId,MouseFilter=Control.MouseFilterEnum.Ignore,
                    HorizontalAlignment=HorizontalAlignment.Center,Size=new(180,45)};
                label.AddThemeFontOverride("font",Jianxia2.Client.UI.SourceFonts.Load(TrainingAssets.Font));
                label.AddThemeFontSizeOverride("font_size",18);label.AddThemeConstantOverride("outline_size",5);label.AddThemeColorOverride("font_outline_color",Colors.Black);
                _rabbitTargetCanvas.AddChild(label);shown=(actor,label);_rabbitTargets.Add(target.TargetId,shown);
            }
            if(HoldRabbitPose(target.TargetId,state.Revision))continue;
            if(target.Hp==0){shown.Actor.EndTrainingPlayback("novice-hunting-target");_rabbitHurtTimers.Remove(target.TargetId);}
            shown.Actor.UpdateState(_map.RenderActorPosition(target.Position),false,shown.Actor.Dead,snap:true);
            if(target.Hp==0&&!shown.Actor.Dead)
            {
                if(liveBasicTarget==target.TargetId)shown.Actor.PlayActiveSkillReaction("death");
                else shown.Actor.ReconcileActiveSkillLife(true);
            }
            shown.Label.Text=$"{target.Name} {target.TargetId}\n气血 {target.Hp}/{target.MaxHp}"+(target.LootAvailable?" · 点击拾取兔尾":target.PickedUp?" · 已拾取":target.Hp==0?" · 无掉落":"");
            shown.Label.Modulate=target.Hp==0?Colors.LightGray:Colors.LightGreen;
        }
    }
    private void ReplaceNoviceHuntingAvatar(string path)
    {
        if(_binding is null || _held is null || _player is not {} current)return;
        CancelNoviceHuntingAttack();
        var player=new ActorView();_held.AddChild(player);
        try
        {
            player.Initialize(_binding.Character,_adventureDisplayName,path,Colors.White,nativePresentation:true);
            if(path==StarterTrainingAssets.FemaleModel)StarterTrainingAssets.VerifyLoaded(player,true);
            else AdventureAvatarAssets.VerifyLoaded(player,_binding.Appearance,_binding.Gender);
        }
        catch {ReleaseScene(player);throw;}
        player.UpdateState(current.DesiredPosition,_latest?.Moving??false,false,snap:true);
        AddName(player,_adventureDisplayName,Colors.White);_player=player;ReleaseScene(current);
    }
    internal bool TryNoviceHuntingTarget(Vector2 screen,out int id)
    {
        id=0;if(!IsReady || _camera is null)return false;
        foreach(var (key,shown) in _rabbitTargets.OrderBy(pair=>_camera.UnprojectPosition(pair.Value.Actor.GlobalPosition+new Vector3(0,.04f,-.08f)).DistanceSquaredTo(screen)))
        {
            Vector2 feet=_camera.UnprojectPosition(shown.Actor.GlobalPosition), head=_camera.UnprojectPosition(shown.Actor.GlobalPosition+new Vector3(0,.04f,-.22f));
            var rect=new Rect2(Math.Min(feet.X,head.X)-21,Math.Min(feet.Y,head.Y)-8,Math.Abs(feet.X-head.X)+42,Math.Abs(feet.Y-head.Y)+24);
            if(rect.HasPoint(screen)){id=key;return true;}
        }
        return false;
    }
    internal Vector2? NoviceHuntingScreenPoint(int id)=>_rabbitTargets.TryGetValue(id,out var target)&&_camera is not null
        ?_camera.UnprojectPosition(target.Actor.GlobalPosition+new Vector3(0,.04f,-.08f)):null;
    internal void CancelNoviceHuntingAttack()
    {bool owned=_rabbitAttackRemaining>0;_rabbitAttackRemaining=0;if(owned)_player?.EndTrainingPlayback("novice-hunting");}
    private void ProcessNoviceHuntingVisual(double delta)
    {
        if(_rabbitAttackRemaining>0 && (_rabbitAttackRemaining-=delta)<=0)_player?.EndTrainingPlayback("novice-hunting");
        foreach(int id in _rabbitHurtTimers.Keys.ToArray()){_rabbitHurtTimers[id]-=delta;if(_rabbitHurtTimers[id]<=0){_rabbitHurtTimers.Remove(id);if(_rabbitTargets.TryGetValue(id,out var hurt)&&!hurt.Actor.Dead)hurt.Actor.EndTrainingPlayback("novice-hunting-target");}}
        if(_camera is null)return;
        foreach(var target in _rabbitTargets.Values)
            target.Label.Position=_camera.UnprojectPosition(target.Actor.GlobalPosition+new Vector3(0,.04f,-.20f))-new Vector2(90,42);
    }
    internal void ClearNoviceHunting()
    {
        CancelNoviceHuntingAttack();_rabbitTraining=null;
        if(_activeSkillBorrowsRabbit)ClearActiveSkill();
        foreach(var target in _rabbitTargets.Values)ReleaseScene(target.Actor);
        _rabbitTargets.Clear();_rabbitHurtTimers.Clear();if(_ordinaryCombatAvatarOwner=="novice-hunting")_ordinaryCombatAvatarOwner="";
        if(_rabbitTargetCanvas is {} canvas){canvas.GetParent()?.RemoveChild(canvas);canvas.QueueFree();_rabbitTargetCanvas=null;}
    }
}
