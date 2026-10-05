using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Cryptography;
using Jianxia2.BusinessScripts;

if (args.Length != 3) throw new ArgumentException("data-directory fresh-test-output pinned-maps-package");
string data = Path.GetFullPath(args[0]), output = Path.GetFullPath(args[1]);
if (Directory.Exists(output)) throw new InvalidOperationException("fresh_test_output_required");
Directory.CreateDirectory(output);
int assertions = 0; List<string> scenarios = [];
void Check(bool value, string name) { assertions++; if (!value) throw new Exception("assertion_failed: " + name); }
void Throws<T>(Action action, string name) where T : Exception
{ try { action(); } catch (T) { assertions++; return; } throw new Exception("missing_exception: " + name); }
string Dir(string name) => Path.Combine(output, name);
byte[] Text(string s) => Encoding.UTF8.GetBytes(s);
void Test(string name, Action action) { action(); scenarios.Add(name); Console.WriteLine("PASS " + name); }

Test("official-version-and-source-provenance", () => {
    Check(LuaVm.Version == "Lua 5.5.1", "version"); Check(VerifiedEntry.Read(data).Length == 321, "derived byte count");
    string copy = Dir("tampered"); Directory.CreateDirectory(copy);
    foreach (string file in Directory.GetFiles(data)) File.Copy(file, Path.Combine(copy, Path.GetFileName(file)));
    File.WriteAllText(Path.Combine(copy, "fish-chief.ondeath.base64"), Convert.ToBase64String(Text("function OnDeath() end")));
    Throws<InvalidDataException>(() => new FishTaskService(copy, Dir("never-created"), [new(1,1,1,1)]), "module checksum");
    Check(!Directory.Exists(Dir("never-created")), "verification before state writes");
});
Test("bounded-file-single-handle-and-exact-limits", () => {
    foreach(int size in new[]{0,7,8}) {
        string path=Dir("bounded-"+size);File.WriteAllBytes(path,new byte[size]);Check(BoundedFile.Read(path,8).Length==size,"bounded exact and below");
    }
    string large=Dir("bounded-large");File.WriteAllBytes(large,new byte[9]);Throws<InvalidDataException>(()=>BoundedFile.Read(large,8),"limit plus one");
    using OneByteReadStream stream=new(new byte[100]);Throws<InvalidDataException>(()=>BoundedFile.Read(stream,8),"growing/short read bound");Check(stream.Position==9,"never read beyond limit plus one");
    string path2=Dir("bounded-identity");File.WriteAllBytes(path2,new byte[]{1,2,3});
    using FileStream opened=new(path2,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete);
    File.Move(path2,path2+".old");File.WriteAllBytes(path2,new byte[100]);
    Check(BoundedFile.Read(opened,8).SequenceEqual(new byte[]{1,2,3}),"opened identity not replacement path");
});
Test("task-condition-golden-and-repeat", () => {
    foreach (long initial in new long[] {0,1,2,-1,149,long.MaxValue}) {
        string path = Dir("state-"+initial);
        using (FishTaskService service = new(data, path, [new(101,7,4,initial)])) {
            ExecutionResult result = service.ReplayOnDeath(new(101,7)); Check(result.ScriptSucceeded && result.Saved, "run saved");
            BusinessState state = service.Snapshot(); BusinessActor actor = state.Actors[101];
            bool awarded = initial == 1;
            Check(actor.Tasks[149] == (awarded ? 2 : initial), "task condition"); Check(actor.Inventory.Count == (awarded ? 1 : 0), "inventory count");
            Check(state.Events.Count == (awarded ? 4 : 0), "event count");
            if (awarded) {
                Check(actor.Inventory[0] == new BagItem(1,2,0,304,1), "exact GDP count");
                Check(state.Events.Select(e=>e.Kind).SequenceEqual(new[]{"task149","item-added","Msg2Player","TaskTip"}), "ordered source effects");
                foreach (BusinessEvent entry in state.Events.Skip(2)) {
                    Check(FishTaskService.DisplayMessage(entry) == "抽取魔兽之精华", "GBK visible message");
                    Check(entry.MessageBase64 == "s+nIocSnyt7Wrr6ru6o=", "exact original message bytes");
                }
            }
            string before = JsonSerializer.Serialize(state);
            Check(service.ReplayOnDeath(new(101,7)).ScriptSucceeded, "replay result");
            Check(before == JsonSerializer.Serialize(service.Snapshot()), "no duplicate reward or events");
        }
        using FishTaskService reload = new(data, path);
        Check(reload.Snapshot().Actors[101].Tasks[149] == (initial == 1 ? 2 : initial), "disk reload");
    }
});
Test("two-players-generation-and-exclusive-save", () => {
    using FishTaskService service = new(data, Dir("two"), [new(11,1,2,1),new(22,9,2,1)]);
    Throws<IOException>(() => new FishTaskService(data, Dir("two")), "same save exclusive lease");
    Throws<InvalidOperationException>(() => service.ReplayOnDeath(new(11,2)), "stale generation");
    Throws<InvalidOperationException>(() => service.ReplayOnDeath(new(99,1)), "unknown actor");
    Check(service.Snapshot().Events.Count == 0, "rejected identity no effects");
    Check(service.ReplayOnDeath(new(22,9)).ScriptSucceeded, "player B executes");
    Check(service.Snapshot().Actors[11].Tasks[149] == 1 && service.Snapshot().Actors[11].Inventory.Count == 0, "A untouched");
    Check(service.ReplayOnDeath(new(11,1)).ScriptSucceeded, "player A executes");
    Check(service.Snapshot().Actors[11].Inventory[0].InstanceId == 2, "distinct owned items");
    Check(service.Snapshot().Events.Take(4).All(e=>e.Player==22), "B events attributed");
    Check(service.Snapshot().Events.Skip(4).All(e=>e.Player==11), "A events attributed");
});
Test("NEW-capacity-failure-preserves-source-order", () => {
    using FishTaskService service = new(data, Dir("full"), [new(1,1,0,1)]);
    ExecutionResult result = service.ReplayOnDeath(new(1,1)); BusinessState state = service.Snapshot();
    Check(result.ScriptSucceeded && result.Saved, "ignored AddItem return continues");
    Check(state.Actors[1].Tasks[149]==2 && state.Actors[1].Inventory.Count==0, "no invented rollback");
    Check(state.Events.Select(e=>e.Kind).SequenceEqual(new[]{"task149","Msg2Player","TaskTip"}), "messages still follow");
});
Test("managed-exception-native-protection-and-prefix-persistence", () => {
    string path = Dir("host-fault");
    using (FishTaskService service = new(data,path,[new(1,1,4,1)])) {
        service.BeforeHostCall = call => { if(call.Operation==3) throw new InvalidOperationException("injected item failure"); };
        ExecutionResult result = service.ReplayOnDeath(new(1,1));
        Check(!result.ScriptSucceeded && result.Saved && result.HostError!.Contains("injected item failure"), "contained managed error");
        Check(service.Snapshot().Actors[1].Tasks[149]==2 && service.Snapshot().Events.Count==1, "partial prefix");
        service.BeforeHostCall = null;
        Check(service.ReplayOnDeath(new(1,1)).ScriptSucceeded, "runtime recovers after protected error");
    }
    using FishTaskService reload = new(data,path);
    Check(reload.Snapshot().Actors[1].Tasks[149]==2 && reload.Snapshot().Actors[1].Inventory.Count==0, "NEW prefix durability");
});
Test("throwing-exception-message-stays-inside-managed-callback", () => {
    using LuaVm vm=new(_=>throw new BrokenMessageException());
    Check(vm.Load(Text("function OnDeath() GetTask(149) end")).Success,"exception fixture load");
    for(int i=0;i<3;i++) { Check(!vm.Run(1).Success,"protected callback returns error");Check(vm.LastHostError=="host_callback_exception","fallback diagnostic survives"); }
});
Test("storage-failure-is-visible-without-in-memory-rollback", () => {
    string path = Dir("save-fault");
    using (FishTaskService service = new(data,path,[new(1,1,4,1)])) {
        service.BeforeSave = () => throw new IOException("injected storage failure");
        ExecutionResult result = service.ReplayOnDeath(new(1,1));
        Check(result.ScriptSucceeded && !result.Saved && result.StorageError!.Contains("injected"), "save failure reported");
        Check(service.Snapshot().Actors[1].Tasks[149]==2, "memory prefix retained");
    }
    using FishTaskService reload = new(data,path);
    Check(reload.Snapshot().Actors[1].Tasks[149]==1 && reload.Snapshot().Events.Count==0, "old disk snapshot intact");
});
Test("reentry-close-during-call-and-disposal", () => {
    FishTaskService service = new(data,Dir("lifetime"),[new(1,1,2,1)]);
    service.BeforeHostCall = _ => { Throws<InvalidOperationException>(()=>service.ReplayOnDeath(new(1,1)),"reentry"); Throws<InvalidOperationException>(service.Dispose,"close during call"); };
    Check(service.ReplayOnDeath(new(1,1)).ScriptSucceeded,"owner remains live");
    service.Dispose(); service.Dispose(); Throws<ObjectDisposedException>(()=>service.Snapshot(),"disposed state");
    Throws<ObjectDisposedException>(()=>service.ReplayOnDeath(new(1,1)),"disposed run");
});
Test("NEW-shared-snapshot-flushes-earlier-unsaved-player-effects", () => {
    string path=Dir("shared-checkpoint");
    using(FishTaskService service=new(data,path,[new(11,1,2,1),new(22,1,2,1)])) {
        service.BeforeSave=()=>throw new IOException("first checkpoint failure");
        Check(!service.ReplayOnDeath(new(11,1)).Saved,"A checkpoint failed");
        service.BeforeSave=null;Check(service.ReplayOnDeath(new(22,1)).Saved,"B checkpoints shared state");
    }
    using FishTaskService reload=new(data,path);
    Check(reload.Snapshot().Actors.Values.All(a=>a.Tasks[149]==2 && a.Inventory.Count==1),"A and B now durable in shared snapshot");
    Check(reload.Snapshot().Events.Count==8,"both ordered effect prefixes persisted");
});
Test("actual-file-replacement-failure", () => {
    string path=Dir("replace-fault"),file=Path.Combine(path,"business-state.json"),prior=file+".prior";
    using FishTaskService service=new(data,path,[new(1,1,3,1)]);
    byte[] original=File.ReadAllBytes(file);File.Move(file,prior);Directory.CreateDirectory(file);
    ExecutionResult result=service.ReplayOnDeath(new(1,1));
    Check(result.ScriptSucceeded && !result.Saved && result.StorageError is not null,"actual replace failed");
    Check(File.ReadAllBytes(prior).SequenceEqual(original),"prior snapshot preserved");
    Check(!Directory.GetFiles(path,"*.tmp").Any(),"private temp cleaned");
    Check(service.Snapshot().Actors[1].Tasks[149]==2,"no fake rollback on IO error");
});
Test("syntax-bytecode-unknown-capabilities-and-context", () => {
    using (LuaVm vm = new(_=>new())) { Check(!vm.Load(Text("function broken(")).Success,"parse error"); Check(!vm.Load(Text("function OnDeath() end")).Success,"no retry dirty module"); }
    using (LuaVm vm = new(_=>new())) Check(!vm.Load(new byte[]{0x1b,0x4c,0x75,0x61}).Success,"bytecode rejected");
    foreach(string name in new[]{"os","io","package","debug","load","require","Include","dofile","UnknownHostApi"}) {
        using LuaVm vm = new(_=>new()); Check(vm.Load(Text($"function OnDeath() {name}() end")).Success,"load unknown reference");
        LuaResult result=vm.Run(1); Check(!result.Success && result.Error.Contains("unknown_global"),"unknown capability explicit error");
    }
    using (LuaVm vm = new(_=>new())) { Check(vm.Load(Text("function OnDeath() PlayerIndex=2; GetTask(149) end")).Success,"context test load"); Check(vm.Run(1).Error.Contains("player_context_changed"),"context cannot silently switch"); }
    using (LuaVm vm = new(_=>throw new Exception("must not call"))) Check(!vm.Load(Text("GetTask(149) function OnDeath() end")).Success,"initialization has no player");
});
Test("argument-validation-and-byte-strings", () => {
    foreach(string expression in new[]{"GetTask()","GetTask(149,1)","GetTask('149')","GetTask(149.0)","Msg2Player(123)","AddItem(2,0,304)"}) {
        int calls=0; using LuaVm vm=new(_=>{calls++;return new();}); Check(vm.Load(Text("function OnDeath() "+expression+" end")).Success,"argument fixture load");
        Check(!vm.Run(1).Success && calls==0,"invalid args rejected before host");
    }
    byte[]? observed=null; using LuaVm bytesVm=new(call=>{observed=call.Message;return new();});
    Check(bytesVm.Load(Text("function OnDeath() Msg2Player('a\\0b\\255') end")).Success,"binary message fixture");
    Check(bytesVm.Run(1).Success && observed!.SequenceEqual(new byte[]{97,0,98,255}),"length not nul terminated");
});
Test("instruction-and-memory-bounds", () => {
    using (LuaVm vm=new(_=>new(),65536,1000)) { Check(vm.Load(Text("function OnDeath() while true do end end")).Success,"budget fixture"); Check(vm.Run(1).Error.Contains("instruction_budget_exceeded"),"infinite loop bounded"); }
    using (LuaVm vm=new(_=>new(),65536,1000000)) { Check(vm.Load(Text("function OnDeath() local x='a'; while true do x=x..x end end")).Success,"oom fixture"); Check(!vm.Run(1).Success,"run OOM protected"); Check(vm.Memory<=65536,"memory cap"); }
    using (LuaVm vm=new(_=>new(),65536)) Check(!vm.Load(Text("local x='"+new string('x',100000)+"'; function OnDeath() end")).Success,"load OOM protected");
    Throws<InvalidOperationException>(()=>new LuaVm(_=>new(),32),"invalid memory cap");
});
Test("save-guards-and-explicit-missing-task", () => {
    string demo=Dir("demo");Directory.CreateDirectory(demo);File.WriteAllText(Path.Combine(demo,"state.json"),"untouched");
    Throws<InvalidDataException>(()=>new FishTaskService(data,demo,[new(1,1,1,1)]),"demo separation");
    Check(File.ReadAllText(Path.Combine(demo,"state.json"))=="untouched","demo bytes unchanged");
    string missing=Dir("missing-task");using(FishTaskService service=new(data,missing,[new(1,1,1,1)])){}
    string file=Path.Combine(missing,"business-state.json"); BusinessState state=JsonSerializer.Deserialize<BusinessState>(File.ReadAllBytes(file))!;state.Actors[1].Tasks.Clear();File.WriteAllBytes(file,JsonSerializer.SerializeToUtf8Bytes(state));
    using(FishTaskService service=new(data,missing)) {ExecutionResult result=service.ReplayOnDeath(new(1,1));Check(!result.ScriptSucceeded && result.HostError!.Contains("absent"),"no guessed absent default");Check(service.Snapshot().Events.Count==0,"missing state no writes");}
    state.RuntimeMode="demo-fixture";File.WriteAllBytes(file,JsonSerializer.SerializeToUtf8Bytes(state));
    Throws<InvalidDataException>(()=>new FishTaskService(data,missing),"wrong mode");
    File.WriteAllText(file,"{}");Throws<JsonException>(()=>new FishTaskService(data,missing),"missing required schema");
});
string learningData=Path.Combine(data,"npc-learning");NpcToken npc=NpcLearningService.LiFengShou.Token;
DialogueOption Find(DialogueView view,string label)=>view.Options.Single(x=>NpcLearningService.Decode(x.LabelBase64)==label);
LearningResult Select(NpcLearningService service,ActorToken actor,DialogueView view,string label)
    =>service.Choose(actor,npc,view.Session,view.Revision,Find(view,label).Token);
