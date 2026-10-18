using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.World;

public partial class ActorView
{
    private Node3D? _weaponSecondAttachment;
    internal string EquippedAppearanceIdentity { get; private set; } = "";
    internal string EquippedAppearanceResource { get; private set; } = "";
    internal int EquippedAppearanceAttachmentCount =>
        (_weaponAttachment is not null&&GodotObject.IsInstanceValid(_weaponAttachment)?_weaponAttachment.GetChildCount():0)+
        (_weaponSecondAttachment is not null&&GodotObject.IsInstanceValid(_weaponSecondAttachment)?_weaponSecondAttachment.GetChildCount():0);

    private void ClearWeaponAttachments()
    {
        if(_weaponAttachment is not null){RemoveSourceNode(_weaponAttachment);_weaponAttachment=null;}
        if(_weaponSecondAttachment is not null){RemoveSourceNode(_weaponSecondAttachment);_weaponSecondAttachment=null;}
        _weaponDefinition="__unset";EquippedAppearanceIdentity="";EquippedAppearanceResource="";
    }

    // Current server-owned equipment projection only. Original handType3 sets two
    // independent PartInfo instances to the same model, on the two source sockets.
    internal void SetCombatTestEquipmentAppearance(CombatTestWeaponAppearance? exact)
    {
        if(!NativePresentation)throw new InvalidOperationException("Equipment appearance requires original actor");
        if(exact is not null && !CombatTestEquipmentAppearance.Registered(exact))
            throw new InvalidDataException("Unregistered exact equipment binding");
        // Original male rows for these weapon classes are null. Do not silently
        // place a female-only source model on an admitted male actor/fallback pose.
        if(exact is { RequiresFemaleBody:true } && SourceEquippedLocomotion.Body(ModelPath)!=2)
            throw new InvalidDataException("female_weapon_body_mismatch");
        string identity=exact?.Identity ?? "unarmed";
        if(EquippedAppearanceIdentity==identity && EquippedAppearanceAttachmentCount==(exact?.SourceSockets.Count??0))return;
        // Clear both before loading: partial failure cannot preserve an old hand.
        ClearWeaponAttachments();
        SetLocomotionEquipment(exact?.UnityItem ?? 0u);
        if(exact is null){EquippedAppearanceIdentity=identity;return;}
        if(_model is null)throw new InvalidDataException("Equipment avatar is not loaded");
        // A verified hand0/model0 weapon is equipped, with no hand object.
        // Keep its identity/class distinct from null/unarmed and never load an empty path.
        if(exact.HasNoHandheldModel)
        {
            _weaponDefinition=identity+"|no_hand_model";
            EquippedAppearanceIdentity=identity;EquippedAppearanceResource="";return;
        }
        Node3D? candidate=null;
        try
        {
            foreach(string sourceSocket in exact.SourceSockets)
            {
                var socket=ResolveSourceSocket(sourceSocket)??throw new InvalidDataException("Original weapon socket missing: "+sourceSocket);
                candidate=SourceModelLoader.Instantiate(exact.Path)??throw new InvalidDataException("Exact weapon load failed: "+SourceModelLoader.LastError);
                // A separate Instantiate per part preserves independent mutable
                // nodes. Original prefab child transforms remain unchanged.
                var attachment=new Node3D{Name="ServerEquippedWeapon"};socket.AddChild(attachment);
                if(_weaponAttachment is null)_weaponAttachment=attachment;else _weaponSecondAttachment=attachment;
                attachment.AddChild(candidate);candidate=null;RegisterSourceModel(attachment);
            }
            _weaponDefinition=identity+"|"+exact.Path;
            EquippedAppearanceIdentity=identity;EquippedAppearanceResource=exact.Resource;
        }
        catch
        {
            if(candidate is not null){candidate.GetParent()?.RemoveChild(candidate);candidate.QueueFree();}
            ClearWeaponAttachments();throw;
        }
    }
}
