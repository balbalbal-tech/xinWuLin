using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.World;

public partial class ActorView
{
    internal string EquippedAppearanceIdentity { get; private set; } = "";
    internal string EquippedAppearanceResource { get; private set; } = "";
    internal int EquippedAppearanceAttachmentCount => _weaponAttachment is null ? 0 : _weaponAttachment.GetChildCount();

    // Called only for the locally admitted, server-owned equipment projection.
    // Keep this separate from legacy SetNativeEquippedWeapon's demo-only gate.
    // Unsupported items are passed as null, so the previous weapon cannot linger.
    internal void SetCombatTestEquipmentAppearance(CombatTestWeaponAppearance? exact)
    {
        if(!NativePresentation)throw new InvalidOperationException("Equipment appearance requires original actor");
        if(exact is not null && !CombatTestEquipmentAppearance.Registered(exact))
            throw new InvalidDataException("Unregistered exact equipment binding");
        string identity=exact?.Identity ?? "unarmed";
        if(EquippedAppearanceIdentity==identity && (exact is null || _weaponAttachment is not null && GodotObject.IsInstanceValid(_weaponAttachment)))return;
        // Removing first is deliberate: a failed new load must never leave an
        // old weapon looking like the newly authoritative equipment.
        if(_weaponAttachment is not null){RemoveSourceNode(_weaponAttachment);_weaponAttachment=null;}
        _weaponDefinition="__unset";EquippedAppearanceIdentity="";EquippedAppearanceResource="";
        SetLocomotionEquipment(exact?.UnityItem ?? 0u);
        if(exact is null){EquippedAppearanceIdentity=identity;return;}
        if(_model is null)throw new InvalidDataException("Equipment avatar is not loaded");
        var socket=ResolveSourceSocket(exact.SourceSocket) ?? throw new InvalidDataException("Original weapon socket missing: "+exact.SourceSocket);
        Node3D? candidate=null;
        try
        {
            candidate=SourceModelLoader.Instantiate(exact.Path) ?? throw new InvalidDataException("Exact weapon load failed: "+SourceModelLoader.LastError);
            // convert_characters preserves original child transforms and resets
            // the prefab root exactly as FashionComponet.PartInfo.LoadAsset does.
            var attachment=new Node3D{Name="ServerEquippedWeapon"};socket.AddChild(attachment);
            _weaponAttachment=attachment;attachment.AddChild(candidate);candidate=null;
            RegisterSourceModel(attachment);
            _weaponDefinition=identity+"|"+exact.Path;
            EquippedAppearanceIdentity=identity;EquippedAppearanceResource=exact.Resource;
        }
        catch
        {
            if(candidate is not null){candidate.GetParent()?.RemoveChild(candidate);candidate.QueueFree();}
            if(_weaponAttachment is not null){RemoveSourceNode(_weaponAttachment);_weaponAttachment=null;}
            throw;
        }
    }
}
