using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private AdventurePlayerSummary? _roleBagIdentity;
    private SourceRolePreview? _roleBagPreview;

    private void ClearRoleBagPreview()
    {
        if (_roleBagPreview is { } preview && GodotObject.IsInstanceValid(preview))
        { preview.GetParent()?.RemoveChild(preview); preview.QueueFree(); }
        _roleBagPreview = null;
    }
    private void BindRoleBagPreview(SourcePrefabView panel)
    {
        ClearRoleBagPreview();
        if (panel.Object("$RoleModel") is not { } anchor || panel.Component<Button>("$RoleModel") is not { } button) return;
        // The original quaternion is a 3D heading, not a canvas rotation.
        // Retain its parent and authored position. The collider starts 513.8
        // above the anchor. NEW viewport width uses only the central free area;
        // the original 174 x 574 interaction rectangle remains unchanged.
        anchor.Rotation = 0; anchor.Scale = Vector2.One; anchor.Visible = true;
        button.Disabled = true; button.TooltipText = "当前角色原外观资源尚未开放";
        if (_roleBagIdentity is not { } identity || !AdventureAvatarAssets.Supports(identity.AppearanceId, identity.Gender)) return;
        var preview = new SourceRolePreview
        {
            Name = "RoleBagSelectedCharacterPreview", Position = new Vector2(-130, button.Position.Y),
            Size = new Vector2(260, button.Size.Y), ClipContents = true
        };
        anchor.AddChild(preview); _roleBagPreview = preview;
        bool loaded = preview.LoadOriginal(identity.AppearanceId, identity.Gender);
        preview.ZIndex = button.ZIndex; // Same authored UI panel depth, below equipment and stats.
        preview.SetMeta("preview_adapter", "NEW RoleBag viewport; original selected model, not an equipment renderer");
        preview.SetMeta("appearance_id", identity.AppearanceId); preview.SetMeta("gender", identity.Gender);
        button.Disabled = !loaded; button.Name = "RoleBagRotateCharacter";
        button.TooltipText = loaded ? "点击旋转当前角色原外观（装备外观尚未接通）" : "原角色资源加载失败";
        button.MouseFilter = MouseFilterEnum.Stop;
        if (!button.HasMeta("role_bag_rotation_bound"))
        {
            button.SetMeta("role_bag_rotation_bound", true);
            button.Pressed += () => { if (ReferenceEquals(_sourcePanel, panel)) _roleBagPreview?.Rotate(30); };
        }
    }
    private void UpdateRoleBagIdentity(AdventurePlayerSummary identity)
    {
        // Account/character entry owns identity. Ignore late updates from a
        // retired character or generation instead of resurrecting its preview.
        if (_roleBagIdentity is not { } current || current.CharacterId != identity.CharacterId ||
            current.CharacterGeneration != identity.CharacterGeneration || identity.Revision < current.Revision) return;
        bool changed = current.AppearanceId != identity.AppearanceId || current.Gender != identity.Gender;
        _roleBagIdentity = identity;
        if (changed && _sourcePanel is { } panel && _section == "starter-inventory" && _modal.Visible) BindRoleBagPreview(panel);
    }
}
