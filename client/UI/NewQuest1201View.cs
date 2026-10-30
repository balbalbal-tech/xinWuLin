using Godot;

namespace Jianxia2.Client.UI;

/// <summary>Original TaskForm artwork/layout with a NEW presentation-only snapshot adapter.</summary>
public partial class NewQuest1201View : Control
{
    private readonly NewQuest1201ViewModel _model = new();
    private Button? _accept, _submit;
    private NewQuest1201ViewAction _completionAction = NewQuest1201ViewAction.Submit;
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

    public void Show(NewQuest1201ViewSnapshot snapshot, Action<NewQuest1201ViewIntent>? intentSink = null)
    {
        // Rebuild must not emit Closed and cancel the newly supplied server snapshot.
        ClearPanel(); _model.Close();
        // Validate the entire admitted snapshot before looking at local resources. A simultaneous
        // missing asset must never hide malformed scope/checkpoint or persistence receipt data.
        _model.Show(snapshot, intentSink is not null);
        try { NewQuest1201Assets.Ensure(); }
        catch (Exception e) when (NewQuest1201PresentationException.IsLocalResourceFailure(e))
        { _model.Close(); ClearPanel(); throw new NewQuest1201PresentationException("TaskForm", e); }
        long generation = _model.Generation;
        try
        {
            MouseFilter = MouseFilterEnum.Stop;
            var panel = SourcePrefabView.Create(this, "LegacyTaskForm", true);
            panel.Name = "NewQuest1201SourcePanel"; panel.ShowRoot(); panel.SetLegacyLayerOffset(1000);
            panel.SetMeta("new_quest1201_mode", snapshot.Mode.ToString());
            panel.SetMeta("new_quest1201_source_row_sha256", snapshot.SourceQuestRowSha256);
            panel.SetMeta("new_quest1201_policy_sha256", snapshot.PolicySha256);
            panel.SetMeta("new_quest1201_map_epoch", snapshot.Scope.MapEpoch);
            panel.SetMeta("new_quest1201_quest_revision", snapshot.Scope.QuestRevision);
            panel.SetMeta("new_quest1201_source_trace", NewQuest1201ViewSource.Trace);
            panel.SetMeta("new_quest1201_description_source_missing", true);
            panel.SetText("$taskName", NewQuest1201ViewSource.Name);
            Rich(panel, "$taskTarget", _model.TargetText, "NewQuest1201Target");
            Rich(panel, "$taskDes", _model.DescriptionText, "NewQuest1201Description");
            Rich(panel, "$taskexp", _model.RewardText, "NewQuest1201Reward");
            // The pinned source quest has no item reward: no synthesized item or fake icon.
            panel.SetVisible("$awardGrid?", false);
            var help = panel.Component<Button>("$helpBtn") ?? throw Missing("help");
            help.Disabled = true; help.TooltipText = "原任务帮助执行未恢复；本页不执行源指令";
            foreach (string closeName in new[] { "$closeBtn", "$backBtn" })
                if (panel.Bind(closeName, () => { if (IsOpen && _model.Generation == generation) Close(); },
                    closeName == "$closeBtn" ? "NewQuest1201Close" : "NewQuest1201Back") is null) throw Missing(closeName);
            _accept = BindAction(panel, "$taskInBtn", "NewQuest1201Accept", NewQuest1201ViewAction.Accept, generation, intentSink);
            // The existing authored action slot also opens the server-issued condition page.
            // Phase selects presentation, never authority: the same scoped capability guard handles both actions.
            _completionAction = snapshot.Phase == NewQuest1201ViewPhase.Active
                ? NewQuest1201ViewAction.BeginTalk : NewQuest1201ViewAction.Submit;
            _submit = BindAction(panel, "$FinishBtn", _completionAction == NewQuest1201ViewAction.BeginTalk
                ? "NewQuest1201BeginTalk" : "NewQuest1201Submit", _completionAction, generation, intentSink);
            if (_completionAction == NewQuest1201ViewAction.BeginTalk)
            {
                var label = panel.At<Label>("$FinishBtn/Label") ?? throw Missing("condition_action_label");
                label.Text = "开始对白";
            }
            // These two original buttons occupy the same authored position. Visibility is presentation only;
            // phase NEVER grants action authority (the model requires an explicit scoped server capability).
            bool showSubmit = snapshot.ServerStateConfirmed && snapshot.Phase != NewQuest1201ViewPhase.NotAccepted;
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
            if (panel.MakePanelScroll(scroll, "NewQuest1201TextScroll") is null) throw Missing("clip");
            RefreshActions();
        }
        catch (Exception e)
        {
            _model.Close(); ClearPanel();
            if (NewQuest1201PresentationException.IsLocalResourceFailure(e)) throw new NewQuest1201PresentationException("TaskForm", e);
            throw;
        }
    }

    private static void Rich(SourcePrefabView panel, string sourceName, string text, string qaName)
    {
        var rich = panel.SetRichText(sourceName, text.Replace("\\n", "\n"), "NpcName", "PlayerName") ?? throw Missing(sourceName);
        rich.Name = qaName;
    }
    private Button BindAction(SourcePrefabView panel, string sourceName, string name, NewQuest1201ViewAction action,
        long generation, Action<NewQuest1201ViewIntent>? sink)
    {
        var button = panel.Component<Button>(sourceName) ?? throw Missing(sourceName);
        button.Name = name; button.MouseFilter = MouseFilterEnum.Stop;
        button.SetMeta("new_quest1201_action", action.ToString());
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
        foreach (var pair in new[] { (_accept, NewQuest1201ViewAction.Accept), (_submit, _completionAction) })
            if (pair.Item1 is { } button && GodotObject.IsInstanceValid(button))
            {
                string blocked = _model.BlockReason(pair.Item2);
                button.Disabled = blocked != "";
                button.TooltipText = blocked == "" ? "NEW 服务端能力允许发送意图；仍须服务器持久化确认" : blocked;
            }
    }
    public void SetPending(bool pending) { _model.SetPending(pending); RefreshActions(); }
    public bool RequireCurrentScope(NewQuest1201ViewScope current)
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
    private static InvalidDataException Missing(string part) => new("NEW quest1201 original TaskForm resource/control unavailable: " + part);
}