LifeSkill[] Skills(int count)=>Enumerable.Range(1,7).Where(i=>i!=3).Take(count).Select(i=>new LifeSkill(i,1,79,0)).ToArray();
Test("npc-source-chain-and-successful-learning-loop",()=>{
    Check(VerifiedLearningEntry.Read(learningData).Length==7815,"exact NPC derived module");
    Check(NpcLearningService.LiFengShou.Map==100 && NpcLearningService.LiFengShou.X==1607 && NpcLearningService.LiFengShou.Y==2970,"source coordinates without conversion");
    string path=Dir("npc-success");DialogueView old;
    using(NpcLearningService service=new(learningData,path,[new(1,4,20,100,[])])){
        LearningResult opened=service.Open(new(1,4),npc);Check(opened.ScriptSucceeded&&opened.Saved&&opened.Dialogue is not null,"open owned NPC");
        old=opened.Dialogue!;Check(old.Options.Count==4,"unlearned source menu");
        Check(NpcLearningService.Decode(old.TitleBase64)=="<color=green>李丰收<color>：前不久皇上颁发圣旨，说是要大力发展农耕。怎么样？你要不要也加入务农大军？侠士当前气力值为：600/600。","original title bytes/rendering");
        DialogueView confirm=Select(service,new(1,4),old,"学习桑耕技能").Dialogue!;
        Check(confirm.Options.Count==2 && NpcLearningService.Decode(confirm.TitleBase64).Contains("你确定学习吗"),"actual confirmation");
        LearningResult result=Select(service,new(1,4),confirm,"是的，我要学");Check(result.ScriptSucceeded&&result.Saved&&result.Dialogue is null,"learning terminal result");
        LearningState state=service.Snapshot();Check(state.Actors[1].Skills[3]==new LifeSkill(3,1,79,0),"real skill state exact arguments");
        Check(state.Events.Select(x=>x.Kind).SequenceEqual(new[]{"Say","Say","skill-learned","Talk","Msg2Player"}),"ordered original learning effects");
        Check(NpcLearningService.Decode(state.Events[^1].TextBase64)=="你学会了生活技能：桑耕","original learned message");
        Throws<InvalidOperationException>(()=>Select(service,new(1,4),confirm,"是的，我要学"),"single-use confirm");
    }
    using NpcLearningService reload=new(learningData,path);
    Check(reload.Snapshot().Actors[1].Skills[3].Level==1,"skill survived reopen");
    Throws<InvalidOperationException>(()=>Select(reload,new(1,4),old,"学习桑耕技能"),"restart invalidates prior session");
    DialogueView learned=reload.Open(new(1,4),npc).Dialogue!;Check(learned.Options.Count==6,"learned source menu retained");
    Check(!learned.Options.Any(x=>NpcLearningService.Decode(x.LabelBase64)=="学习桑耕技能"),"cannot relearn from menu");
    Check(learned.Options.Count(x=>!x.Available)==3,"master teleport forget explicitly pending");
});
Test("npc-level-count-cancel-and-switch-boundaries",()=>{
    foreach(var fixture in new[]{(level:19,count:0,permit:false),(level:20,count:5,permit:true),(level:20,count:6,permit:false)}){
        using NpcLearningService service=new(learningData,Dir($"npc-boundary-{fixture.level}-{fixture.count}"),[new(1,1,fixture.level,100,Skills(fixture.count))]);
        DialogueView view=service.Open(new(1,1),npc).Dialogue!;LearningResult next=Select(service,new(1,1),view,"学习桑耕技能");
        Check((next.Dialogue is not null)==fixture.permit,"19/20 and 5/6 gate");
        if(fixture.permit){Check(Select(service,new(1,1),next.Dialogue!,"让我再考虑考虑").ScriptSucceeded,"cancel branch");}
        Check(!service.Snapshot().Actors[1].Skills.ContainsKey(3),"no learning after gate/cancel");
        if(!fixture.permit)Check(service.Snapshot().Events[^1].Kind=="Talk","source refusal message");
    }
    using(NpcLearningService off=new(learningData,Dir("npc-off"),[new(1,1,20,100,[])],gatherSwitch:0)){
        LearningResult result=off.Open(new(1,1),npc);Check(result.ScriptSucceeded&&result.Dialogue is null,"closed switch no menu");
        Check(NpcLearningService.Decode(off.Snapshot().Events.Single().TextBase64)=="<color=green>李丰收<color>：本人已失业……","source closed text");
    }
});
Test("npc-two-player-options-and-stale-identities",()=>{
    using NpcLearningService service=new(learningData,Dir("npc-ownership"),[new(1,1,20,100,[]),new(2,7,20,100,[])]);
    DialogueView a=service.Open(new(1,1),npc).Dialogue!,b=service.Open(new(2,7),npc).Dialogue!;
    Throws<InvalidOperationException>(()=>service.Choose(new(2,7),npc,a.Session,a.Revision,a.Options[0].Token),"cross-player session");
    Throws<InvalidOperationException>(()=>service.Choose(new(2,7),npc,b.Session,b.Revision,a.Options[0].Token),"cross-player option");
    Throws<InvalidOperationException>(()=>service.Choose(new(1,2),npc,a.Session,a.Revision,a.Options[0].Token),"stale actor");
    Throws<InvalidOperationException>(()=>service.Choose(new(1,1),npc with{Generation=2},a.Session,a.Revision,a.Options[0].Token),"stale NPC");
    Throws<InvalidOperationException>(()=>service.Choose(new(1,1),npc,a.Session,a.Revision,"LearnYes"),"function name is not a capability");
    DialogueView ac=Select(service,new(1,1),a,"学习桑耕技能").Dialogue!;
    Throws<InvalidOperationException>(()=>Select(service,new(1,1),a,"学习桑耕技能"),"old menu revision consumed");
    Check(Select(service,new(1,1),ac,"是的，我要学").ScriptSucceeded,"A confirms");
    Check(!service.Snapshot().Actors[2].Skills.ContainsKey(3),"B untouched");
    DialogueView bc=Select(service,new(2,7),b,"学习桑耕技能").Dialogue!;Check(Select(service,new(2,7),bc,"是的，我要学").ScriptSucceeded,"B independent confirmation");
    Check(service.Snapshot().Events.Where(e=>e.Kind=="skill-learned").Select(e=>e.Player).SequenceEqual(new long[]{1,2}),"owned player effects");
});
Test("npc-option-expiry-replacement-and-view-isolation",()=>{
    FakeClock clock=new();using NpcLearningService service=new(learningData,Dir("npc-expiry"),[new(1,1,20,100,[])],clock);
    DialogueView first=service.Open(new(1,1),npc).Dialogue!;DialogueView second=service.Open(new(1,1),npc).Dialogue!;
    Throws<InvalidOperationException>(()=>Select(service,new(1,1),first,"学习桑耕技能"),"replacement invalidates old menu");
    DialogueOption valid=Find(second,"学习桑耕技能");var exposed=(DialogueOption[])second.Options;exposed[0]=new("forged","",true,null);
    Check(service.Choose(new(1,1),npc,second.Session,second.Revision,valid.Token).Dialogue is not null,"public view cannot change private dispatch");
    DialogueView expiring=service.Open(new(1,1),npc).Dialogue!;clock.Advance(120000);
    Throws<InvalidOperationException>(()=>Select(service,new(1,1),expiring,"学习桑耕技能"),"two minute deadline");
    Check(!service.Snapshot().Actors[1].Skills.ContainsKey(3),"expiry has no learning effect");
});
Test("npc-pending-branches-information-and-lifetime",()=>{
    NpcLearningService service=new(learningData,Dir("npc-pending"),[new(1,1,90,100,[new(3,79,79,0)])]);
    DialogueView view=service.Open(new(1,1),npc).Dialogue!;string before=JsonSerializer.Serialize(service.Snapshot());
    foreach(string label in new[]{"进阶大师级桑耕技能","送我去桑耕地图","遗忘桑耕技能"}){
        LearningResult result=Select(service,new(1,1),view,label);Check(!result.ScriptSucceeded&&result.Code==(label=="送我去桑耕地图"?"transfer_state_unknown":"required_economy_state_unknown"),"unavailable/unknown explicit");
        Check(before==JsonSerializer.Serialize(service.Snapshot()),"pending branch no fake effects");
    }
    Check(Select(service,new(1,1),view,"我要了解采集的相关信息").ScriptSucceeded,"original information branch");
    view=service.Open(new(1,1),npc).Dialogue!;Check(Select(service,new(1,1),view,"了解生活技能").ScriptSucceeded,"original skill information");
    view=service.Open(new(1,1),npc).Dialogue!;Check(Select(service,new(1,1),view,"离开").ScriptSucceeded,"exit branch");
    service.Dispose();service.Dispose();Throws<ObjectDisposedException>(()=>service.Open(new(1,1),npc),"disposed session service");
});
Test("npc-callback-failure-consumes-authority-and-preserves-prefix",()=>{
    using NpcLearningService service=new(learningData,Dir("npc-fault"),[new(1,1,20,100,[])]);
    DialogueView menu=service.Open(new(1,1),npc).Dialogue!,confirm=Select(service,new(1,1),menu,"学习桑耕技能").Dialogue!;
    service.BeforeHostCall=call=>{if(call.Operation==22)throw new BrokenMessageException();};
    LearningResult result=Select(service,new(1,1),confirm,"是的，我要学");
    Check(!result.ScriptSucceeded&&result.Saved&&result.HostError=="host_callback_exception","dialog ABI catches throwing diagnostic");
    Check(service.Snapshot().Events.Count==2&&!service.Snapshot().Actors[1].Skills.ContainsKey(3),"source earlier menus retained");
    Throws<InvalidOperationException>(()=>Select(service,new(1,1),confirm,"是的，我要学"),"failed call authority consumed");
    service.BeforeHostCall=null;menu=service.Open(new(1,1),npc).Dialogue!;confirm=Select(service,new(1,1),menu,"学习桑耕技能").Dialogue!;
    Check(Select(service,new(1,1),confirm,"是的，我要学").ScriptSucceeded,"fresh authorized retry");
});
Test("npc-Lua-nil-versus-zero-truthiness-no-invented-failure-mapping",()=>{
    foreach(bool zero in new[]{false,true}){
        using NpcLearningService service=new(learningData,Dir("npc-truth-"+zero),[new(1,1,20,100,[])]);
        service.LearningOutcomeOverride=_=>zero?DialogHostReply.Integer(0):DialogHostReply.Nil;
        DialogueView menu=service.Open(new(1,1),npc).Dialogue!,confirm=Select(service,new(1,1),menu,"学习桑耕技能").Dialogue!;
        Check(Select(service,new(1,1),confirm,"是的，我要学").ScriptSucceeded,"truthiness fixture run");
        Check(service.Snapshot().Events.Count(e=>e.Kind=="Msg2Player")== (zero?1:0),"zero true and nil false");
        Check(!service.Snapshot().Actors[1].Skills.ContainsKey(3),"diagnostic override is not a gameplay pass");
    }
});
Test("npc-reentry-save-failure-and-reload",()=>{
    string path=Dir("npc-save");DialogueView confirm;
    using(NpcLearningService service=new(learningData,path,[new(1,1,20,100,[])])){
        service.BeforeHostCall=_=>{Throws<InvalidOperationException>(()=>service.Open(new(1,1),npc),"NPC reentry");Throws<InvalidOperationException>(service.Dispose,"NPC close during call");};
        DialogueView menu=service.Open(new(1,1),npc).Dialogue!;confirm=Select(service,new(1,1),menu,"学习桑耕技能").Dialogue!;
        service.BeforeSave=()=>throw new IOException("injected save fault");LearningResult result=Select(service,new(1,1),confirm,"是的，我要学");
        Check(result.ScriptSucceeded&&!result.Saved&&result.Code=="storage_save_failed","NPC save failure reported");
        Check(service.Snapshot().Actors[1].Skills.ContainsKey(3),"learned memory not rolled back");
    }
    using NpcLearningService reload=new(learningData,path);Check(!reload.Snapshot().Actors[1].Skills.ContainsKey(3),"old durable snapshot loaded");
    Throws<InvalidOperationException>(()=>Select(reload,new(1,1),confirm,"是的，我要学"),"old confirm not revived by saved transcript");
});
Test("npc-source-map5100-and-empty-name-no-menu",()=>{
    foreach(bool map5100 in new[]{false,true}){
        int calls=0;using LuaVm vm=LuaVm.CreateDialog(call=>{calls++;return call.Operation switch{16=>DialogHostReply.Position(map5100?5100:100,1607,2970),17=>DialogHostReply.Bytes([]),_=>throw new Exception("unexpected host call")};});
        Check(vm.Load(VerifiedLearningEntry.Read(learningData)).Success,"source guard fixture loads");Check(vm.RunDialog(1,"main").Success,"source guard returns");Check(calls==(map5100?1:2),"no dialog/learning past source guard");
    }
    using NpcLearningService wrongMap=new(learningData,Dir("npc-map"),[new(1,1,20,5100,[])]);
    Throws<InvalidOperationException>(()=>wrongMap.Open(new(1,1),npc),"NEW public map admission");
});
Test("npc-native-capability-profile-and-binary-results",()=>{
    using(LuaVm vm=LuaVm.CreateDialog(_=>DialogHostReply.Nil)){
        Check(vm.Load(Text("function main() return end")).Success,"dialog empty module");Check(!vm.RunDialog(1,"OnDeath").Success,"entry whitelist native");
    }
    foreach(string expression in new[]{"os()","io()","package()","debug()","load()","require()","Include()","string()","table()","('x'):sub(1)"}){
        using LuaVm vm=LuaVm.CreateDialog(_=>DialogHostReply.Nil);Check(vm.Load(Text("function main() "+expression+" end")).Success,"denied capability source parses");Check(!vm.RunDialog(1,"main").Success,"dialog capability denied");
    }
    byte[]? framed=null;
    DialogHostReply Capture(DialogHostCall call){framed=call.Payload;return DialogHostReply.Nil;}
    using(LuaVm vm=LuaVm.CreateDialog(call=>call.Operation==17?DialogHostReply.Bytes([97,0,98,255]):Capture(call))){
        Check(vm.Load(Text("function main() Msg2Player(GetTargetNpcName()) end")).Success,"typed string result fixture");Check(vm.RunDialog(1,"main").Success,"typed result run");
        Check(framed!.SequenceEqual(new byte[]{4,0,0,0,97,0,98,255}),"binary return preserves nul and high byte");
    }
});
Test("npc-dirty-unsupported-result-does-not-claim-save",()=>{
    using NpcLearningService service=new(learningData,Dir("npc-dirty"),[new(1,1,90,100,[new(3,79,79,0)])]);
    service.BeforeSave=()=>throw new IOException("not durable");LearningResult opened=service.Open(new(1,1),npc);
    Check(!opened.Saved,"open dirty after storage failure");int saves=0;service.BeforeSave=()=>{saves++;throw new IOException("must not save pending option");};
    LearningResult unsupported=Select(service,new(1,1),opened.Dialogue!,"进阶大师级桑耕技能");
    Check(!unsupported.Saved&&unsupported.Code=="required_economy_state_unknown"&&saves==0,"pending branch keeps dirty result without implicit save");
});
List<LearningEvent> History(NpcLearningService service){List<LearningEvent> all=[];LearningHistoryPage page=service.ReadHistory();while(true){all.AddRange(page.Events);if(page.OlderArchiveCursor is null)break;page=service.ReadHistory(page.OlderArchiveCursor);}return all.OrderBy(x=>x.Sequence).ToList();}
Test("npc-bounded-history-survives-long-use-and-reload",()=>{
    string path=Dir("npc-archive");string? oldCursor;
    using(NpcLearningService service=new(learningData,path,[new(1,1,20,100,[])])){
        for(int i=0;i<600;i++){Check(service.Open(new(1,1),npc).Saved,"pressure dialogue saved");Check(service.Snapshot().Events.Count<=128,"bounded in-memory window");}
        DialogueView menu=service.Open(new(1,1),npc).Dialogue!,confirm=Select(service,new(1,1),menu,"学习桑耕技能").Dialogue!;
        Check(Select(service,new(1,1),confirm,"是的，我要学").Saved,"can still learn and save beyond history window");
        List<LearningEvent> all=History(service);Check(all.Count==605&&all.Select(e=>e.Sequence).SequenceEqual(Enumerable.Range(1,605).Select(x=>(long)x)),"all history retained once");
        Check(all[^1].Kind=="Msg2Player","current player message retained");oldCursor=service.ReadHistory().OlderArchiveCursor;
        Check(oldCursor is not null,"archive cursor exists");Throws<InvalidOperationException>(()=>service.ReadHistory(new string('0',64)+"."+new string('0',64)),"unissued archive cursor");
        Check(new FileInfo(Path.Combine(path,"npc-learning-state.json")).Length<512*1024,"snapshot size bounded in pressure fixture");
    }
    using NpcLearningService reload=new(learningData,path);
    Check(History(reload).Count==605&&reload.Snapshot().Actors[1].Skills.ContainsKey(3),"archive chain and skill reload");
    Throws<InvalidOperationException>(()=>reload.ReadHistory(oldCursor),"history cursor scoped to owner lifetime");
});
Test("npc-archive-success-snapshot-failure-restart-idempotence",()=>{
    string path=Dir("npc-archive-fault");
    using(NpcLearningService service=new(learningData,path,[new(1,1,20,100,[])])){
        for(int i=0;i<NpcLearningService.EventWindow-NpcLearningService.ReservedEventsPerEntry+1;i++)service.Open(new(1,1),npc);
        string before=JsonSerializer.Serialize(service.Snapshot());service.BeforeSave=()=>throw new IOException("snapshot commit fault after archive");
        LearningResult blocked=service.Open(new(1,1),npc);
        Check(!blocked.ScriptSucceeded&&!blocked.Saved&&blocked.Code.Contains("before_effects"),"archive admission fails before Lua");
        Check(before==JsonSerializer.Serialize(service.Snapshot()),"no gameplay/event effects before capacity admission");
        Check(Directory.GetFiles(Path.Combine(path,"npc-learning-history"),"*.json").Length==1,"immutable uncommitted archive exists");
    }
    using NpcLearningService reload=new(learningData,path);
    Check(reload.Open(new(1,1),npc).Saved,"identical orphan archive verified and reused after restart");
    Check(History(reload).Count==NpcLearningService.EventWindow-NpcLearningService.ReservedEventsPerEntry+2,"no lost or duplicated history after two-write fault");
    Check(Directory.GetFiles(Path.Combine(path,"npc-learning-history"),"*.json").Length==1,"idempotent archive count");
});
Test("npc-orphan-history-does-not-force-divergent-restarted-state",()=>{
    string path=Dir("npc-orphan");
    using(NpcLearningService service=new(learningData,path,[new(1,1,20,100,[])])){
        service.BeforeSave=()=>throw new IOException("all checkpoints fail");
        for(int i=0;i<NpcLearningService.EventWindow-NpcLearningService.ReservedEventsPerEntry+1;i++)service.Open(new(1,1),npc);
        Check(!service.Open(new(1,1),npc).ScriptSucceeded,"failed archive commit blocks next effect");
    }
    using NpcLearningService reload=new(learningData,path);Check(reload.Snapshot().Events.Count==0,"original empty successful snapshot survived");
    for(int i=0;i<65;i++){DialogueView v=reload.Open(new(1,1),npc).Dialogue!;Check(Select(reload,new(1,1),v,"我要了解采集的相关信息").Saved,"different restarted history saves");}
    List<LearningEvent> all=History(reload);Check(all.Count==130&&all.Count(e=>NpcLearningService.Decode(e.TextBase64).Contains("世道艰辛"))==65,"only committed new chain returned");
    Check(Directory.GetFiles(Path.Combine(path,"npc-learning-history"),"*.json").Length==2,"orphan preserved but not adopted");
});
Test("npc-64-session-capacity-and-expired-reclamation",()=>{
    FakeClock clock=new();using NpcLearningService service=new(learningData,Dir("npc-capacity"),Enumerable.Range(1,65).Select(i=>new LearningActorSeed(i,1,20,100,[])).ToArray(),clock);
    for(int i=1;i<=64;i++)Check(service.Open(new(i,1),npc).Dialogue is not null,"owned session admitted");
    string before=JsonSerializer.Serialize(service.Snapshot());Throws<InvalidOperationException>(()=>service.Open(new(65,1),npc),"65th session capacity");
    Check(before==JsonSerializer.Serialize(service.Snapshot()),"capacity rejection no new event");
    Check(service.Open(new(1,1),npc).Dialogue is not null,"same actor replaces without exceeding cap");clock.Advance(120000);
    Check(service.Open(new(65,1),npc).Dialogue is not null,"expired sessions reclaimed");
});
Test("npc-history-head-gap-and-early-end-detection",()=>{
    string original=Dir("npc-archive"),fileName="npc-learning-state.json";
    string Clone(string name){string path=Dir(name);Directory.CreateDirectory(path);File.Copy(Path.Combine(original,fileName),Path.Combine(path,fileName));Directory.CreateDirectory(Path.Combine(path,"npc-learning-history"));foreach(string f in Directory.GetFiles(Path.Combine(original,"npc-learning-history")))File.Copy(f,Path.Combine(path,"npc-learning-history",Path.GetFileName(f)));return path;}
    string oldest=Directory.GetFiles(Path.Combine(original,"npc-learning-history"),"*.json").Single(f=>JsonNode.Parse(File.ReadAllText(f))!["First"]!.GetValue<long>()==1);
    string oldestHash=Path.GetFileNameWithoutExtension(oldest);
    string wrongHead=Clone("npc-wrong-head");JsonNode state=JsonNode.Parse(File.ReadAllText(Path.Combine(wrongHead,fileName)))!;state["ArchiveHead"]=oldestHash;File.WriteAllText(Path.Combine(wrongHead,fileName),state.ToJsonString());
    Throws<InvalidDataException>(()=>new NpcLearningService(learningData,wrongHead),"valid old block cannot replace current head");
    string RewriteHead(string name,bool emptyPrevious){string path=Clone(name);string save=Path.Combine(path,fileName);JsonNode s=JsonNode.Parse(File.ReadAllText(save))!;string hash=s["ArchiveHead"]!.GetValue<string>();JsonNode block=JsonNode.Parse(File.ReadAllText(Path.Combine(path,"npc-learning-history",hash+".json")))!;block["PreviousHash"]=emptyPrevious?"":oldestHash;byte[] bytes=Encoding.UTF8.GetBytes(block.ToJsonString());string next=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();File.WriteAllBytes(Path.Combine(path,"npc-learning-history",next+".json"),bytes);s["ArchiveHead"]=next;File.WriteAllText(save,s.ToJsonString());return path;}
    string gap=RewriteHead("npc-middle-gap",false);using(NpcLearningService service=new(learningData,gap)){
        LearningHistoryPage head=service.ReadHistory(service.ReadHistory().OlderArchiveCursor);Check(head.OlderArchiveCursor is not null,"middle-gap head itself remains well formed");
        Throws<InvalidDataException>(()=>service.ReadHistory(head.OlderArchiveCursor),"expected previous last rejects skipped blocks");
    }
    string early=RewriteHead("npc-early-end",true);Throws<InvalidDataException>(()=>new NpcLearningService(learningData,early),"non-first block cannot terminate history");
    string missing=Clone("npc-missing-head");JsonNode m=JsonNode.Parse(File.ReadAllText(Path.Combine(missing,fileName)))!;File.Move(Path.Combine(missing,"npc-learning-history",m["ArchiveHead"]!.GetValue<string>()+".json"),Path.Combine(missing,"head-moved-away.json"));
    Throws<FileNotFoundException>(()=>new NpcLearningService(learningData,missing),"missing committed head fails startup");
});
LearningActorSeed EconomicSeed(long cash,long forgotten,int level=90,int skillLevel=79,int maximum=79,long id=1,List<long>? recipes=null)
    =>new(id,1,level,100,[new(3,skillLevel,maximum,0),new(4,1,79,0)],Economy:new(){Cash=cash,ForgetTask1941=forgotten,Skill3Recipes=recipes??[10001,10002]});
