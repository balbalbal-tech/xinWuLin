using Godot;

namespace Jianxia2.Client.UI;

/// <summary>Original TaskForm artwork/layout with a NEW presentation-only snapshot adapter.</summary>
public partial class NewQuest1203View : Control
{
    private readonly NewQuest1203ViewModel _model = new();
    private Button? _accept, _submit;
    private Label? _replacementNotice;
    public bool IsOpen => _model.IsOpen;
    public event Action? Closed;
    public override void _Ready() { Ui.Fill(this); MouseFilter = MouseFilterEnum.Ignore; }
    public override void _ExitTree() { _model.Close(); _accept = _submit = null; }
    public override void _Process(double delta) { if (IsOpen) RefreshActions(); }
    public override void _UnhandledKeyInput(InputEvent input)
    {
        if (IsOpen && input is InputEventKey { Pressed: true, Echo: false, Keycode: Key.Escape })
        { Close(); GetViewport().SetInputAsHandled(); }
    }

    public void Show(NewQuest1203ViewSnapshot snapshot, Action<NewQuest1203ViewIntent>? intentSink = null)
    {
        // Rebuild must not emit Closed and cancel the newly supplied server snapshot.
        ClearPanel(); _model.Close(); NewQuest1203Assets.Ensure();
        _model.Show(snapshot, intentSink is not null);
        long generation = _model.Generation;
        try
        {
            MouseFilter = MouseFilterEnum.Stop;
            _replacementNotice = new Label { Name="NewQuest1203ReplacementNotice", Text=NewQuest1203ViewSource.ReplacementNotice,
                Theme=Ui.MakeTheme(), ZIndex=1200, MouseFilter=MouseFilterEnum.Ignore,
                HorizontalAlignment=HorizontalAlignment.Center, AutowrapMode=TextServer.AutowrapMode.WordSmart };
            AddChild(_replacementNotice); _replacementNotice.SetAnchorsAndOffsetsPreset(LayoutPreset.TopWide);
            _replacementNotice.OffsetLeft=12; _replacementNotice.OffsetRight=-12;
            _replacementNotice.OffsetTop=48; _replacementNotice.OffsetBottom=104;
            _replacementNotice.AddThemeFontSizeOverride("font_size",18);
            var panel = SourcePrefabView.Create(this, "LegacyTaskForm", true);
            panel.Name = "NewQuest1203SourcePanel"; panel.ShowRoot(); panel.SetLegacyLayerOffset(1000);
            panel.SetMeta("new_quest1203_mode", snapshot.Mode.ToString());
            panel.SetMeta("new_quest1203_source_row_sha256", snapshot.SourceQuestRowSha256);
            panel.SetMeta("new_quest1203_policy_id", snapshot.PolicyId);
            panel.SetMeta("new_quest1203_map_epoch", snapshot.Scope.MapEpoch);
            panel.SetMeta("new_quest1203_quest_revision", snapshot.Scope.StoreRevision);
            panel.SetMeta("new_quest1203_target_kind", snapshot.Scope.TargetKind.ToString());
            panel.SetMeta("new_quest1203_explicit_explore_notice", NewQuest1203ViewSource.ExplicitHeading);
            panel.SetMeta("new_quest1203_source_trace", NewQuest1203ViewSource.Trace);
            panel.SetMeta("new_quest1203_description_source_missing", true);
            panel.SetText("$taskName", NewQuest1203ViewSource.Name);
            Rich(panel, "$taskTarget", _model.TargetText, "NewQuest1203Target");
            Rich(panel, "$taskDes", _model.DescriptionText, "NewQuest1203Description");
            Rich(panel, "$taskexp", _model.RewardText, "NewQuest1203Reward");
            // The pinned source quest has no item reward: no synthesized item or fake icon.
            panel.SetVisible("$awardGrid?", false);
            var help = panel.Component<Button>("$helpBtn") ?? throw Missing("help");
            help.Disabled = true; help.TooltipText = "原任务帮助执行未恢复；本页不执行源指令";
            foreach (string closeName in new[] { "$closeBtn", "$backBtn" })
                if (panel.Bind(closeName, () => { if (IsOpen && _model.Generation == generation) Close(); },
                    closeName == "$closeBtn" ? "NewQuest1203Close" : "NewQuest1203Back") is null) throw Missing(closeName);
            var primary = NewQuest1203ViewModel.ActionFor(snapshot.Scope.TargetKind);
            _accept = BindAction(panel, "$taskInBtn", primary == NewQuest1203ViewAction.Explore ? "NewQuest1203Explore" : "NewQuest1203Accept", primary, generation, intentSink);
            if (primary == NewQuest1203ViewAction.Explore)
            {
                // Retain original button artwork; replace its authored child label, not an overlapping Button.Text.
                var caption = panel.At<Label>("$taskInBtn/Label") ?? throw Missing("explore-caption");
                caption.Name = "NewQuest1203ExploreCaption";
                caption.Position = new Vector2(-90, -24); caption.Size = new Vector2(180, 48);
                caption.AddThemeFontSizeOverride("font_size", 12);
                SourcePrefabView.SetSourceText(caption, NewQuest1203ViewSource.ExploreButton);
                _accept.SetMeta("new_explicit_button_text", NewQuest1203ViewSource.ExploreButton);
            }
            _submit = BindAction(panel, "$FinishBtn", "NewQuest1203Submit", NewQuest1203ViewAction.Submit, generation, intentSink);
            // These two original buttons occupy the same authored position. Visibility is presentation only;
            // phase NEVER grants action authority (the model requires an explicit scoped server capability).
            bool showSubmit = primary == NewQuest1203ViewAction.Submit;
            panel.SetVisible("$taskInBtn", !showSubmit); panel.SetVisible("$FinishBtn", showSubmit);
            string[] groups = ["tasknametitle", "tasktargettitle", "taskdesctitle", "taskprizestitle"];
            float previousBottom = float.NegativeInfinity;
            foreach (string name in groups)
            {
                var group = panel.Object(name) ?? throw Missing(name);
                var bounds = SourcePrefabView.VisibleWidgetBounds(group);
                if (group.Position.Y + bounds.Position.Y < previousBottom)
                    group.Position = new(group.Position.X, previousBottom - bounds.Position.Y);
                previousBottom = group.Position.Y + bounds.End.Y;
            }
            var scroll = panel.Object("Scroll View") ?? throw Missing("scroll");
            if (panel.MakePanelScroll(scroll, "NewQuest1203TextScroll") is null) throw Missing("clip");
            RefreshActions();
        }
        catch { _model.Close(); ClearPanel(); throw; }
    }

