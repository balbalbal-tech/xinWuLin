using System.Reflection;
using System.Text.Json;
using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared.ConfiguredWorld;
// Real source Actor, deterministic authoritative sample arrival schedule. Not live Main/TCP.
public partial class SourceActorProbe : Node
{
 const BindingFlags B = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
 record Packet(double At, float X, string Kind);
 readonly List<object> rows = [];
 int checks;
 static object? Field(object o, string n) => o.GetType().GetField(n, B)!.GetValue(o);
 static object? Call(object o, string n, params object[] a) => o.GetType().GetMethod(n, B)!.Invoke(o, a);
 void Check(bool value, string label) { checks++; if (!value) throw new Exception(label); }
 static List<Packet> Schedule(string scenario)
 {
  var packets = new List<Packet>(); double last = 0;
  for (int i = 1; i <= 32; i++)
  {
   double at = i * .05;
   if (scenario == "small-jitter-30ms") at += i % 4 == 0 ? .03 : 0;
   if (i == 12 && scenario.StartsWith("gap80")) at += .08;
   if (i == 12 && scenario == "gap120") at += .12;
   if (i == 12 && scenario.StartsWith("gap200")) at += .20;
   at = Math.Max(last, at); last = at;
   packets.Add(new(at, i * .3f, "changed-state"));
  }
  if (scenario == "gap80-refresh") packets.Add(new(.66, 11 * .3f, "duplicate-state-moving-false"));
  if (scenario == "gap200-refresh") packets.Add(new(.75, 11 * .3f, "duplicate-state-moving-false"));
  return packets.OrderBy(x => x.At).ToList();
 }
 public override void _Ready()
 {
  try
  {
   CheckState();
   foreach (bool authoritative in new[]{false,true}) foreach (int fps in new[] { 30, 60, 144 }) foreach (string scenario in new[] { "regular50ms", "small-jitter-30ms", "gap80", "gap120", "gap80-refresh", "gap200", "gap200-refresh" })
   {
    var hero = new ActorView { ProcessMode = ProcessModeEnum.Disabled }; AddChild(hero);
    Call(hero, "InitializeNewWorldMotionHero", 1u, "midroute observation", Colors.White);
    var owner=new NewConfiguredMotionOwner(7,25,3);long sequence=0;
    if(authoritative)Call(hero,"ConfigureAuthoritativeMotion",owner,10L,0d,0d,6f);else Call(hero, "ConfigureSnapshotMotion", 6f, true);
    Check(hero.SourceMeshCount == 4 && hero.ModelPath == "res://assets/characters/player_unity_1011.gltf", "real original male1011 source binding");
    if(authoritative)Call(hero,"UpdateAuthoritativeState",10L,0d,0d,new Vector3(0,2.75f,0),false,false,true);else hero.UpdateState(new Vector3(0,2.75f,0),false,false,true); hero._Process(0);
    var packets = Schedule(scenario); var frames = new List<object>(); var switches = new List<object>();
    int next = 0, midIdleFrames = 0, midStationaryRunFrames = 0; float latest = 0; double dt = 1d / fps;
    string previousClip = hero.CurrentClip; bool ran = false; double? finalReached = null, finalIdle = null;
    var idleWindows = new List<object>(); double? idleStart = null;
    for (int frame = 0; frame <= fps * 3; frame++)
    {
     double t = frame * dt;
     var received = new List<string>();
     while (next < packets.Count && packets[next].At <= t + 1e-9)
     {
      var packet = packets[next++]; bool moving = Math.Abs(latest - packet.X) > .00001;
      if(authoritative)
      {Call(hero,"UpdateAuthoritativeState",10L,(double)packet.X,0d,new Vector3(packet.X,2.75f,0),moving,false,false);
       if(packet.Kind=="changed-state")Check((NewMotionAdmission)Call(hero,"AcceptAuthoritativeMotion",new NewConfiguredMotionLifecycle(owner,10,++sequence,1,next==packets.Count?NewConfiguredMotionPhase.Arrived:NewConfiguredMotionPhase.Active,packet.X,0))! ==NewMotionAdmission.Accepted,"accepted owned route state");}
      else hero.UpdateState(new(packet.X, 2.75f, 0), moving, false); latest = packet.X; received.Add(packet.Kind);
     }
     float before = hero.Position.X; hero._Process(dt);
     string clip = hero.CurrentClip; float x = hero.Position.X;
     Check(Math.Abs(hero.Position.Y-2.75f)<1e-5f && x <= latest + 1e-5f && x >= before - 1e-5f && x-before<=6*dt+1e-5, $"never extrapolates {authoritative}/{scenario}/{fps}/{frame} y={hero.Position.Y} x={x} before={before} latest={latest}");
     bool mid = t >= .3 && next < packets.Count;
     if (clip == "run") ran = true;
     if (mid && ran && clip == "idle") { midIdleFrames++; idleStart ??= t; }
     else if (idleStart is {} start) { idleWindows.Add(new { start, end = t, duration = t - start }); idleStart = null; }
     if (mid && clip == "run" && Math.Abs(x - before) <= 1e-7f) midStationaryRunFrames++;
     if (clip != previousClip) { switches.Add(new { t, from = previousClip, to = clip, position = x, latest, pending = CallPending(hero) }); previousClip = clip; }
     if (next == packets.Count && Math.Abs(x - latest) < 1e-6 && finalReached is null) finalReached = t;
     if (finalReached is not null && clip == "idle" && finalIdle is null) finalIdle = t;
     if (t >= .5 && t <= 1.1) frames.Add(new { frame, t, position = x, latest, clip, pending = CallPending(hero), received });
    }
    Check(finalReached is not null && finalIdle is not null && finalIdle - finalReached <= dt + 1e-8, "final arrival idle no later than next frame");
    Check(hero.Position.DistanceTo(new Vector3(9.6f, 2.75f, 0)) < 1e-5 && hero.CurrentClip == "idle", "eventual exact endpoint and idle");
    var model = Field(hero, "_model") as Node; var player = Field(hero, "_anim") as AnimationPlayer;
    Check(model is not null && player is not null && player.CurrentAnimation.ToString().Length > 0, "actual source AnimationPlayer driven");
    if(authoritative)Check(midIdleFrames==0,"active route never flashes intermediate idle within bounded freshness");
    rows.Add(new { authoritative, scenario, fps, midIdleFrames, midIdleSeconds = midIdleFrames * dt, midStationaryRunFrames, midStationaryRunSeconds = midStationaryRunFrames * dt, idleWindows, switches, finalReached, finalIdle, finalPlayerAnimation = player!.CurrentAnimation.ToString(), packets, frames });
    hero.QueueFree();
   }
   System.IO.File.WriteAllText(ProjectSettings.GlobalizePath("res://lifecycle-result.json"), JsonSerializer.Serialize(new { passed = true, checks, scope = "NEW-opt-in-real-original-male1011-Actor-controlled-lifecycle-not-Main-TCP", rows }, new JsonSerializerOptions { WriteIndented = true }));
   GD.Print($"PASS {checks} midroute observation checks"); GetTree().Quit(0);
  }
  catch (Exception e) { GD.PushError(e.ToString()); GetTree().Quit(1); }
 }
 void Reject(Action a,string label){try{a();}catch(TargetInvocationException e) when(e.InnerException is ArgumentException or InvalidDataException or InvalidOperationException){Check(true,label);return;}catch(ArgumentException){Check(true,label);return;}catch(InvalidDataException){Check(true,label);return;}catch(InvalidOperationException){Check(true,label);return;}throw new Exception(label);}
 void CheckState()
 {
  var o=new NewConfiguredMotionOwner(7,25,3);var s=new NewAuthoritativeMotionState(o,10,0,0);var a=new NewConfiguredMotionLifecycle(o,10,1,1,NewConfiguredMotionPhase.Active,0,0);
  Check(s.Receive(a)==NewMotionAdmission.Accepted,"owned active accepted");
  foreach(var wrong in new[]{a with{Owner=o with{ConnectionGeneration=8}},a with{Owner=o with{MapId=8}},a with{Owner=o with{MapEpoch=4}},a with{WorldRevision=11},a with{X=double.NaN}})Check(s.Receive(wrong)==NewMotionAdmission.RejectedScope,"wrong scope/revision/nonfinite rejected");
  Check(s.Receive(a with{MotionSequence=0})==NewMotionAdmission.RejectedSequence,"old sequence rejected");
  Check(s.Receive(a with{X=1})==NewMotionAdmission.RejectedSequence,"same sequence mutation rejected");
  s.Advance(.49);Check(s.Receive(a)==NewMotionAdmission.Duplicate,"exact duplicate idempotent");s.Advance(.02);Check(!s.HoldRun,"duplicate does not refresh bounded lease");
  var terminal=a with{MotionSequence=2,Phase=NewConfiguredMotionPhase.Arrived,X=70.40000534057617};
  Check(s.Receive(terminal)==NewMotionAdmission.AwaitingPosition&&s.RouteActive,"terminal awaits exact received authority");
  s.ObservePosition(10,70.400005,0);Check(!s.Terminal,"near point not final and never snapped");
  s.ObservePosition(10,terminal.X,0);Check(s.Terminal&&!s.HoldRun,"exact raw double terminal retires active");
  Reject(()=>s.ObservePosition(10,terminal.X+.1,0),"same revision different position after matched terminal rejected");Check(s.Terminal,"rejected terminal position does not mutate terminal");
  Check(s.Receive(a with{MotionSequence=3})==NewMotionAdmission.RejectedTransition,"closed command cannot resurrect");
  var b=a with{MotionSequence=4,CommandSequence=2};Check(s.Receive(b)==NewMotionAdmission.Accepted,"new command accepted");
  Check(s.Receive(terminal with{MotionSequence=5})==NewMotionAdmission.RejectedTransition,"old command terminal rejected");
  Reject(()=>s.ObservePosition(9,0,0),"stale position rejected");Reject(()=>s.Advance(double.NaN),"nonfinite clock rejected");
  Check(s.Receive(b with{MotionSequence=5,Phase=NewConfiguredMotionPhase.Died})==NewMotionAdmission.Accepted&&s.Invalidated&&!s.HoldRun,"death invalidates route");
  Check(s.Receive(b with{MotionSequence=6,CommandSequence=3})==NewMotionAdmission.RejectedScope,"dead owner cannot resume");
  var fresh=new NewAuthoritativeMotionState(o with{MapId=8,MapEpoch=4},11,0,0);Check(fresh.Receive(a)==NewMotionAdmission.RejectedScope,"crossmap old owner rejected");
  var unknown=new NewAuthoritativeMotionState(o,10,0,0);Check(unknown.Receive(a with{Phase=NewConfiguredMotionPhase.Arrived})==NewMotionAdmission.RejectedTransition,"terminal without accepted command rejected");Check(unknown.Receive(a with{Phase=(NewConfiguredMotionPhase)99})==NewMotionAdmission.RejectedScope,"unknown phase rejected");
  var cancelled=new NewAuthoritativeMotionState(o,10,0,0);cancelled.Receive(a);Check(cancelled.Receive(a with{MotionSequence=2,Phase=NewConfiguredMotionPhase.Cancelled})==NewMotionAdmission.Accepted&&cancelled.Terminal,"cancel distinct terminal");
  var hero=new ActorView{ProcessMode=ProcessModeEnum.Disabled};AddChild(hero);Call(hero,"InitializeNewWorldMotionHero",1u,"retire",Colors.White);Call(hero,"ConfigureAuthoritativeMotion",o,10L,0d,0d,6f);
  Call(hero,"UpdateAuthoritativeState",10L,0d,0d,Vector3.Zero,false,false,true);Call(hero,"AcceptAuthoritativeMotion",a);
  Call(hero,"UpdateAuthoritativeState",10L,1d,0d,new Vector3(1,0,0),true,false,false);int pendingBefore=CallPending(hero);Reject(()=>Call(hero,"ConfigureAuthoritativeMotion",o,10L,0d,0d,6f),"same owner configure refused");Check(CallPending(hero)==pendingBefore&&(NewMotionAdmission)Call(hero,"AcceptAuthoritativeMotion",a)! ==NewMotionAdmission.Duplicate,"same owner rejection preserves backlog and sequence");hero._Process(.05);var p=hero.Position;Call(hero,"RetireAuthoritativeMotion");hero._Process(.1);Check(hero.Position==p&&hero.CurrentClip=="idle","retire clears backlog without teleport");
  Check((NewMotionAdmission)Call(hero,"AcceptAuthoritativeMotion",a with{MotionSequence=2,CommandSequence=2})! ==NewMotionAdmission.RejectedScope,"retired actor refuses route");
  var newOwner=o with{MapId=8,MapEpoch=4};Call(hero,"ConfigureAuthoritativeMotion",newOwner,11L,0d,0d,6f);Check(hero.Position==p,"new owner installs without moving pose");
  Check((NewMotionAdmission)Call(hero,"AcceptAuthoritativeMotion",a)! ==NewMotionAdmission.RejectedScope,"old map actor packet rejected");
  var newActive=a with{Owner=newOwner,WorldRevision=11};Check((NewMotionAdmission)Call(hero,"AcceptAuthoritativeMotion",newActive)! ==NewMotionAdmission.Accepted,"new owner route accepted");
  Call(hero,"UpdateAuthoritativeState",11L,1d,0d,new Vector3(1,0,0),true,false,false);hero.Action("hurt",.25);hero._Process(.05);Check(hero.CurrentClip=="hurt","active motion does not override hurt action");hero._Process(.3);
  Call(hero,"UpdateAuthoritativeState",11L,1d,0d,new Vector3(1,0,0),false,true,false);hero._Process(.05);Check(hero.Dead&&hero.CurrentClip=="death","authoritative health death cancels run");
  Reject(()=>Call(hero,"ConfigureAuthoritativeMotion",newOwner,11L,1d,0d,6f),"death cannot reconfigure same owner");
  Check((NewMotionAdmission)Call(hero,"AcceptAuthoritativeMotion",newActive with{MotionSequence=2,CommandSequence=2})! ==NewMotionAdmission.RejectedScope,"dead actor late active rejected");hero.QueueFree();
 }
 static int CallPending(ActorView hero) { var motion = Field(hero, "_snapshotMotion")!; return (int)motion.GetType().GetProperty("PendingPoints", B)!.GetValue(motion)!; }
}
