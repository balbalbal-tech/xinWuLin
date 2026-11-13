using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using System.Text.Json;
namespace Jianxia2.Client.UI;
internal sealed record Scenario(string Id,OrdinaryCraftingState? State,bool Busy=false,bool Fresh=true,string Notice="",int Count=1,bool Active=false,int Completed=0,int Requested=0,string QueueStatus="");
internal sealed record Observation(string Id,string Display,string Text,string StartTooltip,string SliderTooltip,bool StartDisabled,bool CancelDisabled,bool AddDisabled,bool SubtractDisabled,string StartCaption,string CancelCaption,string CountText,string InputText,bool InputEditable,string FamilyLevel,string StaminaText,string ExperienceText,double Fill,Color StartModulate,Color CancelModulate,int EventCalls,int StartSubscribers,int CancelSubscribers);
public partial class GameUi
{
    internal static readonly List<string> Completed=new();
    internal static readonly List<Observation> Matrix=new();
    internal static readonly List<object> Assertions=new();
    private static int assertions;
    private int observedEvents;
    private void RecordEvent()=>observedEvents++;
    private static void Check(bool ok,string label){assertions++;if(!ok)throw new InvalidOperationException(label);}
    private static void Case(string label,Action body){int start=assertions;body();Completed.Add(label);Assertions.Add(new{Label=label,Assertions=assertions-start});Console.WriteLine("PASS "+label);}
    private static readonly Dictionary<string,string> Reasons=new(StringComparer.Ordinal)
    {
        ["craft_inventory_full"]="当前不可制作：行囊已满",
        ["craft_stamina_insufficient"]="当前不可制作：精力不足",
        ["craft_history_capacity"]="当前不可制作：制造记录已达上限",
        ["craft_weight_exceeded"]="当前不可制作：行囊负重超限",
        ["craft_item_identity_exhausted"]="当前不可制作：物品编号已达上限"
    };
    private static OrdinaryCraftingState State(string code="",bool canStart=true)=>new(7,1,10,20,true,OrdinaryCraftingQueue.Policy,1,100,100,0,100,canStart,code,
        new(1,"窝头",1,"家传技艺",1,1,2,0,3000,54,"unknown",1,1,1,0,999),null,null);
    private static OrdinaryCraftingState Pending()=>State("craft_inventory_full",false)with{ReservedStamina=2,Pending=new("pending",0,0)};
    private static OrdinaryCraftingState Depleted()=>State("craft_stamina_insufficient",false)with{Stamina=0,AvailableStamina=0,LastReceipt=new("done","completed","",71)};
    private const string CompleteNotice="制造完成 · 已放入行囊";
    internal static Scenario[] Scenarios()
    {
        var cases=new List<Scenario>();
        foreach(string code in Reasons.Keys)cases.Add(new(code,code=="craft_stamina_insufficient"?Depleted():State(code,false),Notice:code=="craft_stamina_insufficient"?CompleteNotice:""));
        cases.AddRange(new[]{
            new Scenario("busy",State("craft_inventory_full",false),Busy:true,Notice:"旧通知"),
            new Scenario("stale",State("craft_inventory_full",false),Fresh:false,Notice:"状态待确认"),
            new Scenario("stale-empty",State("craft_inventory_full",false),Fresh:false),
            new Scenario("pending",Pending(),Notice:"旧通知"),
            new Scenario("contradictory-canstart",State("craft_inventory_full",true)),
            new Scenario("unknown",State("future_code",false),Notice:"保留通知"),
            new Scenario("empty",State("",false)),
            new Scenario("absent",null),
            new Scenario("ready",State()),
            new Scenario("not-adopted",State()with{Adopted=false}),
            new Scenario("unlearned",State("",false)with{Recipe=State().Recipe with{KnownLevel=0}}),
            new Scenario("queue-active",State("craft_inventory_full",false),Notice:"原通知",Count:2,Active:true,Completed:1,Requested:3,QueueStatus:"等待当前回执"),
            new Scenario("queue-stopped",State("craft_inventory_full",false),Count:2,Completed:1,Requested:3,QueueStatus:"本地已停止"),
            new Scenario("queue-completed",Depleted(),Notice:CompleteNotice,Count:2,Completed:3,Requested:3,QueueStatus:"全部已确认入包"),
            new Scenario("unsupported",State("craft_inventory_full",false)with{PolicyVersion=2},Count:2),
            new Scenario("count-max",State(),Count:10),
            new Scenario("count-two",State(),Count:2),
            new Scenario("count-pending",Pending(),Count:2),
            new Scenario("count-busy",State(),Busy:true,Count:2),
            new Scenario("count-stale",State(),Fresh:false,Count:2),
            new Scenario("zero-maximum",State("",false)with{MaximumStamina=0}),
            new Scenario("half-stamina",State()with{Stamina=50,AvailableStamina=50})
        });
        return cases.ToArray();
    }
    private static string Prefix(Scenario s)=>!s.Busy&&s.Fresh&&s.State is{CanStart:false,Pending:null}state&&Reasons.TryGetValue(state.Code,out var reason)?reason+"\n":"";
    private static Observation Observe(Scenario s,out GameUi ui)
    {
        ui=new GameUi();ui.MountForShow(s.Count);
        ui.OrdinaryCraftingOpenRequested+=ui.RecordEvent;
        ui.OrdinaryCraftingStartRequested+=ui.RecordEvent;
        ui.OrdinaryCraftingCancelRequested+=ui.RecordEvent;
        ui.OrdinarySkillsOpenRequested+=ui.RecordEvent;
        // Read subscription only, not invoke Open or any request.
        Check(ui.OrdinaryCraftingOpenRequested?.GetInvocationList().Length==1,"open listener");
        ui.ObserveOrdinaryCraftingQueue(s.Active,s.Completed,s.Requested,s.QueueStatus);
        ui.ShowOrdinaryCrafting(s.State,s.Busy,s.Fresh,s.Notice);
        return ui.Snapshot(s.Id);
    }
    private Observation Snapshot(string id)
    {
        var p=_craftingPanel!;var count=p.Object("$InputCountObj?")!;var input=count.FindChildren("*","LineEdit",true,false).Cast<LineEdit>().Single();
        return new(id,p.Text("$jingliAndJingduValue"),OrdinaryCraftingText,_craftingStart!.TooltipText,p.Object("$JingliAndjingduSlider")!.TooltipText,
            _craftingStart.Disabled,_craftingCancel!.Disabled,_craftingAdd!.Disabled,_craftingSubtract!.Disabled,
            SourcePrefabView.ChildComponent<Label>(p.Object("$MakeBtn")!,"lab")!.Text,
            SourcePrefabView.ChildComponent<Label>(p.Object("$MakeAllBtn")!,"lab")!.Text,
            SourcePrefabView.ChildComponent<Label>(count,"$countLbl")!.Text,input.Text,input.Editable,
            SourcePrefabView.ChildComponent<Label>(_craftingFamily!,"$skillLevel")!.Text,p.Text("$JingliValue"),p.Text("getexp"),
            p.Fills["$JingliAndjingduSlider/shulian"],p.Object("$MakeBtn")!.Modulate,p.Object("$MakeAllBtn")!.Modulate,
            observedEvents,_craftingStart.SubscriberCount,_craftingCancel.SubscriberCount);
    }
    private static Observation Read(string id)=>Matrix.Single(x=>x.Id==id);
    private static void Controls(Scenario s,Observation o)
    {
        bool locked=s.Busy||!s.Fresh||s.State?.Pending is not null||s.Active;
        Check(o.StartDisabled==(s.Active||s.Busy||!s.Fresh||s.State?.CanStart!=true||(s.Count>1&&!OrdinaryCraftingQueue.Known(s.State))),"start unchanged "+s.Id);
        Check(o.CancelDisabled==(!s.Active&&(s.Busy||!s.Fresh||s.State?.Pending is null)),"cancel unchanged "+s.Id);
        Check(o.AddDisabled==(locked||s.Count>=10)&&o.SubtractDisabled==(locked||s.Count<=1),"count locks "+s.Id);
        Check(o.StartCaption==(s.Count==1?"制造1件":$"制造{s.Count}件 NEW")&&o.CancelCaption==(s.Active?"停止后续":"取消制造"),"captions "+s.Id);
        Check(o.CountText==s.Count.ToString()&&o.InputText==s.Count.ToString()&&!o.InputEditable,"readonly count "+s.Id);
        Check(o.Fill==(s.State is null||s.State.MaximumStamina<=0?0:s.State.AvailableStamina/(double)s.State.MaximumStamina),"fill "+s.Id);
        Check(o.EventCalls==0&&o.StartSubscribers==1&&o.CancelSubscribers==1,"no requests/rebind "+s.Id);
        Check(o.SliderTooltip==o.Text&&o.StartTooltip.StartsWith(o.Text+"\nNEW 数量",StringComparison.Ordinal),"tooltip "+s.Id);
        Check(o.StartModulate==(o.StartDisabled?new Color(.48f,.48f,.48f,1):Colors.White)&&o.CancelModulate==(o.CancelDisabled?new Color(.48f,.48f,.48f,1):Colors.White),"modulate "+s.Id);
    }
    internal static void Run(string mode,Observation[]? baseline)
    {
        foreach(var s in Scenarios()){var o=Observe(s,out _);Matrix.Add(o);}
        if(mode=="before")
        {
            Case("baseline_full_inventory_generic",()=>{var o=Read("craft_inventory_full");Check(o.Display=="条件不足","generic gap");Check(!o.Text.Contains("行囊已满",StringComparison.Ordinal)&&o.StartDisabled,"reason missing; disabled");});
            Case("baseline_depleted_after_completed",()=>{var o=Read("craft_stamina_insufficient");Check(o.Display==CompleteNotice,"success notice remains");Check(!o.Text.Contains("精力不足",StringComparison.Ordinal)&&o.StartDisabled,"current shortage missing");});
            foreach(var s in Scenarios())Controls(s,Read(s.Id));
            return;
        }
        if(mode!="candidate"||baseline is null)throw new InvalidOperationException("mode/baseline");
        Case("inventory_full_reason",()=>{var o=Read("craft_inventory_full");Check(o.Display==Reasons["craft_inventory_full"]+"\n条件不足","inventory reason");Check(o.Text.Contains(o.Display,StringComparison.Ordinal),"full text");});
        Case("stamina_reason_retains_completed",()=>{var o=Read("craft_stamina_insufficient");Check(o.Display==Reasons["craft_stamina_insufficient"]+"\n"+CompleteNotice,"reason plus completion");Check(o.Text.Contains("精力 0/100",StringComparison.Ordinal),"stamina value");});
        Case("history_capacity_reason",()=>Check(Read("craft_history_capacity").Display==Reasons["craft_history_capacity"]+"\n条件不足","history"));
        Case("weight_reason",()=>Check(Read("craft_weight_exceeded").Display==Reasons["craft_weight_exceeded"]+"\n条件不足","weight"));
        Case("identity_capacity_reason",()=>Check(Read("craft_item_identity_exhausted").Display==Reasons["craft_item_identity_exhausted"]+"\n条件不足","identity"));
        Case("busy_keeps_confirmation",()=>Check(Read("busy").Display=="等待服务器确认…","busy"));
        Case("stale_keeps_sync_notice",()=>{Check(Read("stale").Display=="状态待确认","stale notice");Check(Read("stale-empty").Display=="正在同步…","stale fallback");});
        Case("pending_keeps_countdown",()=>Check(Read("pending").Display=="制造中 · 0.0秒","expired deterministic countdown"));
        Case("canstart_ignores_contradictory_code",()=>{var o=Read("contradictory-canstart");Check(o.Display=="3秒制造（新增规则）"&&!o.StartDisabled,"canStart unchanged");});
        Case("unknown_empty_keep_fallback",()=>{Check(Read("unknown").Display=="保留通知","unknown");Check(Read("empty").Display=="条件不足","empty");Check(Read("unlearned").Display=="尚未学习","unlearned");Check(Read("absent").Display=="条件不足","absent");});
        Case("queue_summaries_retained",()=>{
            Check(Read("queue-active").Display==Reasons["craft_inventory_full"]+"\nNEW 1/3 · 当前条件不足","active");
            Check(Read("queue-stopped").Display==Reasons["craft_inventory_full"]+"\nNEW 后续停止 · 当前条件不足","stopped");
            Check(Read("queue-completed").Display==Reasons["craft_stamina_insufficient"]+"\nNEW 已完成3/3","completed");
            Check(Read("unsupported").Display==Reasons["craft_inventory_full"]+"\nNEW队列不支持当前规则","unsupported");
            Check(Read("queue-active").Text.Contains("等待当前回执\n原通知",StringComparison.Ordinal),"queue and notice");
            Check(Read("queue-completed").Text.Contains(CompleteNotice,StringComparison.Ordinal),"queue retains completion");
        });
        Case("unchanged_controls_and_notice_matrix",()=>{
            Check(baseline.Length==Scenarios().Length,"matrix count");
            foreach(var s in Scenarios())
            {
                var o=Read(s.Id);var old=baseline.Single(x=>x.Id==s.Id);string prefix=Prefix(s);
                Controls(s,o);
                Check(o.Display==prefix+old.Display,"display projection "+s.Id);
                string expectedText=old.Text;int split=expectedText.IndexOf('\n',expectedText.IndexOf('\n')+1)+1;
                expectedText=expectedText.Insert(split,prefix);
                Check(o.Text==expectedText,"text projection "+s.Id);
                Check(o.StartTooltip==old.StartTooltip.Replace(old.Text,expectedText,StringComparison.Ordinal),"start tooltip projection "+s.Id);
                Check(o with{Display=old.Display,Text=old.Text,StartTooltip=old.StartTooltip,SliderTooltip=old.SliderTooltip}==old,"all remaining UI fields unchanged "+s.Id);
                var repeated=Observe(s,out var ui);ui.ShowOrdinaryCrafting(s.State,s.Busy,s.Fresh,s.Notice);
                Check(ui.Snapshot(s.Id)==repeated,"repeated Show no accumulated prefix "+s.Id);
            }
        });
    }
}
