using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
var passed=new List<string>();
void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);passed.Add(name);}
MobileBootstrapSnapshot Snapshot(long scope)=>new(new(Guid.NewGuid(),scope,scope,ObjGuid.Create(77,11),InstGuid.Create(1,25,1),new(20,0,30)),false,null,new Dictionary<ObjGuid,MobileNpcPresentation>());
SingleThread.Run(async()=>
{
 foreach(string boundary in new[]{"before_build","before_publish","frame"})
 foreach(bool fail in new[]{false,true})
 foreach(bool replace in new[]{false,true})
 {
  string label=boundary+"_"+(fail?"late_error":"late_success")+"_"+(replace?"new_selection":"disconnect");
  var view=new AdventureView();var entered=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);int calls=0;
  async Task Block(){if(++calls!=1)return;entered.TrySetResult();await release.Task;if(fail)throw new IOException("obsolete_geometry_failure");}
  var currentEntered=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);var currentRelease=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);int builds=0;
  view.BeforeBuild=async _=>{if(++builds==1){if(boundary=="before_build")await Block();}else{currentEntered.TrySetResult();await currentRelease.Task;}};
  if(boundary=="before_publish")view.BeforePublish=_=>Block();else if(boundary=="frame")view.FrameWait=Block;
  var ready=new List<long>();var notices=new List<string>();view.MobileGeometryLoaded+=binding=>ready.Add(binding.ScopeEpoch);view.Changed+=(phase,_)=>notices.Add(phase);
  view.ApplyMobileBootstrap(Snapshot(1));await entered.Task.WaitAsync(TimeSpan.FromSeconds(5));var oldToken=view.LoadingToken!.Value;
  if(replace)view.ApplyMobileBootstrap(Snapshot(2));else view.Clear(false);
  Check(oldToken.IsCancellationRequested,label+"_old_geometry_cancelled");
  Check(view.ActiveLoads==(replace?2:1),label+"_pending_work_accounted");
  release.TrySetResult();
  if(replace)
  {
   await currentEntered.Task.WaitAsync(TimeSpan.FromSeconds(5));
   Check(view.LoadingToken is {IsCancellationRequested:false},label+"_old_finally_preserves_current_loading_cts");
   Check(view.ActiveLoads==1,label+"_old_finally_only_decrements_its_load");currentRelease.TrySetResult();
  }
  await Until(()=>view.ActiveLoads==0);
  Check(!ready.Contains(1),label+"_old_geometry_never_publishes_ready");
  Check(!notices.Contains("failed"),label+"_old_exception_cannot_fail_current_ui");
  Check(replace?view.GeometryReady&&view.Scope==2:!view.GeometryReady&&view.Phase=="hidden",label+"_current_state_preserved");
  Check(ready.SequenceEqual(replace?new long[]{2}:Array.Empty<long>()),label+"_only_current_ready_event");
  Check(view.LoadingToken is null,label+"_loading_reference_drained");
  Check(view.CreatedScenes-view.ReleasedScenes==(replace?1:0),label+"_candidate_cleanup_balanced");
  view.Clear(false);Check(view.CreatedScenes==view.ReleasedScenes,label+"_final_clear_releases_held_scene");view._ExitTree();
 }
 // A ready callback can synchronously disconnect. No later ready notice or
 // actor reconciliation may run against that retired map.
 {
  var view=new AdventureView();int reconciles=0;var notices=new List<string>();
  view.Changed+=(phase,_)=>notices.Add(phase);
  view.MobileGeometryLoaded+=_=>{view.Clear(false);reconciles=view.Reconciles;};
  view.ApplyMobileBootstrap(Snapshot(3));await Until(()=>view.ActiveLoads==0);
  Check(view.Phase=="hidden"&&!view.GeometryReady,"reentrant_ready_disconnect_preserved");
  Check(!notices.Contains("ready")&&view.Reconciles==reconciles,"reentrant_disconnect_stops_old_ready_notice_and_reconcile");
  Check(view.CreatedScenes==view.ReleasedScenes,"reentrant_disconnect_scene_cleanup");view._ExitTree();
 }
 // A current geometry failure remains observable and unwinds its candidate,
 // semaphore and active-load bookkeeping even if the UI synchronously clears.
 foreach(bool clearInCallback in new[]{false,true})
 {
  var view=new AdventureView();int failures=0;
  view.BeforePublish=_=>Task.FromException(new IOException("current_geometry_failure"));
  view.Changed+=(phase,_)=>{if(phase=="failed"){failures++;if(clearInCallback)view.Clear(false);}};
  view.ApplyMobileBootstrap(Snapshot(4));await Until(()=>view.ActiveLoads==0);
  Check(failures==1,"current_geometry_error_visible_"+clearInCallback);
  Check(view.Phase==(clearInCallback?"hidden":"failed"),"current_error_callback_state_preserved_"+clearInCallback);
  Check(view.CreatedScenes==view.ReleasedScenes&&view.LoadingToken is null,"current_error_candidate_and_loading_cleanup_"+clearInCallback);
  view.BeforePublish=null;view.ApplyMobileBootstrap(Snapshot(5));await Until(()=>view.ActiveLoads==0);
  Check(view.GeometryReady&&view.Scope==5,"current_error_recovery_reuses_released_serial_gate_"+clearInCallback);view.Clear(false);view._ExitTree();
 }
 // Exercise production DropHeld and actor-finally cleanup after current failure.
 {
  var view=new AdventureView();view.ApplyMobileBootstrap(Snapshot(6));await Until(()=>view.ActiveLoads==0);
  var a=ObjGuid.Create(77,11);var b=ObjGuid.Create(24849,10);var old=view.SeedPending(a,new object());var other=view.SeedPending(b,new object());var ta=view.PendingToken(old);var tb=view.PendingToken(other);
  view.FailCurrent();Check(ta.IsCancellationRequested&&tb.IsCancellationRequested,"current_failure_cancels_all_actor_loads");
  Check(view.PendingCount==0&&!view.GeometryReady&&view.PlayerAbsent,"current_failure_drops_actor_and_geometry_ownership");
  var fresh=view.SeedPending(a,new object());view.FinishPending(a,old);
  Check(view.PendingCount==1&&!view.PendingToken(fresh).IsCancellationRequested,"obsolete_actor_finally_preserves_same_guid_new_pending");
  view.FinishPending(b,other);view.FinishPending(a,fresh);
  Check(view.ActiveLoads==0&&view.PendingCount==0,"actor_finally_drains_all_load_counts");view.Clear(false);view._ExitTree();
 }
 // Exit while geometry awaits: it must unwind and dispose only after last load.
 {
  var view=new AdventureView();var entered=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
  view.BeforePublish=async _=>{entered.TrySetResult();await release.Task;};
  view.ApplyMobileBootstrap(Snapshot(7));await entered.Task;view._ExitTree();release.TrySetResult();await Until(()=>view.ActiveLoads==0);
  Check(!view.GeometryReady&&view.Phase=="hidden"&&view.CreatedScenes==view.ReleasedScenes,"exit_during_load_cleans_without_publication");
 }
});
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks=passed.Count,passed,scope="Verbatim production geometry/retirement/actor-finally with real async/CTS/semaphore and explicit engine boundaries; not a Godot render or asset validation"}));
static async Task Until(Func<bool> predicate){using var deadline=new CancellationTokenSource(TimeSpan.FromSeconds(5));while(!predicate())await Task.Delay(1,deadline.Token);}
