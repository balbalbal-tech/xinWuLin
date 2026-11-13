using Godot;
using Jianxia2.Shared.ConfiguredWorld;

namespace Jianxia2.Client.UI;

/// <summary>Original retained NPC frame/grid with explicitly NEW read-only source browsing.</summary>
public sealed record NewConfiguredNpcTestEntry(string Name,string Label,Func<bool> Current,Action Open);

public partial class NewConfiguredNpcReadView : Control
{
    private readonly NewConfiguredNpcReadModel _model = new();
    private NewConfiguredNpcReadResult? _displayedResult;
    private SourceScrollRegion? _textScroll, _optionsScroll;
    private void RetireScrollMemory() { _displayedResult = null; _textScroll = null; _optionsScroll = null; }
    private float? CurrentScrollOffset(SourceScrollRegion? scroll) =>
        scroll is not null && GodotObject.IsInstanceValid(scroll) && !scroll.IsQueuedForDeletion() &&
        scroll.IsInsideTree() && IsAncestorOf(scroll) && float.IsFinite(scroll.Offset) ? scroll.Offset : null;
    private readonly List<(Button Button, Func<bool> Current)> _testEntries = [];
    public override void _Process(double delta)
    {
        bool hadFocus=GetViewport().GuiGetFocusOwner() is{} focused&&IsAncestorOf(focused);
        if(RefreshTestEntryAvailability())UpdateKeyboardChoices(hadFocus);
    }
    private readonly List<(Button Button, bool Enabled, bool Closes)> _buttons = [];
    public bool IsOpen => _model.IsOpen;
    public event Action? Closed;

    public override void _Ready() { Ui.Fill(this); MouseFilter = MouseFilterEnum.Ignore; }
    public override void _ExitTree() { RetireScrollMemory(); _model.Close(); _keyboardClose=null; _buttons.Clear(); _testEntries.Clear(); }

