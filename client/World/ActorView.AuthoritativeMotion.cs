using Godot;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.World;
public partial class ActorView
{
 private NewAuthoritativeMotionState? _authoritativeMotion;
 private long _authoritativeCommand;
 internal bool AuthoritativeMotionArrivedAt(NewConfiguredMotionOwner owner,long revision,double x,double z)
 =>_authoritativeMotion?.HasArrivedAt(owner,revision,x,z)==true;
 internal void ConfigureAuthoritativeMotion(NewConfiguredMotionOwner owner,long revision,double x,double z,float speed)
 {
  if(_predictedMotion is not null)throw new InvalidOperationException("motion_prediction_exclusive");
  if(_authoritativeMotion is{} previous&&owner==previous.Owner)throw new InvalidOperationException("motion_same_owner_rebind");
  if(!float.IsFinite(speed)||speed<=0||speed>100)throw new ArgumentOutOfRangeException(nameof(speed));
  var nextOwner=new NewAuthoritativeMotionState(owner,revision,x,z);
  // Explicit owner installation retires any old presentation backlog without changing pose.
  _authoritativeMotion?.Invalidate();_snapshotMotion?.Reset(new(Position.X,Position.Y,Position.Z),false);
  _authoritativeMotion=nextOwner;_authoritativeCommand=0;ConfigureSnapshotMotion(speed,stopWhenCaughtUp:true);
 }
 internal NewMotionAdmission AcceptAuthoritativeMotion(NewConfiguredMotionLifecycle message)
 {
  if(_authoritativeMotion is null)throw new InvalidOperationException("motion_not_negotiated");
  var result=_authoritativeMotion.Receive(message);
  if(result==NewMotionAdmission.Accepted&&_authoritativeMotion.CommandSequence!=_authoritativeCommand)
  {_authoritativeCommand=_authoritativeMotion.CommandSequence;_snapshotMotion?.BeginAuthoritativeCommand();}
  if(_authoritativeMotion.Invalidated)RetireAuthoritativeMotion();
  return result;
 }
 internal void UpdateAuthoritativeState(long revision,double authorityX,double authorityZ,Vector3 point,bool moving,bool dead,bool snap=false)
 {
  if(_authoritativeMotion is null)throw new InvalidOperationException("motion_not_negotiated");
  _authoritativeMotion.ObservePosition(revision,authorityX,authorityZ,!dead);
  UpdateState(point,moving,dead,snap);
 }
 internal void RetireAuthoritativeMotion()
 {
  _authoritativeMotion?.Invalidate();
  // Clear only presentation backlog at current rendered pose; never jump to Latest/terminal.
  _snapshotMotion?.Reset(new(Position.X,Position.Y,Position.Z),false);
 }
 private bool AuthoritativeNetworkMoving(bool inferred)=>_authoritativeMotion?.RouteActive??inferred;
 private void TickAuthoritativeMotion(double delta)
 {
  if(_authoritativeMotion is null)return;
  if(Dead)_authoritativeMotion.Invalidate();
  _authoritativeMotion.Advance(delta);
  _snapshotMotion?.SetAuthoritativeActive(_authoritativeMotion.RouteActive);
 }
 private bool AuthoritativeLocomotion(bool legacy)=>_authoritativeMotion is null?legacy:
  !_authoritativeMotion.Invalidated&&((_snapshotMotion?.PendingPoints??0)>0||_snapshotMotion?.IsMoving==true||_authoritativeMotion.HoldRun);
}
