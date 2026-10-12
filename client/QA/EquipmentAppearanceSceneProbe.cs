using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using System.Text.Json;
namespace Jianxia2.Client.QA;

// Isolated real-engine probe. Launch this scene explicitly; production never
// grants items or runs the probe. It consumes the two shipped original closures.
public partial class EquipmentAppearanceSceneProbe : Node3D
{
    private readonly List<string> _checks=[];
    private void Check(bool value,string name){if(!value)throw new InvalidDataException(name);_checks.Add(name);}
    private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var d in Nodes(c))yield return d;}
    public override async void _Ready()
    {
        try
        {
            foreach(var (appearance,gender) in new[]{(1011u,"male"),(10212u,"female")})
            {
                var actor=new ActorView();AddChild(actor);
                actor.Initialize(appearance,"",AdventureAvatarAssets.Model(appearance,gender),Colors.White,true);
                AdventureAvatarAssets.VerifyLoaded(actor,appearance,gender);
                int original=actor.SourceMeshCount;
                Check(original>0,gender+"_base_original_meshes");
                Check(actor.ResolveSourceSocket("$youshou") is not null,gender+"_source_right_hand");
                foreach(var weapon in new[]{CombatTestEquipmentAppearance.OriginalSword,CombatTestEquipmentAppearance.OriginalBlade,CombatTestEquipmentAppearance.OriginalStaff,CombatTestEquipmentAppearance.Blade,CombatTestEquipmentAppearance.Staff,CombatTestEquipmentAppearance.OriginalSword})
                {
                    actor.SetCombatTestEquipmentAppearance(weapon);
                    await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                    Check(actor.EquippedAppearanceIdentity==weapon.Identity&&actor.EquippedAppearanceResource==weapon.Resource,gender+"_"+weapon.Resource+"_exact_identity");
                    Check(actor.SourceMeshCount==original+1,gender+"_"+weapon.Resource+"_one_real_weapon_mesh");
                    var attachments=Nodes(actor).Where(n=>n.Name.ToString()=="ServerEquippedWeapon").ToArray();
                    Check(attachments.Length==1&&attachments[0].GetParent()==actor.ResolveSourceSocket("$youshou"),gender+"_"+weapon.Resource+"_single_original_socket");
                    Check(attachments[0] is Node3D root&&root.Transform==Transform3D.Identity,gender+"_"+weapon.Resource+"_identity_root");
                    ulong id=attachments[0].GetInstanceId();
                    actor.SetCombatTestEquipmentAppearance(weapon);
                    Check(Nodes(actor).Single(n=>n.Name.ToString()=="ServerEquippedWeapon").GetInstanceId()==id,gender+"_"+weapon.Resource+"_duplicate_no_reload");
                    Check(actor.EquippedAppearanceAttachmentCount==1,gender+"_"+weapon.Resource+"_single_model");
                }
                actor.SetCombatTestEquipmentAppearance(null);
                await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                Check(actor.SourceMeshCount==original&&!Nodes(actor).Any(n=>n.Name.ToString()=="ServerEquippedWeapon"),gender+"_unequip_restores_base_without_missing_clothing");
                actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.Staff);
                actor.SetCombatTestEquipmentAppearance(null); // unsupported GS equipment uses this same clear path
                Check(actor.SourceMeshCount==original&&actor.EquippedAppearanceResource=="",gender+"_unmapped_cannot_retain_previous_weapon");
                actor.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                Check(!GodotObject.IsInstanceValid(actor),gender+"_actor_retired");
            }
            SourceModelLoader.Clear();
            Check(SourceModelLoader.CachedModelCount==0,"original_model_cache_released");
            GD.Print("EQUIPMENT_APPEARANCE_PASS "+JsonSerializer.Serialize(new{checks=_checks.Count,names=_checks}));GetTree().Quit(0);
        }
        catch(Exception error){GD.PushError("EQUIPMENT_APPEARANCE_FAIL "+error);GetTree().Quit(1);}
    }
}
