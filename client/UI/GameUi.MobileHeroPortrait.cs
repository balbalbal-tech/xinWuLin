using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.Networking.MobileBootstrap;

namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private SourcePrefabView? _mobilePortraitHud;
    private Texture2D? _mobilePortraitTexture;

    private void BindMobileHeroPortrait(SourcePrefabView hud)
    {
        ResetMobileHeroPortrait();
        _mobilePortraitHud = hud;
        if (hud.Object("$ptotoBtn") is { } owner)
        { owner.Visible = false; owner.TooltipText = ""; owner.MouseFilter = MouseFilterEnum.Pass; }
        if (hud.Component<Button>("$ptotoBtn") is { } button)
        {
            // Retain no source button hit target, focus or click behavior.
            button.Disabled = true; button.Visible = false;
            button.MouseFilter = MouseFilterEnum.Ignore; button.FocusMode = FocusModeEnum.None; button.TooltipText = "";
        }
        if (hud.Component<SourcePrefabImage>("$ptotoBtn") is { } image)
        { image.Texture = null; image.Visible = false; image.PreserveAspect = true; image.TooltipText = ""; Ui.Fill(image); }
        // Missing cloud/runtime resources are not an excuse to draw bg_0027 or
        // a generated portrait. SourceIcons owns the existing atlas mapping.
        if (!Godot.FileAccess.FileExists("res://assets/ui/source_icons.png")) return;
        try
        {
            if (SourceIcons.Get(MobileHeroPortrait.SupportedIconName) is AtlasTexture texture && texture.Atlas is { } atlas &&
                texture.Region.Size.X > 0 && texture.Region.Size.Y > 0 &&
                texture.Region.Position.X >= 0 && texture.Region.Position.Y >= 0 &&
                texture.Region.End.X <= atlas.GetWidth() && texture.Region.End.Y <= atlas.GetHeight())
                _mobilePortraitTexture = texture;
        }
        catch (Exception error)
        {
            // Loading is attempted once per HUD instance. Failure leaves the
            // portrait hidden, without changing admission or other HUD values.
            GD.PushWarning($"mobile_hero_portrait_texture_unavailable: {error.GetType().Name}");
        }
    }

    private void ObserveMobileHeroPortrait(MobileBootstrapSnapshot snapshot)
    {
        var hero = snapshot.Hero;
        var map = snapshot.Map;
        bool current = Page == "adventure" && snapshot.Entered && hero is not null && map is not null &&
            ReferenceEquals(map, _mobileHudMap) && ReferenceEquals(_mobilePortraitHud, _adventureHud) &&
            hero.Guid == map.HeroGuid && hero.InstanceGuid == map.InstanceGuid && snapshot.ContainsCreation(hero.Guid, hero);
        // ProjectHero admits CreateConfigId1011 before producing this finite
        // male1011 view. These properties are display policy, not raw wire data.
        var view = MobileHeroPortrait.Observe(current, hero?.AppearanceId, hero?.Gender,
            hero is null ? null : snapshot.CurrentName(hero.Guid), _mobilePortraitTexture is not null);
        ApplyMobileHeroPortrait(view);
    }

    private void ApplyMobileHeroPortrait(MobileHeroPortrait? view)
    {
        if (_mobilePortraitHud is not { } hud || !GodotObject.IsInstanceValid(hud)) return;
        if (hud.Object("$ptotoBtn") is { } owner)
        { owner.Visible = view is not null; owner.TooltipText = view?.Tooltip ?? ""; }
        if (hud.Component<SourcePrefabImage>("$ptotoBtn") is { } image)
        { image.Texture = view is null ? null : _mobilePortraitTexture; image.Visible = view is not null; image.QueueRedraw(); }
    }

    private void ResetMobileHeroPortrait()
    {
        ApplyMobileHeroPortrait(null);
        _mobilePortraitHud = null; _mobilePortraitTexture = null;
    }
}
