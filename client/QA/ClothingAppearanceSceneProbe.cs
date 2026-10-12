using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using System.Text.Json;
namespace Jianxia2.Client.QA;
public partial class ClothingAppearanceSceneProbe : Node
{
    public override async void _Ready()
    {
        var checks=new List<string>();int exit=1;
        void Check(bool pass,string name){if(!pass)throw new InvalidOperationException(name);checks.Add(name);GD.Print("CLOTHING_CHECK "+name);}
        IEnumerable<Node> Nodes(Node n){yield return n;foreach(Node c in n.GetChildren())foreach(var d in Nodes(c))yield return d;}
        async Task Frame()=>await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        try
        {
            var actor=new ActorView();AddChild(actor);actor.Initialize(1,"",TrainingAssets.Model,Colors.White,true);await Frame();
            var original=Nodes(actor).OfType<MeshInstance3D>().Single(m=>m.Name==CombatTestClothingAppearance.BlueWhale.BaseMesh);
            var skeleton=Nodes(actor).OfType<Skeleton3D>().Single();int count=actor.SourceMeshCount;
            Check(original.Visible,"original_base_upper_visible");
            actor.SetCombatTestClothingAppearance(CombatTestClothingAppearance.BlueWhale);await Frame();
            var cloth=Nodes(actor).OfType<MeshInstance3D>().Single(m=>m.Name=="mod_m1_1030_2_mesh");
            Check(actor.EquippedClothingResource=="mod_m1_1030_2","exact_original_armor_resource");
            Check(!original.Visible && cloth.Visible,"one_replacement_upper_visible");
            Check(cloth.Skin!.GetBindCount()==36,"all36_original_skin_binds");
            Check(cloth.GetNode<Skeleton3D>(cloth.Skeleton)==skeleton,"real_actor_skeleton_rebound");
            Check(Nodes(actor).OfType<Skeleton3D>().Count()==1,"no_disconnected_secondary_skeleton");
            Check(actor.SourceMeshCount==count+1,"one_added_original_clothing_mesh");
            ulong identity=cloth.GetInstanceId();actor.SetCombatTestClothingAppearance(CombatTestClothingAppearance.BlueWhale);await Frame();
            Check(Nodes(actor).OfType<MeshInstance3D>().Single(m=>m.Name=="mod_m1_1030_2_mesh").GetInstanceId()==identity,"same_armor_idempotent");
            actor.SetCombatTestClothingAppearance(null);await Frame();
            Check(original.Visible && actor.EquippedClothingResource=="","unequip_restores_only_original_upper");
            Check(actor.SourceMeshCount==count,"unequip_unregisters_clothing_mesh");
            actor.SetCombatTestClothingAppearance(CombatTestClothingAppearance.BlueWhale);await Frame();
            Check(!original.Visible && actor.EquippedClothingBindCount==36,"reequip_original_armor");
            actor.QueueFree();await Frame();Check(!GodotObject.IsInstanceValid(actor),"male_retired_without_attachment");
            var female=new ActorView();AddChild(female);female.Initialize(2,"",AdventureAvatarAssets.FemaleModel,Colors.White,true);await Frame();int femaleCount=female.SourceMeshCount;
            female.SetCombatTestClothingAppearance(CombatTestClothingAppearance.BlueWhale);await Frame();
            Check(female.EquippedClothingResource=="" && female.EquippedClothingDiagnostic=="clothing_requires_original_male_size2","female_original_requirement_explicit");
            Check(female.SourceMeshCount==femaleCount && Nodes(female).OfType<MeshInstance3D>().All(m=>m.Visible),"female_base_body_preserved");
            female.QueueFree();await Frame();SourceModelLoader.Clear();exit=0;
            GD.Print("CLOTHING_PASS "+JsonSerializer.Serialize(new{checks=checks.Count,names=checks,pixels=false,wire=false}));
        }
        catch(Exception e){GD.PushError("CLOTHING_FAIL "+e);}
        finally{GetTree().Quit(exit);}
    }
}
