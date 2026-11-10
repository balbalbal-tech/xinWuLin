using Godot;
namespace Jianxia2.Client.UI;

public partial class SourcePrefabView
{
    // Factory-local ownership only. Successful views retain the existing
    // lifetime policy; later CloneSubtree/layout operations are not a factory.
    private List<Node>? _constructionNodes;
    private List<Resource>? _constructionResources;
    private T ConstructionNode<T>(T node) where T:Node
    { _constructionNodes?.Add(node); return node; }
    private T ConstructionResource<T>(T resource) where T:Resource
    { _constructionResources?.Add(resource); return resource; }

    private static SourcePrefabView CreateCore(Node parent,string form,string? json,bool exclusiveTextureLifetime)
    {
        var view=new SourcePrefabView{Name="Unity"+form,_exclusiveTextureLifetime=exclusiveTextureLifetime,
            _constructionNodes=[],_constructionResources=[]};
        try
        {
            parent.AddChild(view);Ui.Fill(view);view.Load(form,json);
            view._constructionNodes=null;view._constructionResources=null;
            return view;
        }
        catch(Exception loadFailure)
        {
            try{view.AbortConstruction();}
            catch(Exception cleanupFailure)
            {
                loadFailure.Data["SourcePrefabConstructionCleanupFailure"]=cleanupFailure;
                GD.PushError("source_prefab_construction_cleanup_failed: "+cleanupFailure);
            }
            throw; // Preserve the original failure: this is ownership cleanup, not recovery/admission.
        }
    }
    private void AbortConstruction()
    {
        var nodes=_constructionNodes!;var resources=_constructionResources!;
        // Drop only texture references held by this failed construction. Never
        // dispose SourceFonts' shared cache or touch an existing sibling view.
        foreach(var node in nodes)
            if(GodotObject.IsInstanceValid(node)&&node is SourcePrefabImage image)image.Texture=null;
        foreach(var resource in resources)
            if(GodotObject.IsInstanceValid(resource)&&resource is AtlasTexture atlas)atlas.Atlas=null;
        // The loader creates layout nodes before attaching them. Free detached
        // roots as well as the attached view tree; children of a freed root are
        // invalidated by Godot and are not freed a second time.
        foreach(var node in nodes)
            if(GodotObject.IsInstanceValid(node)&&node.GetParent() is null)node.Free();
        if(GetParent() is{} parent)parent.RemoveChild(this);
        Free();
        _document?.Dispose();_document=null;
        foreach(var resource in resources)
        {
            if(!GodotObject.IsInstanceValid(resource))continue;
            if(resource is AtlasTexture atlas)atlas.Atlas=null;
            resource.Dispose();
        }
        _constructionNodes=null;_constructionResources=null;
    }
}
