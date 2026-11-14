using Godot;
namespace Jianxia2.Client.World;
public partial class ActorView
{
    private bool _deferPreparedOrder, _ownsPreparedResources;
    private string _preparedAnimation="idle";
    internal bool DetachedPreparationPending=>_deferPreparedOrder;
    internal bool OwnsDetachedPreparation=>_ownsPreparedResources;
    internal void BeginDetachedPreparation()
    {
        if(IsInsideTree()||_facing is not null||_deferPreparedOrder)throw new InvalidOperationException("actor_preparation_requires_new_detached_actor");
        _deferPreparedOrder=true;_ownsPreparedResources=true;
    }
    internal void ActivatePreparedSourceOrder()
    {
        if(!_deferPreparedOrder||!IsInsideTree()||IsQueuedForDeletion())throw new InvalidOperationException("actor_preparation_not_attached");
        foreach(var mesh in _sourceMeshes.Values)
        {
            if(!GodotObject.IsInstanceValid(mesh)||!mesh.IsInsideTree()||!IsAncestorOf(mesh))throw new InvalidOperationException("actor_preparation_mesh_changed");
            SourceRenderOrder.Track(mesh,8,0,3000,-GlobalPosition.Z,this);
        }
        _deferPreparedOrder=false;Play(_preparedAnimation);
    }
    internal void ReleaseDetachedPreparationResources()
    {
        if(!_ownsPreparedResources)return;_ownsPreparedResources=false;
        foreach(var mesh in _sourceMeshes.Values)if(GodotObject.IsInstanceValid(mesh)){SourceRenderOrder.Forget(mesh);ClearOverrides(mesh);}
        foreach(var materials in _sourceMaterials.Values)foreach(var material in materials)material.Dispose();
        _sourceMaterials.Clear();_sourceMeshes.Clear();
        if(_ring is not null&&GodotObject.IsInstanceValid(_ring))
        {var mesh=_ring.Mesh;var material=_ring.MaterialOverride;_ring.Mesh=null;_ring.MaterialOverride=null;mesh?.Dispose();material?.Dispose();}
        // SourceModelLoader/ResourceLoader meshes and textures remain borrowed.
    }
}