    public void Show(NewConfiguredNpcReadResult result, Action<string, int> requestRead, bool quest1201InspectionEnabled = false, bool quest1202InspectionEnabled = false, bool quest1203InspectionEnabled = false, string? statusReasons = null, bool quest1204InspectionEnabled = false, IReadOnlySet<uint>? configuredInspectionQuests = null, IReadOnlyList<NewConfiguredNpcTestEntry>? testEntries = null)
    {
        ArgumentNullException.ThrowIfNull(requestRead);
        // Preserve reading position only for the same accepted menu instance, not a new page or request.
        var priorFocus=GetViewport().GuiGetFocusOwner();
        bool hadFocus=priorFocus is not null&&IsAncestorOf(priorFocus);
        string? focusName=hadFocus?priorFocus!.Name.ToString():null;
        bool preserveScroll = _model.IsOpen && !_model.Pending && ReferenceEquals(_displayedResult, result);
        float? textOffset = preserveScroll ? CurrentScrollOffset(_textScroll) : null;
        float? optionsOffset = preserveScroll ? CurrentScrollOffset(_optionsScroll) : null;
        // Rebuilding is not a user close: Main must keep its new menu token.
        ClearPanel();
        _model.Close();
        _model.Show(result, quest1201InspectionEnabled, quest1202InspectionEnabled, quest1203InspectionEnabled, statusReasons, quest1204InspectionEnabled, configuredInspectionQuests);
        long generation = _model.Generation;
        var tooltipRows = new List<(Button Button,string Text)>();
        try
        {
            string prefabJson=NewConfiguredNpcReadAssets.ReadPrefabJson();
            var panel = SourcePrefabView.CreateFromJson(this, "LegacyNpcMainWindow", prefabJson, true);
            panel.Name = "NewNpcReadSourcePanel";
            panel.SetMeta("new_readonly_source_preview", true);
            panel.SetMeta("source_sha256", result.SourceSha256);
            panel.SetMeta("source_record_sha256", result.SourceRecordSha256);
            panel.SetMeta("source_lines_json", System.Text.Json.JsonSerializer.Serialize(result.Lines));
            panel.SetMeta("map_epoch", result.MapEpoch);
            panel.ShowRoot();
            panel.SetLegacyLayerOffset(1000);
            panel.Bind("$bgBtn", () => { });
            if ((_keyboardClose=panel.Bind("$closeBtn", () => { if (_model.CanClose(generation)) Close(); }, "NewNpcReadBackdropClose")) is null)
                throw new InvalidDataException("NEW NPC original close control is unavailable.");
            var grid = panel.Object("$selectGrid?") ?? throw new InvalidDataException("NEW NPC original choice grid is unavailable.");
            var template = panel.GridTemplate(grid) ?? throw new InvalidDataException("NEW NPC original choice template is unavailable.");
            template.Visible = false;
            // Passing literal tokens avoids SourcePrefabView's default empty replacement.
            var rich = panel.SetRichText("$connectLbl", _model.Body + (testEntries is {Count:>0} ? "\n\nNEW · 已支持的测试入口\n以下为客户端快捷入口，不是原NPC功能。\n派生等级须另行确认；余额不足时服务器拒绝。不是一键60。训练装备仅新模式独立核验与确认，不在此源菜单领取；不提供药品。" : ""), "NpcName", "PlayerName")
                ?? throw new InvalidDataException("NEW NPC original dialogue label is unavailable.");
            rich.Name = "NewNpcReadBody";
            rich.TooltipText = "NEW：菜单持有键盘焦点时，PageUp/PageDown滚动正文，Home/End到正文首尾；不翻服务端页，不执行任务。";
            Rect2 original = panel.PanelClip(grid) ?? throw new InvalidDataException("NEW NPC original clip is unavailable.");
            float rowHeight = panel.GridCell(grid).Y;
            if (rowHeight <= 0) throw new InvalidDataException("NEW NPC original row height is invalid.");
            var owner = (Control)rich.GetParent();
            var labelRect = SourcePrefabView.BoundsIn(rich, (Control)grid.GetParent());
            float bottom = grid.Position.Y + original.End.Y;
            float maximum = Math.Max(30, bottom - labelRect.Position.Y - 17 - rowHeight);
            float shown = Math.Min(rich.Size.Y, maximum);
            var textContent = new Control { Name = "NewNpcReadText", Position = rich.Position, MouseFilter = MouseFilterEnum.Ignore };
            owner.AddChild(textContent); rich.Reparent(textContent, false); rich.Position = Vector2.Zero;
            var textScroll = panel.MakeScroll(owner, new(textContent.Position, new(rich.Size.X, shown)), textContent, "NewNpcReadTextScroll");
            textScroll.ZIndex = rich.ZIndex; textScroll.ZAsRelative = false;
            float top = labelRect.Position.Y + shown + 17 - grid.Position.Y;
            var bounds = new Rect2(original.Position.X, top, original.Size.X, Math.Max(0, original.End.Y - top));
            int display = 0; float start = bounds.Position.Y - original.Position.Y;
            foreach (var row in _model.Rows)
            {
                var slot = panel.CloneSubtree(template, grid);
                slot.Position = template.Position + new Vector2(0, start + display++ * rowHeight);
                var label = SourcePrefabView.ChildComponent<Label>(slot, "$nameLbl")
                    ?? throw new InvalidDataException("NEW NPC original choice label is unavailable.");
                SourcePrefabView.SetSourceText(label, row.Label);
                var button = SourcePrefabView.Descendants(slot).OfType<Button>().FirstOrDefault()
                    ?? throw new InvalidDataException("NEW NPC original choice button is unavailable.");
                button.Name = row.Name;
                button.MouseFilter = MouseFilterEnum.Stop;
                // NEW bounded text adaptation inside the original row, not a new frame.
                // Preserve the complete source label in Text/tooltip; ellipsis only clips its display.
                label.SetMeta("unity_fixed_layout", true);
                var labelBounds = SourcePrefabView.BoundsIn(label, slot);
                var buttonBounds = SourcePrefabView.BoundsIn(button, slot);
                // Clip first: otherwise Godot clamps Size to the full text minimum width.
                label.ClipText = true;
                label.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
                label.Size = new Vector2(Math.Max(1, buttonBounds.End.X - labelBounds.Position.X - 20), label.Size.Y);
                if (!row.Enabled) label.Modulate = Colors.Gray;
                button.SetMeta("new_readonly_key", row.Key);
                button.SetMeta("new_readonly_page", row.Page);
                button.SetMeta("new_execution_enabled", false);
                tooltipRows.Add((button, row.Label));
                button.Pressed += () =>
                {
                    if (row.Closes) { if (_model.CanClose(generation)) Close(); return; }
                    if (button.Disabled || !_model.TryRead(generation, row.Name, out var key, out int page)) return;
                    SetPending(true);
                    requestRead(key, page);
                };
                _buttons.Add((button, row.Enabled, row.Closes));
            }
            // Independent NEW footer: never append source Choices or mint an execution capability.
            foreach(var entry in testEntries ?? Array.Empty<NewConfiguredNpcTestEntry>())
            {
                var slot=panel.CloneSubtree(template,grid);
                slot.Position=template.Position+new Vector2(0,start+display++*rowHeight);
                var label=SourcePrefabView.ChildComponent<Label>(slot,"$nameLbl")??throw new InvalidDataException("NEW test entry label unavailable");
                SourcePrefabView.SetSourceText(label,entry.Label);
                var button=SourcePrefabView.Descendants(slot).OfType<Button>().FirstOrDefault()??throw new InvalidDataException("NEW test entry button unavailable");
                label.SetMeta("unity_fixed_layout",true);
                var labelBounds=SourcePrefabView.BoundsIn(label,slot);var buttonBounds=SourcePrefabView.BoundsIn(button,slot);
                label.ClipText=true;label.TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;
                label.Size=new Vector2(Math.Max(1,buttonBounds.End.X-labelBounds.Position.X-20),label.Size.Y);
                button.Name=entry.Name;tooltipRows.Add((button,entry.Label));button.MouseFilter=MouseFilterEnum.Stop;
                button.SetMeta("new_test_shortcut",true);button.SetMeta("new_execution_enabled",false);
                bool Current()=>_model.CanClose(generation)&&!_model.Pending&&entry.Current();
                button.Disabled=!Current();_testEntries.Add((button,Current));
                button.Pressed+=()=>{if(button.Disabled||!Current())return;button.Disabled=true;entry.Open();};
            }
            var content = new Control { Name = "NewNpcReadOptions", MouseFilter = MouseFilterEnum.Ignore };
            grid.AddChild(content);
            foreach (var child in grid.GetChildren().OfType<Control>().Where(value => value.HasMeta("unity_file_id")).ToArray())
            { var position = child.Position; child.Reparent(content, false); child.Position = position; }
            var optionsScroll = panel.MakeScroll(grid, bounds, content, "NewNpcReadOptionsScroll");
            optionsScroll.BindOptionButtonDrag();
            // Godot GUI hit testing uses sibling order, not CanvasItem ZIndex.
            // Keep both foreground text and choices above the retained backdrop buttons.
            owner.GetParent().MoveChild(owner, -1);
            grid.GetParent().MoveChild(grid, -1);
            SetPending(false);
            // Construction reparents every row; bind lifecycle listeners only after that is complete.
            foreach(var (button,text) in tooltipRows)BindRowTooltip(button,text,generation);
            bool RenderCurrent() => _model.CanClose(generation) && !_model.Pending && GodotObject.IsInstanceValid(panel) &&
                !panel.IsQueuedForDeletion() && ReferenceEquals(panel.GetParent(), this) &&
                GodotObject.IsInstanceValid(textScroll) && !textScroll.IsQueuedForDeletion() && IsAncestorOf(textScroll) &&
                GodotObject.IsInstanceValid(optionsScroll) && !optionsScroll.IsQueuedForDeletion() && IsAncestorOf(optionsScroll);
            if (!RenderCurrent()) return;
            // SetOffset clamps to the new bounds. Changed may close or replace this render.
            if (textOffset is { } savedText) textScroll.SetOffset(savedText);
            if (!RenderCurrent()) return;
            if (optionsOffset is { } savedOptions) optionsScroll.SetOffset(savedOptions);
            if (!RenderCurrent()) return;
            _displayedResult = result; _textScroll = textScroll; _optionsScroll = optionsScroll;
            foreach(var button in _buttons.Select(x=>x.Button).Concat(ReadOnlyKeyboardTestButtons()))
                button.FocusEntered+=()=>{if(_model.CanClose(generation))RevealKeyboardChoice(button);};
            UpdateKeyboardChoices(false);
            if(!preserveScroll||hadFocus)
                (_buttons.Select(x=>x.Button).Concat(ReadOnlyKeyboardTestButtons()).FirstOrDefault(b=>preserveScroll&&b.Name.ToString()==focusName&&!b.Disabled)??_keyboardClose)?.GrabFocus();
        }
        catch (Exception error)
        {
            // Only local rendering is inside this try; source/protocol model admission remains outside.
            ClearPanel(); _model.Close();
            if(error is NewConfiguredNpcReadAssetException)throw;
            if(error is System.Text.Json.JsonException or InvalidDataException or IOException or UnauthorizedAccessException or KeyNotFoundException or FormatException or ArgumentException or InvalidOperationException or IndexOutOfRangeException)
                throw new NewConfiguredNpcReadAssetException("NPC UI retained layout unavailable: "+error.Message,error);
            throw;
        }
    }

