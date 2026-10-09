using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Client.World;
using Jianxia2.Shared;
using System.Reflection;
namespace Jianxia2.Client.QA;

// Source UI presentation probe: synthetic server packets, no host/TCP/account
// writes. Screenshots and real pointer events are kept separate from authority QA.
public partial class OriginalPlayerUiProbe : Node
{
    private GameUi _ui = null!;
    private int _checks, _creates, _selects, _logouts, _pointerClicks;
    private string _stage = "initializing";
    private readonly List<double> _releasedResources = [];
    private readonly CharacterSummary _character = new() { Id = 7, Name = "泉州侠客甲乙丙丁戊己庚辛壬癸子丑", AppearanceId = 1011, Gender = "male", Archetype = "adventure", Level = 1, MapId = 100 };
    private readonly AdventureCreationCatalog _catalog = new() { Enabled = true, CanCreate = true, MaximumCharacters = 4, Choices = [new(1011, "male", "男体型")] };
    public override async void _Ready()
    {
        try
        {
            var layer = new CanvasLayer(); AddChild(layer); _ui = new GameUi { BusinessUiEnabled = true, AdventureUiEnabled = true }; layer.AddChild(_ui);
            _ui.AdventureCreateRequested += (_, _, _) => _creates++;
            _ui.Request += (op, _) => { if (op == Op.CharacterSelect) _selects++; };
            _ui.Logout += () => _logouts++;
            await Frames(); int baseline = RenderEntries(); int cache = SourceModelLoader.CachedModelCount;
            foreach (var size in new[] { new Vector2I(1180, 737), new Vector2I(1440, 900), new Vector2I(1920, 1080) })
            {
                GetTree().Root.Size = size; GetTree().Root.ContentScaleSize = size; await Frames();
                for (int cycle = 0; cycle < 3; cycle++)
                {
                    _stage = $"creator-{size.X}-cycle-{cycle + 1}";
                    _ui.BeginAdventureAccount(); _ui.ShowCharacters([], "synthetic-preview-probe"); _ui.SetAdventureCreationCatalog(_catalog); await Frames(8);
                    Check(Preview().IsPreviewReady && SourceRolePreview.LivePreviews == 1 && SourceRolePreview.LiveCachedModels == 1, "creator owns exactly one verified original model");
                    Check(SourceModelLoader.CachedModelCount == cache, "preview does not populate the shared model cache");
                    float heading = Preview().Heading; await Click(Button("CharacterRotateLeft")); Check(Mathf.IsEqualApprox(Preview().Heading, Mathf.PosMod(heading - 30, 360)), "original left rotation control turns exactly once");
                    heading = Preview().Heading; await Click(Button("CharacterRotateRight")); Check(Mathf.IsEqualApprox(Preview().Heading, Mathf.PosMod(heading + 30, 360)), "original right rotation control turns exactly once");
                    heading = Preview().Heading; await Click(View("UnityLegacyRoleCreatorForm").Component<Button>("$RoleModel")!); Check(Mathf.IsEqualApprox(Preview().Heading, Mathf.PosMod(heading + 30, 360)), "original model hit area rotates the preview exactly once");
                    await CheckPreviewFraming();
                    foreach (var name in new[] { "SelectMenPai", "SelectCareer", "SelectTiXing", "MenPaiMiaoSu", "RotationRole" })
                    {
                        var label = View("UnityLegacyRoleCreatorForm").Component<Label>(name)!;
                        Check(label.GetThemeFontSize("font_size") * label.Scale.Y >= 22, $"source creator heading stays readable: {name} font={label.GetThemeFontSize("font_size")} scale={label.Scale} size={label.Size}");
                    }
                    Check(_creates == 0 && _selects == _logouts, "preview rotation sends no creation or selection intent");
                    if (cycle == 0) await Capture("creator-" + size.X);
                    await Click(Button("CharacterCreateBack")); Check(SourceRolePreview.LivePreviews == 0 && SourceRolePreview.LiveCachedModels == 0 && RenderEntries() == baseline, "cancel empty creator releases model cache and ordering entries");
                    _stage = $"selector-{size.X}-cycle-{cycle + 1}";
                    _ui.ShowCharacters([_character], "synthetic-preview-probe"); await Frames(8); Check(Preview().IsPreviewReady, "selector displays original allowed appearance");
                    heading = Preview().Heading; await Click(View("UnityLegacyRoleSelectorForm").Component<Button>("$RoleModel")!); Check(Mathf.IsEqualApprox(Preview().Heading, Mathf.PosMod(heading + 30, 360)), "selector model hit area rotates the preview exactly once");
                    await CheckPreviewFraming();
                    CheckCells();
                    if (cycle == 0) await Capture("selector-" + size.X);
                    _ui.ShowSourceLoading(.2f, "合成载入中断"); await Frames(); _ui.ShowCharacters([_character], "synthetic-preview-probe"); await Frames();
                    Check(SourceRolePreview.LivePreviews == 1 && SourceRolePreview.LiveCachedModels == 1, "load cancellation replaces the old selector preview");
                    await Click(Button("OpenCharacterCreate")); await Frames(6); Check(SourceRolePreview.LivePreviews == 1, "create from selector replaces rather than retains preview");
                    await Click(Button("CharacterCreateBack")); await Frames(6); Check(SourceRolePreview.LivePreviews == 1, "back restores one selector preview");
                    int beforeSelect = _selects; await Click(Button("EnterSelectedCharacter")); Check(_selects == beforeSelect + 1, "retained enter button sends one server selection intent");
                    _stage = $"hud-{size.X}-cycle-{cycle + 1}";
                    _ui.ShowAdventureWorld(new BusinessActorState { CharacterId = 7, Name = _character.Name, Level = 1, Adventure = new() { CharacterId = 7, AppearanceId = 1011, Gender = "male", Hp = 73, MaxHp = 100, Experience = 4 } }); await Frames();
                    Check(SourceRolePreview.LivePreviews == 0 && SourceRolePreview.LiveCachedModels == 0 && RenderEntries() == baseline, "world entry retires all preview resources");
                    var hud = View("UnityMainWindow");
                    foreach (var name in new[] { "$ActivityShowBtn" }) Check(hud.Component<SourcePrefabImage>(name)?.Visible == false, "unbound placeholder hidden: " + name);
                    Check(hud.Component<SourcePrefabImage>("$taskBtn")?.IsVisibleInTree() == true, "journal uses visible retained quest artwork");
                    Check(hud.At<SourcePrefabImage>("$HongQi/bg")?.Visible == false && hud.Component<SourcePrefabImage>("$HongQi")?.Visible == true, "HongQi placeholder is hidden while original feature artwork remains");
                    Check(hud.Component<Label>("$hpLbl")!.Text == "73/100" && Math.Abs(hud.At<SourcePrefabImage>("$myHpSlider/fg")!.Fill - .73f) < .001, "HP remains server bound");
                    Check(hud.At<SourcePrefabImage>("$myHpSlider/bg")!.Modulate == new Color(.18f, .18f, .18f, 1), "NEW HP backdrop adapter is dimmed independently of the server fill");
                    Check(hud.Component<Label>("$mpLbl")!.Text == "内力未开放" && hud.At<SourcePrefabImage>("$myMpSlider/bg")!.Visible == false, "unbound MP never appears full");
                    Check(hud.Component<Label>("$JlLbl")!.Text == "精力未开放" && hud.At<SourcePrefabImage>("$myJlSlider/bg")!.Visible == false, "unbound JL never appears full");
                    foreach (var path in new[] { "$myMpSlider/fg", "$myJlSlider/fg", "$expSlider/Foreground" }) Check(hud.At<SourcePrefabImage>(path)!.Fill == 0, "unsent fraction stays unfilled: " + path);
                    if (cycle == 0) await Capture("hud-" + size.X);
                    _ui.ShowCharacters([_character], "synthetic-preview-probe"); await Frames(); int beforeLogout = _logouts; await Click(Button("CharacterLogoutButton")); Check(_logouts == beforeLogout + 1, "retained logout button sends one logout intent"); _ui.ShowLogin(); await Frames();
                    Check(SourceRolePreview.LivePreviews == 0 && SourceRolePreview.LiveCachedModels == 0 && RenderEntries() == baseline, "logout releases preview resources");
                    GC.Collect(); GC.WaitForPendingFinalizers(); await Frames();
                    _releasedResources.Add(Performance.GetMonitor(Performance.Monitor.ObjectResourceCount));
                }
            }
            Check(_releasedResources[^1] <= _releasedResources[0] + 16, "native resources remain bounded across repeated source forms");
            GD.Print("ORIGINAL_PLAYER_UI_RESOURCES " + string.Join(",", _releasedResources));
            _ui.ShowCharacters([_character with { AppearanceId = 2011, Gender = "female" }], "synthetic-preview-probe"); await Frames();
            Check(SourceRolePreview.LivePreviews == 0, "unsupported appearance is not replaced by male 1011");
            _ui.QueueFree(); await Frames();
            GD.Print($"ORIGINAL_PLAYER_UI_PROBE PASS checks={_checks} cycles=9 pointerClicks={_pointerClicks} synthetic=true TCP=false"); GetTree().Quit();
        }
        catch (Exception error)
        {
            GD.PushError("ORIGINAL_PLAYER_UI_PROBE FAIL stage=" + _stage + " " + error);
            try { await Capture("failure-" + _stage); } catch (Exception captureError) { GD.Print("ORIGINAL_PLAYER_UI_CAPTURE_FAILED " + captureError.Message); }
            GetTree().Quit(1);
        }
    }
    private void CheckCells()
    {
        var labels = Walk(_ui).OfType<Label>().Where(x => x.HasMeta("character_text_cell") && x.IsVisibleInTree()).ToArray();
        foreach (var label in labels)
        {
            var cell = label.GetMeta("character_text_cell").AsRect2(); var box = label.GetTransform() * new Rect2(Vector2.Zero, label.Size);
            Check(cell.Grow(.5f).Encloses(box), "bounded source text: " + label.GetParent().Name);
            if (label.HasMeta("character_ellipsized_name"))
            {
                float pixels = label.GetThemeFontSize("font_size") * label.GetGlobalTransform().Y.Length();
                Check(pixels >= 14, $"selector name stays at least 14 rendered pixels at viewport {GetViewport().GetVisibleRect().Size}: {pixels}");
                Check(label.ClipText && label.TextOverrunBehavior == TextServer.OverrunBehavior.TrimEllipsis, "long selector name uses bounded ellipsis");
                Check(label.Text == _character.Name && label.TooltipText == _character.Name, "long selector name retains its full source text and tooltip");
            }
        }
        var details = View("UnityLegacyRoleSelectorForm").Object("Info")!;
        Check(SourcePrefabView.ChildComponent<Label>(details, "$RoleName")!.Text == _character.Name, "selected character details retain the full name");
        var fields = new[] { "$RoleName", "$RoleCareer", "$RoleLevel", "$RoleMap", "$time", "$ip", "$expLbl" }.Select(n => SourcePrefabView.ChildComponent<Label>(details, n)!).ToArray();
        for (int i = 0; i < fields.Length; i++) for (int j = i + 1; j < fields.Length; j++) Check(!fields[i].GetGlobalRect().Intersects(fields[j].GetGlobalRect()), "selector value fields do not overlap");
    }
    private static int RenderEntries() => ((System.Collections.IDictionary)typeof(SourceRenderOrder).GetField("Entries", BindingFlags.Static | BindingFlags.NonPublic)!.GetValue(null)!).Count;
    private async Task CheckPreviewFraming()
    {
        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        var viewport = Walk(Preview()).OfType<SubViewport>().Single();
        using var image = viewport.GetTexture().GetImage(); var used = image.GetUsedRect();
        GD.Print($"ORIGINAL_PLAYER_UI_PREVIEW stage={_stage} pixels={used} viewport={viewport.Size}");
        Check(used.Size.X > 40 && used.Size.Y > 100, "original preview has visible rendered body pixels");
        Check(used.Position.X > 3 && used.Position.Y > 3 && used.End.X < viewport.Size.X - 3 && used.End.Y < viewport.Size.Y - 3, "complete preview pose fits without touching viewport edges");
    }
    private static IEnumerable<Node> Walk(Node node) { yield return node; foreach (var child in node.GetChildren()) foreach (var item in Walk(child)) yield return item; }
    private SourceRolePreview Preview() => Walk(_ui).OfType<SourceRolePreview>().Single(x => x.IsInsideTree());
    private SourcePrefabView View(string name) => Walk(_ui).OfType<SourcePrefabView>().Single(x => x.Name == name);
    private Button Button(string name) => Walk(_ui).OfType<Button>().Single(x => x.Name == name);
    private void Check(bool value, string message) { if (!value) throw new InvalidOperationException(message); _checks++; }
    private async Task Frames(int count = 3) { for (int i = 0; i < count; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
    private async Task Click(Button button)
    {
        string name = button.Name; int delivered = 0; void Count() => delivered++;
        // The original right arrow has a rotated parent. Transform its local
        // center; GetGlobalRect is only valid for unrotated Controls.
        var position = button.GetGlobalTransform() * (button.Size / 2); Check(button.IsVisibleInTree() && !button.Disabled && GetViewport().GetVisibleRect().HasPoint(position), "interactive source control: " + name);
        button.Pressed += Count;
        GD.Print($"ORIGINAL_PLAYER_UI_POINTER stage={_stage} button={name} position={position}");
        GetViewport().GuiReleaseFocus(); GetViewport().PushInput(new InputEventMouseMotion { Position = position, GlobalPosition = position }, true);
        GetViewport().PushInput(new InputEventMouseButton { Position = position, GlobalPosition = position, ButtonIndex = MouseButton.Left, ButtonMask = MouseButtonMask.Left, Pressed = true }, true); await Frames();
        GetViewport().PushInput(new InputEventMouseButton { Position = position, GlobalPosition = position, ButtonIndex = MouseButton.Left, Pressed = false }, true); await Frames();
        if (GodotObject.IsInstanceValid(button)) button.Pressed -= Count;
        Check(delivered == 1, "one real pointer press reaches source control: " + name); _pointerClicks++;
    }
    private async Task Capture(string name)
    {
        string folder = System.Environment.GetEnvironmentVariable("ORIGINAL_PLAYER_UI_CAPTURE") ?? ""; if (folder == "") return;
        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        using var image = GetViewport().GetTexture().GetImage();
        Check(image.SavePng(System.IO.Path.Combine(folder, name + ".png")) == Error.Ok, "saved screenshot: " + name);
    }
}
