using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Shared;
using Jianxia2.Client.Business;

var checks = new List<string>();
void Check(bool value, string name) { if (!value) throw new InvalidDataException(name); checks.Add(name); }
var routes = new Dictionary<int,(string From,string To)> {
 [261]=("yesou","yesou"),[262]=("yesou","weapons"),[263]=("weapons","weapons"),[264]=("weapons","mens-clothing"),
 [266]=("mens-clothing","accessories"),[268]=("accessories","medicine"),[269]=("medicine","general-store"),
 [270]=("general-store","yesou"),[271]=("yesou","city-guard"),[272]=("city-guard","martial-teacher")};
var tasks=routes.Select(r=>new StarterStoryTaskState(r.Key,TaskJournalSource.Name(r.Key)!,r.Value.From,r.Value.To,false,true,true,false,false,"starter_wrong_npc","starter_wrong_npc",[],[])).ToArray();
var receipts=tasks.Where(t=>t.TaskId>=264).Select((t,i)=>new TaskJournalRewardReceipt(t.TaskId,10+i*2,
    t.TaskId==264?7:t.TaskId==266?0:TaskJournalReceiptRules.MaximumExperience(t.TaskId),TaskJournalReceiptRules.ExpectedCash(t.TaskId),
    TaskJournalReceiptRules.ExpectedItem(t.TaskId) is {} item ? [new(i+1,1,item.PrizeId,item.Name,item.Quantity)]:[])).ToArray();
var state=new StarterStoryState(5,2,50,1,0,0,64,0,1000,10,0,tasks,[],1,StarterStoryEnvelope.CityCatalog,"new-original-citytour264-272-unopened-rewards-v1",1,2)
    {JournalRewards=new(5,2,50,receipts)};
