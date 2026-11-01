using Godot;
using Jianxia2.Client.SkillVisual.Unarmed;
namespace Jianxia2.Client.World;
public partial class ActorView
{
 private Node3D? _newTrainingWeapon,_newTrainingWeaponModelOwner,_newTrainingWeaponSocket;
 internal int NewTrainingWeaponAttachmentCount=>_newTrainingWeapon is{} n&&GodotObject.IsInstanceValid(n)&&!n.IsQueuedForDeletion()&&ReferenceEquals(_newTrainingWeaponModelOwner,_model)&&_newTrainingWeaponSocket is{} socket&&GodotObject.IsInstanceValid(socket)&&ReferenceEquals(n.GetParent(),socket)?1:0;
 internal long NewTrainingWeaponGeneration{get;private set;}
 internal string NewTrainingWeaponDiagnostic{get;private set;}="unconfirmed";
 internal string NewTrainingWeaponResource=>NewTrainingWeaponAttachmentCount==1?NewTrainingWeaponModel.Resource:"";
 internal void RetireNewTrainingWeapon(long generation,string reason)
 {
  NewTrainingWeaponGeneration=generation;NewTrainingWeaponDiagnostic=reason;
  if(_newTrainingWeapon is{} node&&GodotObject.IsInstanceValid(node))RemoveSourceNode(node);_newTrainingWeapon=null;_newTrainingWeaponModelOwner=null;_newTrainingWeaponSocket=null;
 }
 internal void ShowNewTrainingWeapon(long generation)
 {
  if(NewTrainingWeaponAttachmentCount==1&&NewTrainingWeaponGeneration==generation)return;
  RetireNewTrainingWeapon(generation,"loading_source1009");
  if(!NativePresentation||ModelPath!=UnarmedSourceData.ModelPath||_model is null||Dead||!IsInsideTree())throw new InvalidDataException("training_weapon_hero_scope");
  var modelOwner=_model;var socket=ResolveSourceSocket("$youshou")??throw new InvalidDataException("training_weapon_source_right_socket");
  if(!modelOwner.IsAncestorOf(socket)||socket.Name!="$youshou"||socket is BoneAttachment3D bone&&(bone.GetParent() is not Skeleton3D skeleton||bone.OverridePose||bone.BoneName!="$youshou"||bone.BoneIdx!=skeleton.FindBone("$youshou")))throw new InvalidDataException("training_weapon_current_model_socket");
  Node3D? candidate=null;
  try
  {
   candidate=NewTrainingWeaponModel.Create();
   if(NewTrainingWeaponGeneration!=generation||!ReferenceEquals(modelOwner,_model)||Dead||!IsInsideTree()||!GodotObject.IsInstanceValid(socket)||socket.IsQueuedForDeletion())throw new InvalidDataException("training_weapon_retired_during_load");
   candidate.Name="NewTrainingWeapon1009";socket.AddChild(candidate);RegisterSourceModel(candidate);_newTrainingWeapon=candidate;_newTrainingWeaponModelOwner=modelOwner;_newTrainingWeaponSocket=socket;candidate=null;
   NewTrainingWeaponDiagnostic="NEW_source1009_cosmetic_only";
  }
  catch{if(candidate is not null&&GodotObject.IsInstanceValid(candidate))candidate.Free();RetireNewTrainingWeapon(generation,"source_unavailable_not_substituted");throw;}
  // Deliberately no SetLocomotionEquipment, skill class, attack sampler, HP or damage mutation.
 }
}
