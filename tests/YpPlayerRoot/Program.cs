using Jianxia2.BusinessScripts;
if(args.Length!=1)throw new ArgumentException("yp-player-resource-directory");
var entries=new VerifiedYpPlayerEntries(args[0]);int checks=0;
void Check(bool v,string name){if(!v)throw new Exception(name);checks++;}
void Reject<T>(Action f)where T:Exception{try{f();}catch(T){checks++;return;}throw new Exception("expected "+typeof(T).Name);}
Check(entries.Contains(VerifiedYpPlayerEntries.ModulePath),"exact path");
Check(!entries.Contains(VerifiedYpPlayerEntries.ModulePath.ToUpperInvariant()),"case preserved");
Reject<NotSupportedException>(()=>entries.Read(@"\script\global\playerlogout.lua"));
byte[] original=entries.Read(VerifiedYpPlayerEntries.ModulePath);Check(original.Length==221,"full original bytes");
using var globals=new New_FreshTaskGlobalValues();
using(var loader=new New_FixedLuaModuleLoader(entries.Read,globals))
{
 int module=loader.Load(VerifiedYpPlayerEntries.ModulePath);Check(loader.ModuleCount==1,"dependency-free actual root");
 var login=loader.CaptureFunction(module,"on_player_login");var logout=loader.CaptureFunction(module,"on_player_logout");
 loader.ValidateFunction(login);loader.ValidateFunction(logout);checks++;
 Check(logout.ModulePath==VerifiedYpPlayerEntries.ModulePath&&logout.Function=="on_player_logout","original empty Lua function retained");
 Reject<InvalidOperationException>(()=>loader.CaptureFunction(module,"missing"));
}
using(var targets=new New_IsolateExternalVmTargets(()=>new New_FixedLuaModuleLoader(entries.Read,globals)))
{
 var receipt=targets.Prepare(VerifiedYpPlayerEntries.ModulePath);
 Check(receipt.Functions.SequenceEqual(new[]{"on_player_login","on_player_logout"}),"real target constructor consumes verified reader");
 Check(targets.Inspect().Single().Vm==receipt.Vm,"stable actual VM");
 Reject<InvalidOperationException>(()=>targets.Bind(Guid.NewGuid()));
 targets.Dispose();Reject<ObjectDisposedException>(()=>targets.Inspect());
}
string temp=Path.Combine(Path.GetTempPath(),"yp-source-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(temp);
try{
 var invalid=new VerifiedYpPlayerEntries(temp);string file=Path.Combine(temp,"player_login.lua");
 File.WriteAllBytes(file,original[..220]);Reject<InvalidDataException>(()=>invalid.Read(VerifiedYpPlayerEntries.ModulePath));
 File.WriteAllBytes(file,original.Concat(new byte[]{0}).ToArray());Reject<InvalidDataException>(()=>invalid.Read(VerifiedYpPlayerEntries.ModulePath));
 byte[] altered=(byte[])original.Clone();altered[0]^=1;File.WriteAllBytes(file,altered);Reject<InvalidDataException>(()=>invalid.Read(VerifiedYpPlayerEntries.ModulePath));
 using var broken=new New_IsolateExternalVmTargets(()=>new New_FixedLuaModuleLoader(invalid.Read,globals));
 Reject<InvalidOperationException>(()=>broken.Prepare(VerifiedYpPlayerEntries.ModulePath));Reject<InvalidOperationException>(()=>broken.Inspect());
}finally{Directory.Delete(temp,true);}
Console.WriteLine($"PASS {checks} exact YP reader and actual target preparation checks; no registration or handler execution");