    private static void Rich(SourcePrefabView panel, string sourceName, string text, string qaName)
    {
        var rich = panel.SetRichText(sourceName, text.Replace("\\n", "\n"), "NpcName", "PlayerName") ?? throw Missing(sourceName);
        rich.Name = qaName;
    }
    private Button BindAction(SourcePrefabView panel, string sourceName, string name, NewQuest1203ViewAction action,
        long generation, Action<NewQuest1203ViewIntent>? sink)
    {
        var button = panel.Component<Button>(sourceName) ?? throw Missing(sourceName);
        button.Name = name; button.MouseFilter = MouseFilterEnum.Stop;
        button.SetMeta("new_quest1203_action", action.ToString());
        button.Pressed += () =>
        {
            if (!IsOpen || generation != _model.Generation || sink is null || !GodotObject.IsInstanceValid(button) ||
                !button.IsVisibleInTree() || button.Disabled || !_model.TryIntent(generation, action, out var intent)) return;
            RefreshActions(); sink(intent!);
        };
        return button;
    }
    private void RefreshActions()
    {
        foreach (var pair in new[] { (_accept, _model.PrimaryAction), (_submit, NewQuest1203ViewAction.Submit) })
            if (pair.Item1 is { } button && GodotObject.IsInstanceValid(button))
            {
                string blocked = _model.BlockReason(pair.Item2);
                button.Disabled = blocked != "";
                button.TooltipText = blocked == "" ? "NEW 服务端能力允许发送意图；仍须服务器持久化确认" : blocked;
            }
    }
    public void SetPending(bool pending) { _model.SetPending(pending); RefreshActions(); }
    public bool RequireCurrentScope(NewQuest1203ViewScope current)
    {
        if (_model.MatchesScope(current)) return true;
        Close(); return false;
    }
    public void Close()
    {
        bool wasOpen = _model.Close(); ClearPanel(); if (wasOpen) Closed?.Invoke();
    }
    public void ResetSession() { Close(); _model.ResetSession(); }
    private void ClearPanel()
    {
        MouseFilter = MouseFilterEnum.Ignore; _accept = _submit = null;
        if (_replacementNotice is not null) { _replacementNotice.Hide(); RemoveChild(_replacementNotice); _replacementNotice.QueueFree(); _replacementNotice=null; }
        foreach (var child in GetChildren().OfType<SourcePrefabView>().ToArray())
        { child.Hide(); RemoveChild(child); child.QueueFree(); }
    }
    private static InvalidDataException Missing(string part) => new("NEW quest1203 original TaskForm resource/control unavailable: " + part);
}
