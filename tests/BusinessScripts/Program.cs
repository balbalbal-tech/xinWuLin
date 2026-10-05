using System.Text;
using System.Text.Json;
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
string report=JsonSerializer.Serialize(new{runtime=LuaVm.Version,scenarios=scenarios.Count,assertions,passed=scenarios,scope="derived entry; NEW failure policies separately labeled"},new JsonSerializerOptions{WriteIndented=true});
File.WriteAllText(Path.Combine(output,"report.json"),report);Console.WriteLine(report);

sealed class BrokenMessageException : Exception { public override string Message => throw new InvalidOperationException("diagnostic getter failed"); }
sealed class OneByteReadStream(byte[] bytes) : MemoryStream(bytes)
{
    public override int Read(Span<byte> buffer) => base.Read(buffer[..Math.Min(buffer.Length,1)]);
}
