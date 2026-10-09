using System.Text;
using System.Text.Json.Nodes;
using Jianxia2.Client.Business;
using Jianxia2.Shared;
int checks = 0;
void Check(bool value, string label) { if (!value) throw new InvalidOperationException(label); checks++; }
Packet Packet(ushort op, object value) => new(op, WireJson.Encode(value));
string request = new('1',32), operation = new('2',32), completedOperation = new('3',32), session = new('4',32), hash = new('a',64), completedHash = new('b',64);
var task = new StarterStoryTaskState(283,Quest283Contract.TaskName,"yesou","xuan-ci",false,false,false,true,false,"","quest283_acceptance_required",Quest283Envelope.AcceptDialogue,[]);
var unaccepted = new Quest283State { Enabled=true,Saved=true,CharacterId=1,Generation=1,ActorRevision=10,PlayerRevision=10,PositionRevision=3,
 GsMap=100,ClientMap=10025,MovementSession=session,MapEpoch="initial",Task=task };
var accepted = unaccepted with { ActorRevision=11,PlayerRevision=11,Phase="accepted",AcceptanceOperationId=operation,AcceptanceReceiptSha256=hash,
 Task=task with {Accepted=true,ObjectiveMet=true,CanAccept=false,CanFinish=true} };
var completed = accepted with {ActorRevision=12,PlayerRevision=12,Phase="completed",Experience=500,Sect=1,CompletionOperationId=completedOperation,CompletionReceiptSha256=completedHash,CompletionExperience=500,
 Task=accepted.Task with {Accepted=false,Completed=true,CanFinish=false} };
foreach (var state in new[]{unaccepted,accepted,completed}) Check(Quest283Envelope.StateValid(state),"valid_phase_"+state.Phase);
Check(Quest283Envelope.StateValid(unaccepted with {Enabled=false,Sect=1,Task=task with{CanAccept=false}}),"disabled_legacy_sect1_not_forged_completion");
Check(Quest283Envelope.StateValid(completed with {CompletionExperience=0}),"capped_actual_zero_reward");
foreach(var invalid in new[]{unaccepted with{QuestId=284},unaccepted with{CharacterId=0},unaccepted with{Generation=0},unaccepted with{ActorRevision=0},unaccepted with{PlayerRevision=0},
 unaccepted with{PositionRevision=0},unaccepted with{GsMap=204},unaccepted with{ClientMap=10007},unaccepted with{MovementSession=hash},unaccepted with{MapEpoch="fake"},
 unaccepted with{Policy="fake"},unaccepted with{SourcePrizeSha256=hash},unaccepted with{Sect=1},unaccepted with{Phase="completed"},unaccepted with{Experience=-1},unaccepted with{Experience=2_000_000_001},
 unaccepted with{AcceptanceOperationId=operation},unaccepted with{Task=task with{TaskId=284}},unaccepted with{Task=task with{Name="玄慈送礼"}},unaccepted with{Task=task with{FromNpcKey="xuan-ci"}},
 unaccepted with{Task=task with{ToNpcKey="yesou"}},unaccepted with{Task=task with{Accepted=true}},unaccepted with{Task=task with{Completed=true}},unaccepted with{Task=task with{CanFinish=true}},
 unaccepted with{Task=task with{ObjectiveMet=true}},unaccepted with{Task=task with{AcceptDialogue=[]}},unaccepted with{Task=task with{FinishDialogue=["invented"]}},
 accepted with{AcceptanceOperationId=""},accepted with{AcceptanceReceiptSha256=""},accepted with{Sect=1},accepted with{CompletionExperience=1},accepted with{CompletionOperationId=completedOperation},
 completed with{Sect=0},completed with{CompletionOperationId=operation},completed with{CompletionReceiptSha256=hash},completed with{CompletionExperience=501},completed with{Task=completed.Task with{ObjectiveMet=false}}})
 Check(!Quest283Envelope.StateValid(invalid),"invalid_state_rejected");
var menu = new Quest283Menu(hash,"yesou","野叟",24849,1116,"accept",10,10,3,DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()+30000);
Check(Quest283Envelope.StateValid(unaccepted with{Menu=menu}),"true_yesou_menu");
foreach(var changed in new[]{menu with{NpcKey="xuan-ci"},menu with{NpcName="玄慈"},menu with{SourceSpawnId=1116},menu with{SourceEntryId=24849},menu with{Action="finish"},
 menu with{ActorRevision=9},menu with{PlayerRevision=9},menu with{PositionRevision=2},menu with{Token=operation},menu with{ExpiresUnixMs=0}})
 Check(!Quest283Envelope.StateValid(unaccepted with{Menu=changed}),"wrong_menu_identity");
