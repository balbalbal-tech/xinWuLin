using Godot;
using System.Runtime.CompilerServices;
namespace Jianxia2.Client.UI;

// Family-neutral retained original TaskForm. Not registered with Main by this
// component; a separately admitted coordinator must implement the local adapter.
public partial class NewSourceTaskFormView:Control
{
    private INewSourceTaskFormAdapter? adapter;
    private NewSourceTaskFormSnapshot? snapshot;
    private Button? actionButton,keyboardClose;
    private SourceScrollRegion? readingScroll;
    private readonly List<Button> keyboardButtons=[];
    private Action<string>? setActionTooltip;
    private long generation;
    private readonly ConditionalWeakTable<NewSourceTaskFormSnapshot,object> issued=new();
    private sealed record Unresolved(INewSourceTaskFormAdapter Adapter,NewSourceTaskFormSnapshot Snapshot);
    private readonly ConditionalWeakTable<object,List<Unresolved>> unresolvedOwners=new();
    public bool IsOpen=>snapshot is not null;
    private static readonly string[] Assets=["res://assets/ui/source/LegacyTaskForm.json","res://assets/ui/source/UI_BG_9edae7ec1a.png","res://assets/ui/source/UI_Button_f88be553bf.png","res://assets/ui/source/UI_Item_d6c2b728b1.png","res://assets/ui/source/UTM CAFETA_63_04d2424978.ttf","res://assets/ui/source/simhei_aa4560dd8f.ttf"];
    public override void _Ready(){Ui.Fill(this);MouseFilter=MouseFilterEnum.Ignore;}
    public bool Show(INewSourceTaskFormAdapter owner)
    {
        ArgumentNullException.ThrowIfNull(owner);
        // Controller/model failures remain outside local asset handling.
        var value=owner.Current;
        if(value is null||!owner.IsCurrent(value)){Retire();return false;}
        Retire();Validate(value);
        
        adapter=owner;snapshot=value;if(value.OutcomeUnknown)RememberUnresolved();long own=generation;
        try
        {
            SourceUiResourceAssets.Ensure(Assets);
            var panel=SourcePrefabView.Create(this,"LegacyTaskForm",true);panel.Name="NewSourceTaskForm";panel.ShowRoot();panel.SetLegacyLayerOffset(1000);
            MouseFilter=MouseFilterEnum.Stop;
            panel.SetMeta("new_family_neutral_task",true);panel.SetMeta("quest_id",value.QuestId);
            panel.SetText("$taskName",value.Title);
            Rich(panel,"$taskTarget",(value.Waiting?"等待服务器确认本次操作。\n不会自动重试。\n\n":"")+value.ConditionText,"NewSourceTaskCondition");
            Rich(panel,"$taskDes",value.SourceDescription??"原任务正文未提供；此处不推测或补写 QUEST_DESC。","NewSourceTaskDescription");
            Rich(panel,"$taskexp",value.KnownRewardText,"NewSourceTaskReward");
            // Unknown item rewards are never synthesized from a title or phase.
            panel.SetVisible("$awardGrid?",false);
            var help=panel.Component<Button>("$helpBtn")??throw Missing("help");help.Disabled=true;
            foreach(string key in new[]{"$backBtn","$closeBtn"})
            {
                var button=panel.Bind(key,()=>{if(own==generation&&IsOpen)Close();},key=="$closeBtn"?"NewSourceTaskClose":"NewSourceTaskBack")??throw Missing(key);
                keyboardButtons.Add(button);if(key=="$closeBtn"){keyboardClose=button;button.TooltipText="关闭任务窗（Esc）。本窗可用的任务操作、返回或关闭按钮持焦时，可用 PageUp/PageDown 阅读详情，Home/End 到首尾；不操作任务。";}
            }
            string actionSlot=value.Action==NewSourceTaskFormAction.Accept?"$taskInBtn":"$FinishBtn";
            panel.SetVisible("$taskInBtn",value.Action==NewSourceTaskFormAction.Accept);
            panel.SetVisible("$FinishBtn",value.Action is NewSourceTaskFormAction.Submit or NewSourceTaskFormAction.BeginTalk or NewSourceTaskFormAction.Inspect or NewSourceTaskFormAction.Explore);
            actionButton=panel.Component<Button>(actionSlot)??throw Missing("action");actionButton.Name="NewSourceTaskAction";actionButton.MouseFilter=MouseFilterEnum.Stop;
            if(panel.At<Label>(actionSlot+"/Label") is{} label)label.Text=value.Action switch{NewSourceTaskFormAction.Accept=>"接取",NewSourceTaskFormAction.Submit=>"提交",NewSourceTaskFormAction.BeginTalk=>"开始对白",NewSourceTaskFormAction.Explore=>"确认探索（NEW地点替代）",NewSourceTaskFormAction.Inspect=>owner is INewSourceTaskContinuationDisplay continuation&&continuation.IsContinuation(value)?"查看后续任务":"重新核验",_=>"不可执行"};
            if(value.Action==NewSourceTaskFormAction.Explore)
            {
                var caption=panel.At<Label>(actionSlot+"/Label")??throw Missing("explore-caption");
                caption.Position=new Vector2(-90,-24);caption.Size=new Vector2(180,48);
                caption.AutowrapMode=TextServer.AutowrapMode.WordSmart;caption.AddThemeFontSizeOverride("font_size",12);
            }
            actionButton.Pressed+=()=>Issue(own);keyboardButtons.Insert(0,actionButton);
            float previous=float.NegativeInfinity;
            foreach(string key in new[]{"tasknametitle","tasktargettitle","taskdesctitle","taskprizestitle"})
            {var group=panel.Object(key)??throw Missing(key);var bounds=SourcePrefabView.VisibleWidgetBounds(group);if(group.Position.Y+bounds.Position.Y<previous)group.Position=new(group.Position.X,previous-bounds.Position.Y);previous=group.Position.Y+bounds.End.Y;}
            var scroll=panel.Object("Scroll View")??throw Missing("scroll");if((readingScroll=panel.MakePanelScroll(scroll,"NewSourceTaskTextScroll")) is null)throw Missing("clip");
            BindActionTooltip(actionButton,own);

        }
        catch(Exception error)
        {
            Retire();
            if(NewSourceTaskFormResourceException.IsLocalResource(error))throw new NewSourceTaskFormResourceException("TaskForm",error);
            throw;
        }
        // Current owner queries are not local asset failures.
        RefreshAction();keyboardClose?.GrabFocus();return true;
    }
    private static void Validate(NewSourceTaskFormSnapshot s)
    {
        if(s.DisplayOwner is null||s.DisplayRevision<=0||s.QuestId==0||string.IsNullOrWhiteSpace(s.Title)||s.Title.Length>256||s.ConditionText is null||s.ConditionText.Length>8192||s.KnownRewardText is null||s.KnownRewardText.Length>8192||s.SourceDescription is{Length:>8192}||s.SourceDescription is ""||s.Action is{} action&&!Enum.IsDefined(action)||s.CanExecute&&(s.Action is null||s.Waiting||s.OutcomeUnknown))
            throw new InvalidDataException("source_task_form_display_shape");
    }
    private bool Current()=>snapshot is{} s&&adapter is{} a&&ReferenceEquals(a.Current,s)&&a.IsCurrent(s);
    private bool Allowed()=>snapshot is{CanExecute:true,Waiting:false,OutcomeUnknown:false,Action:not null} s&&Current()&&!issued.TryGetValue(s,out _)&&!OwnerUnresolved(s.DisplayOwner);
    private void RefreshAction()
    {if(actionButton is{} button&&GodotObject.IsInstanceValid(button)){button.Disabled=!Allowed();setActionTooltip?.Invoke(button.Disabled?"等待当前服务端能力；结果不明时不重复提交":snapshot?.Action==NewSourceTaskFormAction.Inspect?"重新核验当前NPC：只读取当前角色/任务状态，不接取、不确认对白、不提交、不发奖":"仅发送已准入控制器的意图，等待服务端持久化确认");}UpdateKeyboardControls();}
    // NEW keyboard route to the exact existing guarded callbacks, not a new capability.
    private void UpdateKeyboardControls()
    {
        var focused=GetViewport().GuiGetFocusOwner();
        bool hadFocus=focused is not null&&IsAncestorOf(focused);
        var buttons=keyboardButtons.Where(b=>GodotObject.IsInstanceValid(b)&&!b.Disabled&&b.IsVisibleInTree()).ToArray();
        for(int i=0;i<buttons.Length;i++)
        {
            var button=buttons[i];button.FocusMode=FocusModeEnum.All;button.RemoveThemeStyleboxOverride("focus");
            button.FocusNext=button.GetPathTo(buttons[(i+1)%buttons.Length]);
            button.FocusPrevious=button.GetPathTo(buttons[(i+buttons.Length-1)%buttons.Length]);
        }
        if(hadFocus&&!buttons.Any(b=>b==focused))keyboardClose?.GrabFocus();
    }
    // Bind only after retained-frame construction. Keep the existing action and all its gates.
    private void BindActionTooltip(Button button,long own)
    {
        var viewport=GetViewport();string raw="";float lastWidth=float.NaN;Rid lastFont=default;int lastSize=0;
        bool Mounted()=>own==generation&&ReferenceEquals(actionButton,button)&&GodotObject.IsInstanceValid(button)&&button.IsInsideTree();
        void Update(string text)
        {
            if(!Mounted())return;
            float width=Math.Max(1,viewport.GetVisibleRect().Size.X-32);
            var font=button.GetThemeFont("font","TooltipLabel");int size=button.GetThemeFontSize("font_size","TooltipLabel");
            if(raw==text&&lastWidth==width&&lastFont.Equals(font.GetRid())&&lastSize==size)return;
            raw=text;lastWidth=width;lastFont=font.GetRid();lastSize=size;
            button.TooltipText=WrapActionTooltip(text,font,size,width);
        }
        void Hover()=>Update(raw);
        void Resize()
        {
            if(!Mounted())return;
            // Any viewport geometry change retires an open/pending popup, even with unchanged width.
            // Ordinary action-state text updates keep the original visibility/callback behavior.
            bool wasVisible=button.Visible,hadFocus=button.HasFocus();button.Hide();Update(raw);
            if(wasVisible&&Mounted()){button.Show();if(hadFocus){if(!button.Disabled)button.GrabFocus();else keyboardClose?.GrabFocus();}}
        }
        setActionTooltip=Update;
        button.MouseEntered+=Hover;viewport.SizeChanged+=Resize;bool subscribed=true;
        button.TreeExiting+=()=>{if(!subscribed)return;subscribed=false;if(GodotObject.IsInstanceValid(viewport))viewport.SizeChanged-=Resize;};
    }
    private static string WrapActionTooltip(string text,Font font,int fontSize,float width)
    {
        if(font.GetMultilineStringSize(text,HorizontalAlignment.Left,-1,fontSize).X<=width)return text;
        var output=new System.Text.StringBuilder();string line="";
        var elements=System.Globalization.StringInfo.GetTextElementEnumerator(text);
        while(elements.MoveNext())
        {
            string element=elements.GetTextElement();
            if(element.Contains('\n')||element.Contains('\r')){output.Append(line).Append(element);line="";continue;}
            string next=line+element;
            if(line.Length>0&&font.GetStringSize(next,HorizontalAlignment.Left,-1,fontSize).X>width){output.Append(line).Append('\n');line=element;}
            else line=next;
        }
        return output.Append(line).ToString();
    }
    private void Issue(long own)
    {
        if(own!=generation||!Allowed()||snapshot is not{} s||adapter is not{} a||actionButton?.IsVisibleInTree()!=true)return;
        issued.GetValue(s,_=>new());RefreshAction();
        try{a.Request(s,s.Action!.Value);}
        catch{Remember(s,a);Retire();throw;}
    }
    public void Close()
    {
        var s=snapshot;var a=adapter;bool dismiss=false;
        try{dismiss=s is not null&&a is not null&&ReferenceEquals(a.Current,s)&&a.IsCurrent(s);}
        finally{Retire();}
        if(dismiss)a!.Dismiss(s!);
    }
    private void RememberUnresolved()
    {
        if(snapshot is{} s&&adapter is{} a&&(s.Waiting||s.OutcomeUnknown||issued.TryGetValue(s,out _)))
            Remember(s,a);
    }
    private void Remember(NewSourceTaskFormSnapshot s,INewSourceTaskFormAdapter a)
    {
        var requests=unresolvedOwners.GetValue(s.DisplayOwner,_=>[]);
        if(!requests.Any(old=>ReferenceEquals(old.Adapter,a)&&ReferenceEquals(old.Snapshot,s)))requests.Add(new(a,s));
    }
    private bool OwnerUnresolved(object owner)
    {
        if(!unresolvedOwners.TryGetValue(owner,out var requests))return false;
        // A receipt for an older request cannot settle a later unknown request.
        for(int i=requests.Count-1;i>=0;i--)
            if(requests[i].Adapter.HasDefinitiveOutcome(requests[i].Snapshot))requests.RemoveAt(i);
        if(requests.Count!=0)return true;
        unresolvedOwners.Remove(owner);return false;
    }
    // Retire an obsolete presentation without dismissing another entry's current owner.
    internal void RetirePresentation()=>Retire();
    private void Retire()
    {
        // Every replacement/close/focus/owner-loss/exit path preserves the old
        // issued request. A new ready snapshot is not a persistence receipt.
        RememberUnresolved();generation++;snapshot=null;adapter=null;actionButton=null;keyboardClose=null;keyboardButtons.Clear();setActionTooltip=null;readingScroll=null;MouseFilter=MouseFilterEnum.Ignore;
        foreach(var child in GetChildren().OfType<SourcePrefabView>().ToArray()){child.Hide();RemoveChild(child);child.QueueFree();}
    }
    public override void _Process(double delta){if(!IsOpen)return;if(!Current()){Retire();return;}RefreshAction();}
    public override void _Notification(int what){if(what==NotificationApplicationFocusOut&&IsOpen)Close();}
    public override void _UnhandledKeyInput(InputEvent input)
    {
        // Keep the existing Escape close behavior; paging is local reading only.
        if(IsOpen&&input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape}){Close();GetViewport().SetInputAsHandled();return;}
        if(!IsOpen||!IsVisibleInTree()||!Current()||input is not InputEventKey{Pressed:true} key||
            key.CtrlPressed||key.AltPressed||key.MetaPressed||key.ShiftPressed||
            key.Keycode is not(Key.Pageup or Key.Pagedown or Key.Home or Key.End)||
            GetViewport().GuiGetFocusOwner() is not{} focused||!IsAncestorOf(focused)||
            !keyboardButtons.Any(button=>ReferenceEquals(button,focused)&&GodotObject.IsInstanceValid(button)&&!button.Disabled&&button.IsVisibleInTree())||
            readingScroll is not{} scroll||!GodotObject.IsInstanceValid(scroll)||scroll.IsQueuedForDeletion()||!scroll.IsInsideTree()||!IsAncestorOf(scroll))return;
        long own=generation;var expected=snapshot;scroll.RefreshBounds();
        if(own!=generation||!ReferenceEquals(snapshot,expected)||!Current()||!IsVisibleInTree()||!ReferenceEquals(readingScroll,scroll)||!GodotObject.IsInstanceValid(scroll)||scroll.IsQueuedForDeletion())return;
        GetViewport().SetInputAsHandled();float page=Math.Max(1,scroll.Size.Y*.8f);
        scroll.SetOffset(key.Keycode switch{Key.Home=>0,Key.End=>scroll.Maximum,Key.Pageup=>scroll.Offset-page,_=>scroll.Offset+page});
    }
    public override void _ExitTree()=>Retire();
    private static void Rich(SourcePrefabView panel,string key,string text,string name)
    {var label=panel.SetRichText(key,text.Replace("\\n","\n"),"NpcName","PlayerName")??throw Missing(key);label.Name=name;}
    private static InvalidDataException Missing(string part)=>new("source_task_form_resource_control:"+part);
}

// Only authored-resource construction wraps this; protocol/admission stays outside.
public sealed class NewSourceTaskFormResourceException:Exception
{
 public NewSourceTaskFormResourceException(string form,Exception inner):base("source_task_local_ui_unavailable:"+form,inner){}
 internal static bool IsLocalResource(Exception e)=>e is IOException or UnauthorizedAccessException or System.Text.Json.JsonException or InvalidDataException or ArgumentException or InvalidOperationException or FormatException or KeyNotFoundException or IndexOutOfRangeException;
}
