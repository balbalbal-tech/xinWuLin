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

    // A matching count is not proof of binding: a detached, retiring or
    // wrong-hand part can still contain its model until the deferred free runs.
    // Duplicate snapshots must preserve only live parts on their exact sockets.
    private bool HasCurrentWeaponAttachments(CombatTestWeaponAppearance? exact)
    {
        var sockets=exact?.SourceSockets;
        int count=sockets?.Count??0;
        return Current(_weaponAttachment, count>0?sockets![0]:null) &&
            Current(_weaponSecondAttachment, count>1?sockets![1]:null);

        bool Current(Node3D? attachment,string? sourceSocket)
        {
            if(sourceSocket is null)return attachment is null;
            if(attachment is null || !GodotObject.IsInstanceValid(attachment) ||
                attachment.IsQueuedForDeletion() || attachment.GetChildCount()!=1)return false;
            var socket=ResolveSourceSocket(sourceSocket);
            var model=attachment.GetChild(0);
            return socket is not null && !socket.IsQueuedForDeletion() &&
                attachment.GetParent()==socket && model is Node3D &&
                GodotObject.IsInstanceValid(model) && !model.IsQueuedForDeletion();
        }
    }

    private void ClearWeaponAttachments()
    {
        if(_weaponAttachment is not null){if(GodotObject.IsInstanceValid(_weaponAttachment))RemoveSourceNode(_weaponAttachment);_weaponAttachment=null;}
        if(_weaponSecondAttachment is not null){if(GodotObject.IsInstanceValid(_weaponSecondAttachment))RemoveSourceNode(_weaponSecondAttachment);_weaponSecondAttachment=null;}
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
        if(exact is not null && !CombatTestEquipmentAppearance.SupportsCosmeticBody(exact,SourceEquippedLocomotion.Body(ModelPath)))
            throw new InvalidDataException("combat_test_cosmetic_alias_body_mismatch");
        string identity=exact?.Identity ?? "unarmed";
        if(EquippedAppearanceIdentity==identity && HasCurrentWeaponAttachments(exact))return;
        // Clear both before loading: partial failure cannot preserve an old hand.
        ClearWeaponAttachments();
        SetLocomotionEquipment(CombatTestEquipmentAppearance.LocomotionItem(exact));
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
                if(socket.IsQueuedForDeletion())throw new InvalidDataException("Original weapon socket retiring: "+sourceSocket);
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