Test("npc-master-upgrade-full-price-order-and-persistence",()=>{
    string path=Dir("economy-master");
    using(NpcLearningService service=new(learningData,path,[EconomicSeed(10_000_000,0)])){
        DialogueView menu=service.Open(new(1,1),npc).Dialogue!;Check(menu.Options.Count(x=>!x.Available)==1,"only teleport remains unavailable when state is known");
        DialogueView confirm=Select(service,new(1,1),menu,"进阶大师级桑耕技能").Dialogue!;
        Check(NpcLearningService.Decode(confirm.TitleBase64).Contains("79级并消耗1000金"),"source quoted level and price");
        LearningResult result=Select(service,new(1,1),confirm,"同意");Check(result.ScriptSucceeded&&result.Saved,"upgrade succeeds and saves");
        LearningActor actor=service.Snapshot().Actors[1];Check(actor.Skills[3].Level==79&&actor.Skills[3].Maximum==99,"only maximum raised");
        Check(actor.Economy!.Cash==0&&actor.Economy.ForgetTask1941==0&&actor.Economy.Skill3Recipes!.Count==2,"exact debit and unrelated state preserved");
        var effects=service.Snapshot().Events.Skip(2).ToArray();Check(effects.Select(e=>e.Kind).SequenceEqual(new[]{"cash","skill-maximum","Msg2Player","sound","actor-sfx"}),"five ordered source effects");
        Check(effects[0].Value==-10_000_000&&effects[1].Value==99,"original numeric effects");
        Check(NpcLearningService.Decode(effects[3].TextBase64)=="\\sound\\sound_i016.wav"&&effects[4].Value==905&&effects[4].TargetEntity==1,"source sound and owned target effect");
        Throws<InvalidOperationException>(()=>Select(service,new(1,1),confirm,"同意"),"upgrade choice consumed once");
        menu=service.Open(new(1,1),npc).Dialogue!;Check(Select(service,new(1,1),menu,"进阶大师级桑耕技能").Dialogue is null,"already upgraded source refusal");
    }
    using NpcLearningService reload=new(learningData,path);Check(reload.Snapshot().Actors[1].Economy!.Cash==0&&reload.Snapshot().Actors[1].Skills[3].Maximum==99,"upgrade reboot persistence");
});
Test("npc-master-level-maximum-wallet-boundaries-and-cancel",()=>{
    foreach(var f in new (int role,int skill,int max,long cash,bool offer,bool success)[]{(89,79,79,10_000_000L,false,false),(90,78,79,10_000_000L,true,false),(90,79,80,10_000_000L,false,false),(90,79,79,9_999_999L,true,false),(90,79,79,10_000_000L,true,true)}){
        using NpcLearningService service=new(learningData,Dir($"master-bound-{f.role}-{f.skill}-{f.max}-{f.cash}"),[EconomicSeed(f.cash,0,f.role,f.skill,f.max)]);
        DialogueView menu=service.Open(new(1,1),npc).Dialogue!;LearningResult next=Select(service,new(1,1),menu,"进阶大师级桑耕技能");Check((next.Dialogue is not null)==f.offer,"source master offer gate");
        if(next.Dialogue is not null)Select(service,new(1,1),next.Dialogue,"同意");
        var actor=service.Snapshot().Actors[1];Check(actor.Skills[3].Maximum==(f.success?99:f.max),"master boundary outcome");Check(actor.Economy!.Cash==(f.success?0:f.cash),"failed gates cannot debit");
    }
    using NpcLearningService cancel=new(learningData,Dir("master-cancel"),[EconomicSeed(10_000_000,0)]);
    var c=Select(cancel,new(1,1),cancel.Open(new(1,1),npc).Dialogue!,"进阶大师级桑耕技能").Dialogue!;Select(cancel,new(1,1),c,"我再看看");
    Check(cancel.Snapshot().Actors[1].Economy!.Cash==10_000_000&&cancel.Snapshot().Actors[1].Skills[3].Maximum==79,"cancel no debit or upgrade");
});
Test("npc-forget-all-price-tiers-and-owned-recipe-removal",()=>{
    foreach(var pair in new (long count,long price)[]{(0L,400_000L),(1L,600_000L),(2L,800_000L),(3L,1_000_000L),(-1L,1_000_000L)}){
        string path=Dir("forget-price-"+pair.count);
        using(NpcLearningService service=new(learningData,path,[EconomicSeed(pair.price,pair.count)])){
            DialogueView menu=service.Open(new(1,1),npc).Dialogue!,confirm=Select(service,new(1,1),menu,"遗忘桑耕技能").Dialogue!;
            Check(NpcLearningService.Decode(confirm.TitleBase64).Contains("花费"+(pair.price/10000)+"金"),"exact source forgetting tier");
            LearningResult result=Select(service,new(1,1),confirm,"是，我心意已决。");Check(result.ScriptSucceeded&&result.Saved,"forget saves");
            var actor=service.Snapshot().Actors[1];Check(!actor.Skills.ContainsKey(3)&&actor.Skills.ContainsKey(4),"only target held skill removed");
            Check(actor.Economy!.Cash==0&&actor.Economy.ForgetTask1941==pair.count+1&&actor.Economy.Skill3Recipes!.Count==0,"debit counter and owned recipes");
            var effects=service.Snapshot().Events.Skip(2).ToArray();Check(effects.Select(e=>e.Kind).SequenceEqual(new[]{"cash","skill-forgotten","task1941","Msg2Player"}),"forget order");
            Check(effects[1].RecipeIds!.SequenceEqual(new long[]{10001,10002}),"explicit NEW recipe ownership recorded");
            Throws<InvalidOperationException>(()=>Select(service,new(1,1),confirm,"是，我心意已决。"),"forget confirm cannot be replayed");
            Check(service.Open(new(1,1),npc).Dialogue!.Options.Any(o=>NpcLearningService.Decode(o.LabelBase64)=="学习桑耕技能"),"source menu returns to learnable");
        }
        using NpcLearningService reload=new(learningData,path);Check(!reload.Snapshot().Actors[1].Skills.ContainsKey(3)&&reload.Snapshot().Actors[1].Economy!.Cash==0,"forget reload");
    }
});
Test("npc-forget-insufficient-cash-cancel-and-zero-refund",()=>{
    using(NpcLearningService service=new(learningData,Dir("forget-poor"),[EconomicSeed(399_999,0)])){
        DialogueView v=Select(service,new(1,1),service.Open(new(1,1),npc).Dialogue!,"遗忘桑耕技能").Dialogue!;Select(service,new(1,1),v,"是，我心意已决。");
        Check(service.Snapshot().Actors[1].Economy!.Cash==399_999&&service.Snapshot().Actors[1].Skills.ContainsKey(3),"one unit short no debit");
    }
    using(NpcLearningService service=new(learningData,Dir("forget-cancel"),[EconomicSeed(400_000,0)])){
        DialogueView v=Select(service,new(1,1),service.Open(new(1,1),npc).Dialogue!,"遗忘桑耕技能").Dialogue!;Select(service,new(1,1),v,"不，我还要再想想。");
        Check(service.Snapshot().Actors[1].Economy!.Cash==400_000&&service.Snapshot().Actors[1].Economy!.ForgetTask1941==0,"forget cancel unchanged");
    }
    using(NpcLearningService service=new(learningData,Dir("forget-refund"),[EconomicSeed(400_000,0)])){
        service.AbandonOutcomeOverride=_=>DialogHostReply.Integer(0);
        DialogueView v=Select(service,new(1,1),service.Open(new(1,1),npc).Dialogue!,"遗忘桑耕技能").Dialogue!;Check(Select(service,new(1,1),v,"是，我心意已决。").ScriptSucceeded,"source refund branch executes");
        var a=service.Snapshot().Actors[1];Check(a.Skills.ContainsKey(3)&&a.Economy!.Cash==400_000&&a.Economy.ForgetTask1941==0&&a.Economy.Skill3Recipes!.Count==2,"failure zero refunds without forgetting");
        Check(service.Snapshot().Events.Skip(2).Select(e=>(e.Kind,e.Value)).SequenceEqual(new[]{("cash",-400_000L),("cash",400_000L)}),"debit then exact refund events");
    }
});
Test("npc-economic-host-exceptions-retain-ordered-prefixes",()=>{
    foreach(int operation in new[]{28,34,33,35}){
        string path=Dir("economic-fault-"+operation);
        using(NpcLearningService service=new(learningData,path,[EconomicSeed(10_000_000,0)])){
            bool master=operation==28;if(operation==35)service.AbandonOutcomeOverride=_=>DialogHostReply.Integer(0);
            var v=Select(service,new(1,1),service.Open(new(1,1),npc).Dialogue!,master?"进阶大师级桑耕技能":"遗忘桑耕技能").Dialogue!;
            service.BeforeHostCall=c=>{if(c.Operation==operation)throw new BrokenMessageException();};
            LearningResult result=Select(service,new(1,1),v,master?"同意":"是，我心意已决。");Check(!result.ScriptSucceeded&&result.Saved&&result.HostError=="host_callback_exception","economic exception contained and prefix saved");
            var a=service.Snapshot().Actors[1];Check(a.Economy!.Cash==(master?0:9_600_000),"debit prefix retained, not fabricated rollback");
            Check(a.Skills.ContainsKey(3)==(operation!=33),"forget prefix matches failure point");Check(a.Economy.ForgetTask1941==0,"counter not changed after stopped callback");
            Throws<InvalidOperationException>(()=>Select(service,new(1,1),v,master?"同意":"是，我心意已决。"),"failed economic capability consumed");
        }
        using NpcLearningService reload=new(learningData,path);Check(reload.Snapshot().Actors[1].Economy!.Cash==(operation==28?0:9_600_000),"failure prefix survives reopen");
    }
});
Test("npc-economic-cross-player-and-seed-ownership",()=>{
    var seed=EconomicSeed(400_000,0);NpcEconomy supplied=seed.Economy!;
    using NpcLearningService service=new(learningData,Dir("economy-owned"),[seed,EconomicSeed(500_000,2,id:2)]);
    supplied.Cash=999_999;supplied.Skill3Recipes!.Clear();
    DialogueView menu=service.Open(new(1,1),npc).Dialogue!,confirm=Select(service,new(1,1),menu,"遗忘桑耕技能").Dialogue!;
    var b=service.Open(new(2,1),npc).Dialogue!;
    Throws<InvalidOperationException>(()=>service.Choose(new(2,1),npc,confirm.Session,confirm.Revision,confirm.Options[0].Token),"foreign wallet cannot use confirm");
    Check(Select(service,new(1,1),confirm,"是，我心意已决。").ScriptSucceeded,"owned seed unaffected by caller mutation");
    Check(service.Snapshot().Actors[1].Economy!.Cash==0&&service.Snapshot().Events.Single(e=>e.Kind=="skill-forgotten").RecipeIds!.Count==2,"seed data cloned");
    Check(service.Snapshot().Actors[2].Economy!.Cash==500_000&&service.Snapshot().Actors[2].Economy!.ForgetTask1941==2,"other wallet and task isolated");
    Check(Select(service,new(2,1),b,"遗忘桑耕技能").Dialogue is not null,"other session remains valid");
});
Test("npc-legacy-save-economic-unknown-and-five-effect-reservation",()=>{
    string path=Dir("economy-legacy");using(NpcLearningService service=new(learningData,path,[new(1,1,90,100,[new(3,79,79,0)])])){}
    string file=Path.Combine(path,"npc-learning-state.json");JsonNode old=JsonNode.Parse(File.ReadAllText(file))!;old["Actors"]!["1"]!.AsObject().Remove("Economy");File.WriteAllText(file,old.ToJsonString());
    using(NpcLearningService service=new(learningData,path)){
        Check(service.Snapshot().Actors[1].Economy is null,"legacy economics remains unknown");var v=service.Open(new(1,1),npc).Dialogue!;
        Check(Select(service,new(1,1),v,"进阶大师级桑耕技能").Code=="required_economy_state_unknown","missing wallet not zero");
        Check(Select(service,new(1,1),v,"遗忘桑耕技能").Code=="required_economy_state_unknown","missing task/recipes not zero");
        Check(Select(service,new(1,1),v,"我要了解采集的相关信息").ScriptSucceeded,"old functionality still available");
    }
    using(NpcLearningService service=new(learningData,Dir("economy-reservation"),[EconomicSeed(10_000_000,0)])){
        for(int i=0;i<120;i++)service.Open(new(1,1),npc);
        var v=Select(service,new(1,1),service.Open(new(1,1),npc).Dialogue!,"进阶大师级桑耕技能").Dialogue!;Check(Select(service,new(1,1),v,"同意").Saved,"five-effect upgrade after window boundary saves");
        Check(service.Snapshot().Events.Count<=NpcLearningService.EventWindow&&History(service).Count==127,"all prior and five new effects retained");
    }
});
Test("npc-forget-counter-overflow-refused-before-payment",()=>{
    foreach(long count in new[]{long.MaxValue,long.MaxValue-1,long.MinValue}){
        using NpcLearningService service=new(learningData,Dir("counter-boundary-"+count),[EconomicSeed(1_000_000,count)]);
        DialogueView menu=service.Open(new(1,1),npc).Dialogue!;LearningResult next=Select(service,new(1,1),menu,"遗忘桑耕技能");
        if(count==long.MaxValue){Check(!next.ScriptSucceeded&&next.HostError!.Contains("counter_overflow"),"NEW overflow guard before source payment");Check(service.Snapshot().Actors[1].Economy!.Cash==1_000_000&&service.Snapshot().Actors[1].Skills.ContainsKey(3)&&service.Snapshot().Events.Count==1,"overflow no debit/removal/event");}
        else{Check(next.Dialogue is not null,"other finite counters retain source tier");Check(Select(service,new(1,1),next.Dialogue!,"是，我心意已决。").Saved,"boundary finite counter succeeds");Check(service.Snapshot().Actors[1].Economy!.ForgetTask1941==count+1,"checked exact counter increment");}
    }
});
Test("npc-revision-admission-precedes-business-mutation",()=>{
    foreach(var f in new[]{(kind:"master",reserve:2),(kind:"forget",reserve:3)})foreach(bool enough in new[]{false,true}){
        string path=Dir($"revision-{f.kind}-{enough}");using(NpcLearningService service=new(learningData,path,[EconomicSeed(10_000_000,0)])){}
        string file=Path.Combine(path,"npc-learning-state.json");JsonNode state=JsonNode.Parse(File.ReadAllText(file))!;state["Actors"]!["1"]!["Revision"]=enough?long.MaxValue-f.reserve:long.MaxValue;File.WriteAllText(file,state.ToJsonString());
        using NpcLearningService current=new(learningData,path);DialogueView menu=current.Open(new(1,1),npc).Dialogue!,confirm=Select(current,new(1,1),menu,f.kind=="master"?"进阶大师级桑耕技能":"遗忘桑耕技能").Dialogue!;
        string before=JsonSerializer.Serialize(current.Snapshot());LearningResult result=Select(current,new(1,1),confirm,f.kind=="master"?"同意":"是，我心意已决。");
        if(!enough){Check(!result.ScriptSucceeded&&result.Code=="revision_admission_refused","NEW metadata exhaustion refused");Check(before==JsonSerializer.Serialize(current.Snapshot()),"no cash/skill/event mutation before refusal");}
        else{Check(result.ScriptSucceeded&&result.Saved,"exact revision budget works");Check(current.Snapshot().Actors[1].Revision==long.MaxValue,"last finite revision used without wrap");}
    }
});
LearningActor FatActor(long id,int recipeCount=256)=>new(){Id=id,Generation=1,Level=90,Map=100,X=1607,Y=2970,Revision=1,
    Skills=Enumerable.Range(1,7).ToDictionary(i=>i,i=>new LifeSkill(i,i==3?79:1,79,0)),Economy=new(){Cash=10_000_000,ForgetTask1941=0,Skill3Recipes=Enumerable.Range(0,recipeCount).Select(i=>long.MaxValue-i).ToList()}};
