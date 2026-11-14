using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private NewConfirmedPositionSampleView? confirmedSamples;
 private Node3D? confirmedSampleWorld;private ActorView? confirmedSampleActor;
 private NewConfiguredMotionOwner? confirmedSampleOwner;private long confirmedSampleLife,confirmedSampleCommand;
 private void RetireConfirmedSamples()
 {
  if(confirmedSamples is{} old&&GodotObject.IsInstanceValid(old)){old.ClearSamples();old.GetParent()?.RemoveChild(old);old.QueueFree();}
  confirmedSamples=null;confirmedSampleWorld=null;confirmedSampleActor=null;confirmedSampleOwner=null;confirmedSampleLife=confirmedSampleCommand=0;
 }
 private void TickConfirmedSamples()
 {
  if(!OrdinaryLifeWorldCurrent||!OrdinaryLifeOwnerCurrent||OrdinaryPlayerLifeHeroDead||travelSent||!ready||world is null||hero is null||map is null||position is not{} p||ordinaryLife.State is not{} life||ordinaryMotionWire.Owner is not{} owner||!ReferenceEquals(ordinaryMotionActor,hero)||!world.IsInsideTree()||world.IsQueuedForDeletion()||!hero.IsInsideTree()||hero.IsQueuedForDeletion())
  {RetireConfirmedSamples();return;}
  if(!ReferenceEquals(confirmedSampleWorld,world)||!ReferenceEquals(confirmedSampleActor,hero)||confirmedSampleOwner!=owner||confirmedSampleLife!=life.LifeSequence)
  {
   RetireConfirmedSamples();confirmedSampleWorld=world;confirmedSampleActor=hero;confirmedSampleOwner=owner;confirmedSampleLife=life.LifeSequence;
   confirmedSamples=new NewConfirmedPositionSampleView();world.AddChild(confirmedSamples);
  }
  // A newer Position may precede its motion frame. Do not invent a command or sample it.
  if(!hero.TryConfirmedSampleCommand(owner,p.Revision,out long command))return;
  if(command!=confirmedSampleCommand){confirmedSamples!.ClearSamples();confirmedSampleCommand=command;}
  if(confirmedSamples!.Enabled)confirmedSamples.Observe(p.X,p.Z,map.RenderConfiguredActorPosition(p.X,p.Z));
 }
}
