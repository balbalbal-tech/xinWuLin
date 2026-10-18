using Godot;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.QA;

// Original actor/node closure only. Does not load the full map25 or authorize equipment/combat.
public partial class FemaleMap25ActorProbe : Node3D
{
    private readonly List<string> _checks=[];
    private void Check(bool value,string label){if(!value)throw new InvalidDataException(label);_checks.Add(label);}
    private static IEnumerable<Node> Nodes(Node node){yield return node;foreach(Node child in node.GetChildren())foreach(Node value in Nodes(child))yield return value;}
    public override async void _Ready()
    {
        try
        {
            string project=ProjectSettings.GlobalizePath("res://");
            var closure=MobileBootstrapAssets.VerifyActor(project,true,CancellationToken.None,femaleHero:true);
            Check(closure.Count==1&&closure[0].Files.Count==6&&closure[0].Path==MobileBootstrapPresentation.FemaleHeroModelPath,"exact_original_female_model_six_file_closure");
            var actor=new ActorView();AddChild(actor);actor.Initialize(42,"",closure[0].Path,Colors.White,true);actor.SetProcess(false);
            MobileBootstrapAssets.VerifyLoaded(actor,closure);
            Check(actor.NativePresentation&&actor.SourceMeshCount==4&&SourceEquippedLocomotion.Body(actor.ModelPath)==2,"actual_body2_four_source_meshes_loaded");
            // Imported original joints may be Skeleton3D bones rather than child Nodes.
            // Use the same exact source socket resolver as production equipment/props.
            var right=actor.ResolveSourceSocket("$youshou");var left=actor.ResolveSourceSocket("$zuoshou");
            Check(right is not null&&left is not null&&right!=left&&actor.IsAncestorOf(right)&&actor.IsAncestorOf(left)&&
                right.Name.ToString()=="$youshou"&&left.Name.ToString()=="$zuoshou"&&
                ReferenceEquals(right,actor.ResolveSourceSocket("$youshou"))&&ReferenceEquals(left,actor.ResolveSourceSocket("$zuoshou")),
                "original_two_independent_hand_anchors");
            actor.ConfigureDirectSourceLocomotion();actor.UpdateState(Vector3.Zero,false,false,true);actor._Process(.01);
            var player=Nodes(actor).OfType<AnimationPlayer>().Single();
            Check(player.CurrentAnimation=="locomotion_idle"&&actor.SourceLocomotionDiagnostic=="source_basic_action:20000:k_stand2_w1","body2_original_stand_row_and_embedded_clip");
            Check(player.GetAnimation(player.CurrentAnimation).LoopMode==Animation.LoopModeEnum.Linear,"original_stand_loop");
            actor.SetSourcePlayerWalkMode(true);actor.UpdateState(new Vector3(.5f,0,0),true,false);actor._Process(.01);
            Check(player.CurrentAnimation=="source_equipped/z_move_w1"&&actor.SourceLocomotionDiagnostic=="source_basic_action:20002:z_move_w1","body2_original_walk2_row");
            var walk=player.GetAnimation(player.CurrentAnimation);
            Check(walk.GetTrackCount()==123&&Math.Abs(walk.Length-.9333334)<1e-6&&walk.LoopMode==Animation.LoopModeEnum.Linear,"original_123_walk_tracks_actual_tail_and_loop");
            Check(Enumerable.Range(0,walk.GetTrackCount()).All(i=>player.GetNode(player.RootNode).HasNode(walk.TrackGetPath(i).GetConcatenatedNames())),"all123_original_walk_targets_bind_current_actor");
            string alias=EquippedLocomotionClips.Ensure(player,"z_move_w1");Check(player.GetAnimation(alias)==walk,"duplicate_walk_selection_reuses_same_animation");
            actor.SetSourcePlayerWalkMode(false);actor._Process(.01);
            Check(player.CurrentAnimation=="locomotion_run"&&actor.SourceLocomotionDiagnostic=="source_basic_action:20003:k_walk_w1","body2_original_run_row_and_embedded_clip");
            Check(Math.Abs(player.GetAnimation(player.CurrentAnimation).Length-.6333334)<1e-6&&player.GetAnimation(player.CurrentAnimation).LoopMode==Animation.LoopModeEnum.Linear,"original_run_length_and_loop");
            Check(actor.EquippedAppearanceAttachmentCount==0&&!Nodes(actor).Any(n=>n.Name.ToString()=="ServerEquippedWeapon"),"first_stage_has_no_weapon_attachment");
            actor.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);Check(!GodotObject.IsInstanceValid(actor),"actor_retirement_frees_original_nodes");
            SourceModelLoader.Clear();GD.Print("FEMALE_MAP25_ACTOR_PASS "+JsonSerializer.Serialize(new{checks=_checks.Count,names=_checks,fullMapAndGui="not_run"}));GetTree().Quit(0);
        }
        catch(Exception error){GD.PushError("FEMALE_MAP25_ACTOR_FAIL "+error);GetTree().Quit(1);}
    }
}