LearningState ActorSizeFixture(int target){const long first=1_000_000_000_000_000_000;LearningState state=new();state.Actors.Add(first,FatActor(first));int one=NpcLearningService.ActorDataBytes(state);state.Actors.Add(first+1,FatActor(first+1));int two=NpcLearningService.ActorDataBytes(state),per=two-one,overhead=one-per,n=(target-overhead)/per;Check(n>0&&n<=1000,"real budget fixture actor count in schema");state.Actors.Clear();for(int i=0;i<n;i++)state.Actors.Add(first+i,FatActor(first+i));return state;}
void WriteState(string path,LearningState state){Directory.CreateDirectory(path);File.WriteAllText(Path.Combine(path,"npc-learning-state.json"),JsonSerializer.Serialize(state,new JsonSerializerOptions{WriteIndented=true}));}
Test("npc-real-near-8MiB-role-data-rejected-before-effects",()=>{
    string path=Dir("roles-near-8m");LearningState state=ActorSizeFixture(8*1024*1024-16384);WriteState(path,state);string file=Path.Combine(path,"npc-learning-state.json");byte[] before=File.ReadAllBytes(file);
    Check(before.Length>7_500_000&&before.Length<8*1024*1024&&state.Events.Count==0,"actual near-limit role-only save");
    try{using NpcLearningService service=new(learningData,path);throw new Exception("expected actor budget failure");}catch(InvalidDataException ex){Check(ex.Message=="actor_data_budget_exceeded","actor budget rather than late 8MiB save failure");}
    Check(before.AsSpan().SequenceEqual(File.ReadAllBytes(file)),"large original save not rewritten or trimmed");
});
Test("npc-near-actor-budget-full-history-still-forgets-and-saves",()=>{
    string path=Dir("roles-safe-budget");LearningState state=ActorSizeFixture(NpcLearningService.MaximumActorDataBytes-2048);long actor=state.Actors.Keys.First();
    string text=Convert.ToBase64String(new byte[4096]),choice=Convert.ToBase64String(new byte[600]);
    for(int i=1;i<=128;i++)state.Events.Add(new(i,actor,"Say",text,Enumerable.Repeat(choice,16).ToList()));state.NextSequence=129;WriteState(path,state);
    Check(new FileInfo(Path.Combine(path,"npc-learning-state.json")).Length<8*1024*1024,"full bounded window has file headroom");
    using NpcLearningService service=new(learningData,path);ActorToken who=new(actor,1);
    var menu=service.Open(who,npc).Dialogue!;Check(menu is not null,"near-budget actor admitted with history rotation");var confirm=Select(service,who,menu!,"遗忘桑耕技能").Dialogue!;
    Check(Select(service,who,confirm,"是，我心意已决。").Saved,"full recipe removal and effects fit persistence budget");
    Check(History(service).Count==134&&service.Snapshot().Actors[actor].Economy!.Cash==9_600_000,"all old and new events preserved at budget boundary");
});
Test("npc-actor-growth-reserved-before-any-entry-effects",()=>{
    string path=Dir("roles-growth-reserve");LearningState state=ActorSizeFixture(NpcLearningService.MaximumActorDataBytes);long next=state.Actors.Keys.Max()+1;
    // Replace the last full actor with a smaller record and grow its explicit
    // recipe list to a real serialized size inside the final 512-byte reserve.
    state.Actors.Remove(next-1);state.Actors.Add(next,FatActor(next,0));
    for(int i=0;i<256;i++){state.Actors[next].Economy!.Skill3Recipes!.Add(long.MaxValue-i);if(NpcLearningService.ActorDataBytes(state)>NpcLearningService.MaximumActorDataBytes){state.Actors[next].Economy!.Skill3Recipes!.RemoveAt(i);break;}}
    // Add one small actor if the full-record granularity left more than reserve.
    if(NpcLearningService.ActorDataBytes(state)<=NpcLearningService.MaximumActorDataBytes-512){long extra=next+1;state.Actors.Add(extra,FatActor(extra,0));for(int i=0;i<256;i++){state.Actors[extra].Economy!.Skill3Recipes!.Add(long.MaxValue-i);if(NpcLearningService.ActorDataBytes(state)>NpcLearningService.MaximumActorDataBytes){state.Actors[extra].Economy!.Skill3Recipes!.RemoveAt(i);break;}}}
    int bytes=NpcLearningService.ActorDataBytes(state);Check(bytes>NpcLearningService.MaximumActorDataBytes-512&&bytes<=NpcLearningService.MaximumActorDataBytes,"real thin-headroom fixture");WriteState(path,state);
    using NpcLearningService service=new(learningData,path);string before=JsonSerializer.Serialize(service.Snapshot());var result=service.Open(new(state.Actors.Keys.First(),1),npc);
    Check(!result.ScriptSucceeded&&result.Code=="actor_data_budget_exceeded"&&before==JsonSerializer.Serialize(service.Snapshot()),"capacity rejected before Lua/menu or economy changes");
});
using TransferWorldCatalog worlds=TransferWorldCatalog.Load(args[2]);
ActorTravelState Travel(long? party=null,int fight=1,string domain="owned-npc-only")=>new(){PartyId=party,FightState=fight,InteractionDomain=domain};
LearningActorSeed Traveler(long id=1,long? party=null,int fight=1,string domain="owned-npc-only")=>new(id,1,90,100,[new(3,79,79,0)],Economy:new(){Cash=12345678,ForgetTask1941=2,Skill3Recipes=[99,100]},Travel:Travel(party,fight,domain));
string DestinationLabel(int map)=>map switch{713=>"前往青水村(初级)",718=>"前往盈民村(中级)",723=>"前往岚岳村(高级)",_=>throw new Exception("test destination")};
DialogueView TransferMenu(NpcLearningService s,ActorToken actor,int map=713){var root=s.Open(actor,npc).Dialogue!;var choices=Select(s,actor,root,"送我去桑耕地图").Dialogue!;return Select(s,actor,choices,DestinationLabel(map)).Dialogue!;}
TravelPartySeed Party(int count=3)=>new(81,4,new(1,1),Enumerable.Range(1,count).Select(i=>new ActorToken(i,1)).ToArray());
LearningActorSeed[] PartyActors(int count=3)=>Enumerable.Range(1,count).Select(i=>Traveler(i,81)).ToArray();
void Membership(NpcLearningService s,long actor,int expected){var rows=s.WorldMemberships();Check(rows.Count==4&&rows.Count(w=>w.Actors.Contains(actor))==1&&rows.Single(w=>w.Map==expected).Actors.Contains(actor),"exactly one real world membership");}
Test("transfer-pinned-four-worlds-own-861-regions",()=>{
    var info=worlds.Snapshot();Check(info.Select(w=>w.Map).SequenceEqual(new[]{100,713,718,723}),"source enabled worlds");
    Check(info.Select(w=>w.PresentRegions).SequenceEqual(new[]{301,187,177,196})&&info.Sum(w=>w.PresentRegions)==861,"actual decoded regions held");
    Check(info.Select(w=>w.MissingRegions).SequenceEqual(new[]{239,85,93,60}),"missing edges observed not fabricated");
    Check(info.Select(w=>w.RegionBytes).SequenceEqual(new long[]{637202,391329,364185,410229}),"actual resource byte counts");
    string copy=Dir("maps-tampered.pak");File.Copy(args[2],copy);using(var file=new FileStream(copy,FileMode.Open,FileAccess.Write)){file.Position=32;file.WriteByte(77);}
    Throws<InvalidDataException>(()=>TransferWorldCatalog.Load(copy),"package hash pin");File.WriteAllBytes(copy,new byte[10]);Throws<EndOfStreamException>(()=>TransferWorldCatalog.Load(copy),"same handle truncated package");
    File.Copy(args[2],copy,true);using(var file=new FileStream(copy,FileMode.Append)){file.WriteByte(0);}Throws<InvalidDataException>(()=>TransferWorldCatalog.Load(copy),"package trailing byte");
});
Test("transfer-three-source-destinations-success-and-reload",()=>{
    foreach(var dest in new[]{(Map:713,X:1477,Y:2948),(Map:718,X:1708,Y:3405),(Map:723,X:1700,Y:3448)}){
        string path=Dir("transfer-"+dest.Map);using(var s=new NpcLearningService(learningData,path,[Traveler()],worlds:worlds,newParties:[])){
            var menu=TransferMenu(s,new(1,1),dest.Map);var before=s.Snapshot().Actors[1];Check(s.HasOwnedInteraction(new(1,1)),"live owned interaction before source clean");
            bool sawClean=false;s.BeforeHostCall=call=>{if(call.Operation is >=37 and <=39){Check(!s.HasOwnedInteraction(new(1,1)),"actual interaction cleared while VM continues");sawClean=true;Throws<InvalidOperationException>(s.Dispose,"VM owner cannot dispose while borrowed");}};
            var result=Select(s,new(1,1),menu,"我要去");Check(result.ScriptSucceeded&&result.Saved&&result.Dialogue is null&&sawClean,"source transfer completes");
            var state=s.Snapshot();var actor=state.Actors[1];Check((actor.Map,actor.X,actor.Y)==dest,"exact landing values no origin offset");Check(actor.Travel!.FightState==0&&actor.Travel.PartyId is null,"peace and known nonparty");
            Check(JsonSerializer.Serialize(actor.Economy)==JsonSerializer.Serialize(before.Economy)&&actor.Skills.SequenceEqual(before.Skills),"transfer no fee or skill mutation");
            Check(state.Events.TakeLast(4).Select(e=>e.Kind).SequenceEqual(new[]{"interaction-cleared","party-left","fight-state","world-changed"}),"original ordered effects");
            var landed=state.Events.Last();Check((landed.Value,landed.PositionX,landed.PositionY)==(dest.Map,dest.X,dest.Y),"visible destination event");Membership(s,1,dest.Map);
            Throws<InvalidOperationException>(()=>Select(s,new(1,1),menu,"我要去"),"old option cannot repeat after world move");Throws<InvalidOperationException>(()=>s.Open(new(1,1),npc),"source NPC not in destination");
        }
        using var reload=new NpcLearningService(learningData,path,worlds:worlds);Membership(reload,1,dest.Map);Check(reload.Snapshot().Actors[1].Map==dest.Map,"reload reconstructs indices from durable position");
    }
});
Test("transfer-nonleader-leaves-real-party-and-saves-reciprocals",()=>{
    string path=Dir("transfer-party");var seeds=PartyActors(4);var sourceParty=Party(4);using(var s=new NpcLearningService(learningData,path,seeds,worlds:worlds,newParties:[sourceParty])){
        seeds[1].Travel!.PartyId=null;((ActorToken[])sourceParty.Members)[0]=new(99,1);Check(s.Snapshot().Parties![81].Leader==new ActorToken(1,1),"party seed list owned clone");
        var menu=TransferMenu(s,new(2,1),718);var result=Select(s,new(2,1),menu,"我要去");Check(result.ScriptSucceeded&&result.Saved,"nonleader source chain");var state=s.Snapshot();
        Check(state.Parties![81].Members.SequenceEqual(new[]{new ActorToken(1,1),new ActorToken(3,1),new ActorToken(4,1)})&&state.Parties[81].Revision==2,"held party removed actor only");
        Check(state.Actors[2].Travel!.PartyId is null&&state.Actors[1].Travel!.PartyId==81&&state.Actors[3].Travel!.PartyId==81,"reciprocal graph retained");Check(state.Actors.Where(p=>p.Key!=2).All(p=>p.Value.Revision==1&&p.Value.Map==100&&p.Value.Travel!.FightState==1),"other actors not changed");Membership(s,2,718);
    }
    using var reload=new NpcLearningService(learningData,path,worlds:worlds);Check(reload.Snapshot().Parties![81].Members.Count==3&&reload.Snapshot().Actors[2].Travel!.PartyId is null,"party graph reload");Membership(reload,2,718);
});
Test("transfer-unknown-other-interactions-leader-smallparty-before-effects",()=>{
    foreach(string mode in new[]{"unknown","other","leader","small","resources"}){
        var seeds=mode is "leader"?PartyActors():mode is "small"?PartyActors(2):new[]{mode=="unknown"?Traveler() with{Travel=null}:Traveler(domain:mode=="other"?"other-interactions":"owned-npc-only")};
        long actor=mode=="small"?2:1;using var s=new NpcLearningService(learningData,Dir("refuse-"+mode),seeds,worlds:worlds,newParties:mode is "leader"?[Party()]:mode=="small"?[Party(2)]:[]);
        // Missing bound resources is tested by loading the otherwise complete save in another instance below.
        var view=s.Open(new(actor,1),npc).Dialogue!;if(mode=="resources")continue;var before=JsonSerializer.Serialize(s.Snapshot());var result=Select(s,new(actor,1),view,"送我去桑耕地图");
        string code=mode switch{"unknown"=>"transfer_state_unknown","other"=>"transfer_interaction_domain_unsupported","leader"=>"party_leader_transition_unsupported",_=>"small_party_transition_unsupported"};
        Check(!result.ScriptSucceeded&&result.Saved&&result.Code==code&&before==JsonSerializer.Serialize(s.Snapshot()),"conservative branch refused without fabricated effects");
    }
    using var noResources=new NpcLearningService(learningData,Dir("refuse-resources"));var v=noResources.Open(new(1,1),npc).Dialogue!;Check(Select(noResources,new(1,1),v,"送我去桑耕地图").Code=="world_resources_unavailable","unbound catalog not fake active");
});
Test("transfer-source-cancel-and-server-owned-choice-context",()=>{
    using var s=new NpcLearningService(learningData,Dir("transfer-auth"),[Traveler(1),Traveler(2)],worlds:worlds,newParties:[]);var who=new ActorToken(1,1);var menu=TransferMenu(s,who);
    string before=JsonSerializer.Serialize(s.Snapshot().Actors);Throws<InvalidOperationException>(()=>s.Choose(who,npc,menu.Session,menu.Revision,"#GotoWorld(713,1477,2948)"),"raw callback never authority");
    Throws<InvalidOperationException>(()=>s.Choose(new(2,1),npc,menu.Session,menu.Revision,Find(menu,"我要去").Token),"cross-player choice");
    Throws<InvalidOperationException>(()=>s.Choose(who,new(npc.Key,2),menu.Session,menu.Revision,Find(menu,"我要去").Token),"stale NPC generation");
    Check(Select(s,who,menu,"稍后再说").ScriptSucceeded,"source cancellation");Check(before==JsonSerializer.Serialize(s.Snapshot().Actors),"cancel leaves all gameplay state untouched");
    var next=TransferMenu(s,who);Check(s.SetPositionFromServer(who,100,1608,2970).Saved,"trusted server position update");
    Throws<InvalidOperationException>(()=>Select(s,who,next,"我要去"),"old choice invalid after position change");Membership(s,1,100);
    Check(s.SetPositionFromServer(who,713,1477,2948).Saved,"trusted server map update");Throws<InvalidOperationException>(()=>s.Open(who,npc),"different map cannot interact");Membership(s,1,713);
});
Test("transfer-stale-party-revision-and-expiry",()=>{
    using var s=new NpcLearningService(learningData,Dir("party-context"),PartyActors(4),worlds:worlds,newParties:[Party(4)]);var a=TransferMenu(s,new(2,1));var b=TransferMenu(s,new(3,1));
    Check(Select(s,new(3,1),b,"我要去").Saved,"other member leaves");string before=JsonSerializer.Serialize(s.Snapshot());var rejected=Select(s,new(2,1),a,"我要去");Check(rejected.Code=="party_context_changed"&&before==JsonSerializer.Serialize(s.Snapshot()),"party revision revalidated before clean");
    var fresh=TransferMenu(s,new(2,1));Check(Select(s,new(2,1),fresh,"我要去").Saved&&s.Snapshot().Parties![81].Members.Count==2,"reopen accepts proven nonleader leave to two");
    FakeClock clock=new();using var timed=new NpcLearningService(learningData,Dir("transfer-expiry"),[Traveler()],timeProvider:clock,worlds:worlds,newParties:[]);var menu=TransferMenu(timed,new(1,1));clock.Advance(120001);Throws<InvalidOperationException>(()=>Select(timed,new(1,1),menu,"我要去"),"transfer option expires");Check(timed.Snapshot().Actors[1].Map==100,"expired no move");
});
Test("transfer-faults-persist-exact-source-prefix-no-rollback",()=>{
    foreach(int stop in new[]{36,37,38,39}){
        string path=Dir("transfer-prefix-"+stop);using(var s=new NpcLearningService(learningData,path,PartyActors(),worlds:worlds,newParties:[Party()])){
            var menu=TransferMenu(s,new(2,1));s.BeforeHostCall=call=>{if(call.Operation==stop)throw new IOException("injected transfer host fault");};
            var result=Select(s,new(2,1),menu,"我要去");Check(!result.ScriptSucceeded&&result.Saved&&result.HostError!.Contains("injected"),"protected failure persisted");var state=s.Snapshot();var actor=state.Actors[2];
            var effects=state.Events.Where(e=>e.Kind!="Say").Select(e=>e.Kind).ToArray();Check(effects.SequenceEqual(new[]{"interaction-cleared","party-left","fight-state"}.Take(stop-36)),"precise ordered partial prefix");
            Check(actor.Map==100&&actor.Travel!.PartyId==(stop>37?null:81)&&actor.Travel.FightState==(stop>38?0:1),"no invented compensation");Check(!s.HasOwnedInteraction(new(2,1)),"failed VM session released safely");Membership(s,2,100);
        }
        using var reload=new NpcLearningService(learningData,path,worlds:worlds);Check(reload.Snapshot().Actors[2].Map==100&&reload.Snapshot().Parties![81].Members.Count==(stop>37?2:3),"partial cross entity state reload");
    }
});
Test("transfer-retired-resources-before-and-during-source-chain",()=>{
    using var own=TransferWorldCatalog.Load(args[2]);using var s=new NpcLearningService(learningData,Dir("retired-before"),[Traveler()],worlds:own,newParties:[]);var menu=TransferMenu(s,new(1,1));string before=JsonSerializer.Serialize(s.Snapshot());own.Dispose();
    Check(Select(s,new(1,1),menu,"我要去").Code=="world_resources_unavailable"&&before==JsonSerializer.Serialize(s.Snapshot()),"retired before effects");Check(s.WorldMemberships().All(w=>!w.ResourcesActive),"retirement reported no active fiction");Throws<ObjectDisposedException>(()=>own.Snapshot(),"closed catalog");
    using var during=TransferWorldCatalog.Load(args[2]);string path=Dir("retired-during");using(var service=new NpcLearningService(learningData,path,PartyActors(),worlds:during,newParties:[Party()])){
        var confirm=TransferMenu(service,new(2,1));service.BeforeHostCall=call=>{if(call.Operation==39)during.Dispose();};var result=Select(service,new(2,1),confirm,"我要去");var actor=service.Snapshot().Actors[2];
        Check(!result.ScriptSucceeded&&result.Saved&&actor.Map==100&&actor.Travel!.PartyId is null&&actor.Travel.FightState==0,"NEW NewWorld resource refusal preserves earlier effects");Membership(service,2,100);
    }
    using var reload=new NpcLearningService(learningData,path,worlds:worlds);Membership(reload,2,100);
});
Test("transfer-save-failure-and-later-shared-checkpoint",()=>{
    string path=Dir("transfer-save-failure");using(var s=new NpcLearningService(learningData,path,[Traveler(1),Traveler(2)],worlds:worlds,newParties:[])){
        var a=TransferMenu(s,new(1,1));s.BeforeSave=()=>throw new IOException("injected save fault");var result=Select(s,new(1,1),a,"我要去");Check(result.ScriptSucceeded&&!result.Saved&&s.Snapshot().Actors[1].Map==713,"memory move survives failed snapshot");Membership(s,1,713);
        var disk=JsonSerializer.Deserialize<LearningState>(File.ReadAllBytes(Path.Combine(path,"npc-learning-state.json")))!;Check(disk.Actors[1].Map==100,"old disk intact");
        s.BeforeSave=null;Check(s.Open(new(2,1),npc).Saved,"other player commits shared state");
    }
    using var reload=new NpcLearningService(learningData,path,worlds:worlds);Membership(reload,1,713);Check(reload.Snapshot().Actors[2].Map==100,"other player unchanged");
});
Test("transfer-native-typed-destinations-and-zero-argument-entries",()=>{
    List<int> order=[];using var vm=LuaVm.CreateDialog(call=>{order.Add(call.Operation);if(call.Operation==39)Check((call.A,call.B,call.C)==(718,1708,3405),"three typed source parameters");return DialogHostReply.Nil;});
    Check(vm.Load(Text("function GotoWorld(m,x,y) CleanInteractive();LeaveTeam();SetFightState(0);NewWorld(m,x,y) end function GotoWorld_Confirm() end")).Success,"native transfer fixture");
    Check(vm.RunTransfer(7,718,1708,3405).Success&&order.SequenceEqual(new[]{36,37,38,39}),"protected typed argument chain");int before=order.Count;
    Check(!vm.RunTransfer(7,718,1708,3406).Success&&!vm.RunDialog(7,"GotoWorld").Success&&order.Count==before,"non-source tuple and direct arbitrary call refused");Check(vm.RunDialog(7,"GotoWorld_Confirm").Success,"old three args not leaked into later zero-arg entry");
});
Test("transfer-revision-exhaustion-and-inconsistent-graph-refused",()=>{
    foreach(string mode in new[]{"actor-revision","party-revision","member","generation","profile"}){
        string path=Dir("transfer-invalid-"+mode);using(var seed=new NpcLearningService(learningData,path,PartyActors(),worlds:worlds,newParties:[Party()])){}
        string file=Path.Combine(path,"npc-learning-state.json");var state=JsonSerializer.Deserialize<LearningState>(File.ReadAllBytes(file))!;
        if(mode=="actor-revision")state.Actors[2].Revision=long.MaxValue-2;else if(mode=="party-revision")state.Parties![81].Revision=long.MaxValue;else if(mode=="member")state.Parties![81].Members.RemoveAt(2);else if(mode=="generation")state.Parties![81].Members[2]=new(3,2);else state.WorldProfile="unverified";WriteState(path,state);
        if(mode is "member" or "generation" or "profile"){Throws<InvalidDataException>(()=>new NpcLearningService(learningData,path,worlds:worlds),"invalid graph rejected on load");continue;}
        using var s=new NpcLearningService(learningData,path,worlds:worlds);DialogueView view=mode=="actor-revision"?TransferMenu(s,new(2,1)):s.Open(new(2,1),npc).Dialogue!;string before=JsonSerializer.Serialize(s.Snapshot());
        var result=Select(s,new(2,1),view,mode=="actor-revision"?"我要去":"送我去桑耕地图");Check(result.Code==(mode=="actor-revision"?"revision_admission_refused":"party_revision_exhausted")&&before==JsonSerializer.Serialize(s.Snapshot()),"revision guard precedes all source effects");
    }
});
Test("transfer-repeated-roundtrips-archive-all-effects-and-reload",()=>{
    string path=Dir("transfer-history");using(var s=new NpcLearningService(learningData,path,[Traveler()],worlds:worlds,newParties:[])){
        for(int i=0;i<50;i++){int map=new[]{713,718,723}[i%3];var menu=TransferMenu(s,new(1,1),map);Check(Select(s,new(1,1),menu,"我要去").Saved,"transfer saved after many history windows");Check(s.SetPositionFromServer(new(1,1),100,1607,2970).Saved,"server return saved");Membership(s,1,100);}
        var history=History(s);Check(history.Count==400&&history.Count(e=>e.Kind=="world-changed")==50&&history.Count(e=>e.Kind=="position-updated")==50,"all 400 effects accessible through archives");Check(s.Snapshot().Events.Count<=128&&s.Snapshot().Actors[1].Economy!.Cash==12345678,"bounded history and cash independent");
    }
    using var reload=new NpcLearningService(learningData,path,worlds:worlds);Check(History(reload).Count==400,"full archived transfer history survives process-style reload");Membership(reload,1,100);
});

