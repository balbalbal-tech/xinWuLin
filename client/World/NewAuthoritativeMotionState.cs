using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.World;
public enum NewMotionAdmission { Accepted, AwaitingPosition, Duplicate, RejectedScope, RejectedSequence, RejectedTransition }
// Presentation-only owner. Coordinates only match received authority; never move an actor.
public sealed class NewAuthoritativeMotionState
{
 public const double MaximumActiveSilenceSeconds=.5;
 public NewConfiguredMotionOwner Owner {get;}
 public long WorldRevision {get;private set;}
 public long CommandSequence {get;private set;}
 public bool Invalidated {get;private set;}
 public bool RouteActive => !Invalidated&&revisionCurrent&&last is not null&&(last.Phase==NewConfiguredMotionPhase.Active||terminalPending);
 public bool HoldRun => RouteActive&&age<=MaximumActiveSilenceSeconds;
 public bool Terminal => !Invalidated&&revisionCurrent&&last is not null&&last.Phase!=NewConfiguredMotionPhase.Active&&!terminalPending;
 // Read-only UI sequencing evidence, never a gameplay/capability grant.
 public bool HasArrivedAt(NewConfiguredMotionOwner owner,long revision,double px,double pz)
 =>owner==Owner&&revision==WorldRevision&&Terminal&&last is{Phase:NewConfiguredMotionPhase.Arrived}&&
   last.X==px&&last.Z==pz&&x==px&&z==pz;
 private NewConfiguredMotionLifecycle? last;
 private long sequence;private double x,z,age;private bool revisionCurrent,terminalPending,closedCommand;
 public NewAuthoritativeMotionState(NewConfiguredMotionOwner owner,long revision,double initialX,double initialZ)
 {if(owner is null||owner.ConnectionGeneration<1||owner.MapId==0||owner.MapEpoch<1||revision<1||!Finite(initialX)||!Finite(initialZ))throw new ArgumentException("motion_owner");Owner=owner;WorldRevision=revision;x=initialX;z=initialZ;}
 private static bool Finite(double v)=>double.IsFinite(v)&&Math.Abs(v)<=100000;
 public void ObservePosition(long revision,double px,double pz,bool alive=true)
 {
  if(!alive){Invalidate();return;}
  if(Invalidated)throw new InvalidOperationException("motion_owner_retired");
  if(revision<WorldRevision||!Finite(px)||!Finite(pz))throw new InvalidDataException("motion_position_scope");
  if(Terminal&&revision==WorldRevision&&last is not null&&(px!=last.X||pz!=last.Z))throw new InvalidDataException("motion_terminal_position_changed");
  if(revision>WorldRevision){revisionCurrent=false;terminalPending=false;}
  WorldRevision=revision;x=px;z=pz;
  if(terminalPending&&last is not null&&last.WorldRevision==revision&&Matches(last))terminalPending=false;
 }
 private bool Matches(NewConfiguredMotionLifecycle m)=>m.X==x&&m.Z==z;
 public NewMotionAdmission Receive(NewConfiguredMotionLifecycle m)
 {
  if(Invalidated||m is null||m.Owner!=Owner||m.WorldRevision!=WorldRevision||!Finite(m.X)||!Finite(m.Z)||!Enum.IsDefined(m.Phase))return NewMotionAdmission.RejectedScope;
  if(m.MotionSequence<1||m.CommandSequence<1||m.MotionSequence<sequence)return NewMotionAdmission.RejectedSequence;
  if(m.MotionSequence==sequence)return m==last?NewMotionAdmission.Duplicate:NewMotionAdmission.RejectedSequence;
  if(m.CommandSequence<CommandSequence||(m.CommandSequence>CommandSequence&&m.Phase!=NewConfiguredMotionPhase.Active)||(m.CommandSequence==CommandSequence&&closedCommand))return NewMotionAdmission.RejectedTransition;
  if(m.CommandSequence>CommandSequence)closedCommand=false;
  CommandSequence=m.CommandSequence;sequence=m.MotionSequence;last=m;age=0;revisionCurrent=true;
  terminalPending=m.Phase!=NewConfiguredMotionPhase.Active&&!Matches(m);closedCommand=m.Phase!=NewConfiguredMotionPhase.Active;
  if(m.Phase==NewConfiguredMotionPhase.Died){Invalidate();return NewMotionAdmission.Accepted;}
  return terminalPending?NewMotionAdmission.AwaitingPosition:NewMotionAdmission.Accepted;
 }
 public void Advance(double delta){if(!double.IsFinite(delta)||delta<0)throw new ArgumentOutOfRangeException(nameof(delta));age=Math.Min(1e6,age+delta);}
 public void Invalidate(){Invalidated=true;revisionCurrent=false;terminalPending=false;}
}
