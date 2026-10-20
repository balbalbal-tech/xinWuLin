using Godot;
namespace Jianxia2.Client.World;

public partial class OriginalTargetSelection
{
    private object? _localIdentity;
    private long _localEntityId;
    private bool HasSelection => Current is not null || _localIdentity is not null;
    // A local immutable owner/creation token, not a fabricated combat/session identity.
    public bool BindLocal(object identity, ActorView target)
    {
        if(identity is null||_disposed||_loadFailed||!Live(this)||!Live(target)||target.Dead||
            !target.NativePresentation||target.SourceMeshCount<1||target.EntityId<=0)return false;
        if(ReferenceEquals(_localIdentity,identity)&&ReferenceEquals(_target,target))return TargetValid();
        double retainedAge=HasSelection?Age:0;Clear("rebind");
        try
        {
            EnsureLoaded();_localIdentity=identity;_localEntityId=target.EntityId;
            _target=target;_targetParent=target.GetParent();Age=retainedAge;long serial=++_serial;
            _exit=()=>{if(serial==_serial&&ReferenceEquals(_localIdentity,identity)&&ReferenceEquals(_target,target))Clear("target_retired");};
            target.TreeExiting+=_exit;TopLevel=true;GlobalTransform=NewTopDownSelectionTransform(target);Visible=true;
            Diagnostic="original_sfx_ty1003_local";UpdateLayers();return true;
        }
        catch(Exception error){_loadFailed=true;Clear("original_selection_assets_failed");GD.PrintErr("ORIGINAL_TARGET_SELECTION_FAILED "+error.GetType().Name+" "+error.Message);return false;}
    }
}
