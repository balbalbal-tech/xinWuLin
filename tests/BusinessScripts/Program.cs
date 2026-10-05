using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Cryptography;
using Jianxia2.BusinessScripts;

if (args.Length != 2) throw new ArgumentException("data-directory fresh-test-output");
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
        LearningResult result=Select(service,new(1,1),view,label);Check(!result.ScriptSucceeded&&result.Code=="feature_not_implemented","unimplemented explicit");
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
    Check(!unsupported.Saved&&unsupported.Code=="feature_not_implemented"&&saves==0,"pending branch keeps dirty result without implicit save");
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
        for(int i=0;i<125;i++)service.Open(new(1,1),npc);
        string before=JsonSerializer.Serialize(service.Snapshot());service.BeforeSave=()=>throw new IOException("snapshot commit fault after archive");
        LearningResult blocked=service.Open(new(1,1),npc);
        Check(!blocked.ScriptSucceeded&&!blocked.Saved&&blocked.Code.Contains("before_effects"),"archive admission fails before Lua");
        Check(before==JsonSerializer.Serialize(service.Snapshot()),"no gameplay/event effects before capacity admission");
        Check(Directory.GetFiles(Path.Combine(path,"npc-learning-history"),"*.json").Length==1,"immutable uncommitted archive exists");
    }
    using NpcLearningService reload=new(learningData,path);
    Check(reload.Open(new(1,1),npc).Saved,"identical orphan archive verified and reused after restart");
    Check(History(reload).Count==126,"no lost or duplicated history after two-write fault");
    Check(Directory.GetFiles(Path.Combine(path,"npc-learning-history"),"*.json").Length==1,"idempotent archive count");
});
Test("npc-orphan-history-does-not-force-divergent-restarted-state",()=>{
    string path=Dir("npc-orphan");
    using(NpcLearningService service=new(learningData,path,[new(1,1,20,100,[])])){
        service.BeforeSave=()=>throw new IOException("all checkpoints fail");
        for(int i=0;i<125;i++)service.Open(new(1,1),npc);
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
string report=JsonSerializer.Serialize(new{runtime=LuaVm.Version,scenarios=scenarios.Count,assertions,passed=scenarios,scope="task reward and source-bound NPC learning; NEW admission/failure policies labeled"},new JsonSerializerOptions{WriteIndented=true});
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
