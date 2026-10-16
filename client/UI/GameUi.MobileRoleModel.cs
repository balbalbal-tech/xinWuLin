using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private object? _mobileRoleModelIdentity;
    private float _mobileRoleModelHeading = 180;
    private Label? _mobileRoleModelStatus;

    private void ResetMobileRoleModel()
    {
        ClearRoleBagPreview(); _mobileRoleModelIdentity = null;
        _mobileRoleModelHeading = 180; _mobileRoleModelStatus = null;
    }

    private void BindMobileRoleModel(SourcePrefabView panel, MobileEquipmentState state, long epoch)
    {
        ClearRoleBagPreview(); _mobileRoleModelStatus = null;
        if (panel.Object("$RoleModel") is not { } anchor || panel.Component<Button>("$RoleModel") is not { } button)
            throw new InvalidDataException("mobile_role_model_source_anchor_missing");
        // Same retained RoleBag anchor/collider and existing SourceRolePreview
        // camera framing. The source 3D quaternion is not a canvas rotation.
        anchor.Rotation = 0; anchor.Scale = Vector2.One; anchor.Visible = true;
        button.Disabled = true; button.FocusMode = FocusModeEnum.None;
        button.TooltipText = "等待当前角色和装备外观";
        var bounds = new Vector2(260, button.Size.Y);
        var status = new Label { Name = "MobileRoleModelStatus", Position = new(-130, button.Position.Y),
            Size = bounds, Text = "角色预览未同步", HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center, AutowrapMode = TextServer.AutowrapMode.WordSmart,
            MouseFilter = MouseFilterEnum.Ignore, ZIndex = button.ZIndex, ZAsRelative = false };
        if (panel.Component<Label>("$FittingLabel") is { } originalLabel)
            status.AddThemeFontOverride("font", originalLabel.GetThemeFont("font"));
        status.AddThemeFontSizeOverride("font_size", 22);
        anchor.AddChild(status); _mobileRoleModelStatus = status;
        if (_mobileGrowthHero is not { } hero || !state.Active || state.Hero != hero.Guid) return;
        if (!ReferenceEquals(_mobileRoleModelIdentity, state.Identity)) _mobileRoleModelHeading = 180;
        _mobileRoleModelIdentity = state.Identity;
        var preview = new SourceRolePreview { Name = "MobileRoleEquipmentPreview", Position = status.Position,
            Size = bounds, ClipContents = true };
        anchor.AddChild(preview); _roleBagPreview = preview;
        bool loaded = preview.LoadOriginal(hero.AppearanceId, hero.Gender);
        preview.ZIndex = button.ZIndex;
        preview.SetMeta("preview_adapter", "NEW mobile RoleBag viewport; actual82/417 equipment appearance");
        if (loaded) preview.Rotate(_mobileRoleModelHeading - preview.Heading);
        RefreshMobileRoleModel();
        button.Name = "MobileRoleModelRotate";
        button.MouseFilter = MouseFilterEnum.Stop;
        button.Pressed += () =>
        {
            if (!MobileEquipmentOpen || !ReferenceEquals(_mobileEquipmentPanel, panel) ||
                epoch != _mobileEquipmentEpoch || !ReferenceEquals(_mobileEquipment, state) || !state.Active ||
                !ReferenceEquals(_mobileGrowthHero, hero) || !ReferenceEquals(_roleBagPreview, preview) ||
                !GodotObject.IsInstanceValid(preview) || !preview.IsPreviewReady) return;
            preview.Rotate(30); _mobileRoleModelHeading = preview.Heading;
        };
    }

    private void RefreshMobileRoleModel()
    {
        if (!MobileEquipmentOpen || _mobileEquipmentPanel is not { } panel) return;
        bool ready = _mobileEquipment is { Active: true } state && _mobileGrowthHero is { } hero &&
            state.Hero == hero.Guid && ReferenceEquals(_mobileRoleModelIdentity, state.Identity) &&
            _roleBagPreview is { } preview && GodotObject.IsInstanceValid(preview) && !preview.IsQueuedForDeletion() &&
            preview.ApplyMobileEquipmentAppearance(state, hero);
        string diagnostic = _roleBagPreview?.MobileEquipmentPreviewDiagnostic ?? "mobile_preview_owner_not_ready";
        if (_mobileRoleModelStatus is { } status && GodotObject.IsInstanceValid(status))
        { status.Visible = !ready; status.Text = "预览不可用\n" + diagnostic; }
        if (panel.Component<Button>("$RoleModel") is { } button)
        {
            button.Disabled = !ready;
            button.TooltipText = ready
                ? "当前服务器已确认装备外观；点击旋转角色（NEW每次30度）"
                : "角色或装备资源尚不可用：" + diagnostic;
        }
        if (!ready && _roleBagPreview is { } old && GodotObject.IsInstanceValid(old))
        { old.Visible = false; }
    }
}
