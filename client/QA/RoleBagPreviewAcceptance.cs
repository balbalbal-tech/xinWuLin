using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Client.World;
using Jianxia2.Client.Business;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.QA;

// Explicit presentation fixture: no accounts, network, saves or gameplay changes.
public partial class RoleBagPreviewAcceptance : Node
{
    private GameUi _ui = null!;
    private readonly List<string> _checks = [];
    private string _output = "";
    private static IEnumerable<Node> Walk(Node n) { yield return n; foreach (var c in n.GetChildren()) foreach (var d in Walk(c)) yield return d; }
    private SourceRolePreview Preview() => Walk(_ui).OfType<SourceRolePreview>().Single(p => !p.IsQueuedForDeletion());
    private SourcePrefabView Bag() => Walk(_ui).OfType<SourcePrefabView>().Single(p => p.Name == "UnityLegacyRoleBagForm" && !p.IsQueuedForDeletion());
    private static int OrderingEntries() => ((System.Collections.IDictionary)typeof(SourceRenderOrder).GetField("Entries", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)!.GetValue(null)!).Count;
    private void Check(bool value, string message) { if (!value) throw new InvalidDataException(message); _checks.Add(message); GD.Print("ROLE_BAG_PREVIEW_CHECK " + message); }
    private async Task Frames() { for (int i = 0; i < 4; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
    private static AdventurePlayerSummary Identity(uint id, uint appearance, string gender, long revision = 1) => new() { CharacterId = id, CharacterGeneration = 1, AppearanceId = appearance, Gender = gender, Revision = revision, Hp = 100, MaxHp = 100 };
    private void Enter(AdventurePlayerSummary identity) => _ui.ShowAdventureWorld(new BusinessActorState { CharacterId = identity.CharacterId, Generation = identity.CharacterGeneration, Name = "预览展示测试", Level = 8, Adventure = identity });
    private void Open() => _ui.ShowStarterInventory(new StarterStoryState(1, 1, 20, 8, 146, 850, 64, 0, 1000, 16, 0, [], [], 1, "preview-fixture", "preview-fixture"), new StarterStoryInventoryContext("preview-fixture", 1, 1, 20, long.MaxValue));
    private async Task Click(Button button)
    {
        var position = button.GetGlobalTransformWithCanvas() * (button.Size / 2);
        Check(GetViewport().GetVisibleRect().HasPoint(position), "original preview collider is on screen");
        GetViewport().GuiReleaseFocus();
        GetViewport().PushInput(new InputEventMouseMotion { Position = position, GlobalPosition = position }, true);
        GetViewport().PushInput(new InputEventMouseButton { Position = position, GlobalPosition = position, ButtonIndex = MouseButton.Left, ButtonMask = MouseButtonMask.Left, Pressed = true }, true); await Frames();
        GetViewport().PushInput(new InputEventMouseButton { Position = position, GlobalPosition = position, ButtonIndex = MouseButton.Left, Pressed = false }, true); await Frames();
    }
    private async Task CheckPixels(string name)
    {
        if (DisplayServer.GetName() == "headless") return;
        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        using var image = Walk(Preview()).OfType<SubViewport>().Single().GetTexture().GetImage();
        var occupied = image.GetUsedRect();
        Check(occupied.Size.X > 8 && occupied.Size.Y > 40, "rendered original pixels " + name);
        Check(occupied.Position.X > 1 && occupied.Position.Y > 1 && occupied.End.X < image.GetWidth() - 1 && occupied.End.Y < image.GetHeight() - 1, "full model inside transparent margins " + name);
        Check(image.GetPixel(0,0).A == 0 && image.GetPixel(image.GetWidth()-1,image.GetHeight()-1).A == 0, "transparent viewport corners " + name);
        if (_output.Length > 0) Check(image.SavePng(Path.Combine(_output, name + "-alpha.png")) == Error.Ok, "alpha capture " + name);
    }
    private async Task Capture(string name)
    {
        if (_output.Length == 0 || DisplayServer.GetName() == "headless") return;
        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        using var image = GetViewport().GetTexture().GetImage();
        Check(image.SavePng(Path.Combine(_output, name + ".png")) == Error.Ok, "capture " + name);
    }
    private void Exact(uint appearance, string gender)
    {
        var preview = Preview(); var actor = Walk(preview).OfType<ActorView>().Single();
        Check(preview.IsPreviewReady && actor.ModelPath == AdventureAvatarAssets.Model(appearance, gender), "exact selected " + gender + " original model");
        AdventureAvatarAssets.VerifyLoaded(actor, appearance, gender);
        Check(SourceRolePreview.LivePreviews == 1 && SourceRolePreview.LiveCachedModels == 1, "one preview and one cache");
        Check(Walk(preview).OfType<SubViewport>().Single().OwnWorld3D && Walk(preview).OfType<SubViewport>().Single().TransparentBg, "isolated transparent viewport");
        Check(actor.CurrentClip.EndsWith("idle"), "original idle animation");
    }
    public override async void _Ready()
    {
        try
        {
            _output = OS.GetEnvironment("ROLE_BAG_PREVIEW_OUTPUT"); if (_output.Length > 0) Directory.CreateDirectory(_output);
            GetTree().Root.Size = new(1440, 900); GetTree().Root.ContentScaleSize = new(1440, 900); GetTree().Root.ContentScaleMode = Window.ContentScaleModeEnum.CanvasItems;
            _ui = new GameUi { BusinessUiEnabled = true, AdventureUiEnabled = true }; AddChild(_ui); await Frames();
            foreach (var identity in new[] { Identity(1, 1011, "male"), Identity(2, 10212, "female") })
            {
                Enter(identity); Open(); await Frames(); Exact(identity.AppearanceId, identity.Gender);
                Check(Bag().SourcePath == "Assets/Resources/RoleBagForm.prefab", "original panel retained");
                Check(Bag().Object("$RoleModel")!.GetMeta("unity_file_id").AsString() == "1974285216377724", "original role anchor retained");
                var bounds = Preview().GetGlobalRect();
                foreach (var field in new[] { "$PresentExpLabel", "$NeedExpLabel", "$ManuallevelupBtn", "$CharmLabel" })
                { var c = Bag().Component<Control>(field); if (c is not null) Check(!bounds.Intersects(c.GetGlobalRect()), "no preview overlap " + field); }
                if (Bag().Object("$EquipGrid?") is { } equipment)
                    foreach (var slot in equipment.GetChildren().OfType<Control>().Where(c => c.HasMeta("unity_name")))
                        if (slot.GetChildren().OfType<Button>().FirstOrDefault() is { } equipmentButton)
                            Check(!bounds.Intersects(equipmentButton.GetGlobalRect()), "no preview overlap equipment " + slot.GetMeta("unity_name").AsString());
                await Capture(identity.Gender + "-1440x900");
                for (int angle = 0; angle < 12; angle++) { await CheckPixels(identity.Gender + "-angle-" + angle * 30); Preview().Rotate(30); await Frames(); }
                var button = Bag().Component<Button>("$RoleModel")!; float heading = Preview().Heading; await Click(button);
                Check(Preview().Heading == Mathf.PosMod(heading + 30, 360), "NEW click rotation adapter");
                await Frames(); await Capture(identity.Gender + "-rotated");
                Bag().Visible = false; await Frames();
                Check(Walk(Preview()).OfType<SubViewport>().Single().RenderTargetUpdateMode == SubViewport.UpdateMode.Disabled, "hidden panel pauses rendering");
                Bag().Visible = true; await Frames();
                Check(Walk(Preview()).OfType<SubViewport>().Single().RenderTargetUpdateMode == SubViewport.UpdateMode.Always, "reshown panel resumes one preview");
                var before = Preview().RenderSize; GetTree().Root.Size = new(1024, 768); GetTree().Root.ContentScaleSize = new(1024, 768); await Frames();
                Check(Preview().RenderSize != before && Preview().RenderSize.X > 0, "responsive viewport pixel size");
                await Capture(identity.Gender + "-1024x768"); await CheckPixels(identity.Gender + "-1024x768");
                GetTree().Root.Size = new(1920, 1080); GetTree().Root.ContentScaleSize = new(1920, 1080); await Frames(); await Capture(identity.Gender + "-1920x1080"); await CheckPixels(identity.Gender + "-1920x1080");
                for (int i = 0; i < 6; i++) { _ui.CloseModal(); Check(SourceRolePreview.LivePreviews == 0 && SourceRolePreview.LiveCachedModels == 0, "synchronous close release"); Check(OrderingEntries() == 0, "synchronous render ordering cleanup"); Open(); Exact(identity.AppearanceId, identity.Gender); }
                _ui.UpdateAdventurePlayer(Identity(99, 1011, "male", 999)); Exact(identity.AppearanceId, identity.Gender);
                Check(Preview().GetMeta("gender").AsString() == identity.Gender, "late other-character update ignored");
                _ui.ShowLogin(); Check(SourceRolePreview.LivePreviews == 0 && SourceRolePreview.LiveCachedModels == 0, "logout immediate cleanup"); await Frames();
                Enter(identity); Open(); await Frames(); Exact(identity.AppearanceId, identity.Gender); Check(Preview().Heading == 180, "relogin fresh preview heading"); _ui.CloseModal();
                GetTree().Root.Size = new(1440, 900); GetTree().Root.ContentScaleSize = new(1440, 900);
            }
            Enter(Identity(3, 1011, "male")); Open(); await Frames();
            _ui.UpdateAdventurePlayer(Identity(3, 10212, "female", 2)); await Frames(); Exact(10212, "female");
            _ui.UpdateAdventurePlayer(Identity(3, 1011, "male", 1)); Exact(10212, "female"); Check(true, "same-character newer selection replaces; stale revision ignored");
            _ui.UpdateAdventurePlayer(Identity(3, 99999, "unknown", 3)); await Frames();
            Check(SourceRolePreview.LivePreviews == 0 && Bag().Component<Button>("$RoleModel")!.Disabled, "unsupported selection has no fabricated fallback model");
            _ui.CloseModal();
            _ui.ShowCharacters([new CharacterSummary { Id=4, Name="选择女侠", Gender="female", AppearanceId=10212, Level=1, MapId=100, Archetype="adventure" }], "presentation-fixture"); await Frames();
            Check(SourceRolePreview.LivePreviews == 1, "selector owns only its preview");
            Enter(Identity(4, 10212, "female")); Open(); await Frames(); Exact(10212, "female");
            Check(true, "selector to world bag has no hidden duplicate preview");
            _ui.CloseModal(); _ui.QueueFree(); await Frames(); Check(SourceRolePreview.LivePreviews == 0 && SourceRolePreview.LiveCachedModels == 0, "final all preview resources released"); Check(OrderingEntries() == 0, "final no retained render mesh entries");
            if (_output.Length > 0) File.WriteAllText(Path.Combine(_output, "report.json"), JsonSerializer.Serialize(new { Passed = true, Scope = "presentation fixture; no network/account/save evidence", Rendered = DisplayServer.GetName() != "headless", Checks = _checks }, new JsonSerializerOptions { WriteIndented = true }));
            GD.Print("ROLE_BAG_PREVIEW_PASS checks=" + _checks.Count); GetTree().Quit();
        }
        catch (Exception e) { GD.PushError("ROLE_BAG_PREVIEW_FAIL " + e); GetTree().Quit(1); }
    }
}
