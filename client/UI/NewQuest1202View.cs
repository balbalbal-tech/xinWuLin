using Godot;

namespace Jianxia2.Client.UI;

/// <summary>Original TaskForm artwork/layout with a NEW presentation-only snapshot adapter.</summary>
public partial class NewQuest1202View : Control
{
    private readonly NewQuest1202ViewModel _model = new();
    private Button? _accept, _submit;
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

    public void Show(NewQuest1202ViewSnapshot snapshot, Action<NewQuest1202ViewIntent>? intentSink = null)
    {
        // Rebuild must not emit Closed and cancel the newly supplied server snapshot.
        ClearPanel(); _model.Close(); NewQuest1202Assets.Ensure();
        _model.Show(snapshot, intentSink is not null);
        long generation = _model.Generation;
        try
        {
            MouseFilter = MouseFilterEnum.Stop;
            var panel = SourcePrefabView.Create(this, "LegacyTaskForm", true);
            panel.Name = "NewQuest1202SourcePanel"; panel.ShowRoot(); panel.SetLegacyLayerOffset(1000);
            panel.SetMeta("new_quest1202_mode", snapshot.Mode.ToString());
            panel.SetMeta("new_quest1202_source_row_sha256", snapshot.SourceQuestRowSha256);
            panel.SetMeta("new_quest1202_mode_id", snapshot.ModeId);
            panel.SetMeta("new_quest1202_map_epoch", snapshot.Scope.MapEpoch);
            panel.SetMeta("new_quest1202_quest_revision", snapshot.Scope.StoreRevision);
            panel.SetMeta("new_quest1202_source_trace", NewQuest1202ViewSource.Trace);
            panel.SetMeta("new_quest1202_description_source_missing", true);
            panel.SetText("$taskName", NewQuest1202ViewSource.Name);
            Rich(panel, "$taskTarget", _model.TargetText, "NewQuest1202Target");
            Rich(panel, "$taskDes", _model.DescriptionText, "NewQuest1202Description");
            Rich(panel, "$taskexp", _model.RewardText, "NewQuest1202Reward");
            // The pinned source quest has no item reward: no synthesized item or fake icon.
            panel.SetVisible("$awardGrid?", false);
            var help = panel.Component<Button>("$helpBtn") ?? throw Missing("help");
            help.Disabled = true; help.TooltipText = "原任务帮助执行未恢复；本页不执行源指令";
            foreach (string closeName in new[] { "$closeBtn", "$backBtn" })
                if (panel.Bind(closeName, () => { if (IsOpen && _model.Generation == generation) Close(); },
                    closeName == "$closeBtn" ? "NewQuest1202Close" : "NewQuest1202Back") is null) throw Missing(closeName);
            _accept = BindAction(panel, "$taskInBtn", "NewQuest1202Accept", NewQuest1202ViewAction.Accept, generation, intentSink);
            _submit = BindAction(panel, "$FinishBtn", "NewQuest1202Submit", NewQuest1202ViewAction.Submit, generation, intentSink);
            // These two original buttons occupy the same authored position. Visibility is presentation only;
            // phase NEVER grants action authority (the model requires an explicit scoped server capability).
            bool showSubmit = snapshot.ServerStateConfirmed && snapshot.Phase != NewQuest1202ViewPhase.NotAccepted;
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
            if (panel.MakePanelScroll(scroll, "NewQuest1202TextScroll") is null) throw Missing("clip");
            RefreshActions();
        }
        catch { _model.Close(); ClearPanel(); throw; }
    }

    private static void Rich(SourcePrefabView panel, string sourceName, string text, string qaName)
    {
        var rich = panel.SetRichText(sourceName, text.Replace("\\n", "\n"), "NpcName", "PlayerName") ?? throw Missing(sourceName);
        rich.Name = qaName;
    }
    private Button BindAction(SourcePrefabView panel, string sourceName, string name, NewQuest1202ViewAction action,
        long generation, Action<NewQuest1202ViewIntent>? sink)
    {
        var button = panel.Component<Button>(sourceName) ?? throw Missing(sourceName);
        button.Name = name; button.MouseFilter = MouseFilterEnum.Stop;
        button.SetMeta("new_quest1202_action", action.ToString());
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
        foreach (var pair in new[] { (_accept, NewQuest1202ViewAction.Accept), (_submit, NewQuest1202ViewAction.Submit) })
            if (pair.Item1 is { } button && GodotObject.IsInstanceValid(button))
            {
                string blocked = _model.BlockReason(pair.Item2);
                button.Disabled = blocked != "";
                button.TooltipText = blocked == "" ? "NEW 服务端能力允许发送意图；仍须服务器持久化确认" : blocked;
            }
    }
    public void SetPending(bool pending) { _model.SetPending(pending); RefreshActions(); }
    public bool RequireCurrentScope(NewQuest1202ViewScope current)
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
        foreach (var child in GetChildren().OfType<SourcePrefabView>().ToArray())
        { child.Hide(); RemoveChild(child); child.QueueFree(); }
    }
    private static InvalidDataException Missing(string part) => new("NEW quest1202 original TaskForm resource/control unavailable: " + part);
}
