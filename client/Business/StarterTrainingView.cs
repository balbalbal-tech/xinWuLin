using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private StarterTrainingState? _starterTraining;
    private string _ordinaryCombatAvatarOwner="";
    private readonly Dictionary<int,(ActorView Actor,Label Label)> _starterTargets=[];
    private double _starterAttackRemaining;
    private CanvasLayer? _starterTargetCanvas;
    internal int StarterTrainingHitEffects {get;private set;}
    internal IReadOnlyDictionary<int,ActorView> StarterTrainingActors => _starterTargets.ToDictionary(p=>p.Key,p=>p.Value.Actor);
    internal void SetStarterTrainingLabelsVisible(bool visible)
    {foreach(var shown in _starterTargets.Values)shown.Label.Visible=visible;}
    internal bool StarterTrainingLabelsVisible=>_starterTargets.Values.Any(t=>t.Label.IsVisibleInTree());
    internal void ApplyStarterTraining(StarterTrainingState state,int attackTarget=0)
    {
        if (_binding is null || state.CharacterId!=_binding.Character || state.CharacterGeneration!=_binding.Generation || state.MovementSession!=_binding.Session) return;
        _starterTraining=state;
        try { SyncStarterTraining(); }
        catch(Exception error)
        {
            ClearStarterTraining();Changed?.Invoke("ready","木桩原资源加载失败，请返回角色列表重试");
            GD.PrintErr("STARTER_TRAINING_PRESENTATION_FAILED "+error.GetType().Name+" "+error.Message);return;
        }
        if(attackTarget==0 || !IsReady || _player is null || _map is null || !_starterTargets.TryGetValue(attackTarget,out var target)) return;
        _player.FacePoint(target.Actor.Position);
        // Original act_j1_m1 / act_j1_w1 clips, explicitly NEW selection for
        // this adapter. No original weapon/skill-selection rule is claimed.
        _starterAttackRemaining=_player.TrainingClipLength("attack");
        _player.PlayTrainingClip("attack","starter-training");
        StarterTrainingHitEffects++;
    }
    private void SyncStarterTraining()
    {
        if(!IsReady || _held is null || _map is null)return;
        var state=_starterTraining;
        if(state is null || !state.Adopted || state.QuestCompleted)
        {
            if(_ordinaryCombatAvatarOwner=="starter-training" && _binding?.Gender=="female" && _player?.ModelPath==StarterTrainingAssets.FemaleModel)ReplaceStarterTrainingAvatar(AdventureAvatarAssets.FemaleModel);
            ClearStarterTraining();return;
        }
        if(_starterTargets.Count==0)StarterTrainingAssets.Verify(ProjectSettings.GlobalizePath("res://"),default);
        if(_binding?.Gender=="female" && _player is {} current && current.ModelPath!=StarterTrainingAssets.FemaleModel)
            ReplaceStarterTrainingAvatar(StarterTrainingAssets.FemaleModel);
        if(_binding?.Gender=="female")_ordinaryCombatAvatarOwner="starter-training";
        foreach(var target in state.Targets)
        {
            if(!_starterTargets.TryGetValue(target.TargetId,out var shown))
            {
                var actor=new ActorView();_held.AddChild(actor);
                try
                {
                    actor.Initialize((uint)(900000+target.TargetId),target.Name,StarterTrainingAssets.Model,Colors.White,nativePresentation:true);
                    StarterTrainingAssets.VerifyLoaded(actor,false);
                }
                catch {ReleaseScene(actor);throw;}
                if(_starterTargetCanvas is null){_starterTargetCanvas=new CanvasLayer{Name="StarterTrainingLabels",Layer=0};_held.AddChild(_starterTargetCanvas);}
                var label=new Label{Name="StarterTargetStatus"+target.TargetId,MouseFilter=Control.MouseFilterEnum.Ignore,
                    HorizontalAlignment=HorizontalAlignment.Center,Size=new(180,45)};
                label.AddThemeFontOverride("font",Jianxia2.Client.UI.SourceFonts.Load(TrainingAssets.Font));
                label.AddThemeFontSizeOverride("font_size",18);label.AddThemeConstantOverride("outline_size",5);label.AddThemeColorOverride("font_outline_color",Colors.Black);
                _starterTargetCanvas.AddChild(label);shown=(actor,label);_starterTargets.Add(target.TargetId,shown);
            }
            shown.Actor.UpdateState(_map.RenderActorPosition(target.Position),false,target.Hp==0,snap:true);
            // The source post has no death clip. This explicit NEW fallen pose
            // displays a committed death without inventing source animation.
            shown.Actor.GetNode<Node3D>("SourceProjectionPose").RotationDegrees=new(-60,0,target.Hp==0?65:0);
            shown.Label.Text=$"{target.Name} {target.TargetId}\n气血 {target.Hp}/{target.MaxHp}"+(target.Hp==0?" · 已击倒":"");
            shown.Label.Modulate=target.Hp==0?Colors.LightGray:Colors.LightGreen;
        }
    }
    private void ReplaceStarterTrainingAvatar(string path)
    {
        if(_binding is null || _held is null || _player is not {} current)return;
        CancelStarterTrainingAttack();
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
    internal bool TryStarterTrainingTarget(Vector2 screen,out int id)
    {
        id=0;if(!IsReady || _camera is null)return false;
        foreach(var (key,shown) in _starterTargets)
        {
            Vector2 feet=_camera.UnprojectPosition(shown.Actor.GlobalPosition), head=_camera.UnprojectPosition(shown.Actor.GlobalPosition+new Vector3(0,.08f,-.9f));
            var rect=new Rect2(Math.Min(feet.X,head.X)-21,Math.Min(feet.Y,head.Y)-8,Math.Abs(feet.X-head.X)+42,Math.Abs(feet.Y-head.Y)+24);
            if(rect.HasPoint(screen)){id=key;return true;}
        }
        return false;
    }
    internal Vector2? StarterTrainingScreenPoint(int id)=>_starterTargets.TryGetValue(id,out var target)&&_camera is not null
        ?_camera.UnprojectPosition(target.Actor.GlobalPosition+new Vector3(0,.08f,-.45f)):null;
    internal void CancelStarterTrainingAttack()
    {bool owned=_starterAttackRemaining>0;_starterAttackRemaining=0;if(owned)_player?.EndTrainingPlayback("starter-training");}
    private void ProcessStarterTrainingVisual(double delta)
    {
        if(_starterAttackRemaining>0 && (_starterAttackRemaining-=delta)<=0)_player?.EndTrainingPlayback("starter-training");
        if(_camera is null)return;
        foreach(var target in _starterTargets.Values)
            target.Label.Position=_camera.UnprojectPosition(target.Actor.GlobalPosition+new Vector3(0,.08f,-1.12f))-new Vector2(90,42);
    }
    internal void ClearStarterTraining()
    {
        CancelStarterTrainingAttack();_starterTraining=null;
        foreach(var target in _starterTargets.Values)ReleaseScene(target.Actor);
        _starterTargets.Clear();if(_ordinaryCombatAvatarOwner=="starter-training")_ordinaryCombatAvatarOwner="";
        if(_starterTargetCanvas is {} canvas){canvas.GetParent()?.RemoveChild(canvas);canvas.QueueFree();_starterTargetCanvas=null;}
    }
}