Test("transfer-near-actor-budget-and-full-history-remains-savable",()=>{
    string path=Dir("transfer-budget");LearningState state=ActorSizeFixture(NpcLearningService.MaximumActorDataBytes-4096);long id=state.Actors.Keys.First();state.Actors[id].Travel=Travel();state.Parties=[];state.WorldProfile=TransferWorldCatalog.PackageSha256;
    string text=Convert.ToBase64String(new byte[4096]),choice=Convert.ToBase64String(new byte[600]);for(int i=1;i<=128;i++)state.Events.Add(new(i,id,"Say",text,Enumerable.Repeat(choice,16).ToList()));state.NextSequence=129;WriteState(path,state);
    using(var service=new NpcLearningService(learningData,path,worlds:worlds)){var before=JsonSerializer.Serialize(service.Snapshot().Actors[id].Economy);var menu=TransferMenu(service,new(id,1),723);var result=Select(service,new(id,1),menu,"我要去");Check(result.ScriptSucceeded&&result.Saved,"near role budget full event window transfers and saves");Check(History(service).Count==135&&before==JsonSerializer.Serialize(service.Snapshot().Actors[id].Economy),"all events and fat recipe/cash data preserved");Membership(service,id,723);}
    Check(new FileInfo(Path.Combine(path,"npc-learning-state.json")).Length<8*1024*1024,"bounded save remains below reader cap");using var reload=new NpcLearningService(learningData,path,worlds:worlds);Membership(reload,id,723);
});
Test("transfer-world-resource-borrow-prevents-reentrant-retirement",()=>{
    using var own=TransferWorldCatalog.Load(args[2]);own.Admit(713,()=>Throws<InvalidOperationException>(own.Dispose,"active operation holds resource identity"));Check(own.Snapshot().Count==4,"failed reentrant disposal kept worlds");
    Throws<IOException>(()=>own.Admit(713,()=>throw new IOException("operation failure")),"resource callback fault");own.Dispose();Throws<ObjectDisposedException>(()=>own.Admit(713,()=>throw new Exception("must not call")),"released borrow does not hide retirement");
});

string report=JsonSerializer.Serialize(new{runtime=LuaVm.Version,scenarios=scenarios.Count,assertions,passed=scenarios,scope="task reward and source-bound NPC learning/economy/finite transfer; NEW admission/failure policies labeled"},new JsonSerializerOptions{WriteIndented=true});
File.WriteAllText(Path.Combine(output,"report.json"),report);Console.WriteLine(report);

sealed class BrokenMessageException : Exception { public override string Message => throw new InvalidOperationException("diagnostic getter failed"); }
sealed class OneByteReadStream(byte[] bytes) : MemoryStream(bytes)
{
    public override int Read(Span<byte> buffer) => base.Read(buffer[..Math.Min(buffer.Length,1)]);
}
sealed class FakeClock:TimeProvider
{
    private long _now;
    public override long TimestampFrequency=>1000;
    public override long GetTimestamp()=>_now;
    internal void Advance(long milliseconds)=>_now+=milliseconds;
}
