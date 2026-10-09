using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Client.World;
using Jianxia2.Client.Business;
using Jianxia2.Shared;
namespace Jianxia2.Client.QA;

// Rendered HUD/input acceptance with synthetic values, not a server-authority
// test. Uses the actual retained UI and original Quanzhou renderer; no account
// or gameplay save is created. Never calls a blank headless view a visual pass.
public partial class MainHudLayoutProbe : Node3D
{
    private GameUi _ui = null!;
    private int _checks, _clicks, _journal, _bag, _skills, _stop, _leave, _logout, _worldClicks, _casts, _upgrades;
    private string _stage = "start", _output = "";
    private readonly BusinessActorState _actor = new() { CharacterId = 7, Generation = 1, Name = "泉州侠客甲乙丙丁戊己庚辛壬癸子丑", Level = 3,
        Adventure = new() { CharacterId = 7, AppearanceId = 1011, Gender = "male", Hp = 73, MaxHp = 100, Experience = 4 } };
    public override async void _Ready()
    {
        try
        {
            _output = OS.GetEnvironment("HUD_LAYOUT_OUTPUT"); Directory.CreateDirectory(_output);
            Check(DisplayServer.GetName() != "headless", "real window display");
            Check(RenderingServer.GetCurrentRenderingMethod() == "gl_compatibility", "GLES renderer");
            var map = new MapLoader(); AddChild(map); map.LoadMap("res://assets/maps/10025_quanzhou/map.json");
            Check(map.MapId == 10025 && map.BatchCount > 0 && map.LoadedTilemapBatchCount > 0, "original Quanzhou loaded");
            AddChild(new WorldEnvironment { Environment = new Godot.Environment { BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = new Color("203c3c"), AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightColor = Colors.White, AmbientLightEnergy = 1 } });
            var point = map.RenderActorPosition(new Vec3(125.556f, 0, 52.4006f));
            var camera = new Camera3D { Projection = Camera3D.ProjectionType.Orthogonal, Size = 7, Near = .001f, Far = 20.001f, RotationDegrees = new(-90, 0, 0), Position = point + new Vector3(0, 14.001f, 0), Current = true }; AddChild(camera);
            var actor = new ActorView(); AddChild(actor); actor.Initialize(7, "HUD视觉验收", "res://assets/characters/player_unity_1011.gltf", Colors.White, nativePresentation: true); actor.UpdateState(point, false, false, true);
            Check(actor.SourceMeshCount > 0, "original character model loaded");
            var layer = new CanvasLayer(); AddChild(layer); _ui = new GameUi { BusinessUiEnabled = true, AdventureUiEnabled = true }; layer.AddChild(_ui);
            _ui.StarterJournalRequested += () => _journal++;
            _ui.StarterStoryInventoryRequested += () => _bag++;
            _ui.OrdinarySkillsOpenRequested += () => { _skills++; _ui.ShowOrdinarySkills(); };
            _ui.AdventureStopRequested += () => _stop++;
            _ui.AdventureLeaveRequested += () => _leave++;
            _ui.Logout += () => _logout++;
            _ui.OrdinaryCombatCastRequested += () => _casts++;
            _ui.OrdinaryGrowthUpgradeRequested += () => _upgrades++;
            await Frames();
            foreach (var size in new[] { new Vector2I(1280, 720), new Vector2I(1300, 585), new Vector2I(1920, 1080), new Vector2I(1024, 768) })
            {
                _stage = $"hud-{size.X}x{size.Y}";
                GetTree().Root.Size = size; GetTree().Root.ContentScaleSize = size; await Frames();
                _ui.ShowAdventureWorld(_actor); _ui.UpdateAdventureWorld(_actor, Movement(new(125.556f, 0, 52.4006f)));
                _ui.ObserveOrdinaryCombat(new OrdinaryCombatState { Enabled = true, Saved = true, PolicyId = OrdinaryCombatContract.Policy, CombatNamespace = OrdinaryCombatContract.Namespace, Learned = [new(35, 1, 1), new(36, 1, 1)] });
                _ui.UpdateOrdinaryCombatCast(null, 0, false, false, "HUD合成状态；未选择目标");
                _ui.SetAdventureNotice("已进入泉州。点击地面行走，空格停止。");
                await Frames(6); await CheckHudData(); CheckGeometry(); await Capture(_stage);
                int upgrades = _upgrades;
                var upgrade = Button("OrdinaryManualLevelUp");
                Check(upgrade.Disabled && Hud().Component<SourcePrefabImage>("$Manuallevelup")!.Modulate.R < .5f, "unavailable upgrade is visibly disabled");
                await Pointer(upgrade.GetGlobalRect().GetCenter()); Check(_upgrades == upgrades, "disabled upgrade does not send intent");
                _ui.ShowOrdinaryGrowth(new(7, 1, 1, 1, 3, 4, 0, 1, true, "ok", false, 0), false, true, "");
                Check(!upgrade.Disabled && Hud().Component<SourcePrefabImage>("$Manuallevelup")!.Modulate == Colors.White, "available upgrade is visibly enabled");
                await Click(upgrade); Check(_upgrades == upgrades + 1, "enabled upgrade sends exactly one intent");
                _ui.ShowOrdinaryGrowth(new(7, 1, 1, 1, 3, 4, 0, 100, false, "ordinary_growth_experience_insufficient", false, 0), false, true, "");
                Check(Walk(_ui).OfType<SourcePrefabImage>().Any(c => c.Name == "HudNoticeSourceBackground" && c.IsVisibleInTree()), "retained notice background visible");
                int journal = _journal; await Click(Button("StarterOpenJournal")); Check(_journal == journal + 1, "visible quest cell reaches journal once");
                int bag = _bag; await Click(Button("StarterOpenInventory")); Check(_bag == bag + 1, "bag intent once");
                int stop = _stop; await Click(Button("AdventureStop")); Check(_stop == stop + 1, "stop intent once");
                _ui.UpdateOrdinaryCombatCast(null, 0, true, true, "合成验收目标，不发送网络请求");
                int casts = _casts; await Click(Button("OrdinaryCombatCast0")); Check(_casts == casts + 1, "retained skill slot remains reachable");
                _ui.UpdateOrdinaryCombatCast(null, 0, false, false, "HUD合成状态；未选择目标");
                int skill = _skills; await Click(Button("OrdinarySkillsOpen")); Check(_skills == skill + 1 && _ui.ModalOpen, "original skill panel opens");
                int blocked = _bag; await Pointer(Button("StarterOpenInventory").GetGlobalRect().GetCenter()); Check(_bag == blocked, "modal blocks underlying HUD");
                int blockedJournal = _journal; await Pointer(Button("AdventureHudTaskOpen").GetGlobalRect().GetCenter()); Check(_journal == blockedJournal, "modal blocks task tracker");
                var close = Walk(_ui).OfType<SourcePrefabView>().Single(p => p.Name == "UnityLegacySkillForm").Buttons().First(x => x.Name is "$closeBtn" or "$CloseBtn" && x.Button.IsVisibleInTree()).Button;
                await Click(close); Check(!_ui.ModalOpen, "original panel close returns to HUD");
                await Click(Button("AdventureMenu")); Check(Menu().Visible, "system menu visible");
                int leave = _leave, logout = _logout; await Click(Button("AdventureReturn")); await Click(Button("AdventureLogout")); Check(_leave == leave + 1 && _logout == logout + 1, "both system actions reachable exactly once");
                await Capture(_stage + "-menu"); await Click(Button("AdventureMenu")); Check(!Menu().Visible, "system menu closes on second click");
                var hud = Hud(); var before = hud.Component<Button>("$bagBtn")!.GetGlobalRect(); camera.Size = 4; await Frames(); Check(hud.Component<Button>("$bagBtn")!.GetGlobalRect() == before, "world zoom cannot move HUD hit area"); camera.Size = 9; await Frames(); Check(hud.Component<Button>("$bagBtn")!.GetGlobalRect() == before, "zoom out cannot move HUD hit area"); camera.Size = 7;
                int world = _worldClicks; await Pointer(new Vector2(size.X / 2f, size.Y / 2f)); Check(_worldClicks == world + 1, "center remains world-clickable");
                GetTree().Root.ContentScaleFactor = 1.25f; await Frames(6); CheckGeometry(); await Click(Button("AdventureMenu")); Check(Menu().Visible, "scaled UI keeps menu hit area"); await Click(Button("AdventureMenu"));
                GetTree().Root.ContentScaleFactor = 1; await Frames(6); CheckGeometry();
                _ui.ResetAdventureWorld(); _ui.ShowBusinessLogin(); await Frames(); Check(!Walk(_ui).OfType<Control>().Any(c => c.Name == "AdventureHudRegions" && c.IsVisibleInTree()), "logout removes HUD hit regions");
                Check(_ui.AdventureHudTaskText == "" && _ui.AdventureHudPortrait == "", "retirement clears task and portrait identity");
                _ui.ShowAdventureWorld(_actor with { Name = "重新登录的侠客" }); await Frames(); Check(!Menu().Visible, "relogin resets system menu"); Check(Hud().Component<Label>("$playerName")!.Text == "重新登录的侠客", "relogin replaces actor text"); CheckGeometry();
            }
            // Same HUD instance survives both directions of real window Resize.
            _ui.ObserveOrdinaryCombat(new OrdinaryCombatState { Enabled = true, Saved = true, PolicyId = OrdinaryCombatContract.Policy, CombatNamespace = OrdinaryCombatContract.Namespace, Learned = [new(35, 1, 1), new(36, 1, 1)] });
            var continuous = Hud();
            foreach (var next in new[] { new Vector2I(1920,1080), new Vector2I(1300,585), new Vector2I(1024,768), new Vector2I(1280,720) })
            { GetTree().Root.Size = next; GetTree().Root.ContentScaleSize = next; await Frames(6); Check(ReferenceEquals(continuous, Hud()), "continuous resize retains HUD instance"); CheckGeometry(); await Click(Button("AdventureMenu")); await Click(Button("AdventureMenu")); }
            _ui.ShowAdventureWorld(_actor with { CharacterId = 8, Generation = 2, Name = "女侠", Adventure = _actor.Adventure! with { CharacterId = 8, CharacterGeneration = 2, AppearanceId = 10212, Gender = "female" } });
            await Frames(); Check(_ui.AdventureHudPortrait == "icon_0011", "second original appearance has correct source portrait");
            FeedTasks(Tasks(99, Active(273))); Check(!_ui.AdventureHudTaskText.Contains(TaskJournalSource.Name(273)!), "old actor cannot repopulate tracker after role switch");
            _ui.ResetAdventureWorld(); _ui.ShowBusinessLogin(); await Frames(); Check(_ui.AdventureHudTaskText == "" && _ui.AdventureHudPortrait == "", "disconnect retirement clears bound identity");
            _ui.ShowAdventureWorld(_actor); _ui.UpdateAdventureWorld(_actor, Movement(new(125.556f,0,52.4006f))); await Frames(); await CheckHudData();
            GD.Print($"MAIN_HUD_LAYOUT PASS checks={_checks} pointerClicks={_clicks} resolutions=4 rendered=true synthetic=true TCP=false");
            await Capture("final"); GetTree().Quit();
        }
        catch (Exception ex) { GD.PushError($"MAIN_HUD_LAYOUT FAIL stage={_stage}: {ex}"); try { await Capture("failure"); } catch { } GetTree().Quit(1); }
    }
    public override void _UnhandledInput(InputEvent input) { if (input is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true }) _worldClicks++; }
    private SourcePrefabView Hud() => Walk(_ui).OfType<SourcePrefabView>().Single(p => p.Name == "UnityMainWindow" && !p.IsQueuedForDeletion());
    private Control Menu() => Walk(_ui).OfType<Control>().Single(c => c.Name == "AdventureHudSystemMenu" && !c.IsQueuedForDeletion());
    private Button Button(string name) => Walk(_ui).OfType<Button>().Single(b => b.Name == name && !b.IsQueuedForDeletion());
    private static IEnumerable<Node> Walk(Node node) { yield return node; foreach (var child in node.GetChildren()) foreach (var n in Walk(child)) yield return n; }
    private void CheckGeometry()
    {
        var screen = GetViewport().GetVisibleRect(); var hud = Hud();
        var buttons = hud.Buttons().Where(x => x.Button.IsVisibleInTree() && !x.Button.IsQueuedForDeletion()).ToArray();
        foreach (var (name, button) in buttons)
        {
            var rect = button.GetGlobalRect(); Check(screen.Grow(.5f).Encloses(rect), "in-screen action " + name);
            Check(rect.Size.X * GetTree().Root.ContentScaleFactor >= 24 && rect.Size.Y * GetTree().Root.ContentScaleFactor >= 24, "usable rendered hit target " + name);
            Check(button.FocusMode == Control.FocusModeEnum.None, "HUD does not steal movement focus " + name);
        }
        for (int i = 0; i < buttons.Length; i++) for (int j = i + 1; j < buttons.Length; j++) Check(!buttons[i].Button.GetGlobalRect().Intersects(buttons[j].Button.GetGlobalRect()), "distinct action cells");
        foreach (string name in new[] { "$playerName", "$hpLbl", "$mpLbl", "$JlLbl", "$lblexp", "$timeLabel", "$chatLabel" }) Check(screen.Grow(.5f).Encloses(hud.Component<Label>(name)!.GetGlobalRect()), "in-screen text " + name);
        foreach (string name in new[] { "AdventureHudTaskTracker", "AdventureHudMiniMap" })
            Check(screen.Grow(.5f).Encloses(Walk(_ui).OfType<Control>().Single(c => c.Name == name && !c.IsQueuedForDeletion()).GetGlobalRect()), "HUD data region on screen " + name);
        Check(hud.Component<SourcePrefabImage>("$taskBtn")!.IsVisibleInTree(), "journal never invisible");
        Check(hud.Component<Label>("$hpLbl")!.Text == "73/100", "server HP retained");
        Check(hud.At<SourcePrefabImage>("$myMpSlider/fg")!.Fill == 0 && hud.At<SourcePrefabImage>("$myJlSlider/fg")!.Fill == 0, "unbound values remain empty");
        foreach (var slot in Walk(_ui).OfType<Control>().Where(c => c.Name == "OrdinaryCombatSourceSlot" || c.Name == "OrdinaryCombatSourceSlot36").Where(c => c.IsVisibleInTree()))
        {
            var bounds = slot.GetGlobalTransform() * SourcePrefabView.VisibleWidgetBounds(slot);
            Check(screen.Grow(.5f).Encloses(bounds), "learned skill stays in screen");
            foreach (var (_, button) in buttons) Check(!bounds.Intersects(button.GetGlobalRect()), "skill does not overlap main action");
        }
    }
    private static StarterStoryTaskState Active(int id) => new(id, TaskJournalSource.Name(id)!, "yesou", "weapons", true, false, false, false, false, "", "", [], []);
    private static StarterStoryState Tasks(long revision, params StarterStoryTaskState[] tasks) => new(7,1,revision,3,4,0,64,0,1000,0,0,tasks,[],0,"synthetic-hud","synthetic-hud")
        { StarterTraining = new("synthetic-hud", "synthetic-hud", true, 1, 3, false, 0) };
    private static AdventureMovementState Movement(Vec3 p) => new() { CharacterId = 7, CharacterGeneration = 1, ClientMap = 10025, Position = p, XQ16 = 1607L * 65536, YQ16 = 2970L * 65536, Saved = true };
    private void FeedTasks(StarterStoryState state, bool saved = true, bool accepted = true) =>
        _ui.ObserveAdventureHudTasks(new StarterStoryReply { State = state, Saved = saved, Accepted = accepted }, []);
    private async Task CheckHudData()
    {
        Check(_ui.AdventureHudPortrait == "icon_0014" && Hud().Component<SourcePrefabImage>("$ptotoBtn")!.IsVisibleInTree(), "source male portrait bound by CfgId modulo10");
        FeedTasks(Tasks(1, Active(273), Active(269)));
        Check(_ui.AdventureHudTaskText.StartsWith(TaskJournalSource.Name(269)!) && _ui.AdventureHudTaskText.Contains("另有 1"), "active tasks use source ID order");
        FeedTasks(Tasks(2, Active(269) with { Completed = true }, Active(273)));
        Check(_ui.AdventureHudTaskText.StartsWith(TaskJournalSource.Name(273)!) && _ui.AdventureHudTaskText.Contains("1/3"), "completion selects next active with actual kill count");
        FeedTasks(Tasks(3, Active(273) with { Accepted = false })); Check(_ui.AdventureHudTaskText.Contains("没有已接"), "abandoned or completed history is not active tracking");
        FeedTasks(Tasks(2, Active(273))); Check(_ui.AdventureHudTaskText.Contains("没有已接"), "older task state cannot replace empty state");
        FeedTasks(Tasks(4, Active(273))); Check(_ui.AdventureHudTaskText.Contains("1/3"), "newly accepted task updates tracker");
        int journal = _journal; await Click(Button("AdventureHudTaskOpen")); Check(_journal == journal + 1, "retained task title opens journal once");
        var tracker = Walk(_ui).OfType<Control>().Single(c => c.Name == "AdventureHudTaskTracker" && !c.IsQueuedForDeletion());
        var taskLabels = tracker.GetChildren().OfType<Label>().ToArray();
        FeedTasks(Tasks(5, Active(273) with { Name = new string('长', 100) })); await Frames();
        Check(taskLabels.All(l => new Rect2(Vector2.Zero, tracker.Size).Encloses(l.GetRect())), "retained task label cannot source-auto-resize out of fixed region");
        FeedTasks(Tasks(6, Active(273))); await Frames();
        string committed = _ui.AdventureHudTaskText;
        var proposed = Tasks(8, Active(273) with { Name = "已保存当前任务" });
        FeedTasks(proposed, saved: false);
        Check(_ui.AdventureHudTaskText == committed, "unsaved high revision cannot alter tracker or advance its revision");
        FeedTasks(proposed, accepted: false);
        Check(_ui.AdventureHudTaskText.StartsWith("已保存当前任务"), "same revision saved current snapshot may update after a rejected stale request");
        FeedTasks(Tasks(9, Active(273)));
        int world = _worldClicks; await Pointer(tracker.GetGlobalTransform() * new Vector2(340,180)); Check(_worldClicks == world + 1, "transparent task edge remains world clickable");
        world = _worldClicks; await Pointer(Hud().Object("$ptotoBtn")!.GetGlobalRect().GetCenter()); Check(_worldClicks == world + 1, "decorative portrait never blocks world click");
        var map = Walk(_ui).OfType<Control>().Single(c => c.Name == "AdventureHudMiniMap" && !c.IsQueuedForDeletion());
        var marker = Walk(_ui).OfType<TextureRect>().Single(c => c.Name == "AdventureHudSelfMarker" && !c.IsQueuedForDeletion());
        foreach (var (appearance, expected) in new[] { (1013u,"icon_0013"), (1014u,"icon_0012"), (1000u,"") })
        { _ui.UpdateAdventureWorld(_actor with { Adventure = _actor.Adventure! with { AppearanceId = appearance } }, Movement(new(125.556f,0,52.4006f)));
          Check(_ui.AdventureHudPortrait == expected && Hud().Component<SourcePrefabImage>("$ptotoBtn")!.Visible == (expected.Length>0), "all original portrait keys plus unknown fail closed"); }
        const float x0=.255875f, x1=153.86099f, z0=.729046f, z1=92.9282f;
        int index = 0; var expectedPoints = new[] { new Vector2(0,206), new Vector2(246,206), new Vector2(0,0), new Vector2(246,0), new Vector2(123,103) };
        foreach (var p in new[] { new Vec3(x0,0,z0), new Vec3(x1,0,z0), new Vec3(x0,0,z1), new Vec3(x1,0,z1), new Vec3((x0+x1)/2,0,(z0+z1)/2) })
        { _ui.UpdateAdventureWorld(_actor, Movement(p)); Check(marker.Visible, "minimap corner or center is visible"); var center=marker.Position+marker.Size/2; Check(center.DistanceTo(expectedPoints[index++]) < .01, "minimap source XZ mapping and inverted Godot Y"); }
        Check(map.ClipContents, "minimap clips boundary marker pixels");
        world = _worldClicks; int stops = _stop, casts = _casts, opens = _journal;
        await Pointer(marker.GetGlobalRect().GetCenter()); await Pointer(map.GetGlobalTransform() * new Vector2(50,50));
        Check(_worldClicks == world && _stop == stops && _casts == casts && _journal == opens, "read-only map and marker consume clicks without sending world or action intents");
        await Pointer(map.GetGlobalTransform() * new Vector2(-8,50)); Check(_worldClicks == world + 1, "outside minimap stays world-clickable");
        _ui.UpdateAdventureWorld(_actor, Movement(new(-1,0,-1))); Check(!marker.Visible && !map.Visible, "out-of-bounds map and self marker are not fabricated at edge");
        world = _worldClicks; await Pointer(map.GetGlobalTransform() * new Vector2(50,50)); Check(_worldClicks == world+1, "unavailable map leaves no invisible blocking rectangle");
        _ui.UpdateAdventureWorld(_actor, Movement(new(125.556f,0,52.4006f))); Check(marker.Visible && (marker.Position + marker.Size/2).DistanceTo(new(123,103)) < .01, "actual source position centers in following minimap");
        var mapTexture = Walk(_ui).OfType<TextureRect>().Single(c => c.Name == "OriginalQuanzhouMiniMap" && !c.IsQueuedForDeletion());
        var region = (AtlasTexture)mapTexture.Texture; var beforeCrop = region.Region;
        _ui.UpdateAdventureWorld(_actor, Movement(new(124.556f,0,53.4006f)));
        Check(region.Region.Position.X < beforeCrop.Position.X && region.Region.Position.Y < beforeCrop.Position.Y &&
            (marker.Position+marker.Size/2).DistanceTo(new(123,103)) < .01, "source map crop follows X and Z while self stays centered");
        Check(new Rect2(Vector2.Zero,region.Atlas.GetSize()).Encloses(region.Region), "crop stays inside original map pixels");
        _ui.UpdateAdventureWorld(_actor, Movement(new(125.556f,0,52.4006f)));
    }
    private void Check(bool value, string message) { if (!value) throw new InvalidOperationException(message); _checks++; }
    private async Task Frames(int count = 3) { for (int i = 0; i < count; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
    private async Task Pointer(Vector2 position)
    {
        GetViewport().PushInput(new InputEventMouseMotion { Position = position, GlobalPosition = position }, true);
        GetViewport().PushInput(new InputEventMouseButton { Position = position, GlobalPosition = position, ButtonIndex = MouseButton.Left, ButtonMask = MouseButtonMask.Left, Pressed = true }, true); await Frames();
        GetViewport().PushInput(new InputEventMouseButton { Position = position, GlobalPosition = position, ButtonIndex = MouseButton.Left, Pressed = false }, true); await Frames();
    }
    private async Task Click(Button button)
    {
        Check(button.IsVisibleInTree() && !button.Disabled, "enabled visible button " + button.Name); int count = 0; void Hit() => count++; button.Pressed += Hit;
        await Pointer(button.GetGlobalTransform() * (button.Size / 2));
        if (GodotObject.IsInstanceValid(button)) button.Pressed -= Hit; Check(count == 1, "single real GUI delivery"); _clicks++;
    }
    private async Task Capture(string name)
    {
        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw); using var image = GetViewport().GetTexture().GetImage();
        Check(image.GetWidth() > 0 && image.GetHeight() > 0, "rendered framebuffer"); Check(image.SavePng(Path.Combine(_output, name + ".png")) == Error.Ok, "screenshot saved");
    }
}
