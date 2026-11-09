using Godot;
namespace Jianxia2.Client.World;
// NEW remaining-time aid, not recovered source art, range, protection or a hit promise.
internal partial class ActorWindupProgressBar : Control
{
 private readonly ActorView actor;
 internal double RemainingFraction {get;private set;}
 internal bool HasCurrentLease {get;private set;}
 internal Rect2 ScreenBounds {get;private set;}
 internal ActorWindupProgressBar(ActorView owner)
 {actor=owner;Name="NewWindupRemaining";MouseFilter=MouseFilterEnum.Ignore;ProcessPriority=111;Visible=false;}
 internal void SetRemaining(double fraction)
 {HasCurrentLease=double.IsFinite(fraction)&&fraction>0&&fraction<=1;RemainingFraction=HasCurrentLease?fraction:0;if(!HasCurrentLease)Hide();QueueRedraw();}
 public override void _Process(double delta)
 {
  if(!HasCurrentLease||!GodotObject.IsInstanceValid(actor)||actor.IsQueuedForDeletion()||actor.Dead||!actor.HasCurrentWindupProgress||!actor.IsVisibleInTree()||actor.OverheadHealth is not{} health||!GodotObject.IsInstanceValid(health)||!health.Visible)
  {Hide();return;}
  Position=health.Position;Scale=health.Scale;
  // HP occupies -2.5..2.5; this NEW strip occupies 6.5..9.5 (4px gap).
  ScreenBounds=new(Position+new Vector2(-50,6.5f)*Scale,new Vector2(100,3)*Scale);
  Visible=GetViewportRect().Encloses(ScreenBounds);
 }
 public override void _Draw()
 {
  if(!HasCurrentLease)return;
  DrawRect(new Rect2(-50,6.5f,100,3),new Color(.08f,.12f,.18f,.9f));
  DrawRect(new Rect2(-50,6.5f,(float)(100*RemainingFraction),3),new Color(.25f,.7f,1,1));
 }
}
