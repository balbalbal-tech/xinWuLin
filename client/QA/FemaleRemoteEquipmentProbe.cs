using Godot;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
namespace Jianxia2.Client.QA;

// Actual remote renderer and original Body2/Qin nodes. Synthetic82/417/83 input,
// no full map, live NPC contact, inventory authority or GUI visual acceptance.
public partial class FemaleRemoteEquipmentProbe : Node3D
{
    private readonly List<string> checks=[];
    private void Check(bool ok,string name){if(!ok)throw new InvalidDataException(name);checks.Add(name);}
    private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(Node c in n.GetChildren())foreach(Node x in Nodes(c))yield return x;}
    public override async void _Ready()
    {
        try
        {
            var hero=ObjGuid.Create(41,11);var remote=ObjGuid.Create(42,11);var map=InstGuid.Create(1,25,1);
            var scope=new New_OrdinaryRenderScope(hero,map,1,OrdinaryAdmissionPolicy.RemotePlayerV1,true,allowEquipment:true,allowFemalePlayer:true);
            var adapter=new OrdinaryObjectActorAdapter();AddChild(adapter);bool current=true;
            adapter.Initialize(scope,()=>current,p=>new(p.X,p.Y,p.Z),ProjectSettings.GlobalizePath("res://"));
            var body=new PlayerCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=map,Position=new(1,0,2),Direction=new(0,0,1)},Unit=new(){CharPrototypeId=900},Player=new(){CreateConfigId=10212,Name="远端女侠"}};
            body.Values32[4]=1;body.Values32[9]=BitConverter.SingleToInt32Bits(4);body.Values64[3]=90;body.Values64[4]=100;
            var create=MobileWorldCodec.EncodeCreateObject(new(remote,body),hero);
            async Task<ActorView> WaitActor()
            {
                long until=System.Environment.TickCount64+15000;
                while(adapter.Actor(remote) is null)
                {if(adapter.Failure is {} fail)throw new InvalidDataException("actual_adapter:"+fail);if(System.Environment.TickCount64>until)throw new TimeoutException("actual_adapter_load");await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
                return adapter.Actor(remote)!;
            }
            adapter.Receive(create);var actor=await WaitActor();actor.SetProcess(false);
            Check(actor.ModelPath==MobileBootstrapPresentation.FemaleHeroModelPath&&SourceEquippedLocomotion.Body(actor.ModelPath)==2&&actor.SourceMeshCount==4,"actual_remote_adapter_loads_original_female_body2_four_meshes");
            Check(adapter.ActorCount==1&&scope.Registry.Count==1&&adapter.DisplayName(remote)=="远端女侠","one_known_remote_actor_and_original_name_font");
            actor._Process(.01);var player=Nodes(actor).OfType<AnimationPlayer>().Single();
            Check(player.CurrentAnimation=="locomotion_idle"&&actor.SourceLocomotionDiagnostic=="source_basic_action:20000:k_stand2_w1","remote_empty_hands_use_original_body2_stand");
            uint guid=MobileFemaleEquipmentCatalog.WireGuid(remote.Uid,1);
            var qin=new ItemInSlot{Slot=10,Item=new(){TypeId=1012,Count=1,Guid=guid,SerialNumber=guid,Owner=remote.Uid,Creator=remote.Uid}};
            scope.ReceiveRemoteEquipment(MobileWorldCodec.EncodeEquipmentReload(new(remote,[qin])));adapter.Reconcile();actor._Process(.01);
            var hand=Nodes(actor).OfType<Node3D>().Single(n=>n.Name.ToString()=="ServerEquippedWeapon");
            Check(ReferenceEquals(adapter.Actor(remote),actor)&&actor.EquippedAppearanceIdentity==CombatTestEquipmentAppearance.JadeMelodyQin.Identity&&actor.SourceMeshCount==5,"actual417_updates_same_actor_with_original_qin_model");
            Check(hand.GetParent()==actor.ResolveSourceSocket("$zuoshou")&&hand.Transform==Transform3D.Identity,"original_qin_hand1_left_socket_and_root_transform");
            Check(player.CurrentAnimation=="source_equipped/qin_stand2_w1"&&actor.SourceLocomotionDiagnostic=="source_basic_action:21100:qin_stand2_w1","remote417_uses_exact_original_qin_stand_row");
            var move=new PacketWriter();move.Guid(remote);move.U32(0);move.Vec3(new(1,0,2));move.Vec3(new(1,0,0));move.Vec3(new(2,0,2));move.F32(0);move.U32(0);move.U32(1);move.Vec3(new(2,0,2));
            scope.ReceiveRemoteMotion(new(47,move.ToArray()));adapter.Reconcile();actor._Process(.01);
            Check(player.CurrentAnimation=="source_equipped/qin_walk_w1"&&actor.SourceLocomotionDiagnostic=="source_basic_action:21103:qin_walk_w1","actual_remote47_uses_received_motion_and_original_qin_run_row");
            scope.ReceiveRemoteEquipment(MobileWorldCodec.EncodeEquipmentReload(new(remote,[])));adapter.Reconcile();actor._Process(.01);
            Check(!Nodes(actor).Any(n=>n.Name.ToString()=="ServerEquippedWeapon")&&hand.GetParent() is null&&actor.SourceMeshCount==4,"actual_empty417_detaches_old_weapon_without_replacing_actor");
            var oldCreation=scope.Registry.FindController(remote)!.CreationIdentity;
            adapter.Receive(MobileWorldCodec.EncodeRemoveObject(remote));
            Check(adapter.ActorCount==0&&actor.GetParent() is null&&actor.IsQueuedForDeletion(),"actual83_detaches_current_remote_actor");
            adapter.Receive(create);var replacement=await WaitActor();replacement.SetProcess(false);
            Check(!ReferenceEquals(replacement,actor)&&!ReferenceEquals(oldCreation,scope.Registry.FindController(remote)!.CreationIdentity)&&replacement.EquippedAppearanceIdentity=="unarmed","new82_has_new_actor_creation_and_no_old_hand_model");
            current=false;adapter.Reconcile();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            Check(adapter.ActorCount==0&&!scope.Registry.Active&&!GodotObject.IsInstanceValid(replacement),"binding_retirement_frees_current_remote_actor_and_scope");
            SourceModelLoader.Clear();GD.Print("FEMALE_REMOTE_EQUIPMENT_PASS "+JsonSerializer.Serialize(new{checks=checks.Count,names=checks,gui="not_run"}));GetTree().Quit(0);
        }
        catch(Exception e){GD.PushError("FEMALE_REMOTE_EQUIPMENT_FAIL "+e);GetTree().Quit(1);}
    }
}
