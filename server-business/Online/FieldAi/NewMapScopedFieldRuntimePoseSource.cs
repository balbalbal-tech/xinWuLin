using XinWuLin.All31Combat;
namespace Jianxia2.BusinessHost.ConfiguredWorld;
// One map-entry owned binding. A fresh source is attached once after authenticated roster ACK.
internal sealed class NewMapScopedFieldRuntimePoseSource(object hostGate):IServerRuntimeTargetPose
{
 private NewMapScopedFieldAiController? controller;
 internal void Attach(NewMapScopedFieldAiController owner)
 {
  if(!Monitor.IsEntered(hostGate)||controller is not null||!owner.OwnsHostGate(hostGate)||!owner.OwnsRuntimePoseSource(this))throw new InvalidOperationException("field_pose_source_attach_owner");controller=owner;
 }
 public RuntimeTargetPoseObservation Capture(RuntimeTargetPoseQuery query)
 {
  if(!Monitor.IsEntered(hostGate)||controller is null)throw new InvalidOperationException("field_pose_source_host_gate_or_unbound");
  return controller.CaptureRuntimePose(query);
 }
}
