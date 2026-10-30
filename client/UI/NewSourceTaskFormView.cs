using Godot;
using System.Runtime.CompilerServices;
namespace Jianxia2.Client.UI;

// Family-neutral retained original TaskForm. Not registered with Main by this
// component; a separately admitted coordinator must implement the local adapter.
public partial class NewSourceTaskFormView:Control
{
    private INewSourceTaskFormAdapter? adapter;
    private NewSourceTaskFormSnapshot? snapshot;
    private Button? actionButton;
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
            Rich(panel,"$taskTarget",value.ConditionText,"NewSourceTaskCondition");
            Rich(panel,"$taskDes",value.SourceDescription??"原任务正文未提供；此处不推测或补写 QUEST_DESC。","NewSourceTaskDescription");
            Rich(panel,"$taskexp",value.KnownRewardText,"NewSourceTaskReward");
            // Unknown item rewards are never synthesized from a title or phase.
            panel.SetVisible("$awardGrid?",false);
            var help=panel.Component<Button>("$helpBtn")??throw Missing("help");help.Disabled=true;
            foreach(string key in new[]{"$closeBtn","$backBtn"})
                if(panel.Bind(key,()=>{if(own==generation&&IsOpen)Close();},key=="$closeBtn"?"NewSourceTaskClose":"NewSourceTaskBack") is null)throw Missing(key);
            string actionSlot=value.Action==NewSourceTaskFormAction.Accept?"$taskInBtn":"$FinishBtn";
            panel.SetVisible("$taskInBtn",value.Action==NewSourceTaskFormAction.Accept);
            panel.SetVisible("$FinishBtn",value.Action is NewSourceTaskFormAction.Submit or NewSourceTaskFormAction.BeginTalk or NewSourceTaskFormAction.Inspect);
            actionButton=panel.Component<Button>(actionSlot)??throw Missing("action");actionButton.Name="NewSourceTaskAction";actionButton.MouseFilter=MouseFilterEnum.Stop;
            if(panel.At<Label>(actionSlot+"/Label") is{} label)label.Text=value.Action switch{NewSourceTaskFormAction.Accept=>"接取",NewSourceTaskFormAction.Submit=>"提交",NewSourceTaskFormAction.BeginTalk=>"开始对白",NewSourceTaskFormAction.Inspect=>"重新核验",_=>"不可执行"};
            actionButton.Pressed+=()=>Issue(own);
            float previous=float.NegativeInfinity;
            foreach(string key in new[]{"tasknametitle","tasktargettitle","taskdesctitle","taskprizestitle"})
            {var group=panel.Object(key)??throw Missing(key);var bounds=SourcePrefabView.VisibleWidgetBounds(group);if(group.Position.Y+bounds.Position.Y<previous)group.Position=new(group.Position.X,previous-bounds.Position.Y);previous=group.Position.Y+bounds.End.Y;}
            var scroll=panel.Object("Scroll View")??throw Missing("scroll");if(panel.MakePanelScroll(scroll,"NewSourceTaskTextScroll") is null)throw Missing("clip");

        }
        catch(Exception error)
        {
            Retire();
            if(NewSourceTaskFormResourceException.IsLocalResource(error))throw new NewSourceTaskFormResourceException("TaskForm",error);
            throw;
        }
        // Current owner queries are not local asset failures.
        RefreshAction();return true;
    }
    private static void Validate(NewSourceTaskFormSnapshot s)
    {
        if(s.DisplayOwner is null||s.DisplayRevision<=0||s.QuestId==0||string.IsNullOrWhiteSpace(s.Title)||s.Title.Length>256||s.ConditionText is null||s.ConditionText.Length>8192||s.KnownRewardText is null||s.KnownRewardText.Length>8192||s.SourceDescription is{Length:>8192}||s.SourceDescription is ""||s.Action is{} action&&!Enum.IsDefined(action)||s.CanExecute&&(s.Action is null||s.Waiting||s.OutcomeUnknown))
            throw new InvalidDataException("source_task_form_display_shape");
    }
    private bool Current()=>snapshot is{} s&&adapter is{} a&&ReferenceEquals(a.Current,s)&&a.IsCurrent(s);
    private bool Allowed()=>snapshot is{CanExecute:true,Waiting:false,OutcomeUnknown:false,Action:not null} s&&Current()&&!issued.TryGetValue(s,out _)&&!OwnerUnresolved(s.DisplayOwner);
    private void RefreshAction()
    {if(actionButton is{} button&&GodotObject.IsInstanceValid(button)){button.Disabled=!Allowed();button.TooltipText=button.Disabled?"等待当前服务端能力；结果不明时不重复提交":snapshot?.Action==NewSourceTaskFormAction.Inspect?"重新核验当前NPC：只读取当前角色/任务状态，不接取、不确认对白、不提交、不发奖":"仅发送已准入控制器的意图，等待服务端持久化确认";}}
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
    private void Retire()
    {
        // Every replacement/close/focus/owner-loss/exit path preserves the old
        // issued request. A new ready snapshot is not a persistence receipt.
        RememberUnresolved();generation++;snapshot=null;adapter=null;actionButton=null;MouseFilter=MouseFilterEnum.Ignore;
        foreach(var child in GetChildren().OfType<SourcePrefabView>().ToArray()){child.Hide();RemoveChild(child);child.QueueFree();}
    }
    public override void _Process(double delta){if(!IsOpen)return;if(!Current()){Retire();return;}RefreshAction();}
    public override void _Notification(int what){if(what==NotificationApplicationFocusOut&&IsOpen)Close();}
    public override void _UnhandledKeyInput(InputEvent input){if(IsOpen&&input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape}){Close();GetViewport().SetInputAsHandled();}}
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
