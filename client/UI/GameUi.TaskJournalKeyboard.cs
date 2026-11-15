using Godot;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private sealed record JournalKeyRow(string Key,Button Button,Action? Select,Control.GuiInputEventHandler Input);
    private readonly List<JournalKeyRow> _journalKeyRows=[];
    private void RetireJournalRowKeys()
    {
        RetireJournalSearchRowEntry();
        RetireJournalDetailReturn();
        var old=_journalKeyRows.ToArray();_journalKeyRows.Clear();
        foreach(var row in old)
            if(GodotObject.IsInstanceValid(row.Button))row.Button.GuiInput-=row.Input;
    }
    private Button? _journalDetailReturnButton;
    private Control.GuiInputEventHandler? _journalDetailReturnInput;
    private void RetireJournalDetailReturn()
    {
        var button=_journalDetailReturnButton;var input=_journalDetailReturnInput;
        _journalDetailReturnButton=null;_journalDetailReturnInput=null;
        if(button is not null&&GodotObject.IsInstanceValid(button)&&input is not null)button.GuiInput-=input;
    }
    private LineEdit? _journalRowEntrySearch;
    private Control.GuiInputEventHandler? _journalRowEntryInput;
    private void RetireJournalSearchRowEntry()
    {
        var search=_journalRowEntrySearch;var input=_journalRowEntryInput;
        _journalRowEntrySearch=null;_journalRowEntryInput=null;
        if(search is not null&&GodotObject.IsInstanceValid(search)&&input is not null)search.GuiInput-=input;
    }
    private void BindJournalSearchRowEntry(LineEdit search,long epoch)
    {
        // A retired render must not unsubscribe the replacement search's input handler.
        if(epoch!=_journalRenderEpoch||!ReferenceEquals(search,_journalSearchBox)||
            !GodotObject.IsInstanceValid(search)||search.IsQueuedForDeletion())return;
        RetireJournalSearchRowEntry();
        uint owner=_journalOwner;int generation=_journalGeneration;long revision=_journalHistoryRevision;
        bool Current()=>epoch==_journalRenderEpoch&&_section=="starter-journal"&&!_starterBusy&&
            owner==_journalOwner&&generation==_journalGeneration&&revision==_journalHistoryRevision&&
            ReferenceEquals(search,_journalSearchBox)&&GodotObject.IsInstanceValid(search)&&!search.IsQueuedForDeletion()&&
            search.IsInsideTree()&&search.IsVisibleInTree()&&IsAncestorOf(search)&&search.HasFocus();
        if(epoch!=_journalRenderEpoch||!ReferenceEquals(search,_journalSearchBox)||
            !GodotObject.IsInstanceValid(search)||search.IsQueuedForDeletion())return;
        Control.GuiInputEventHandler input=e=>
        {
            if(e is not InputEventKey{Pressed:true,Echo:false,Keycode:Key.Down} key||
                key.AltPressed||key.CtrlPressed||key.MetaPressed||key.ShiftPressed||!Current()||search.HasImeText())return;
            var target=_journalKeyRows.FirstOrDefault(r=>GodotObject.IsInstanceValid(r.Button)&&!r.Button.IsQueuedForDeletion()&&
                r.Button.IsInsideTree()&&r.Button.IsVisibleInTree()&&IsAncestorOf(r.Button)&&!r.Button.Disabled);
            if(target is null)return;
            search.AcceptEvent();
            if(!Current()||!_journalKeyRows.Contains(target))return;
            FocusJournalKeyRow(target.Button,epoch); // Focus only: never invoke Select, Pressed or the special 283 action.
        };
        _journalRowEntrySearch=search;_journalRowEntryInput=input;search.GuiInput+=input;
    }
    private void BindJournalRowKeys(Button button,long epoch,Action? select,string? copyText=null)
    {
        button.FocusMode=Control.FocusModeEnum.Click; // Explicit pointer focus; do not add rows to the existing Tab cycle.
        string key=button.Name.ToString();
        if(select is not null)button.TooltipText+="\n已选中本行时按→聚焦详情操作，再按←回本行；不自动执行。";
        bool Current()=>epoch==_journalRenderEpoch&&_section=="starter-journal"&&!_starterBusy&&
            GodotObject.IsInstanceValid(button)&&!button.IsQueuedForDeletion()&&button.IsVisibleInTree()&&!button.Disabled;
        Control.GuiInputEventHandler input=e=>
        {
            if(select is not null&&e is InputEventKey {Pressed:true,Echo:false,Keycode:Key.Right} detail&&
                !detail.CtrlPressed&&!detail.ShiftPressed&&!detail.AltPressed&&!detail.MetaPressed&&Current()&&button.HasFocus())
            { FocusJournalDetailFromRow(button,key,epoch);return; }
            if(copyText is not null&&e is InputEventKey {Pressed:true,Echo:false,Keycode:Key.C,CtrlPressed:true,ShiftPressed:true} copy&&
                !copy.AltPressed&&!copy.MetaPressed&&Current()&&button.HasFocus())
            { CopyJournalTaskRow(button,epoch,copyText);return; }
            if(e is InputEventKey {Pressed:true,Echo:false,Keycode:Key.F,CtrlPressed:true} find&&
                !find.AltPressed&&!find.MetaPressed&&!find.ShiftPressed&&Current()&&button.HasFocus())
            { FocusJournalSearchFromRow(button,epoch);return; }
            if(e is not InputEventKey {Pressed:true,Echo:false} k||k.AltPressed||k.CtrlPressed||k.MetaPressed||k.ShiftPressed||
                k.Keycode is not (Key.Up or Key.Down or Key.Home or Key.End)||!Current()||!button.HasFocus())return;
            var visible=_journalKeyRows.Where(r=>GodotObject.IsInstanceValid(r.Button)&&!r.Button.IsQueuedForDeletion()&&r.Button.IsVisibleInTree()&&!r.Button.Disabled).ToArray();
            int index=Array.FindIndex(visible,r=>ReferenceEquals(r.Button,button));if(index<0)return;
            int next=k.Keycode switch
            {
                Key.Home=>0,
                Key.End=>visible.Length-1,
                _=>Math.Clamp(index+(k.Keycode==Key.Down?1:-1),0,visible.Length-1)
            };
            button.AcceptEvent();if(next==index)return;
            var target=visible[next];
            if(target.Select is null) { FocusJournalKeyRow(target.Button,epoch);return; } // 283 is an action, never synthesize it from row navigation.
            RunJournalRowSelection(target.Key,epoch,target.Select,true);
        };
        _journalKeyRows.Add(new(key,button,select,input));button.GuiInput+=input;
        // NEW Home/End and arrow handling apply only to focused visible rows; search/filter keys are untouched.
    }
    private void FocusJournalDetailFromRow(Button row,string key,long epoch)
    {
        uint owner=_journalOwner;int generation=_journalGeneration;long revision=_journalHistoryRevision;
        var panel=_sourcePanel;var target=_journalNavigateButton;
        int ordinary=_journalSelected,history=_journalHistorySelected;
        bool MatchesSelection()=>history!=0?key=="TaskJournalHistoryRow_"+history:
            ordinary!=283&&key=="TaskJournalRow_"+ordinary;
        bool CurrentDetail()=>epoch==_journalRenderEpoch&&Page=="adventure"&&_section=="starter-journal"&&!_starterBusy&&
            owner==_journalOwner&&generation==_journalGeneration&&revision==_journalHistoryRevision&&
            ordinary==_journalSelected&&history==_journalHistorySelected&&MatchesSelection()&&
            ReferenceEquals(panel,_sourcePanel)&&panel is not null&&GodotObject.IsInstanceValid(panel)&&!panel.IsQueuedForDeletion()&&
            panel.IsInsideTree()&&panel.IsVisibleInTree()&&ReferenceEquals(target,_journalNavigateButton)&&
            target is not null&&GodotObject.IsInstanceValid(target)&&!target.IsQueuedForDeletion()&&
            target.IsInsideTree()&&target.IsVisibleInTree()&&!target.Disabled&&target.FocusMode==Control.FocusModeEnum.All&&panel.IsAncestorOf(target)&&
            GodotObject.IsInstanceValid(row)&&!row.IsQueuedForDeletion()&&row.IsInsideTree()&&row.IsVisibleInTree()&&!row.Disabled&&
            panel.IsAncestorOf(row)&&_journalKeyRows.Any(r=>ReferenceEquals(r.Button,row)&&r.Key==key&&r.Select is not null);
        if(!CurrentDetail()||!row.HasFocus())return;
        row.AcceptEvent();
        if(!CurrentDetail()||!row.HasFocus())return;
        // Bind only this explicit row-to-detail round trip, never a different row or action.
        RetireJournalDetailReturn();
        Control.GuiInputEventHandler back=e=>
        {
            if(e is not InputEventKey{Pressed:true,Echo:false,Keycode:Key.Left} keyEvent||
                keyEvent.CtrlPressed||keyEvent.ShiftPressed||keyEvent.AltPressed||keyEvent.MetaPressed||
                !CurrentDetail()||!target!.HasFocus())return;
            target.AcceptEvent();
            if(!CurrentDetail()||!target.HasFocus())return;
            FocusJournalKeyRow(row,epoch); // Focus/scroll only; no selection or task action.
        };
        _journalDetailReturnButton=target;_journalDetailReturnInput=back;
        target!.GuiInput+=back;
        target.GrabFocus();
        if(!CurrentDetail()||!target.HasFocus())return;
        // Focus only. Existing Pressed guards own any later explicit action.
    }
    private void CopyJournalTaskRow(Button row,long epoch,string text)
    {
        uint owner=_journalOwner;int generation=_journalGeneration;long revision=_journalHistoryRevision;
        var panel=_sourcePanel;
        bool CurrentCopy()=>epoch==_journalRenderEpoch&&Page=="adventure"&&_section=="starter-journal"&&!_starterBusy&&
            owner==_journalOwner&&generation==_journalGeneration&&revision==_journalHistoryRevision&&
            ReferenceEquals(panel,_sourcePanel)&&panel is not null&&GodotObject.IsInstanceValid(panel)&&!panel.IsQueuedForDeletion()&&
            panel.IsInsideTree()&&panel.IsVisibleInTree()&&GodotObject.IsInstanceValid(row)&&!row.IsQueuedForDeletion()&&
            row.IsInsideTree()&&row.IsVisibleInTree()&&!row.Disabled&&row.HasFocus()&&panel.IsAncestorOf(row)&&
            _journalKeyRows.Any(r=>ReferenceEquals(r.Button,row));
        if(!CurrentCopy())return;
        row.AcceptEvent();
        if(!CurrentCopy())return;
        if(!DisplayServer.HasFeature(DisplayServer.Feature.Clipboard))
        { row.TooltipText="当前平台未提供剪贴板；未复制、未触发任务操作。";return; }
        DisplayServer.ClipboardSet(text);
        if(CurrentCopy())row.TooltipText="已请求复制只读任务摘要；未触发任务操作。Ctrl+Shift+C 可再次请求。";
    }
    private void FocusJournalSearchFromRow(Button row,long epoch)
    {
        uint owner=_journalOwner;int generation=_journalGeneration;long revision=_journalHistoryRevision;
        var search=_journalSearchBox;var panel=_sourcePanel;
        bool CurrentSearch()=>epoch==_journalRenderEpoch&&Page=="adventure"&&_section=="starter-journal"&&!_starterBusy&&
            owner==_journalOwner&&generation==_journalGeneration&&revision==_journalHistoryRevision&&
            ReferenceEquals(panel,_sourcePanel)&&panel is not null&&GodotObject.IsInstanceValid(panel)&&!panel.IsQueuedForDeletion()&&
            panel.IsInsideTree()&&panel.IsVisibleInTree()&&ReferenceEquals(search,_journalSearchBox)&&
            search is not null&&GodotObject.IsInstanceValid(search)&&!search.IsQueuedForDeletion()&&
            search.IsInsideTree()&&search.IsVisibleInTree()&&search.Editable&&panel.IsAncestorOf(search)&&!search.HasImeText()&&
            GodotObject.IsInstanceValid(row)&&!row.IsQueuedForDeletion()&&row.IsInsideTree()&&row.IsVisibleInTree()&&
            !row.Disabled&&panel.IsAncestorOf(row)&&_journalKeyRows.Any(r=>ReferenceEquals(r.Button,row));
        if(!CurrentSearch()||!row.HasFocus())return;
        row.AcceptEvent();
        if(!CurrentSearch()||!row.HasFocus())return;
        search!.GrabFocus();
        if(!CurrentSearch()||!search.HasFocus())return;
        search.SelectAll(); // Text/filters/selection unchanged; no writes after the focus/selection signals.
    }
    private void RunJournalRowSelection(string key,long epoch,Action select,bool arrow=false)
    {
        if(epoch!=_journalRenderEpoch||_section!="starter-journal"||_starterBusy)return;
        var old=_journalKeyRows.FirstOrDefault(r=>r.Key==key);
        bool restore=arrow||old is not null&&GodotObject.IsInstanceValid(old.Button)&&old.Button.HasFocus();
        uint owner=_journalOwner;int generation=_journalGeneration;long revision=_journalHistoryRevision;
        select();
        if(!restore||_journalRenderEpoch!=epoch+1||_section!="starter-journal"||_starterBusy||owner!=_journalOwner||generation!=_journalGeneration||revision!=_journalHistoryRevision)return;
        var row=_journalKeyRows.FirstOrDefault(r=>r.Key==key);
        if(row is null||!GodotObject.IsInstanceValid(row.Button)||row.Button.IsQueuedForDeletion()||!row.Button.IsVisibleInTree()||row.Button.Disabled)return;
        FocusJournalKeyRow(row.Button,_journalRenderEpoch);
    }
    private void FocusJournalKeyRow(Button button,long epoch)
    {
        uint owner=_journalOwner;int generation=_journalGeneration;long revision=_journalHistoryRevision;
        bool CurrentFocus()=>epoch==_journalRenderEpoch&&_section=="starter-journal"&&!_starterBusy&&
            owner==_journalOwner&&generation==_journalGeneration&&revision==_journalHistoryRevision&&
            GodotObject.IsInstanceValid(button)&&!button.IsQueuedForDeletion()&&button.IsInsideTree()&&
            button.IsVisibleInTree()&&IsAncestorOf(button)&&!button.Disabled&&_journalKeyRows.Any(r=>ReferenceEquals(r.Button,button));
        if(!CurrentFocus())return;
        button.GrabFocus();
        if(!CurrentFocus()||!button.HasFocus())return;
        for(Node? parent=button.GetParent();parent is not null;parent=parent.GetParent())
            if(parent is SourceScrollRegion scroll&&scroll.Name=="TaskJournalListScroll")
            {
                var inverse=scroll.GetGlobalTransform().AffineInverse();var rect=button.GetGlobalRect();
                float top=(inverse*rect.Position).Y,bottom=(inverse*rect.End).Y;
                if(top<0)scroll.SetOffset(scroll.Offset+top);
                else if(bottom>scroll.Size.Y)scroll.SetOffset(scroll.Offset+bottom-scroll.Size.Y);
                return; // SetOffset can emit Changed; do not touch the old render afterwards.
            }
    }

}