var shaolin = accepted with{GsMap=204,ClientMap=10007,MapEpoch=hash};
var xuanciMenu=menu with{NpcKey="xuan-ci",NpcName="玄慈",SourceSpawnId=15280,SourceEntryId=1252,Action="finish",ActorRevision=11,PlayerRevision=11};
Check(Quest283Envelope.StateValid(shaolin with{Menu=xuanciMenu}),"true_xuanci_menu");
Check(!Quest283Envelope.StateValid(shaolin with{Menu=xuanciMenu,Enabled=false,Task=shaolin.Task with{CanFinish=false}}),"disabled_no_menu");
var reply=new Quest283Reply{RequestId=request,RequestOpcode=Quest283Op.StateRequest,Accepted=true,Saved=true,State=unaccepted};
Check(Quest283Envelope.TryReply(Packet(Quest283Op.Reply,reply),out _),"reply_state");
Check(Quest283Envelope.TryReply(Packet(Quest283Op.Reply,reply with{Saved=false,State=unaccepted with{Saved=false}}),out _),"unsaved_read");
Check(Quest283Envelope.TryReply(Packet(Quest283Op.Reply,reply with{RequestOpcode=Quest283Op.Open,State=unaccepted with{Menu=menu}}),out _),"reply_open");
Check(Quest283Envelope.TryReply(Packet(Quest283Op.Reply,reply with{RequestOpcode=Quest283Op.Commit,OperationId=operation,State=accepted}),out _),"reply_commit");
foreach(var invalid in new[]{reply with{Accepted=true,Code="not_selected"},reply with{Accepted=true,Code="business_cold_reload_required"},reply with{Accepted=true,Code="quest283_cold_reload_required"},reply with{Accepted=true,Code="cold_reload_required"},reply with{Version=2},reply with{RequestId=""},reply with{RequestOpcode=StarterStoryOp.StateRequest},reply with{OperationId=operation},reply with{WasReplay=true},
 reply with{State=null},reply with{Saved=false},reply with{State=unaccepted with{Menu=menu}},reply with{RequestOpcode=Quest283Op.Open},
 reply with{RequestOpcode=Quest283Op.Commit,State=accepted},reply with{RequestOpcode=Quest283Op.Commit,OperationId=operation,State=accepted with{Saved=false},Saved=false}})
 Check(!Quest283Envelope.TryReply(Packet(Quest283Op.Reply,invalid),out _),"bad_reply");
foreach(var code in new[]{"authentication_required","character_required","session_expired_or_revoked","not_selected"})
{
    Check(!Quest283Envelope.TryReply(Packet(Quest283Op.Reply,reply with{Accepted=true,Code=code}),out _),"accepted_owner_lost_rejected_"+code);
    Check(!Quest283Envelope.TryReply(Packet(Quest283Op.Reply,reply with{Accepted=false,Code=code}),out _),"actorful_owner_lost_rejected_"+code);
    Check(Quest283Envelope.TryReply(Packet(Quest283Op.Reply,reply with{Accepted=false,Saved=true,State=null,Code=code}),out _),"saved_owner_lost_does_not_mean_uncommitted_"+code);
    Check(Quest283Envelope.TryReply(Packet(Quest283Op.Reply,reply with{Accepted=false,Saved=false,State=null,RequestOpcode=Quest283Op.Commit,OperationId=operation,Code=code}),out _),"owner_lost_actor_free_commit_remains_observable_"+code);
}
var full=reply with{RequestOpcode=Quest283Op.Open,State=unaccepted with{Menu=menu}};
string encoded=Encoding.UTF8.GetString(WireJson.Encode(full));
void CheckMutations(string? child)
{
 var obj=JsonNode.Parse(encoded)!.AsObject();var keys=(child is null?obj:obj[child]!.AsObject()).Select(kv=>kv.Key).ToArray();
 foreach(string key in keys){var copy=JsonNode.Parse(encoded)!.AsObject();(child is null?copy:copy[child]!.AsObject()).Remove(key);
  Check(!Quest283Envelope.TryReply(new(Quest283Op.Reply,Encoding.UTF8.GetBytes(copy.ToJsonString())),out _),"missing_"+child+"_"+key);}
}
CheckMutations(null);CheckMutations("state");
if(Environment.GetEnvironmentVariable("QUEST283_RED_TYPED")!="story-link")
foreach(string path in new[]{"root","state","task","menu"})
{
 var fullJson=JsonNode.Parse(encoded)!.AsObject();
 JsonObject NumericObject(JsonObject root)=>path=="root"?root:path=="state"?root["state"]!.AsObject():root["state"]![path]!.AsObject();
 foreach(var key in NumericObject(fullJson).Where(p=>p.Value?.GetValueKind()==System.Text.Json.JsonValueKind.Number).Select(p=>p.Key).OrderBy(key=>key=="version"?0:1).ToArray())
 {
  var copy=JsonNode.Parse(encoded)!.AsObject();var target=NumericObject(copy);target[key]=target[key]!.ToJsonString();
  Check(!Quest283Envelope.TryReply(new(Quest283Op.Reply,Encoding.UTF8.GetBytes(copy.ToJsonString())),out _),"quest_numeric_string_"+path+"_"+key);
 }
}