    // Keep original buttons and hit testing; only bound their native tooltip text.
    private void BindRowTooltip(Button button,string text,long generation)
    {
        var viewport=GetViewport();
        var font=button.GetThemeFont("font","TooltipLabel");
        int fontSize=button.GetThemeFontSize("font_size","TooltipLabel");
        void Refresh()=>button.TooltipText=WrapRowTooltip(text,font,fontSize,
            Math.Max(1,viewport.GetVisibleRect().Size.X-32));
        void RetireResizedTooltip()
        {
            if(!_model.CanClose(generation)||!GodotObject.IsInstanceValid(button)||!button.IsInsideTree())return;
            bool wasVisible=button.Visible;button.Hide();Refresh();if(wasVisible)button.Show();
        }
        button.MouseEntered+=Refresh;Refresh();
        bool subscribed=true;viewport.SizeChanged+=RetireResizedTooltip;
        button.TreeExiting+=()=>
        {
            if(!subscribed)return;subscribed=false;
            if(GodotObject.IsInstanceValid(viewport))viewport.SizeChanged-=RetireResizedTooltip;
        };
    }
    // Insert display line breaks without splitting a Unicode text element or changing source labels.
    private static string WrapRowTooltip(string text,Font font,int fontSize,float width)
    {
        // Most source labels already fit. Shape once before using the wrapping path.
        if(font.GetMultilineStringSize(text,HorizontalAlignment.Left,-1,fontSize).X<=width)return text;
        var output=new System.Text.StringBuilder();string line="";
        var elements=System.Globalization.StringInfo.GetTextElementEnumerator(text);
        while(elements.MoveNext())
        {
            string element=elements.GetTextElement();
            if(element.Contains('\n')||element.Contains('\r')){output.Append(line).Append(element);line="";continue;}
            string next=line+element;
            if(line.Length>0&&font.GetStringSize(next,HorizontalAlignment.Left,-1,fontSize).X>width)
            {output.Append(line).Append('\n');line=element;}
            else line=next;
        }
        return output.Append(line).ToString();
    }

    public void SetPending(bool pending)
    {
        bool hadFocus=GetViewport().GuiGetFocusOwner() is{} focused&&IsAncestorOf(focused);
        _model.SetPending(pending);
        foreach (var item in _buttons)
            if (GodotObject.IsInstanceValid(item.Button)) item.Button.Disabled = !item.Enabled || pending && !item.Closes;
        RefreshTestEntryAvailability();
        UpdateKeyboardChoices(hadFocus);
    }
    public void Close()
    {
        bool wasOpen = _model.Close(); ClearPanel();
        if (wasOpen) Closed?.Invoke();
    }
    private void ClearPanel()
    {
        RetireScrollMemory();
        _keyboardClose=null;_buttons.Clear();_testEntries.Clear();
        foreach (var child in GetChildren().OfType<SourcePrefabView>().ToArray())
        { child.Hide(); RemoveChild(child); child.QueueFree(); }
    }
}
