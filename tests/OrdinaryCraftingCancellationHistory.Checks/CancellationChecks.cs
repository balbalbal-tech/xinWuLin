using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using System.Text.Json;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    private const string CancelNotice="已取消制造";
    private static readonly Dictionary<string,string> CancelReasons=new(StringComparer.Ordinal)
    {
        ["craft_cancelled"]="上次制造已取消",
        ["craft_interrupted"]="上次制造已取消：制造中断",
        ["craft_inventory_full"]="上次制造已取消：行囊已满",
        ["craft_weight_exceeded"]="上次制造已取消：行囊负重超限",
        ["craft_item_identity_exhausted"]="上次制造已取消：物品编号已达上限"
    };
    private static OrdinaryCraftingState Cancelled(string code)=>State()with{LastReceipt=new("last-craft","cancelled",code,0)};
    internal static Scenario[] CancellationScenarios()
    {
        var cases=new List<Scenario>();
        foreach(string code in CancelReasons.Keys)cases.Add(new(code,Cancelled(code),Notice:CancelNotice));
        var s=Cancelled("craft_inventory_full");
        cases.AddRange(new[]{
            new Scenario("busy",s,Busy:true,Notice:CancelNotice),
            new Scenario("stale",s,Fresh:false,Notice:"状态待确认"),
            new Scenario("pending",s with{CanStart=false,ReservedStamina=2,Pending=new("new-pending",0,0)},Notice:CancelNotice),
            new Scenario("absent",null,Notice:"原通知"),
            new Scenario("no-receipt",State(),Notice:"原通知"),
            new Scenario("completed",s with{LastReceipt=new("done","completed","",71)},Notice:CompleteNotice),
            new Scenario("pending-receipt",s with{LastReceipt=new("last-craft","pending","craft_inventory_full",0)},Notice:"原通知"),
            new Scenario("unknown-status",s with{LastReceipt=new("last-craft","future","craft_inventory_full",0)},Notice:"原通知"),
            new Scenario("empty-code",Cancelled(""),Notice:CancelNotice),
            new Scenario("unknown-code",Cancelled("future_reason"),Notice:CancelNotice),
            new Scenario("wrong-case",Cancelled("CRAFT_INVENTORY_FULL"),Notice:CancelNotice),
            new Scenario("positive-output",s with{LastReceipt=new("last-craft","cancelled","craft_inventory_full",71)},Notice:CancelNotice),
            new Scenario("current-and-history",s with{CanStart=false,Code="craft_stamina_insufficient",Stamina=0,AvailableStamina=0},Notice:CancelNotice),
            new Scenario("queue-active",s,Notice:CancelNotice,Count:2,Active:true,Completed:1,Requested:3,QueueStatus:"等待当前回执"),
            new Scenario("queue-stopped",s,Notice:CancelNotice,Count:2,Completed:1,Requested:3,QueueStatus:"本地已停止"),
            new Scenario("queue-completed",s,Notice:CancelNotice,Count:2,Completed:3,Requested:3,QueueStatus:"全部已确认入包"),
            new Scenario("queue-unsupported",s with{PolicyVersion=2},Notice:CancelNotice,Count:2),
            new Scenario("unknown-policy",s with{PolicyVersion=2},Notice:CancelNotice),
            new Scenario("empty-notice",s),
            new Scenario("currently-unavailable",s with{CanStart=false},Notice:CancelNotice),
            new Scenario("contradictory-current-code",s with{Code="craft_stamina_insufficient"},Notice:CancelNotice),
            new Scenario("stale-empty-notice",s,Fresh:false)
        });
        return cases.ToArray();
    }
    private static string CancellationLine(Scenario s)=>
        !s.Busy&&s.Fresh&&s.State?.Pending is null&&s.State?.LastReceipt is{Status:"cancelled",ItemInstanceId:0}r&&CancelReasons.TryGetValue(r.Code,out var line)?line:"";
    internal static void ResetChecks(){Completed.Clear();Matrix.Clear();Assertions.Clear();assertions=0;}
    internal static void RunCancellation(string mode,Observation[]? baseline)
    {
        if(mode is not("before" or "candidate"))throw new InvalidOperationException("invalid mode");
        foreach(var s in CancellationScenarios())Matrix.Add(Observe(s,out _));
        if(mode=="before"){
            Case("baseline_interruption_reason_missing",()=>{
                var o=Read("craft_interrupted");Check(o.Display==CancelNotice,"generic notice");
                Check(!o.Text.Contains("制造中断",StringComparison.Ordinal)&&!o.StartDisabled,"historical reason omitted although currently available");
            });
            Case("baseline_capacity_recovered_reason_missing",()=>{
                var o=Read("craft_inventory_full");Check(o.Display==CancelNotice,"generic after recovered capacity");
                Check(!o.Text.Contains("行囊已满",StringComparison.Ordinal)&&!o.StartDisabled,"current capacity does not explain prior cancellation");
            });
            foreach(var s in CancellationScenarios())Controls(s,Read(s.Id));
            return;
        }
        if(baseline is null||baseline.Length!=CancellationScenarios().Length)throw new InvalidOperationException("missing before matrix");
        void Reason(string code){
            var o=Read(code);Check(o.Display==CancelNotice+"\n"+CancelReasons[code],"exact visible historical reason");
            Check(o.Text.EndsWith("\n"+CancelReasons[code],StringComparison.Ordinal),"full text history");
            Check(o.SliderTooltip==o.Text&&o.StartTooltip.StartsWith(o.Text+"\nNEW 数量",StringComparison.Ordinal),"both tooltips");
        }
        Case("cancelled_receipt_generic_history",()=>Reason("craft_cancelled"));
        Case("interrupted_receipt_no_invented_cause",()=>Reason("craft_interrupted"));
        Case("inventory_receipt_after_capacity_recovered",()=>Reason("craft_inventory_full"));
        Case("weight_receipt_history",()=>Reason("craft_weight_exceeded"));
        Case("identity_receipt_history",()=>Reason("craft_item_identity_exhausted"));
        Case("busy_stale_pending_unknown_preserved",()=>{
            foreach(var s in CancellationScenarios().Where(s=>s.Id!="positive-output"&&CancellationLine(s).Length==0))
                Check(Read(s.Id)==baseline.Single(o=>o.Id==s.Id),"fallback unchanged "+s.Id);
        });
        Case("contradictory_output_receipt_preserved",()=>Check(Read("positive-output")==baseline.Single(o=>o.Id=="positive-output"),"no cancellation inference from positive output"));
        Case("current_and_historical_reasons_distinct",()=>{
            var o=Read("current-and-history");
            Check(o.Display.StartsWith(Reasons["craft_stamina_insufficient"]+"\n",StringComparison.Ordinal),"current availability remains");
            Check(o.Display.EndsWith("\n"+CancelReasons["craft_inventory_full"],StringComparison.Ordinal),"history does not use current code");
            Check(!Read("craft_inventory_full").StartDisabled,"recovered state remains enabled");
            Check(Read("currently-unavailable").Display.EndsWith("\n"+CancelReasons["craft_inventory_full"],StringComparison.Ordinal),"unavailable history");
            Check(Read("contradictory-current-code").Display==CancelNotice+"\n"+CancelReasons["craft_inventory_full"],"history not relabelled by current code");
            Check(Read("unknown-policy").Display==CancelNotice+"\n"+CancelReasons["craft_inventory_full"],"finite receipt text is not new policy permission");
        });
        Case("queue_summaries_and_original_notice_preserved",()=>{
            foreach(string id in new[]{"queue-active","queue-stopped","queue-completed","queue-unsupported"}){
                var o=Read(id);var old=baseline.Single(x=>x.Id==id);
                Check(o.Display==old.Display+"\n"+CancelReasons["craft_inventory_full"],"queue display "+id);
                Check(o.Text==old.Text+"\n"+CancelReasons["craft_inventory_full"],"queue status and notice "+id);
            }
        });
        Case("repeat_and_terminal_transitions_no_accumulation",()=>{
            foreach(var s in CancellationScenarios()){
                var expected=Observe(s,out var ui);ui.ShowOrdinaryCrafting(s.State,s.Busy,s.Fresh,s.Notice);
                Check(ui.Snapshot(s.Id)==expected,"repeat "+s.Id);
            }
            var first=CancellationScenarios()[0];_ = Observe(first,out var held);
            foreach(var next in new[]{new Scenario("ready",State()),CancellationScenarios().Single(s=>s.Id=="pending"),CancellationScenarios().Single(s=>s.Id=="completed")}){
                held.ShowOrdinaryCrafting(next.State,next.Busy,next.Fresh,next.Notice);
                Check(held.Snapshot(next.Id)==Observe(next,out _),"transition "+next.Id);
            }
        });
        Case("unchanged_all_controls_and_event_matrix",()=>{
            foreach(var s in CancellationScenarios()){
                var o=Read(s.Id);var old=baseline.Single(x=>x.Id==s.Id);string line=CancellationLine(s),suffix=line.Length==0?"":"\n"+line;
                Controls(s,o);
                Check(o.Display==old.Display+suffix,"display projection "+s.Id);
                Check(o.Text==old.Text+suffix,"text projection "+s.Id);
                Check(o.StartTooltip==old.StartTooltip.Replace(old.Text,old.Text+suffix,StringComparison.Ordinal),"tooltip projection "+s.Id);
                Check(o with{Display=old.Display,Text=old.Text,StartTooltip=old.StartTooltip,SliderTooltip=old.SliderTooltip}==old,"all non-text state unchanged "+s.Id);
            }
        });
        Case("immutable_input_and_no_refund_or_action_claim",()=>{
            foreach(var s in CancellationScenarios()){
                string original=JsonSerializer.Serialize(s);_ = Observe(s,out _);
                Check(JsonSerializer.Serialize(s)==original,"immutable dto/notice "+s.Id);
                Check(!Read(s.Id).Display.Contains("退款",StringComparison.Ordinal),"no refund claim "+s.Id);
            }
            string interrupted=Read("craft_interrupted").Display;
            Check(!interrupted.Contains("移动",StringComparison.Ordinal)&&!interrupted.Contains("退出",StringComparison.Ordinal)&&!interrupted.Contains("重启",StringComparison.Ordinal),"no invented interruption cause");
            Check(Read("craft_cancelled").Display==CancelNotice+"\n上次制造已取消","no actor/action attribution");
        });
    }
}
