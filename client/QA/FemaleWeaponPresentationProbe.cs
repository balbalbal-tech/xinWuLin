using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using System.Text.Json;

namespace Jianxia2.Client.QA;

// Exact original Body2 nodes and curves only; does not issue/equip inventory or enable a capability.
public partial class FemaleWeaponPresentationProbe : Node3D
{
    private readonly List<string> _checks=[];
    private void Check(bool value,string name){if(!value)throw new InvalidDataException(name);_checks.Add(name);}
    private static IEnumerable<Node> Nodes(Node node){yield return node;foreach(Node child in node.GetChildren())foreach(Node item in Nodes(child))yield return item;}
    private static Node3D[] Hands(ActorView actor)=>Nodes(actor).OfType<Node3D>().Where(n=>n.Name.ToString()=="ServerEquippedWeapon").ToArray();
    public override async void _Ready()
    {
        try
        {
            var actor=new ActorView();AddChild(actor);
            actor.Initialize(42,"",MobileBootstrapPresentation.FemaleHeroModelPath,Colors.White,true);
            actor.SetProcess(false);actor.ConfigureDirectSourceLocomotion();
            int baseMeshes=actor.SourceMeshCount;
            Check(baseMeshes==4&&SourceEquippedLocomotion.Body(actor.ModelPath)==2,"original_female10212_body2_four_meshes");
            var player=Nodes(actor).OfType<AnimationPlayer>().Single();
            Node3D[] previous=[];
            foreach(var weapon in new[]{CombatTestEquipmentAppearance.JadeMelodyQin,CombatTestEquipmentAppearance.ShortFlute,CombatTestEquipmentAppearance.WhiteFeather})
            {
                string label=weapon.UnityItem.ToString();
                bool qin=weapon.UnityItem==1012,flute=weapon.UnityItem==1014;
                int third=qin?11:flute?13:14;
                string[] clips=qin?["qin_stand2_w1","qin_walk_w1","qin_walk_w1"]:flute?["d_stand2_w1","d_walk_w1","b_walk_w1"]:["b_stand2_w1","d_move_w1","d_walk_w1"];
                double[] durations=qin?[1.2666668,.6333334,.6333334]:flute?[2.6000001,.6333334,.6333334]:[2.6000001,.9333334,.6333334];
                var selection=OrdinaryPlayerEquipmentAppearance.Select(new ItemInSlot[]{new(){Slot=10,Item=new(){TypeId=weapon.UnityItem,Count=1}}});
                Check(selection.Weapon==weapon&&selection.UnmappedItems==0&&weapon.RequiresFemaleBody&&
                    SourceEquippedLocomotion.ThirdClass(weapon.UnityItem)==third,label+"_exact_slot10_identity_and_body2_class");
                Check(string.IsNullOrEmpty(SourceEquippedLocomotion.Select(1,third,false).SourceClip),label+"_original_male_null_row_not_guessed");
                actor.UpdateState(actor.Position,false,false,true);
                var position=actor.Position;var desired=actor.DesiredPosition;
                actor.SetCombatTestEquipmentAppearance(selection.Weapon);
                var hands=Hands(actor);
                Check(hands.Length==1&&actor.EquippedAppearanceIdentity==weapon.Identity&&actor.SourceMeshCount==baseMeshes+1,label+"_one_original_weapon_instance");
                Check(hands[0].GetParent()==actor.ResolveSourceSocket(qin?"$zuoshou":"$youshou")&&hands[0].Transform==Transform3D.Identity,label+"_exact_original_hand_socket_and_root");
                Check(previous.All(n=>n.GetParent() is null&&n.IsQueuedForDeletion()),label+"_previous_weapon_detached");
                Check(actor.Position==position&&actor.DesiredPosition==desired,label+"_equipment_does_not_move_actor");
                void Clip(int ordinal,int state)
                {
                    actor._Process(.01);
                    int index=20000+third*100+state;
                    Check(player.CurrentAnimation=="source_equipped/"+clips[ordinal]&&actor.SourceLocomotionDiagnostic==$"source_basic_action:{index}:{clips[ordinal]}",label+"_exact_action_row_"+index);
                    var clip=player.GetAnimation(player.CurrentAnimation);
                    Check(clip.GetTrackCount()==(qin?129:123)&&Math.Abs(clip.Length-durations[ordinal])<1e-6&&clip.LoopMode==Animation.LoopModeEnum.Linear,label+"_literal_tracks_tail_loop_"+state);
                    Check(Enumerable.Range(0,clip.GetTrackCount()).All(i=>player.GetNode(player.RootNode).HasNode(clip.TrackGetPath(i).GetConcatenatedNames())),label+"_all_tracks_bind_current_actor_"+state);
                }
                Clip(0,0);
                actor.SetSourcePlayerWalkMode(true);actor.UpdateState(actor.Position+new Vector3(.8f,0,0),true,false);Clip(1,2);
                actor.SetSourcePlayerWalkMode(false);Clip(2,3);
                player.Play(player.CurrentAnimation,0);player.Advance(player.CurrentAnimationLength*3+.1);
                Check(player.IsPlaying()&&player.CurrentAnimationPosition<player.CurrentAnimationLength,label+"_original_run_loops");
                ulong id=hands[0].GetInstanceId();double phase=player.CurrentAnimationPosition;
                actor.SetCombatTestEquipmentAppearance(weapon);actor._Process(.01);
                Check(Hands(actor).Single().GetInstanceId()==id&&Math.Abs(player.CurrentAnimationPosition-phase)<1e-7,label+"_repeat_projection_keeps_instance_and_phase");
                previous=hands;
            }
            actor.UpdateState(actor.Position,false,false,true);actor.SetCombatTestEquipmentAppearance(null);actor._Process(.01);
            Check(Hands(actor).Length==0&&actor.SourceMeshCount==baseMeshes&&actor.EquippedAppearanceIdentity=="unarmed"&&player.CurrentAnimation=="locomotion_idle","unequip_returns_original_body2_empty_hands_and_stand");
            actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.JadeMelodyQin);
            actor.PlayTrainingClip("locomotion_idle","female_weapon_probe");
            actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.ShortFlute);actor._Process(.01);
            Check(actor.TrainingPlaybackOwner=="female_weapon_probe","equipment_does_not_replace_active_animation_lease");
            actor.EndTrainingPlayback("female_weapon_probe");
            var retiring=Hands(actor).Single();actor.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            Check(!GodotObject.IsInstanceValid(actor)&&!GodotObject.IsInstanceValid(retiring),"actor_retirement_frees_attached_weapon");
            SourceModelLoader.Clear();GD.Print("FEMALE_WEAPON_PRESENTATION_PASS "+JsonSerializer.Serialize(new{checks=_checks.Count,names=_checks,inventoryClaim="not_enabled",visualAcceptance="not_run"}));GetTree().Quit(0);
        }
        catch(Exception error){GD.PushError("FEMALE_WEAPON_PRESENTATION_FAIL "+error);GetTree().Quit(1);}
    }
}
