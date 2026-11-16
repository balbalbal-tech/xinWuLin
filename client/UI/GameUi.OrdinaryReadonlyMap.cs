using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    // NEW display only: the existing ordinary Quanzhou adapter proves this one mapping.
    // Never derive scene IDs by subtracting 10000; do not borrow Configured authority.
    private sealed record OrdinaryReadonlyMapFrame(uint Actor, int Generation, string Session,
        int GsMap, int ClientMap, long Revision, double X, double Z);
    private OrdinaryReadonlyMapFrame? _ordinaryReadonlyMapFrame;
    private Button? _ordinaryReadonlyMapButton;
    private Control? _ordinaryReadonlyMapPanel, _ordinaryReadonlyMapCanvas;
    private ScrollContainer? _ordinaryReadonlyMapScroll;
    private TextureRect? _ordinaryReadonlyMapTexture;
    private Label? _ordinaryReadonlyMapMarker;
    private AtlasTexture? _ordinaryReadonlyMapRegion;
    private Texture2D? _ordinaryReadonlyMapAtlas;
    private OrdinaryReadonlyMapInputGuard? _ordinaryReadonlyMapInput;
    private long _ordinaryReadonlyMapEpoch, _ordinaryReadonlyMapNavigation;
    private float _ordinaryReadonlyMapZoom = 1;
    private static bool ReadonlyMapLive(GodotObject? value) => value is not null && GodotObject.IsInstanceValid(value) &&
        (value is not Node node || !node.IsQueuedForDeletion());
    private static bool SameReadonlyMapOwner(OrdinaryReadonlyMapFrame a, OrdinaryReadonlyMapFrame b) =>
        a.Actor == b.Actor && a.Generation == b.Generation && a.Session == b.Session && a.GsMap == b.GsMap && a.ClientMap == b.ClientMap;
    private void BindOrdinaryReadonlyMap(Control regions)
    {
        var hud = _adventureHud;
        if (hud is null) return;
        Button? button = null;
        button = hud.Bind("$WorldMapBtn", () =>
        {
            if (ReferenceEquals(hud, _adventureHud) && ReferenceEquals(button, _ordinaryReadonlyMapButton) &&
                ReadonlyMapLive(button) && button!.IsVisibleInTree() && !button.Disabled) OpenOrdinaryReadonlyMap();
        }, "OrdinaryReadonlyQuanzhouMap");
        _ordinaryReadonlyMapButton = button;
        if (button is null) return;
        button.Disabled = true;
        // MainHud hides unarranged source widgets. Explicitly expose this existing button.
        if (hud.Object("$WorldMapBtn") is not { } item) return;
        item.Reparent(regions, false); item.Visible = true; item.Scale = Vector2.One; item.Rotation = 0;
        Ui.Anchor(item, LayoutPreset.TopRight, new Vector2(-390, 112), new Vector2(112, 44));
        foreach (var graphic in SourcePrefabView.Descendants(item).OfType<SourcePrefabImage>()) graphic.Visible = false;
        button.Visible = true; Ui.Fill(button);
        var caption = Ui.Label("泉州全图\n只读", 16, Ui.Gold); caption.MouseFilter = MouseFilterEnum.Ignore;
        item.AddChild(caption); Ui.Fill(caption);
        button.TooltipText = "NEW 泉州全图（只读）：浏览、缩放、定位自己；不移动或传送";
    }
    private bool CanOpenOrdinaryReadonlyMap() => Page == "adventure" && _ordinaryReadonlyMapFrame is { } frame &&
        frame.Actor == _hudActor && frame.Generation == _hudGeneration && frame.GsMap == 100 && frame.ClientMap == 10025 &&
        frame.Session.Length > 0 && ReadonlyMapLive(_ordinaryReadonlyMapButton) && ReadonlyMapLive(_hudMinimapRegion) &&
        ReadonlyMapLive(_hudMinimapRegion!.Atlas) && _hudMinimapRegion.Atlas.GetWidth() > 0 && _hudMinimapRegion.Atlas.GetHeight() > 0;
    private void ObserveOrdinaryReadonlyMap(BusinessActorState actor, AdventureMovementState movement, long render)
    {
        bool valid = Page == "adventure" && actor.CharacterId == _hudActor && actor.Generation == _hudGeneration &&
            movement.CharacterId == actor.CharacterId && movement.CharacterGeneration == actor.Generation &&
            movement.Session.Length > 0 && movement.GsMap == 100 && movement.ClientMap == 10025 && movement.Position.IsFinite;
        var (u, v) = OrdinaryMinimapRatios(movement.Position.X, movement.Position.Z);
        valid &= u is >= 0 and <= 1 && v is >= 0 and <= 1;
        if (!valid)
        {
            _ordinaryReadonlyMapFrame = null;
            RetireOrdinaryReadonlyMap();
            if (render == _hudLocationRenderEpoch && ReadonlyMapLive(_ordinaryReadonlyMapButton)) _ordinaryReadonlyMapButton!.Disabled = true;
            return;
        }
        var next = new OrdinaryReadonlyMapFrame(actor.CharacterId, actor.Generation, movement.Session,
            movement.GsMap, movement.ClientMap, movement.PositionRevision, movement.Position.X, movement.Position.Z);
        if (_ordinaryReadonlyMapFrame is { } old && SameReadonlyMapOwner(old, next))
        {
            // Out-of-order or contradictory equal-revision observations cannot move the marker back.
            if (next.Revision < old.Revision || next.Revision == old.Revision && (next.X != old.X || next.Z != old.Z)) return;
        }
        else
        {
            _ordinaryReadonlyMapFrame = null;
            RetireOrdinaryReadonlyMap();
            if (render != _hudLocationRenderEpoch) return;
        }
        _ordinaryReadonlyMapFrame = next;
        if (ReadonlyMapLive(_ordinaryReadonlyMapButton)) _ordinaryReadonlyMapButton!.Disabled = !CanOpenOrdinaryReadonlyMap();
        if (render != _hudLocationRenderEpoch || !ReferenceEquals(next, _ordinaryReadonlyMapFrame)) return;
        if (_ordinaryReadonlyMapPanel is { } panel)
        {
            if (!CurrentOrdinaryReadonlyMap(panel, _ordinaryReadonlyMapEpoch)) RetireOrdinaryReadonlyMap();
            else RefreshOrdinaryReadonlyMap(panel, _ordinaryReadonlyMapEpoch);
        }
    }
    private bool CurrentOrdinaryReadonlyMap(Control panel, long epoch) => epoch == _ordinaryReadonlyMapEpoch &&
        ReferenceEquals(panel, _ordinaryReadonlyMapPanel) && ReadonlyMapLive(panel) && ModalOpen &&
        CombatTestNavigationRevision == _ordinaryReadonlyMapNavigation && CanOpenOrdinaryReadonlyMap() &&
        ReferenceEquals(_ordinaryReadonlyMapRegion, _hudMinimapRegion) &&
        ReferenceEquals(_ordinaryReadonlyMapAtlas, _hudMinimapRegion!.Atlas);
    private void OpenOrdinaryReadonlyMap()
    {
        if (!CanOpenOrdinaryReadonlyMap() || ModalOpen || _modal.GetChildCount() != 0) return;
        var frame = _ordinaryReadonlyMapFrame!; var region = _hudMinimapRegion!; var atlas = region.Atlas;
        var panel = new Control { Name = "OrdinaryReadonlyQuanzhouMapPanel", MouseFilter = MouseFilterEnum.Stop };
        long epoch = ++_ordinaryReadonlyMapEpoch;
        _ordinaryReadonlyMapPanel = panel; _ordinaryReadonlyMapRegion = region; _ordinaryReadonlyMapAtlas = atlas;
        _ordinaryReadonlyMapZoom = 1;
        _ordinaryReadonlyMapNavigation = ++CombatTestNavigationRevision;
        _modal.Visible = true;
        bool Current() => CurrentOrdinaryReadonlyMap(panel, epoch) && _ordinaryReadonlyMapFrame is { } now && SameReadonlyMapOwner(frame, now);
        if (!Current()) { RetireOrdinaryReadonlyMapIfOwned(panel, epoch); return; }
        _modal.AddChild(panel); Ui.Fill(panel);
        if (!Current()) return;
        panel.TreeExiting += () => RetireOrdinaryReadonlyMapIfOwned(panel, epoch);
        var guard = new OrdinaryReadonlyMapInputGuard { IsCurrent = Current, CloseOwnPanel = () => CloseOrdinaryReadonlyMap(panel, epoch), TextEditing = () => Current() && ReadonlyMapLive(_readonlyEntitySearch) && ReferenceEquals(GetViewport().GuiGetFocusOwner(), _readonlyEntitySearch) };
        _ordinaryReadonlyMapInput = guard; panel.AddChild(guard);
        var veil = new ColorRect { Color = new Color(0.015f, 0.025f, 0.027f, .94f), MouseFilter = MouseFilterEnum.Stop };
        panel.AddChild(veil); Ui.Fill(veil);
        var body = Ui.Panel(panel, Vector2.Zero, new Vector2(1060, 720));
        Ui.Anchor(body, LayoutPreset.Center, new Vector2(-530, -360), new Vector2(1060, 720));
        var column = Ui.Column(body, 8); var row = Ui.Row(column);
        row.AddChild(Ui.Label("NEW 泉州地图 · 只读", 24, Ui.Gold)); Ui.Spacer(row);
        var close = Ui.Button("关闭 Esc", () => CloseOrdinaryReadonlyMap(panel, epoch), new Vector2(112, 40)); row.AddChild(close);
        column.AddChild(Ui.Wrap("仅浏览当前泉州地图与自己位置，不移动、传送或保存。", 16, Ui.Muted));
        var controls = Ui.Row(column);
        void Zoom(float delta)
        {
            if (!Current()) return;
            ++_readonlyEntityLocateGeneration;
            _ordinaryReadonlyMapZoom = Math.Clamp(_ordinaryReadonlyMapZoom + delta, .5f, 2f);
            RefreshOrdinaryReadonlyMap(panel, epoch);
        }
        controls.AddChild(Ui.Button("缩小", () => Zoom(-.25f)));
        controls.AddChild(Ui.Button("放大", () => Zoom(.25f)));
        controls.AddChild(Ui.Button("定位自己（只读）", () => CenterOrdinaryReadonlyMap(panel, epoch)));
        var scroll = new ScrollContainer { CustomMinimumSize = new Vector2(980, 380), SizeFlagsVertical = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Stop };
        _ordinaryReadonlyMapScroll = scroll; column.AddChild(scroll);
        var canvas = new Control { MouseFilter = MouseFilterEnum.Ignore }; _ordinaryReadonlyMapCanvas = canvas; scroll.AddChild(canvas);
        var texture = new TextureRect { Texture = atlas, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.Scale, MouseFilter = MouseFilterEnum.Ignore };
        _ordinaryReadonlyMapTexture = texture; canvas.AddChild(texture); Ui.Fill(texture);
        var marker = Ui.Label("●", 20, Colors.Gold); marker.MouseFilter = MouseFilterEnum.Ignore;
        _ordinaryReadonlyMapMarker = marker; canvas.AddChild(marker);
        if (!Current()) return;
        BuildReadonlyMapEntities(column, canvas, panel, epoch);
        if (!Current()) return;
        RefreshOrdinaryReadonlyMap(panel, epoch);
        if (Current()) close.GrabFocus();
    }
    private void RefreshOrdinaryReadonlyMap(Control panel, long epoch)
    {
        if (!CurrentOrdinaryReadonlyMap(panel, epoch) || _ordinaryReadonlyMapFrame is not { } frame ||
            _ordinaryReadonlyMapCanvas is not { } canvas || _ordinaryReadonlyMapMarker is not { } marker || _ordinaryReadonlyMapAtlas is not { } atlas) return;
        bool Current() => CurrentOrdinaryReadonlyMap(panel, epoch) && ReferenceEquals(frame, _ordinaryReadonlyMapFrame) &&
            ReferenceEquals(canvas, _ordinaryReadonlyMapCanvas) && ReferenceEquals(marker, _ordinaryReadonlyMapMarker) && ReadonlyMapLive(canvas) && ReadonlyMapLive(marker);
        var size = atlas.GetSize(); var shown = size * (960f / size.X * _ordinaryReadonlyMapZoom);
        canvas.CustomMinimumSize = shown; if (!Current()) return;
        canvas.Size = shown; if (!Current()) return;
        var (u, v) = OrdinaryMinimapRatios(frame.X, frame.Z);
        marker.Position = new Vector2((float)u * shown.X - 10, (float)(1-v) * shown.Y - 10);
        if (Current()) RefreshReadonlyMapEntities();
    }
    private void CenterOrdinaryReadonlyMap(Control panel, long epoch)
    {
        if (!CurrentOrdinaryReadonlyMap(panel, epoch) || _ordinaryReadonlyMapScroll is not { } scroll ||
            _ordinaryReadonlyMapCanvas is not { } canvas || _ordinaryReadonlyMapFrame is not { } frame) return;
        ++_readonlyEntityLocateGeneration;
        var (u, v) = OrdinaryMinimapRatios(frame.X, frame.Z);
        scroll.ScrollHorizontal = Math.Max(0, (int)(u * canvas.Size.X - scroll.Size.X / 2));
        if (!CurrentOrdinaryReadonlyMap(panel, epoch) || !ReferenceEquals(frame, _ordinaryReadonlyMapFrame) || !ReferenceEquals(scroll, _ordinaryReadonlyMapScroll)) return;
        scroll.ScrollVertical = Math.Max(0, (int)((1-v) * canvas.Size.Y - scroll.Size.Y / 2));
    }
    private void CloseOrdinaryReadonlyMap(Control panel, long epoch)
    {
        if (!CurrentOrdinaryReadonlyMap(panel, epoch)) return;
        RetireOrdinaryReadonlyMap();
    }
    private void RetireOrdinaryReadonlyMapIfOwned(Control panel, long epoch)
    { if (epoch == _ordinaryReadonlyMapEpoch && ReferenceEquals(panel, _ordinaryReadonlyMapPanel)) RetireOrdinaryReadonlyMap(); }
    private void RetireOrdinaryReadonlyMap()
    {
        var panel = _ordinaryReadonlyMapPanel; var texture = _ordinaryReadonlyMapTexture; var guard = _ordinaryReadonlyMapInput;
        bool ownsModal = panel is not null && CombatTestNavigationRevision == _ordinaryReadonlyMapNavigation;
        long retired = ++_ordinaryReadonlyMapEpoch;
        _ordinaryReadonlyMapPanel = _ordinaryReadonlyMapCanvas = null; _ordinaryReadonlyMapScroll = null;
        _ordinaryReadonlyMapTexture = null; _ordinaryReadonlyMapMarker = null; _ordinaryReadonlyMapRegion = null;
        _ordinaryReadonlyMapAtlas = null; _ordinaryReadonlyMapInput = null;
        RetireReadonlyMapEntityFields();
        if (ReadonlyMapLive(guard)) { guard!.IsCurrent = null; guard.CloseOwnPanel = null; guard.TextEditing = null; guard.SetProcessInput(false); guard.SetProcessUnhandledInput(false); guard.SetProcessUnhandledKeyInput(false); }
        if (ReadonlyMapLive(texture)) texture!.Texture = null;
        if (ownsModal && retired == _ordinaryReadonlyMapEpoch && _ordinaryReadonlyMapPanel is null) _modal.Visible = false;
        if (ReadonlyMapLive(panel)) { panel!.GetParent()?.RemoveChild(panel); panel.QueueFree(); }
    }
    private void ResetOrdinaryReadonlyMap()
    {
        _ordinaryReadonlyMapFrame = null; _ordinaryReadonlyMapButton = null;
        RetireOrdinaryReadonlyMap();
    }
}
