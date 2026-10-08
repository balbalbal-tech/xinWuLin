using Godot;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
 internal async Task RunNoviceHuntingDiagnostic()
 {
    string output=OS.GetEnvironment("NOVICE_DIAGNOSTIC_OUTPUT");Directory.CreateDirectory(output);int checks=0;
    void Check(bool value,string name){if(!value)throw new InvalidOperationException(name);checks++;GD.Print("PASS NOVICE_DIAGNOSTIC "+name);}
    async Task Frame()=>await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
    async Task Frames(int n=3){for(int i=0;i<n;i++)await Frame();}
    async Task Until(Func<bool> ok,string name){var end=DateTime.UtcNow.AddSeconds(90);while(!ok()){if(DateTime.UtcNow>end)throw new TimeoutException(name+" moving="+_adventureMovement?.Moving+" saved="+_adventureMovement?.Saved+" pendingMove="+(_pendingAdventureMovement is not null)+" pendingHunt="+_pendingNoviceHunting?.Opcode+" pendingStory="+(_pendingStarterStory is not null)+" huntRev="+_rabbitTrainingState?.Revision+" moveRev="+_adventureMovement?.PositionRevision+" tokenLength="+_rabbitTrainingState?.Session.Length+" refresh="+_rabbitTrainingNeedsRefresh+" modal="+_ui.ModalOpen+" notice="+_ui.AdventureNotice);await Frame();}}
    IEnumerable<Node> Nodes(Node n){yield return n;foreach(var child in n.GetChildren())foreach(var x in Nodes(child))yield return x;}
    T Find<T>(string name)where T:Node=>Nodes(_ui).OfType<T>().Single(n=>n.Name==name&&!n.IsQueuedForDeletion());
    int keySequence=0; void Key(Key key){GD.Print($"DIAGNOSTIC_KEY seq={++keySequence} frame={Engine.GetProcessFrames()} key={key} modal={_ui.ModalOpen} storyView={_starterStoryView} pendingStory={_pendingStarterStory?.Opcode}");Input.ParseInputEvent(new InputEventKey{Keycode=key,PhysicalKeycode=key,Pressed=true});Input.ParseInputEvent(new InputEventKey{Keycode=key,PhysicalKeycode=key,Pressed=false});}
    async Task Capture(string name){await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);using var image=GetViewport().GetTexture().GetImage();image.SavePng(Path.Combine(output,name+".png"));}
    async Task Click(Vector2 point){var p=GetViewport().GetFinalTransform()*point;Input.ParseInputEvent(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=true});await Frame();Input.ParseInputEvent(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=false});}
    using(var auth=JsonDocument.Parse(File.ReadAllText(OS.GetEnvironment("NOVICE_DIAGNOSTIC_AUTH")))){Find<LineEdit>("Username").Text=auth.RootElement.GetProperty("username").GetString();Find<LineEdit>("Password").Text=auth.RootElement.GetProperty("password").GetString();Find<Button>("LoginButton").EmitSignal(Button.SignalName.Pressed);}
    await Until(()=>_authenticated&&_ui.Page=="characters","isolated_copy_login");Find<Button>("EnterSelectedCharacter").EmitSignal(Button.SignalName.Pressed);
    await Until(()=>_inAdventure&&_adventure.IsReady&&_adventureWorld is not null&&_adventureMovement is{Moving:false,Saved:true},"copied_actual_world");
    Key(Godot.Key.I);await Frames();await Until(()=>_starterStoryReply?.State?.NoviceHunting?.Adopted==true&&_pendingStarterStory is null,"actual279_read");Key(Godot.Key.Escape);await Frames();
    await Until(()=>_rabbitTrainingState is{Adopted:true}&&_pendingNoviceHunting is null&&!_ui.ModalOpen,"actual279_hunting_context");
    bool previousTurnIn=_starterStoryReply!.State!.Tasks.Single(t=>t.TaskId==279).Completed;
    if(OS.GetEnvironment("NOVICE_NOTICE_ONLY")=="1")
    {
       Check(previousTurnIn,"notice_probe_requires_real_completed279");
       string beforeNotice=_ui.AdventureNotice;RequestNoviceHuntingState();await Until(()=>_pendingNoviceHunting is null,"completed279_read_refresh");await Frames(3);
       Check(_ui.AdventureNotice==beforeNotice,"completed279_refresh_preserves_current_notice");
       File.WriteAllText(Path.Combine(output,"report.json"),JsonSerializer.Serialize(new{passed=true,checks,diagnosticOnly=true,finalFreshAcceptance=false,scope="Read-only actual completed279 refresh; no gameplay or authentication changes"}));return;
    }
    if(!previousTurnIn)for(int id=1;id<=10;id++)
    {
       var target=_rabbitTrainingState!.Targets.Single(t=>t.TargetId==id);if(Vec3.Distance(_adventureMovement!.Position,target.Position)>1.3f)MoveAdventure(target.Position with{Z=target.Position.Z+.6f});
       await Until(()=>_adventureMovement is{Moving:false,Saved:true} m&&Vec3.Distance(m.Position,target.Position)<1.4f&&_pendingAdventureMovement is null&&CanSendNoviceHunting(NoviceHuntingOp.Attack),"real_target_move");await Frames(8);
       if(id==1)
       {
          long revision=_rabbitTrainingState!.Revision;int hp=_rabbitTrainingState.Targets[0].Hp;var p=GetViewport().GetFinalTransform()*_adventure.NoviceHuntingScreenPoint(id)!.Value;
          Input.ParseInputEvent(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=true});await Frames(2);
          Input.ParseInputEvent(new InputEventMouseMotion{Position=p+new Vector2(24,0),GlobalPosition=p+new Vector2(24,0),Relative=new Vector2(24,0)});await Frames(2);
          Input.ParseInputEvent(new InputEventMouseMotion{Position=p,GlobalPosition=p,Relative=new Vector2(-24,0)});await Frames(2);
          Input.ParseInputEvent(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=false});await Frames(3);
          Check(_pendingNoviceHunting is null&&_rabbitTrainingState.Revision==revision&&_rabbitTrainingState.Targets[0].Hp==hp,"actual_cross_frame_drag_no_attack");
       }
       while(_rabbitTrainingState!.Targets.Single(t=>t.TargetId==id).Hp>0)
       {
          await Until(()=>CanSendNoviceHunting(NoviceHuntingOp.Attack)&&_rabbitTrainingState.NextAttackUnixMs<=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),"hit_ready");
          int before=_rabbitTrainingState.Targets.Single(t=>t.TargetId==id).Hp;long rev=_rabbitTrainingState.Revision;
          await Click(_adventure.NoviceHuntingScreenPoint(id)!.Value);await Until(()=>_pendingNoviceHunting is null&&_rabbitTrainingState.Revision>rev&&_rabbitTrainingState.Targets.Single(t=>t.TargetId==id).Hp==before-10,"actual_mouse_hit");
          Check(_adventure.Player!.CurrentClip=="attack"&&_adventure.Player.TrainingPlaybackOwner=="novice-hunting","original_player_attack");
          var heldActor=_adventure.Player;var heldModel=heldActor.ModelPath;if(_starterTrainingState is {} old273)_adventure.ApplyStarterTraining(old273);
          Check(ReferenceEquals(heldActor,_adventure.Player)&&_adventure.Player.CurrentClip=="attack"&&_adventure.Player.ModelPath==heldModel,"completed273_refresh_preserves_rabbit_owned_clip_and_model");
          Check(_adventure.NoviceHuntingActors[id].CurrentClip==(before==10?"death":"hurt"),"original_rabbit_hurt_or_death");
          if(id==1)await Capture("target1-hp"+(before-10));
       }
       if(_rabbitTrainingState.Targets.Single(t=>t.TargetId==id).LootAvailable){await Until(()=>CanSendNoviceHunting(NoviceHuntingOp.Pickup),"pickup_ready");await Click(_adventure.NoviceHuntingScreenPoint(id)!.Value);await Until(()=>_rabbitTrainingState.Targets.Single(t=>t.TargetId==id).PickedUp&&_pendingNoviceHunting is null,"actual_mouse_pickup");Check(true,"actual_pickup");}
    }
    Check(_rabbitTrainingState!.Targets.All(t=>t.Hp==0)&&_rabbitTrainingState.Targets.Count(t=>t.PickedUp)==5,"ten_actual_deaths_five_tail_pickups");if(!previousTurnIn){Key(Godot.Key.I);await Until(()=>_starterStoryReply?.State?.Items.Count(i=>i.Name=="兔尾")==5,"actual_tail_bag");await Capture("five-actual-tails");}
    async Task Close(){await Frames();if(_ui.ModalOpen||_starterStoryView!="")Key(Godot.Key.Escape);await Frames();await Until(()=>!_ui.ModalOpen&&_pendingStarterStory is null,"close");}
    async Task Talk(string npc){await Close();var point=_adventureWorld!.Npcs.Single(n=>n.Key==npc).Position;MoveAdventure(point);await Until(()=>_adventureMovement is{Moving:false,Saved:true}&&_adventureWorld.Npcs.Single(n=>n.Key==npc).CanContact&&_pendingAdventureMovement is null&&_pendingNoviceHunting is null,"npc_movement");OpenStarterNpc(npc);await Until(()=>_starterStoryReply?.Menu?.NpcKey==npc&&_pendingStarterStory is null,"real_npc_menu");}
    async Task Quest(int id,bool finish){var task=_starterStoryReply!.Menu!.Tasks.Single(t=>t.TaskId==id);if(task.Completed||!finish&&task.Accepted)return;var pages=finish?task.FinishDialogue:task.AcceptDialogue;long rev=_starterStoryReply.State!.Revision;Find<Button>("StarterTask_"+id).EmitSignal(Button.SignalName.Pressed);await Frames();foreach(var page in pages){Find<Button>("StarterDialogueContinue").EmitSignal(Button.SignalName.Pressed);await Frames();}await Until(()=>_pendingStarterStory is null&&_starterStoryReply!.State!.Revision>rev&&(finish?_starterStoryReply.State.Tasks.Single(t=>t.TaskId==id).Completed:_starterStoryReply.State.Tasks.Single(t=>t.TaskId==id).Accepted),"quest_"+id);}
    await Talk("storage");await Quest(279,true);await Quest(280,false);await Talk("baixiaosheng");await Capture("original-baixiaosheng");await Quest(280,true);await Quest(281,false);await Talk("yesou");await Quest(281,true);await Quest(282,false);await Close();
    Key(Godot.Key.F5);await Until(()=>_ui.OrdinarySkillsOpen,"original_f5_basic");Find<Button>("OrdinaryCombatLifeTab").EmitSignal(Button.SignalName.Pressed);await Until(()=>_ui.OrdinaryCraftingOpen&&CraftingFresh&&_pendingOrdinaryCrafting is null,"original_f5");var panel=Find<Jianxia2.Client.UI.SourcePrefabView>("UnityLegacySkillForm");var icon=panel.Component<Jianxia2.Client.UI.SourcePrefabImage>("$Scicon")!;float alpha=icon.SelfModulate.A*icon.Tint.A;for(Node? at=icon;at is not null;at=at.GetParent())if(at is CanvasItem canvas)alpha*=canvas.Modulate.A;
    Check(icon.IsVisibleInTree()&&alpha>.1f&&icon.Texture is AtlasTexture atlas&&atlas.GetSize()==new Vector2(80,80)&&atlas.Region==new Rect2(1316,1798,70,76)&&ReferenceEquals(icon.Texture,Jianxia2.Client.UI.SourceIcons.Get("UI_Item:food_001a0")),"original_loaf_texture_visible_ancestor_alpha_and80logical");await Capture("original-f5-before");if(_ordinaryCraftingState?.LastReceipt?.Status!="completed"&&_ordinaryCraftingState?.Pending is null)Find<Button>("OrdinaryCraftingStart").EmitSignal(Button.SignalName.Pressed);await Until(()=>_ordinaryCraftingState is{Pending:null,Stamina:98,LastReceipt.Status:"completed"}&&_pendingOrdinaryCrafting is null,"actual_loaf");await Close();Key(Godot.Key.I);await Until(()=>_starterStoryReply!.State!.Items.Any(i=>i.Name=="窝头"),"actual_loaf_bag");await Capture("actual-loaf-bag");await Talk("yesou");await Quest(282,true);await Capture("completed282-visible-boundary");await Close();Key(Godot.Key.I);await Until(()=>_starterStoryView=="inventory"&&_pendingStarterStory is null,"growth_bag");
    for(int level=_cachedBusinessState!.Level+1;level<=10;level++){await Until(()=>_ui.OrdinaryGrowthCanUpgrade&&_pendingOrdinaryGrowth is null,"growth_ready");Find<Button>("OrdinaryBagLevelUp").EmitSignal(Button.SignalName.Pressed);await Until(()=>_ordinaryGrowthState is{PendingTimer:false}&&_ordinaryGrowthState.Level==level&&_pendingOrdinaryGrowth is null,"actual_growth_"+level);}
    await Until(()=>_starterStoryReply!.State is{Level:10,Experience:358,Cash:900}&&_ordinaryGrowthState!.Potential==28,"earned_final10");await Capture("actual10-358EXP28potential");string final=JsonSerializer.Serialize(_starterStoryReply!.State);
    await Close();Key(Godot.Key.Escape);await Until(()=>_selected==0&&_ui.Page=="characters"&&!_leaving,"diagnostic_leave");Find<Button>("CharacterLogoutButton").EmitSignal(Button.SignalName.Pressed);await Until(()=>_ui.Page=="login"&&!_logoutPending,"diagnostic_logout");
    using(var auth=JsonDocument.Parse(File.ReadAllText(OS.GetEnvironment("NOVICE_DIAGNOSTIC_AUTH")))){Find<LineEdit>("Username").Text=auth.RootElement.GetProperty("username").GetString();Find<LineEdit>("Password").Text=auth.RootElement.GetProperty("password").GetString();Find<Button>("LoginButton").EmitSignal(Button.SignalName.Pressed);}
    await Until(()=>_authenticated&&_ui.Page=="characters","diagnostic_relogin");Find<Button>("EnterSelectedCharacter").EmitSignal(Button.SignalName.Pressed);await Until(()=>_inAdventure&&_adventure.IsReady&&_adventureWorld is not null&&_adventureMovement is{Moving:false,Saved:true},"diagnostic_world_restored");Key(Godot.Key.I);await Until(()=>_starterStoryView=="inventory"&&_pendingStarterStory is null,"diagnostic_final_state");Check(JsonSerializer.Serialize(_starterStoryReply!.State)==final,"diagnostic_relogin_gameplay_equal");await Capture("diagnostic-relogin10");
    File.WriteAllText(Path.Combine(output,"report.json"),JsonSerializer.Serialize(new{passed=true,checks,diagnosticOnly=true,finalFreshAcceptance=false,actualSavedCheckpointGameplayUnchangedAtStart=true}));
 }
}