foreach(string child in new[]{"task","menu"})
{
 var inner=JsonNode.Parse(encoded)!["state"]![child]!.AsObject();
 foreach(string key in inner.Select(kv=>kv.Key).ToArray()){var copy=JsonNode.Parse(encoded)!;copy["state"]![child]!.AsObject().Remove(key);
  Check(!Quest283Envelope.TryReply(new(Quest283Op.Reply,Encoding.UTF8.GetBytes(copy.ToJsonString())),out _),"missing_"+child+"_"+key);}
}
Check(!Quest283Envelope.TryReply(new(Quest283Op.Reply,Encoding.UTF8.GetBytes(encoded.Insert(1,"\"version\":1,"))),out _),"duplicate_field");
var unknown=JsonNode.Parse(encoded)!.AsObject();unknown["extra"]=1;Check(!Quest283Envelope.TryReply(new(Quest283Op.Reply,Encoding.UTF8.GetBytes(unknown.ToJsonString())),out _),"unknown_field");
Check(Quest283Envelope.TryChanged(Packet(Quest283Op.Changed,new Quest283Changed{State=accepted}),out _),"changed_read");
Check(!Quest283Envelope.TryChanged(Packet(Quest283Op.Changed,new Quest283Changed{RequestId=request,State=accepted}),out _),"changed_no_request_ownership");
if(Environment.GetEnvironmentVariable("QUEST283_RED_TYPED")!="story-link")
{
 var copy=JsonNode.Parse(WireJson.Encode(new Quest283Changed{State=accepted}))!;copy["version"]="1";
 Check(!Quest283Envelope.TryChanged(new(Quest283Op.Changed,Encoding.UTF8.GetBytes(copy.ToJsonString())),out _),"changed_numeric_string_version");
}

Check(!Quest283Envelope.TryChanged(Packet(Quest283Op.Changed,new Quest283Changed{State=unaccepted with{Menu=menu}}),out _),"changed_cannot_open_menu");
var movement=new AdventureMovementState{CharacterId=1,CharacterGeneration=1,PositionRevision=3,Session=session,PolicyId=AdventureMapProfiles.Shaolin.Policy,PolicyVersion=1,
 NavigationSha256=AdventureMapProfiles.Shaolin.NavigationHash,GsMap=204,ClientMap=10007,XQ16=1599*65536L,YQ16=3182*65536L,
 Position=new(102.88800048828125f,0,70.89469909667969f),Destination=new(102.88800048828125f,0,70.89469909667969f),Saved=true};
var npc=new AdventureVisibleNpc("xuan-ci","玄慈","npc_10018",movement.Position,180,true,true);
var player=new AdventurePlayerSummary{CharacterId=1,CharacterGeneration=1,Revision=11,Hp=100,MaxHp=100};
var world=new AdventureWorldState{CharacterId=1,CharacterGeneration=1,Sequence=1,PolicyId=movement.PolicyId,PolicyVersion=1,NavigationSha256=movement.NavigationSha256,
 GsMap=204,ClientMap=10007,Saved=true,Self=player,Movement=movement,Npcs=[npc]};
