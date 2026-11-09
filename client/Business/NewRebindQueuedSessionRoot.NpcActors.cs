using Godot;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
internal sealed partial class NewRebindQueuedSessionRoot
{
 NewRebindNpcActorSelection? npcActors;
 // Explicit dedicated source-coordinate scene mount, not terrain-grounded map placement.
 // Never borrows the ordinary Main roster; the host scene owns its visual transform.
 internal void MountNpcActors()
 {
  if(retired||!IsInsideTree()||IsQueuedForDeletion()||npcActors is not null)throw new InvalidOperationException("queued_npc_actor_mount");
  _=coordinator.GuideSession;var snapshot=coordinator.NpcCandidates;
  var entries=snapshot.Rows.Select(row=>new NewRebindNpcActorSelection.Entry(row,row.Entity.EntityId,row.Entity.PrototypeId,row.Entity.ModelId,row.Entity.Name,new((float)row.Entity.X,(float)row.Entity.Y,(float)row.Entity.Z),(float)row.Entity.Heading)).ToArray();
  var display=new NewRebindNpcActorSelection{Name="NewRebindPublisherActors"};npcActors=display;
  bool DisplayCurrent()=>GodotObject.IsInstanceValid(display)&&display.IsPresentationAlive&&ReferenceEquals(npcActors,display);
  bool Current(object row)=>GodotObject.IsInstanceValid(this)&&!retired&&IsInsideTree()&&!IsQueuedForDeletion()&&DisplayCurrent()&&row is NewRebindNpcCandidate candidate&&coordinator.IsCurrent(snapshot,candidate);
  try{AddChild(display);display.Mount(entries,Current,row=>Current(row)?OpenNpcGuideAsync(snapshot,(NewRebindNpcCandidate)row,CancellationToken.None,DisplayCurrent):Task.FromResult(false));}
  catch{RetireNpcActors();throw;}
 }
 void RetireNpcActors()
 {
  var display=npcActors;npcActors=null;
  if(display is not null&&GodotObject.IsInstanceValid(display)){display.Retire();display.QueueFree();}
 }
}
