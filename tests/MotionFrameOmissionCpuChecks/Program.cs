global using System;
global using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using Jianxia2.Client.World;
using Jianxia2.Shared.ConfiguredWorld;
internal static class Program
{
 static void Need(bool b,string m){if(!b)throw new InvalidDataException(m);}
 static void Main(string[] args){
  var owner=new NewConfiguredMotionOwner(7,25,10);
  var observations=new List<object>();
  object Snapshot(string label,NewAuthoritativeMotionState s)=>new{label,command=s.CommandSequence,route_active=s.RouteActive,hold_run=s.HoldRun,terminal=s.Terminal,arrived=s.HasArrivedAt(owner,20,12.25,-4.5)};
  NewAuthoritativeMotionState Fresh()=>new(owner,20,12.25,-4.5);
  NewConfiguredMotionLifecycle Frame(long seq,long command,NewConfiguredMotionPhase phase)=>new(owner,20,seq,command,phase,12.25,-4.5);
  var active=Frame(1,1,NewConfiguredMotionPhase.Active);var terminal=Frame(2,1,NewConfiguredMotionPhase.Arrived);
  var keep=Fresh();Need(keep.Receive(active)==NewMotionAdmission.Accepted&&keep.RouteActive,"baseline active");
  Need(keep.Receive(terminal)==NewMotionAdmission.Accepted&&keep.Terminal&&!keep.RouteActive&&keep.HasArrivedAt(owner,20,12.25,-4.5),"baseline terminal");
  observations.Add(Snapshot("baseline_active_terminal",keep));
  Console.WriteLine("CHECK baseline_active_terminal");
  var missed=Fresh(); // Supplied false current drops Active; no Main/transport scheduler is executed.
  Need(missed.Receive(terminal)==NewMotionAdmission.RejectedTransition&&missed.CommandSequence==0&&!missed.Terminal&&!missed.RouteActive,"unseen command terminal rejected");
  observations.Add(Snapshot("omitted_active_rejects_terminal",missed));
  Console.WriteLine("CHECK omitted_active_rejects_terminal");
  var lingering=Fresh();Need(lingering.Receive(active)==NewMotionAdmission.Accepted,"known active");
  // Supplied false current drops terminal. Real Advance bounds HoldRun, not RouteActive.
  lingering.Advance(.6);Need(lingering.RouteActive&&!lingering.HoldRun&&!lingering.Terminal&&!lingering.HasArrivedAt(owner,20,12.25,-4.5),"omitted terminal retains route");
  observations.Add(Snapshot("omitted_terminal_retains_route",lingering));
  Console.WriteLine("CHECK omitted_terminal_retains_route");
  // A later Active is a distinct recoverable sequence, not proof terminal-only resumes safely.
  Need(missed.Receive(Frame(3,2,NewConfiguredMotionPhase.Active))==NewMotionAdmission.Accepted&&missed.CommandSequence==2&&missed.RouteActive,"new active");
  Need(missed.Receive(Frame(4,2,NewConfiguredMotionPhase.Cancelled))==NewMotionAdmission.Accepted&&missed.Terminal&&!missed.RouteActive,"new terminal");
  observations.Add(Snapshot("later_active_can_reestablish_command",missed));
  Console.WriteLine("CHECK later_active_can_reestablish_command");
  File.WriteAllText(args[0],JsonSerializer.Serialize(new{labels=new[]{"baseline_active_terminal","omitted_active_rejects_terminal","omitted_terminal_retains_route","later_active_can_reestablish_command"},observations,shared_mvid=typeof(NewConfiguredMotionOwner).Assembly.ManifestModule.ModuleVersionId.ToString(),fixed_revision=20,observe_position_executed=false,actual_travel_reproduced=false,actual_main=false,network_used=false,production_patch_approved=false}));
  Console.WriteLine("PASS motion_omission_counterexample 4");
 }
}