Check(Quest283Envelope.NpcContact(world,movement,"xuan-ci"),"fresh_stopped_real_xuanci");
foreach(var broken in new[]{world with{Saved=false},world with{Movement=movement with{Moving=true}},world with{Movement=movement with{Saved=false}},world with{Movement=movement with{PositionRevision=2}},
 world with{Movement=movement with{LastSequence=1}},world with{Movement=movement with{Session=operation}},world with{CharacterId=2},world with{CharacterGeneration=2},world with{Self=player with{Hp=0}},
 world with{Npcs=[npc with{CanContact=false}]},world with{Npcs=[npc with{InteractionImplemented=false}]},world with{Npcs=[npc with{Name="fake"}]},world with{Npcs=[npc with{ModelResource="npc_10041"}]},
 world with{Npcs=[npc with{HeadingDegrees=0}]},world with{Npcs=[npc with{Position=new(0,0,0)}]},world with{Npcs=[npc,npc]},world with{Npcs=[]}})
 Check(!Quest283Envelope.NpcContact(broken,movement,"xuan-ci"),"contact_rejects_stale_or_wrong_world");
Check(!Quest283Envelope.NpcContact(world,movement with{Moving=true},"xuan-ci"),"local_stop_click_not_authority");
Check(!Quest283Envelope.NpcContact(world,movement,"yesou"),"cross_map_npc");
Check(Quest283Envelope.Matches(shaolin,movement,hash),"state_current_binding");
Check(!Quest283Envelope.Matches(shaolin,movement,completedHash),"old_map_epoch");
Check(!Quest283Envelope.Matches(shaolin,movement with{Session=operation},hash),"old_movement_session");
// Explicit bridge proof: original twenty-task set and raw counter remain exact.
int[] ids=[261,262,263,264,266,268,269,270,271,272,273,274,275,276,277,278,279,280,281,282];
var oldTasks=ids.Select(id=>new StarterStoryTaskState(id,"source-task","yesou","yesou",false,true,true,false,false,"","",[],[])).ToArray();
var story=new StarterStoryState(1,1,11,1,0,0,30,0,1000,21,0,oldTasks,[],1,StarterStoryEnvelope.CityCatalog,"new-original-citytour264-272-unopened-rewards-v1")
 {NoviceHunting=new("new-novice279-282-finite-hunting-v1","3862333bd45c21529acbd49ae43374566fee5c05f1d4409010484708798decc3",true,true)};
var link=new Quest283StoryLink(Quest283Contract.Policy,Quest283Contract.SourcePrizeSha256,1,1,11,11,"accepted",operation,hash,"","",0);
story=story with{Quest283=link};Check(Quest283StoryRules.Valid(story),"raw21_with_separate_link");Check(Quest283StoryRules.Matches(link,accepted),"link_matches_independent_283_state");
foreach(var bad in new[]{story with{Task3359=20},story with{Task3359=22},story with{Tasks=oldTasks.Append(task).ToArray()},story with{Tasks=oldTasks.Skip(1).ToArray()},story with{NoviceHunting=null},
 story with{Quest283=link with{CharacterId=2}},story with{Quest283=link with{Generation=2}},story with{Quest283=link with{PlayerRevision=10}},story with{Quest283=link with{Policy="fake"}},
 story with{Quest283=link with{AcceptanceReceiptSha256=""}},story with{Quest283=link with{Phase="unaccepted"}},story with{Quest283=link with{CompletionExperience=1}},
 story with{Tasks=oldTasks.Select(t=>t.TaskId==282?t with{Completed=false,Accepted=true}:t).ToArray()}})
 Check(!Quest283StoryRules.Valid(bad),"bridge_rejects_counter_or_receipt_forgery");
