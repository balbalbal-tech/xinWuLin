using System.Text;using System.Text.Json.Nodes;using Jianxia2.Shared;using Jianxia2.Client.Business;
void Check(bool ok,string why){if(!ok)throw new Exception(why);}
string H(char c)=>new(c,64);
var producer=new Producer();
var source=new StoredAdventurePlayer(7,1,100,new(new(new(10),H('a')),new(new(20,0,500),H('b'))),new(new(new(30),H('c')),new(new(40,500,520),H('d'))),new(new(new(50),H('e')),new(new(60,520,540),H('f'))),new(new(new(70),H('1')),new(new(80,540,560),H('2'))));
int[] ids=[261,262,263,264,266,268,269,270,271,272,273,274,275,276,277,278,279,280,281,282];
string[] from=["yesou","yesou","weapons","weapons","mens-clothing","accessories","medicine","general-store","yesou","city-guard","martial-teacher","martial-teacher","martial-teacher","restaurant","escort","yesou","storage","storage","baixiaosheng","yesou"];
string[] to=["yesou","weapons","weapons","mens-clothing","accessories","medicine","general-store","yesou","city-guard","martial-teacher","martial-teacher","martial-teacher","restaurant","escort","yesou","storage","storage","baixiaosheng","yesou","yesou"];
var tasks=ids.Select((id,i)=>new StarterStoryTaskState(id,"task",from[i],to[i],false,true,true,false,false,"","",[],[])).ToArray();
var state=new StarterStoryState(7,1,100,8,560,0,64,0,1000,21,0,tasks,[],1,StarterStoryEnvelope.CityCatalog,"new-original-citytour264-272-unopened-rewards-v1",1,2){
 StarterTraining=new("starter-training-targets-v1","0df625e0d71249c1a7b31e66f4022482151bebd3e1dcb01cfbe42e200d4006f7",true,3,3,true,1),
 StarterTown=new("new-original-starter274-278-atomic-v1","86c437a2f7185f115e62953311ebc47412e60529925fb4cb74f6e2904cabe85a",true,[7001,7002],true,1,null),
 NoviceHunting=new("new-novice279-282-finite-hunting-v1","3862333bd45c21529acbd49ae43374566fee5c05f1d4409010484708798decc3",true,true),
 Quest283=new(Quest283Contract.Policy,Quest283Contract.SourcePrizeSha256,7,1,100,100,"completed",new('a',32),H('a'),new('b',32),H('b'),500),
 ContinuationJournal=producer.ProjectContinuationJournal(source)};
StarterStoryReply Reply(StarterStoryState s)=>new(){RequestId="journal",RequestOpcode=StarterStoryOp.StateRequest,Enabled=true,Accepted=true,Saved=true,SwitchPolicy="new-explicit-starter261-282-enable-v1",State=s};
bool Valid(StarterStoryState s)=>StarterStoryEnvelope.TryReply(new Packet(StarterStoryOp.Reply,WireJson.Encode(Reply(s))),out _);
Check(Valid(state),"actual producer -> shared wire -> full starter envelope four completed");
Check(Valid(state with{ContinuationJournal=null}),"old producer omission remains accepted");
var accepted=state with{ContinuationJournal=producer.ProjectContinuationJournal(source with{Quest295=source.Quest295! with{Completion=null}})};
Check(Valid(accepted),"accepted last row actual producer");
foreach(var bad in new[]{state.ContinuationJournal! with{Version=2},state.ContinuationJournal! with{CharacterId=8},state.ContinuationJournal! with{Generation=2},state.ContinuationJournal! with{Revision=99},state.ContinuationJournal! with{Rows=state.ContinuationJournal!.Rows.Reverse().ToArray()},state.ContinuationJournal! with{Rows=state.ContinuationJournal!.Rows.Concat([state.ContinuationJournal.Rows[3]]).ToArray()}})Check(!Valid(state with{ContinuationJournal=bad}),"bad snapshot rejected");
var early=new StarterStoryState(7,1,1,1,0,0,64,0,1000,0,0,tasks.Take(3).Select(t=>t with{Completed=false,ObjectiveMet=false}).ToArray(),[],0,StarterStoryEnvelope.Catalog,"new-original-starter261-263-atomic-v1"){ContinuationJournal=producer.ProjectContinuationJournal(new(7,1,1))};
var earlyReply=Reply(early) with{SwitchPolicy="new-explicit-starter261-263-enable-v1"};Check(StarterStoryEnvelope.TryReply(new Packet(StarterStoryOp.Reply,WireJson.Encode(earlyReply)),out _),"valid empty snapshot no eligibility inference");
var bytes=WireJson.Encode(Reply(state));Check(bytes.Length<65536,"small fixture within packet budget, not universal max proof");
var json=JsonNode.Parse(bytes)!.AsObject();var row=json["state"]!["continuationJournal"]!["rows"]![0]!.AsObject();row.Remove("acceptanceSha256");Check(!StarterStoryEnvelope.TryReply(new Packet(StarterStoryOp.Reply,Encoding.UTF8.GetBytes(json.ToJsonString())),out _),"missing receipt field rejected");
var raw=Encoding.UTF8.GetString(bytes).Replace("\"acceptedRevision\":10","\"acceptedRevision\":10,\"acceptedRevision\":10");Check(!StarterStoryEnvelope.TryReply(new Packet(StarterStoryOp.Reply,Encoding.UTF8.GetBytes(raw)),out _),"duplicate receipt field rejected");
Console.WriteLine("PASS actual producer cut + actual DTO/WireJson + complete StarterStoryEnvelope; outer storage and unused player boundary doubles; no Host/Store/lifecycle execution");

var root=new Root();var gate=new Gate(root);Check(gate.Read(new(7)) is not null,"ordinary owner included");root.MobileMetricRecords[7]=true;Check(gate.Read(new(7)) is null,"metric owner omitted");root.MobileMetricRecords.Clear();root.MobileRuntimeRecords[7]=true;Check(gate.Read(new(7)) is null,"runtime owner omitted");root.MobileRuntimeRecords.Clear();Check(gate.Read(new(7,new object())) is null,"taskflow owner omitted");var next=new Root();next.MobileMetricRecords[7]=true;Check(gate.Read(new(7),next) is null,"current commit root selected");
