using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private readonly OrdinaryTaskHudSelection _hudTaskSelection=new();
    private string _hudJournalMovementSession="";
    private OptionButton? _hudTaskChoice;
    private OptionButton.ItemSelectedEventHandler? _hudTaskChoiceHandler;
    private IReadOnlyList<AdventureVisibleNpc> _hudTaskNpcs=[];
    private uint _hudActor;
    private int _hudGeneration;
    private long _hudTaskRevision = -1;
    private long _hudLocationRenderEpoch;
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
        BindShaolinRelativePosition(actor,regions);
        var map = new Control { Name = "AdventureHudMiniMap", Visible = false, MouseFilter = MouseFilterEnum.Stop, ClipContents = true, TooltipText = "泉州小地图（只读）" };
        regions.AddChild(map); Ui.Anchor(map, LayoutPreset.TopRight, new(-270, 112), MinimapSize);
        _hudMinimapRegion = new AtlasTexture { Atlas = ImageTexture.CreateFromImage(Image.LoadFromFile(ProjectSettings.GlobalizePath("res://assets/ui/source/minimap/25.png"))), FilterClip = true };
        var texture = new TextureRect { Name = "OriginalQuanzhouMiniMap", Texture = _hudMinimapRegion, Visible = false,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.Scale, MouseFilter = MouseFilterEnum.Ignore };
        map.AddChild(texture); Ui.Fill(texture); _hudMinimapTexture = texture;
        // A source self-position dot conveys position only, not a guessed facing.
        _hudSelfMarker = SourceIcons.View("icon_zishen", 16); _hudSelfMarker.Name = "AdventureHudSelfMarker";
        _hudSelfMarker.Size = new(16, 16); _hudSelfMarker.Visible = false; map.AddChild(_hudSelfMarker);
        BindOrdinaryReadonlyMap(regions);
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
        long locationRender=++_hudLocationRenderEpoch;
        var locationTexture=_hudMinimapTexture;var locationRegion=_hudMinimapRegion;var locationMarker=_hudSelfMarker;
        bool SameLocationRender()=>locationRender==_hudLocationRenderEpoch&&
            ReferenceEquals(locationTexture,_hudMinimapTexture)&&ReferenceEquals(locationRegion,_hudMinimapRegion)&&
            ReferenceEquals(locationMarker,_hudSelfMarker);
        ObserveOrdinaryReadonlyMap(actor,movement,locationRender);if(!SameLocationRender())return;
        ObserveOrdinaryPositionCopy(actor,movement,locationRender);if(!SameLocationRender())return;
        ObserveShaolinRelativePosition(actor,movement);if(!SameLocationRender())return;
        HideOrdinaryNpcMinimap();if(!SameLocationRender())return;
        HideOrdinaryRabbitMinimap();if(!SameLocationRender())return;
        if (actor.CharacterId != _hudActor || actor.Generation != _hudGeneration) { ResetOrdinaryRabbitMinimap(); if(!SameLocationRender())return; ResetOrdinaryNpcMinimap(); if(!SameLocationRender())return; return; }
        UpdateAdventureHudPortrait(actor);if(!SameLocationRender())return;
        _hudJournalMovementSession=movement.Session;
        ObserveAdventureHudHistoryOwner(actor,movement);if(!SameLocationRender())return;
        if(_hudTaskSelection.ObserveOwner(actor.CharacterId,actor.Generation,movement.GsMap,movement.ClientMap,movement.Session,actor.Adventure?.Revision??0))
        {_hudTaskNpcs=[];RenderAdventureTaskSelection();if(!SameLocationRender())return;}
        if (_hudSelfMarker is not { } marker || !GodotObject.IsInstanceValid(marker)) { ResetOrdinaryRabbitMinimap(); if(!SameLocationRender())return; ResetOrdinaryNpcMinimap(); if(!SameLocationRender())return; return; }
        if (movement.GsMap != 100 || movement.ClientMap != 10025)
        {
            ResetOrdinaryRabbitMinimap(); if(!SameLocationRender())return; ResetOrdinaryNpcMinimap(); if(!SameLocationRender())return;
            long render = _hudHistoryEpoch; var title = _hudTaskName; var detail = _hudTaskDetail;
            bool Current() => SameLocationRender() && Page == "adventure" && render == _hudHistoryEpoch && actor.CharacterId == _hudActor && actor.Generation == _hudGeneration &&
                ReferenceEquals(title, _hudTaskName) && ReferenceEquals(detail, _hudTaskDetail);
            marker.Visible = false; if (!Current()) return;
            if (_hudMinimapTexture is { } hidden && GodotObject.IsInstanceValid(hidden))
            {
                hidden.Visible = false; if (!Current() || !GodotObject.IsInstanceValid(hidden)) return;
                if (hidden.GetParent() is Control map) { map.Visible = false; if (!Current()) return; }
            }
            string mapName = AdventureMapProfiles.Find(movement.GsMap, movement.ClientMap)?.Name ?? "当前地图（GS " + movement.GsMap + "）";
            string notice = (movement.GsMap, movement.ClientMap) == (204, 10007)
                ? "后继流程依赖开关与现场交互。\n请与可交互人物明确交谈；HUD不判断接取或提交资格。"
                : "此地图不显示泉州任务追踪。\n本提示不代表任务未开放或当前可接取。";
            AdventureHudTaskText = mapName + "\n" + notice;
            if (title is not null && GodotObject.IsInstanceValid(title)) { title.Text = mapName; if (!Current()) return; }
            if (detail is not null && GodotObject.IsInstanceValid(detail))
            { detail.Text = notice; if (!Current() || !GodotObject.IsInstanceValid(detail)) return; detail.TooltipText = AdventureHudTaskText; }
            return;
        }
        var (u,v) = OrdinaryMinimapRatios(movement.Position.X,movement.Position.Z);
        marker.Visible = movement.ClientMap == 10025 && movement.CharacterId == _hudActor && movement.CharacterGeneration == _hudGeneration &&
            movement.Position.IsFinite && u is >= 0 and <= 1 && v is >= 0 and <= 1;
        if(!SameLocationRender()||!GodotObject.IsInstanceValid(marker)||marker.IsQueuedForDeletion())return;
        if (_hudMinimapTexture is { } texture && GodotObject.IsInstanceValid(texture))
        { texture.Visible = marker.Visible; if(!SameLocationRender()||!GodotObject.IsInstanceValid(texture)||texture.IsQueuedForDeletion())return;
          if (texture.GetParent() is Control map) {map.Visible = marker.Visible;if(!SameLocationRender())return;} }
        if (marker.Visible && _hudMinimapRegion is { } region)
        {
            // Algebraically equivalent to MiniMapForm.RefreshHeroPos val2:
            // center on self until the authored map edge stops texture motion.
            // Godot top-origin Y is the inverse of the original Unity/NGUI Z.
            var point = new Vector2((float)u * MinimapNativeTextureSize.X, (float)(1 - v) * MinimapNativeTextureSize.Y);
            var origin = (point - MinimapSize / 2).Clamp(Vector2.Zero, MinimapNativeTextureSize - MinimapSize);
            var pixelScale = region.Atlas.GetSize() / MinimapNativeTextureSize;
            region.Region = new Rect2(origin * pixelScale, MinimapSize * pixelScale);
            if(!SameLocationRender())return;
            marker.Position = point - origin - marker.Size / 2;
            if(!SameLocationRender())return;
            ObserveOrdinaryRabbitMinimapFrame(movement,origin);
            if(!SameLocationRender()||Page!="adventure"||actor.CharacterId!=_hudActor||actor.Generation!=_hudGeneration||
                !GodotObject.IsInstanceValid(locationTexture)||locationTexture!.IsQueuedForDeletion()||
                !GodotObject.IsInstanceValid(region)||region.Region!=new Rect2(origin*pixelScale,MinimapSize*pixelScale))return;
            ObserveOrdinaryNpcMinimapFrame(movement,origin);
        }
        else { ResetOrdinaryRabbitMinimap(); if(!SameLocationRender())return; ResetOrdinaryNpcMinimap(); if(!SameLocationRender())return; }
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
        _hudTaskChoice=new OptionButton{Name="AdventureHudTaskSelection",TooltipText="只调整本地追踪，不接取、交付或移动"};
        tracker.AddChild(_hudTaskChoice);Ui.Anchor(_hudTaskChoice,LayoutPreset.TopLeft,new(0,190),new(352,36));
        BindAdventureHudHistory(tracker);
        RenderAdventureTaskSelection();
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
            uint boundOwner=_hudActor;int boundGeneration=_hudGeneration;var boundChoice=_hudTaskChoice;
            row.Pressed += () => {
                if(Page!="adventure"||_hudActor!=boundOwner||_hudGeneration!=boundGeneration||!ReferenceEquals(boundChoice,_hudTaskChoice)||
                    !GodotObject.IsInstanceValid(row)||row.IsQueuedForDeletion()||!row.IsVisibleInTree()||row.Disabled)return;
                if(_hudHistorySelection.Selected is null&&_hudTaskSelection.InScope&&_hudTaskSelection.State is{} state&&
                    _hudTaskSelection.SelectedTask is{} task&&task.TaskId!=283&&_hudJournalMovementSession.Length>0)
                    StarterJournalTrackedTaskRequested?.Invoke(state,task.TaskId,_hudJournalMovementSession);
                else StarterJournalRequested?.Invoke();
            };
        }
    }
    public void ObserveAdventureHudTasks(StarterStoryReply reply, IReadOnlyList<AdventureVisibleNpc> npcs)
    {
        // Only a saved authoritative snapshot may advance the HUD revision.
        // A rejected request can still carry a saved, current server snapshot.
        if (!reply.Saved || reply.State is not { } state) return;
        if (Page != "adventure" || state.CharacterId != _hudActor || state.Generation != _hudGeneration || state.Revision < _hudTaskRevision) return;
        _hudTaskRevision = state.Revision;
        _hudHistorySelection.Observe(state);
        if(!_hudTaskSelection.Observe(state))return;
        _hudTaskNpcs=npcs;RenderAdventureTaskSelection();
    }
    private void RenderAdventureTaskSelection()
    {
        var state=_hudTaskSelection.State;
        if(_hudTaskChoice is{} choice&&GodotObject.IsInstanceValid(choice))
        {
            if(_hudTaskChoiceHandler is{} old)choice.ItemSelected-=old;
            choice.Clear();choice.AddItem("自动追踪",0);choice.AddItem("取消追踪",1);
            var ids=new List<int>{0,-1};
            if(state is not null)foreach(var optionTask in state.Tasks.Where(t=>t.Accepted&&!t.Completed).OrderBy(t=>t.TaskId))
            {ids.Add(optionTask.TaskId);choice.AddItem(optionTask.Name,ids.Count-1);}
            int selected=ids.IndexOf(_hudTaskSelection.Selection);
            if(selected<0){ids.Add(_hudTaskSelection.Selection);choice.AddItem("原追踪任务已完结或不可用",ids.Count-1);selected=ids.Count-1;choice.SetItemDisabled(selected,true);}
            choice.Select(selected);choice.Disabled=state is null;choice.Visible=_hudTaskSelection.InScope;
            _hudTaskChoiceHandler=index=>{
                if(Page!="adventure"||!ReferenceEquals(choice,_hudTaskChoice)||state is null||index<0||index>=ids.Count)return;
                if(_hudTaskSelection.Choose(state,ids[(int)index])){_hudHistorySelection.ClearSelection();RenderAdventureTaskSelection();}
            };
            choice.ItemSelected+=_hudTaskChoiceHandler;
        }
        if(!_hudTaskSelection.InScope){RenderAdventureHudHistory();return;} // Existing other-map HUD owns its own text.
        string name="任务追踪",detail=state is null?"任务记录等待同步":_hudTaskSelection.Selection==-1?"已取消追踪":
            _hudTaskSelection.Selection>0?"原追踪任务已完结或不可用；请明确选择其他任务":"当前没有已接任务";
        if(_hudTaskSelection.SelectedTask is{} task)
        {
            name=task.Name;detail=TaskJournalModel.Status(task);
            if(TaskJournalModel.UsesPracticeTargets(task))detail+=state!.StarterTraining is{} training?$"\n练功木桩 {training.KillCount}/{training.RequiredKills}":"\n练功木桩目标正在同步";
            else if(TaskJournalModel.Contact(task,_hudTaskNpcs) is{} contact)detail+="\n"+(task.ObjectiveMet?"交付：":"任务人物：")+contact.Name;
            detail+="\n上次已确认记录";
        }
        AdventureHudTaskText=name+"\n"+detail;
        if(_hudTaskName is{} title&&GodotObject.IsInstanceValid(title))title.Text=name;
        if(_hudTaskDetail is{} body&&GodotObject.IsInstanceValid(body)){body.Text=detail;body.TooltipText=AdventureHudTaskText;}
        RenderAdventureHudHistory();
    }
    private void ResetAdventureHudData()
    {
        ++_hudLocationRenderEpoch;_hudJournalMovementSession="";
        ResetOrdinaryReadonlyMap();
        ResetShaolinRelativePosition();
        ResetOrdinaryPositionCopy();
        ResetOrdinaryRabbitMinimap(); ResetOrdinaryNpcMinimap();
        ResetAdventureHudHistory();
        if(_hudTaskChoice is{} choice&&GodotObject.IsInstanceValid(choice)&&_hudTaskChoiceHandler is{} handler)choice.ItemSelected-=handler;
        _hudTaskChoice=null;_hudTaskChoiceHandler=null;_hudTaskSelection.Reset();_hudTaskNpcs=[];
        _hudActor = 0; _hudGeneration = 0; _hudTaskRevision = -1;
        _hudTaskName = _hudTaskDetail = null; _hudSelfMarker = _hudMinimapTexture = null; _hudMinimapRegion = null;
        AdventureHudTaskText = AdventureHudPortrait = "";
    }
}
