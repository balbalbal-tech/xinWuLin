using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private uint _hudActor;
    private int _hudGeneration;
    private long _hudTaskRevision = -1;
    private Label? _hudTaskName, _hudTaskDetail;
    private TextureRect? _hudSelfMarker, _hudMinimapTexture;
    private AtlasTexture? _hudMinimapRegion;
    public string AdventureHudTaskText { get; private set; } = "";
    public string AdventureHudPortrait { get; private set; } = "";
    // Original worlddb 53a80b38...: map_info25 -> scene_info25 -> 10025;
    // auto_map_setting25 is1440x864; MiniMapForm doubles this and follows the
    // player in the original ShowRoleMap246x206 window, clamped at map edges.
    // Only display projection is implemented; no pathfinding or invented NPCs.
    private static readonly Vector2 MinimapSize = new(246, 206);
    private static readonly Vector2 MinimapNativeTextureSize = new(2880, 1728);
    private void BindAdventureHudData(BusinessActorState actor, Control regions)
    {
        ResetAdventureHudData(); _hudActor = actor.CharacterId; _hudGeneration = actor.Generation;
        UpdateAdventureHudPortrait(actor);
        var map = new Control { Name = "AdventureHudMiniMap", Visible = false, MouseFilter = MouseFilterEnum.Stop, ClipContents = true, TooltipText = "泉州小地图（只读）" };
        regions.AddChild(map); Ui.Anchor(map, LayoutPreset.TopRight, new(-270, 112), MinimapSize);
        _hudMinimapRegion = new AtlasTexture { Atlas = ImageTexture.CreateFromImage(Image.LoadFromFile(ProjectSettings.GlobalizePath("res://assets/ui/source/minimap/25.png"))), FilterClip = true };
        var texture = new TextureRect { Name = "OriginalQuanzhouMiniMap", Texture = _hudMinimapRegion, Visible = false,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.Scale, MouseFilter = MouseFilterEnum.Ignore };
        map.AddChild(texture); Ui.Fill(texture); _hudMinimapTexture = texture;
        // A source self-position dot conveys position only, not a guessed facing.
        _hudSelfMarker = SourceIcons.View("icon_zishen", 16); _hudSelfMarker.Name = "AdventureHudSelfMarker";
        _hudSelfMarker.Size = new(16, 16); _hudSelfMarker.Visible = false; map.AddChild(_hudSelfMarker);
    }
    private void UpdateAdventureHudPortrait(BusinessActorState actor)
    {
        // MainWindow.GetPlayerHead: CfgId %10 -> auto_resource_texture.
        // Verified exact rows1..4, not an inference from portrait appearance.
        uint id = (actor.Adventure?.AppearanceId ?? 0) % 10;
        AdventureHudPortrait = id switch { 1 => "icon_0014", 2 => "icon_0011", 3 => "icon_0013", 4 => "icon_0012", _ => "" };
        if (_adventureHud?.Component<SourcePrefabImage>("$ptotoBtn") is { } portrait)
        { portrait.Texture = SourceIcons.Get(AdventureHudPortrait); portrait.Visible = portrait.Texture is not null; portrait.QueueRedraw(); }
        if (_adventureHud?.Object("$ptotoBtn") is { } owner) owner.TooltipText = "";
    }
    private void UpdateAdventureHudLocation(BusinessActorState actor, AdventureMovementState movement)
    {
        if (actor.CharacterId != _hudActor || actor.Generation != _hudGeneration) return;
        UpdateAdventureHudPortrait(actor);
        if (_hudSelfMarker is not { } marker || !GodotObject.IsInstanceValid(marker)) return;
        if (movement.GsMap != 100 || movement.ClientMap != 10025)
        {
            marker.Visible = false;
            if (_hudMinimapTexture is { } hidden && GodotObject.IsInstanceValid(hidden)) { hidden.Visible = false; if (hidden.GetParent() is Control map) map.Visible = false; }
            if (_hudTaskName is { } title) title.Text = "少林";
            if (_hudTaskDetail is { } detail) detail.Text = "后续任务尚未开放\n净圆：返回本次出发地（NEW）";
            return;
        }
        double u = (movement.Position.X - .25587499141693115) / (153.86099243164062 - .25587499141693115);
        double v = (movement.Position.Z - .7290459871292114) / (92.9281997680664 - .7290459871292114);
        marker.Visible = movement.ClientMap == 10025 && movement.CharacterId == _hudActor && movement.CharacterGeneration == _hudGeneration &&
            movement.Position.IsFinite && u is >= 0 and <= 1 && v is >= 0 and <= 1;
        if (_hudMinimapTexture is { } texture && GodotObject.IsInstanceValid(texture))
        { texture.Visible = marker.Visible; if (texture.GetParent() is Control map) map.Visible = marker.Visible; }
        if (marker.Visible && _hudMinimapRegion is { } region)
        {
            // Algebraically equivalent to MiniMapForm.RefreshHeroPos val2:
            // center on self until the authored map edge stops texture motion.
            // Godot top-origin Y is the inverse of the original Unity/NGUI Z.
            var point = new Vector2((float)u * MinimapNativeTextureSize.X, (float)(1 - v) * MinimapNativeTextureSize.Y);
            var origin = (point - MinimapSize / 2).Clamp(Vector2.Zero, MinimapNativeTextureSize - MinimapSize);
            var pixelScale = region.Atlas.GetSize() / MinimapNativeTextureSize;
            region.Region = new Rect2(origin * pixelScale, MinimapSize * pixelScale);
            marker.Position = point - origin - marker.Size / 2;
        }
    }
    private void BindAdventureHudTaskTracker(Control regions)
    {
        if (_ordinarySkillBar?.Object("$RoleTaskWindow?") is not { } source) return;
        var main = SourcePrefabView.ChildComponent<Label>(source, "MainTaskInfo");
        var detail = SourcePrefabView.ChildComponent<Label>(source, "Label");
        if (main is null || detail is null) throw new InvalidDataException("hud_original_task_labels_missing");
        var tracker = new Control { Name = "AdventureHudTaskTracker", MouseFilter = MouseFilterEnum.Ignore };
        regions.AddChild(tracker); Ui.Anchor(tracker, LayoutPreset.TopLeft, new(128, 268), new(352, 190));
        main.SetMeta("unity_fixed_layout", true); detail.SetMeta("unity_fixed_layout", true);
        main.Reparent(tracker, false); detail.Reparent(tracker, false);
        _hudTaskName = main; _hudTaskDetail = detail;
        foreach (var label in new[] { main, detail })
        { label.Visible = true; label.ZAsRelative = true; label.ZIndex = 0; label.MouseFilter = MouseFilterEnum.Ignore;
          label.AutowrapMode = TextServer.AutowrapMode.WordSmart; label.ClipText = true; label.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
          label.AddThemeFontSizeOverride("font_size", 24); }
        Ui.Anchor(main, LayoutPreset.TopLeft, Vector2.Zero, new(352, 38));
        Ui.Anchor(detail, LayoutPreset.TopLeft, new(0, 42), new(352, 142));
        main.MaxLinesVisible = 1; detail.MaxLinesVisible = 4;
        main.VerticalAlignment = detail.VerticalAlignment = VerticalAlignment.Top;
        main.AddThemeColorOverride("font_color", new Color("e8ce81"));
        main.Text = "任务追踪"; detail.Text = "正在同步任务…"; AdventureHudTaskText = detail.Text;
        // Reuse the actual original task-row hit control. It opens the already
        // authenticated journal, without automatic navigation/accept/finish.
        if (SourcePrefabView.ChildNamed(source, "$taskListTable") is { } table &&
            SourcePrefabView.ChildNamed(table, "template")?.GetChildren().OfType<Button>().FirstOrDefault() is { } row)
        {
            row.Reparent(tracker, false); row.Visible = true; row.Disabled = false; row.ZAsRelative = true; row.ZIndex = 1;
            row.Name = "AdventureHudTaskOpen"; row.FocusMode = FocusModeEnum.None; row.TooltipText = "打开任务日志"; row.MouseFilter = MouseFilterEnum.Stop; Ui.Anchor(row, LayoutPreset.TopLeft, Vector2.Zero, new(352, 48));
            row.Pressed += () => StarterJournalRequested?.Invoke();
        }
    }
    public void ObserveAdventureHudTasks(StarterStoryReply reply, IReadOnlyList<AdventureVisibleNpc> npcs)
    {
        // Only a saved authoritative snapshot may advance the HUD revision.
        // A rejected request can still carry a saved, current server snapshot.
        if (!reply.Saved || reply.State is not { } state) return;
        if (Page != "adventure" || state.CharacterId != _hudActor || state.Generation != _hudGeneration || state.Revision < _hudTaskRevision) return;
        _hudTaskRevision = state.Revision;
        // Active accepted tasks only, ascending source task ID. History and
        // merely available recommendations are not presented as active tasks.
        var tasks = state.Tasks.Where(t => t.Accepted && !t.Completed).OrderBy(t => t.TaskId).ToArray();
        string name = "任务追踪", detail = "当前没有已接任务";
        if (tasks.FirstOrDefault() is { } task)
        {
            name = task.Name;
            detail = TaskJournalModel.Status(task);
            if (TaskJournalModel.UsesPracticeTargets(task))
                detail += state.StarterTraining is { } training ? $"\n练功木桩 {training.KillCount}/{training.RequiredKills}" : "\n练功木桩目标正在同步";
            else if (TaskJournalModel.Contact(task, npcs) is { } contact) detail += "\n" + (task.ObjectiveMet ? "交付：" : "任务人物：") + contact.Name;
            if (tasks.Length > 1) detail += $"\n另有 {tasks.Length - 1} 个已接任务";
        }
        AdventureHudTaskText = name + "\n" + detail;
        if (_hudTaskName is { } title && GodotObject.IsInstanceValid(title)) title.Text = name;
        if (_hudTaskDetail is { } body && GodotObject.IsInstanceValid(body)) { body.Text = detail; body.TooltipText = AdventureHudTaskText; }
    }
    private void ResetAdventureHudData()
    {
        _hudActor = 0; _hudGeneration = 0; _hudTaskRevision = -1;
        _hudTaskName = _hudTaskDetail = null; _hudSelfMarker = _hudMinimapTexture = null; _hudMinimapRegion = null;
        AdventureHudTaskText = AdventureHudPortrait = "";
    }
}
