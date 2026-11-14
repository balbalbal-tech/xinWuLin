using Godot;
namespace Jianxia2.Client.UI;

/// <summary>Original DialogueForm frame/text with explicit NEW condition-confirmation lifecycle, never a source-preview executor.</summary>
public partial class NewQuest1201ConditionDialogueView : Control
{
    private readonly NewQuest1201ConditionModel model = new();
    private Action<NewQuest1201TalkAckIntent>? ackSink;
    private Action<NewQuest1201TalkCancelIntent>? cancelSink;
    private Button? complete, keyboardClose;
    private RichTextLabel? body;
    private ulong mountedFrame;
    public bool IsOpen => model.IsOpen;
    public bool Pending => model.Pending;
    public event Action<NewQuest1201DialogueDismissal>? Closed;
    public override void _Ready() { Ui.Fill(this); MouseFilter = MouseFilterEnum.Ignore; }
    public override void _ExitTree() { Dismiss(NewQuest1201DialogueDismissal.Unavailable); }
    public override void _Notification(int what)
    {
        // Regaining focus does not reopen or confirm the old page.
        if (what == NotificationApplicationFocusOut && IsOpen) Dismiss(NewQuest1201DialogueDismissal.FocusLost);
    }
    public override void _UnhandledKeyInput(InputEvent input)
    {
        if (IsOpen && input is InputEventKey { Pressed: true, Echo: false, Keycode: Key.Escape })
        { Dismiss(NewQuest1201DialogueDismissal.Escape); GetViewport().SetInputAsHandled(); }
    }
    public override void _Process(double delta)
    {
        if (!IsOpen) return;
        if (model.Expired) { Dismiss(NewQuest1201DialogueDismissal.Timeout); return; }
        if (model.Page is not null && Engine.GetProcessFrames() > mountedFrame && body is not null && complete is not null &&
            body.IsVisibleInTree() && complete.IsVisibleInTree() && IsVisibleInTree()) model.MarkVisibleFrame(model.Generation);
        Refresh();
    }
    // Future Main calls this BEFORE sending BeginTalk. No network message, nonce, or authorization is minted here.
    public void ExpectPage(NewQuest1201TalkRequest request, Action<NewQuest1201TalkAckIntent>? acknowledge = null,
        Action<NewQuest1201TalkCancelIntent>? cancel = null)
    {
        if (IsOpen) Dismiss(NewQuest1201DialogueDismissal.Replaced);
        model.Expect(request, acknowledge is not null, cancel is not null);
        // No source panel exists while waiting: do not leave an invisible full-screen mouse blocker
        // over explicit reconnect/quit. IsOpen still makes Main reject world actions until resolved.
        ackSink = acknowledge; cancelSink = cancel; MouseFilter = MouseFilterEnum.Ignore;
    }
    public bool Show(NewQuest1201TalkEnvelope envelope, NewQuest1201ViewScope current)
    {
        if (!model.MatchesScope(current)) { if (IsOpen) Dismiss(NewQuest1201DialogueDismissal.ScopeChanged); return false; }
        if (!model.Receive(envelope, current)) return false;
        try
        {
            NewQuest1201ConditionAssets.Ensure(); ClearPanel();
            MouseFilter = MouseFilterEnum.Stop;
            var panel = SourcePrefabView.Create(this, "LegacyDialogueForm", true);
            panel.Name = "NewQuest1201ConditionSourcePanel"; panel.ShowRoot(); panel.SetLegacyLayerOffset(1100);
            panel.SetMeta("new_condition_dialogue", true);
            panel.SetMeta("source_group_id", 1201200);
            panel.SetMeta("source_text_sha256", NewQuest1201ConditionModel.SourceTextSha256);
            panel.SetMeta("source_text", NewQuest1201ConditionModel.SourceText);
            panel.SetMeta("map_epoch", envelope.Scope.MapEpoch);
            panel.SetMeta("quest_revision", envelope.Scope.QuestRevision);
            panel.SetMeta("not_before_after_preview", true);
            // Never place bearer nonce/delivery tokens in metadata, labels or logs.
            string text = "NEW 任务1201 · 条件对白 1201200（1/1；非接取前/后预览）\n" +
                NewQuest1201ConditionModel.SourceText + "\n\n点击下方确认仅发送本页确认；进度须服务器落盘后确认。" +
                "\n原 QUEST_DESC 缺失，未补造。NpcName / PlayerName 保留原字面。";
            body = panel.SetRichText("$connectLbl", text, "NpcName", "PlayerName") ?? throw Missing("connectLbl");
            body.Name = "NewQuest1201ConditionBody";
            long generation = model.Generation;
            var close = panel.Bind("$closeBtn", () => { if (generation == model.Generation) Dismiss(NewQuest1201DialogueDismissal.Close); }, "NewQuest1201ConditionClose")
                ?? throw Missing("closeBtn");
            close.TooltipText = "取消此条件对白；不发送完成确认";
            keyboardClose = close;
            ConfigureKeyboardButton(close);
            complete = panel.Component<Button>("$clicksBtn") ?? throw Missing("clicksBtn");
            complete.Name = "NewQuest1201ConditionConfirm";
            complete.MouseFilter = MouseFilterEnum.Stop;
            ConfigureKeyboardButton(complete);
            // NEW explicit small confirmation target inside the authored page-click region; original artwork unchanged.
            // This deliberately avoids treating an arbitrary click on source text as task completion.
            var original = new Rect2(complete.Position, complete.Size);
            // Keep the original page hit area passive after shrinking the explicit confirmation.
            // Otherwise text clicks fall through to the authored full-screen close collider.
            var pageOwner = complete.GetParent();
            var pageHitLayer = new Control { Name = "NewQuest1201ConditionPageHitLayer", MouseFilter = MouseFilterEnum.Ignore };
            pageOwner.AddChild(pageHitLayer);
            var pageShield = new SourceDepthButton(); pageHitLayer.AddChild(pageShield);
            pageShield.Name = "NewQuest1201ConditionPageShield"; pageShield.SourceView = panel;
            pageShield.Position = original.Position; pageShield.Size = original.Size; pageShield.Flat = true;
            pageShield.FocusMode = FocusModeEnum.None; pageShield.MouseFilter = MouseFilterEnum.Stop;
            pageShield.ZIndex = complete.ZIndex; pageShield.ZAsRelative = complete.ZAsRelative;
            pageOwner.MoveChild(complete, -1); // Keep the original button lookup and its foreground priority.
            panel.HitButtons.Add(pageShield);
            if (complete.HasMeta("unity_widget_z")) pageShield.SetMeta("unity_widget_z", complete.GetMeta("unity_widget_z"));
            foreach (string state in new[] { "normal", "hover", "pressed", "disabled", "focus", "hover_pressed" })
            { using var style = new StyleBoxEmpty(); pageShield.AddThemeStyleboxOverride(state, style); }
            complete.Position = original.End - new Vector2(460, 58);
            complete.Size = new Vector2(440, 50);
            complete.SetMeta("new_explicit_confirmation_target", true);
            var label = new Label { Name = "NewQuest1201ConditionConfirmLabel", Text = "确认本页（NEW 条件对白）",
                MouseFilter = MouseFilterEnum.Ignore, HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center };
            label.AddThemeFontOverride("font", body.GetThemeFont("normal_font"));
            label.AddThemeFontSizeOverride("font_size", 26);
            complete.AddChild(label); Ui.Fill(label);
            complete.Pressed += () =>
            {
                if (!IsOpen || !GodotObject.IsInstanceValid(complete) || !complete.IsVisibleInTree() ||
                    !IsVisibleInTree() || complete.Disabled || ackSink is null || !model.TryAcknowledge(generation, out var ack)) return;
                Refresh(); ackSink(ack!);
                // No local Talk progress / receipt / reward update. Even a transport exception keeps this nonce spent.
            };
            mountedFrame = Engine.GetProcessFrames(); Refresh();
            // Start on cancel, never implicitly acknowledge the newly mounted page.
            close.GrabFocus(); return true;
        }
        catch (Exception e)
        {
            Dismiss(NewQuest1201DialogueDismissal.Unavailable);
            if (NewQuest1201PresentationException.IsLocalResourceFailure(e)) throw new NewQuest1201PresentationException("DialogueForm", e);
            throw;
        }
    }
    public void SetPending(bool pending) { model.SetPending(pending); Refresh(); }
    public bool RequireCurrentScope(NewQuest1201ViewScope current)
    {
        if (model.MatchesScope(current)) return true;
        if (IsOpen) Dismiss(NewQuest1201DialogueDismissal.ScopeChanged); return false;
    }
    public void Close() => Dismiss(NewQuest1201DialogueDismissal.Close);
    public void Back() => Dismiss(NewQuest1201DialogueDismissal.Back);
    public void Dismiss(NewQuest1201DialogueDismissal reason)
    {
        bool wasOpen = IsOpen; var cancel = model.Dismiss(); var sink = cancelSink;
        ackSink = null; cancelSink = null; ClearPanel(); MouseFilter = MouseFilterEnum.Ignore;
        try { if (cancel is not null) sink?.Invoke(cancel); }
        finally { if (wasOpen) Closed?.Invoke(reason); }
        // A sent cancellation is not proof of server receipt. Main owns delivery errors and final state refresh.
    }
    public void ResetSession() { Close(); model.ResetSession(); }
    private void Refresh()
    {
        if (complete is null || !GodotObject.IsInstanceValid(complete)) return;
        string blocked = model.BlockReason;
        bool hadConfirmFocus = complete.HasFocus();
        complete.Disabled = blocked != "";
        complete.FocusMode = complete.Disabled ? FocusModeEnum.None : FocusModeEnum.All;
        if (keyboardClose is { } close && GodotObject.IsInstanceValid(close))
        {
            var next = complete.Disabled ? close : complete;
            close.FocusNext = close.GetPathTo(next); close.FocusPrevious = close.FocusNext;
            complete.FocusNext = complete.GetPathTo(close); complete.FocusPrevious = complete.FocusNext;
            // Pending/expiry never leaves keyboard focus on a disabled confirmation.
            if (hadConfirmFocus && complete.Disabled && close.IsVisibleInTree()) close.GrabFocus();
        }
        complete.TooltipText = blocked == "" ? "发送本页一次确认；不直接发奖励" : blocked;
    }
    private static void ConfigureKeyboardButton(Button button)
    {
        button.FocusMode = FocusModeEnum.All;
        // Retained prefab buttons normally suppress the focus style. Make this explicit target visible.
        using var focus = new StyleBoxFlat { BgColor = new Color(0, 0, 0, 0),
            BorderColor = new Color(1, .85f, .25f, 1), BorderWidthLeft = 2, BorderWidthRight = 2,
            BorderWidthTop = 2, BorderWidthBottom = 2 };
        button.AddThemeStyleboxOverride("focus", focus);
    }
    private void ClearPanel()
    {
        complete = null; keyboardClose = null; body = null;
        foreach (var panel in GetChildren().OfType<SourcePrefabView>().ToArray())
        { panel.Hide(); RemoveChild(panel); panel.QueueFree(); }
    }
    private static InvalidDataException Missing(string part) => new("Original DialogueForm resource/control unavailable: " + part);
}

// Emitted only inside local authored-resource construction, never around server/model validation.
public sealed class NewQuest1201PresentationException : Exception
{
    public NewQuest1201PresentationException(string form, Exception inner) : base("quest1201_local_ui_unavailable:" + form, inner) { }
    internal static bool IsLocalResourceFailure(Exception e) => e is IOException or UnauthorizedAccessException or
        System.Text.Json.JsonException or InvalidDataException or ArgumentException or InvalidOperationException or
        FormatException or KeyNotFoundException or IndexOutOfRangeException;
}