var reply=new StarterStoryReply{RequestId="journal",RequestOpcode=StarterStoryOp.StateRequest,Enabled=true,Accepted=true,Saved=true,SwitchPolicy="new-explicit-starter261-272-enable-v1",State=state};
bool Valid(StarterStoryState value)=>StarterStoryEnvelope.TryReply(new(StarterStoryOp.Reply,WireJson.Encode(reply with {State=value})),out _);
Check(Valid(state),"canonical bounded receipt snapshot admitted");
Check(TaskJournalModel.EarnedRewards(state,tasks[3]).Contains("经验 +7"),"actual reduced EXP7 not nominal20");
Check(TaskJournalModel.EarnedRewards(state,tasks[4]).Contains("经验 +0"),"capped zero EXP remains zero");
Check(TaskJournalModel.EarnedRewards(state,tasks[5]).Contains("金创散 ×20"),"historical medicine20 survives empty current inventory");
foreach(var task in tasks.Take(3))Check(TaskJournalModel.EarnedRewards(state,task).Contains("无法核实"),"no invented receipt for"+task.TaskId);
Check(TaskJournalModel.EarnedRewards(state,tasks[3] with {Completed=false,Accepted=true}).Contains("暂无"),"current task never marked paid");
Check(Valid(state with {JournalRewards=null})&&TaskJournalModel.EarnedRewards(state with {JournalRewards=null},tasks[3]).Contains("无法核实"),"older server missing receipt remains explicit unknown");
void Bad(Func<TaskJournalRewardSnapshot,TaskJournalRewardSnapshot> mutate,string label){var bad=state with{JournalRewards=mutate(state.JournalRewards!)};Check(!Valid(bad),label);Check(TaskJournalModel.EarnedRewards(bad,tasks[3]).Contains("校验失败"),label+" cannot render confirmed reward");}
Bad(s=>s with{CharacterId=6},"foreign actor");Bad(s=>s with{Generation=1},"stale generation");Bad(s=>s with{Revision=49},"stale snapshot");Bad(s=>s with{Revision=51},"future snapshot");
Bad(s=>s with{Receipts=[..receipts.Skip(1)]},"missing completed receipt");Bad(s=>s with{Receipts=[..receipts,receipts[0]]},"duplicate receipt");
void BadFirst(Func<TaskJournalRewardReceipt,TaskJournalRewardReceipt> mutate,string label)=>Bad(s=>s with{Receipts=[mutate(receipts[0]),..receipts.Skip(1)]},label);
BadFirst(r=>r with{TaskId=283},"unadmitted task");BadFirst(r=>r with{TaskId=261},"invented starter receipt");BadFirst(r=>r with{CompletedRevision=51},"future completion");BadFirst(r=>r with{CompletedRevision=0},"zero completion");BadFirst(r=>r with{Experience=-1},"negative reward");BadFirst(r=>r with{Experience=21},"reward above source bound");BadFirst(r=>r with{Cash=1},"unissued money");
BadFirst(r=>r with{Items=[r.Items[0] with{Quantity=2}]},"duplicate item quantity");BadFirst(r=>r with{Items=[r.Items[0] with{Name="<color=green>invented"}]},"malformed item text");BadFirst(r=>r with{Items=[r.Items[0],r.Items[0]]},"duplicate item record");
Bad(s=>s with{Receipts=[receipts[0],receipts[1] with{CompletedRevision=receipts[0].CompletedRevision},..receipts.Skip(2)]},"stale completion ordering");
Bad(s=>s with{Receipts=[receipts[0],receipts[1] with{Items=[receipts[1].Items[0] with{InstanceId=receipts[0].Items[0].InstanceId}]},..receipts.Skip(2)]},"same item paid twice");
foreach(var value in new[]{"unknown","null", "duplicate"}) {
 var node=JsonNode.Parse(WireJson.Encode(reply))!;var journal=node["state"]!["journalRewards"]!;
 if(value=="unknown")journal["unowned"]=true;else if(value=="null")journal["receipts"]=null;else journal["receipts"]![0]!["extra"]=1;
 Check(!StarterStoryEnvelope.TryReply(new(StarterStoryOp.Reply,Encoding.UTF8.GetBytes(node.ToJsonString())),out _),"strict malformed receipt "+value);
}
var raw = Encoding.UTF8.GetString(WireJson.Encode(reply));
Check(!StarterStoryEnvelope.TryReply(new(StarterStoryOp.Reply, Encoding.UTF8.GetBytes(raw.Replace("\"completedRevision\":10", "\"completedRevision\":10,\"completedRevision\":10"))), out _), "duplicate JSON receipt key rejected");
var missing = JsonNode.Parse(raw)!; missing["state"]!["journalRewards"]!["receipts"]![0]!.AsObject().Remove("cash");
Check(!StarterStoryEnvelope.TryReply(new(StarterStoryOp.Reply, Encoding.UTF8.GetBytes(missing.ToJsonString())), out _), "missing receipt field rejected");
Check(TaskJournalSource.Description(tasks[3],"甲","male").Contains("行走江湖"),"completed city gets pinned description despite empty wire dialogue");
Check(TaskJournalSource.Description(tasks[0],"甲","male").Contains("原始接取对白"),"source dialogue explicitly labelled");
Check(TaskJournalSource.Description(tasks[0] with{TaskId=283},"甲","male").Contains("尚未核实"),"unknown source task has no invented description");
Check(TaskJournalSource.Description(tasks[0] with{Name="malformed"},"甲","male").Contains("尚未核实"),"source task title binding");
var novice=tasks[0] with{TaskId=282,Name=TaskJournalSource.Name(282)!};
var text=TaskJournalSource.Description(novice,"<color=green>[url]坏名[/url]","female");
Check(!text.Contains("<")&&!text.Contains("[")&&text.Contains("坏名"),"malicious character name is inert text");
Check(TaskJournalSource.PlainText("<ctrl> <Enter> <F6> <color=yellow>文字<color> [url] <broken")=="＜ctrl＞ ＜Enter＞ ＜F6＞ 文字 ［url］ ＜broken","exact tags removed but original key labels and malformed tags safely retained");
Check(TaskJournalSource.PlainText("\0A\u001bB\nC")=="AB\nC","control text filtered");Check(TaskJournalSource.PlainText(new string('字',8193)).Contains("超出"),"malformed oversized text bounded");
Check(TaskJournalSource.Description(novice,"甲","male").Contains("窝头"),"all source282 paragraphs retained");
Check(TaskJournalSource.Description(tasks[0] with{TaskId=274,Name=TaskJournalSource.Name(274)!},"甲","male").Contains("不授予或验证轻功"),"known lightness source gap disclosed");
Check(TaskJournalSource.Description(tasks[0] with{TaskId=279,Name=TaskJournalSource.Name(279)!},"甲","male").Contains("不能据此原文认定已开放"),"storage omission never invents entitlement");
string before=JsonSerializer.Serialize(state);for(int i=0;i<100;i++)foreach(var task in tasks){_=TaskJournalModel.EarnedRewards(state,task);_=TaskJournalSource.Description(task,"甲","male");}Check(before==JsonSerializer.Serialize(state),"repeated presentation cannot mutate receipt or task state");
var bag=tasks[0] with{TaskId=281,Name=TaskJournalSource.Name(281)!};var bagState=state with{Tasks=[bag],JournalRewards=new(5,2,50,[new(281,40,500,0,[new(999,1,256,"新手头饰包",1)])])};
Check(TaskJournalModel.EarnedRewards(bagState,bag).Contains("新手头饰包 ×1")&&!TaskJournalModel.EarnedRewards(bagState,bag).Contains("风雨巾"),"opened281 bag remains original award, never substituted cap");
Console.WriteLine(JsonSerializer.Serialize(new{passed=true,assertions=checks.Count,checks},new JsonSerializerOptions{WriteIndented=true}));
