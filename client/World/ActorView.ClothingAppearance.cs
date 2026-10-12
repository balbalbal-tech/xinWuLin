using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.World;

public partial class ActorView
{
    private MeshInstance3D? _equippedUpperBody;
    private MeshInstance3D? _baseUpperBody;
    internal string EquippedClothingResource {get;private set;}="";
    internal string EquippedClothingDiagnostic {get;private set;}="base_clothing";
    internal int EquippedClothingBindCount=>_equippedUpperBody?.Skin?.GetBindCount()??0;

    internal void SetCombatTestClothingAppearance(CombatTestClothingBinding? exact)
    {
        if(!NativePresentation)throw new InvalidOperationException("Clothing requires original actor");
        if(exact is not null && exact!=CombatTestClothingAppearance.BlueWhale)
            throw new InvalidDataException("Unregistered original clothing");
        if(exact is not null && EquippedClothingResource==exact.Resource &&
            _equippedUpperBody is not null && GodotObject.IsInstanceValid(_equippedUpperBody))return;
        RestoreCombatTestUpperBody();
        if(exact is null)return;
        // item_prototype 7595 requires male/size2. No GS Body inference or female substitution.
        if(ModelPath!=TrainingAssets.Model)
        {EquippedClothingDiagnostic="clothing_requires_original_male_size2";return;}
        if(_model is null)throw new InvalidDataException("Clothing avatar missing");
        Node3D? source=null;
        MeshInstance3D? replacement=null;
        try
        {
            var target=FindSkeleton(_model)??throw new InvalidDataException("Clothing target skeleton missing");
            _baseUpperBody=ClothingNodes(_model).OfType<MeshInstance3D>().SingleOrDefault(m=>m.Name==exact.BaseMesh)
                ??throw new InvalidDataException("Exact base upper body missing");
            source=SourceModelLoader.Instantiate(exact.Path)??throw new InvalidDataException(SourceModelLoader.LastError);
            var sourceSkeleton=FindSkeleton(source)??throw new InvalidDataException("Original clothing skeleton missing");
            var mesh=ClothingNodes(source).OfType<MeshInstance3D>().Single();
            var originalSkin=mesh.Skin??throw new InvalidDataException("Original clothing skin missing");
            if(originalSkin.GetBindCount()!=36)throw new InvalidDataException("Original clothing bind count changed");
            var remapped=new Skin();
            for(int index=0;index<originalSkin.GetBindCount();index++)
            {
                string name=originalSkin.GetBindName(index).ToString();
                int sourceBone=originalSkin.GetBindBone(index);
                if(name.Length>0)sourceBone=sourceSkeleton.FindBone(name);
                else if(sourceBone>=0 && sourceBone<sourceSkeleton.GetBoneCount())name=sourceSkeleton.GetBoneName(sourceBone).ToString();
                if(sourceBone<0 || name.Length==0)throw new InvalidDataException("Unresolved original clothing bind");
                int targetBone=target.FindBone(name);
                if(targetBone<0 || !sourceSkeleton.GetBoneRest(sourceBone).IsEqualApprox(target.GetBoneRest(targetBone)))
                    throw new InvalidDataException("Clothing skeleton identity mismatch: "+name);
                // Preserve original inverse bind poses and vertex joint indices; only skeleton indices change.
                remapped.AddBind(targetBone,originalSkin.GetBindPose(index));
            }
            // Imported skin vertices and inverse binds already use the skeleton's space.
            // Folding the source Bip001 ancestor into the mesh applies that pose twice
            // after rebinding, displacing the whole upper body (observed 0.72-0.81 m).
            // Match the target's original body meshes: direct skeleton child, identity local.
            mesh.Owner=null;
            mesh.GetParent().RemoveChild(mesh);replacement=mesh;
            target.AddChild(mesh);mesh.Transform=Transform3D.Identity;mesh.Skin=remapped;mesh.Skeleton=mesh.GetPathTo(target);
            RegisterSourceModel(mesh);_equippedUpperBody=mesh;replacement=null;
            _baseUpperBody.Visible=false;
            EquippedClothingResource=exact.Resource;EquippedClothingDiagnostic="exact_clothing:"+exact.Resource;
        }
        catch
        {
            if(replacement is not null)RemoveSourceNode(replacement);
            RestoreCombatTestUpperBody();throw;
        }
        finally{source?.Free();}
    }
    private void RestoreCombatTestUpperBody()
    {
        if(_equippedUpperBody is not null){RemoveSourceNode(_equippedUpperBody);_equippedUpperBody=null;}
        if(_baseUpperBody is not null && GodotObject.IsInstanceValid(_baseUpperBody))_baseUpperBody.Visible=true;
        _baseUpperBody=null;EquippedClothingResource="";EquippedClothingDiagnostic="base_clothing";
    }
    private static IEnumerable<Node> ClothingNodes(Node node)
    {yield return node;foreach(Node child in node.GetChildren())foreach(var descendant in ClothingNodes(child))yield return descendant;}
}