Check(!Quest283StoryRules.Matches(link,accepted with{PlayerRevision=12}),"bridge_rejects_independent_revision_mismatch");
Check(!Quest283StoryRules.Matches(link,completed),"bridge_rejects_phase_mismatch");
Check(!Encoding.UTF8.GetString(WireJson.Encode(story with{Quest283=null})).Contains("quest283"),"old_wire_null_descriptor_omitted");
Check(!StarterStoryEnvelope.StateValid(story with{Quest283=null}),"raw21_without_link_still_rejected");
// A full real-schema old journal/backpack projection remains exactly twenty tasks.
Dictionary<int,(string From,string To)> routes=new(){[261]=("yesou","yesou"),[262]=("yesou","weapons"),[263]=("weapons","weapons"),[264]=("weapons","mens-clothing"),[266]=("mens-clothing","accessories"),[268]=("accessories","medicine"),[269]=("medicine","general-store"),[270]=("general-store","yesou"),[271]=("yesou","city-guard"),[272]=("city-guard","martial-teacher"),[273]=("martial-teacher","martial-teacher"),[274]=("martial-teacher","martial-teacher"),[275]=("martial-teacher","restaurant"),[276]=("restaurant","escort"),[277]=("escort","yesou"),[278]=("yesou","storage"),[279]=("storage","storage"),[280]=("storage","baixiaosheng"),[281]=("baixiaosheng","yesou"),[282]=("yesou","yesou")};
var completeTasks=oldTasks.Select(t=>t with{FromNpcKey=routes[t.TaskId].From,ToNpcKey=routes[t.TaskId].To}).ToArray();
var rewards=completeTasks.Where(t=>t.TaskId>=264).Select((t,i)=>new TaskJournalRewardReceipt(t.TaskId,i+1,TaskJournalReceiptRules.MaximumExperience(t.TaskId),TaskJournalReceiptRules.ExpectedCash(t.TaskId),TaskJournalReceiptRules.ExpectedItem(t.TaskId) is{} reward?[new TaskJournalItemReceipt(i+1,1,reward.PrizeId,reward.Name,reward.Quantity)]:[])).ToArray();
var completeStory=story with{Revision=100,Tasks=completeTasks,MainTaskNew6B=1,InventoryVersion=2,Quest283=link with{PlayerRevision=100,ActorRevision=100},
 StarterTraining=new("starter-training-targets-v1","0df625e0d71249c1a7b31e66f4022482151bebd3e1dcb01cfbe42e200d4006f7",true,3,3,true,1),
 StarterTown=new("new-original-starter274-278-atomic-v1","86c437a2f7185f115e62953311ebc47412e60529925fb4cb74f6e2904cabe85a",true,[7001,7002],true,1,null),JournalRewards=new(1,1,100,rewards)};
Check(StarterStoryEnvelope.StateValid(completeStory),"full_old_twenty_tasks_accept_raw21_only_with_verified_link_schema");
Check(completeStory.Tasks.Count==20&&completeStory.JournalRewards!.Receipts.Count==17,"old_task_and_reward_sets_not_expanded");
Check(StarterStoryEnvelope.StateValid(completeStory with{Quest283=null,Task3359=20}),"unchanged_old_twenty_task_state_still_valid");
Check(!StarterStoryEnvelope.StateValid(completeStory with{Quest283=null}),"full_old_state_does_not_accept_unexplained21");
Check(!StarterStoryEnvelope.StateValid(completeStory with{Task3359=22}),"no_broad_counter_relaxation");
var storyReply=new StarterStoryReply{RequestId=request,RequestOpcode=StarterStoryOp.StateRequest,Enabled=true,Accepted=true,Saved=true,SwitchPolicy="new-explicit-starter261-282-enable-v1",State=completeStory};
Check(StarterStoryEnvelope.TryReply(Packet(StarterStoryOp.Reply,storyReply),out _),"full_optional_link_wire_shape");
var storyJson=JsonNode.Parse(WireJson.Encode(storyReply))!;
foreach(string key in storyJson["state"]!["quest283"]!.AsObject().Select(kv=>kv.Key).ToArray())
{
 var copy=JsonNode.Parse(WireJson.Encode(storyReply))!;copy["state"]!["quest283"]!.AsObject().Remove(key);
 Check(!StarterStoryEnvelope.TryReply(new(StarterStoryOp.Reply,Encoding.UTF8.GetBytes(copy.ToJsonString())),out _),"missing_story_link_"+key);
}
foreach(string key in new[]{"characterId","generation","actorRevision","playerRevision","completionExperience"})
{
 var copy=JsonNode.Parse(WireJson.Encode(storyReply))!;var q=copy["state"]!["quest283"]!.AsObject();q[key]=q[key]!.ToJsonString();
 Check(!StarterStoryEnvelope.TryReply(new(StarterStoryOp.Reply,Encoding.UTF8.GetBytes(copy.ToJsonString())),out _),"story_link_numeric_string_"+key);
}
var extraLink=JsonNode.Parse(WireJson.Encode(storyReply))!;extraLink["state"]!["quest283"]!["extra"]=1;
Check(!StarterStoryEnvelope.TryReply(new(StarterStoryOp.Reply,Encoding.UTF8.GetBytes(extraLink.ToJsonString())),out _),"unknown_story_link_field");
Console.WriteLine($"QUEST283_CLIENT_PORTABLE_PASS checks={checks}; synthetic wire/owner tests only, no production Host registration or task mutation");
