using Jianxia2.BusinessScripts;
int checks=0;
void Check(bool value,string name){if(!value)throw new Exception(name);checks++;}
void Reject<T>(Action call,string name) where T:Exception
{try{call();}catch(T){checks++;return;}throw new Exception(name);}
string root=args.Single();int reads=0;
const string YpPath=@"\script\missions\yp\vn\player_login.lua";
byte[] Read(string path)
{
    if(path!=YpPath)throw new NotSupportedException("only_actual_yp_root");
    reads++;byte[] bytes=File.ReadAllBytes(Path.Combine(root,"player_login.lua"));
    if(bytes.Length!=221||Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)).ToLowerInvariant()!="ddd2c61ca2d691daa9c579b2703470b9234079cc816d65d3ac7bff7f29c4dd81")throw new InvalidDataException("yp_original_identity");
    return bytes;
}
using var globals=new New_FreshTaskGlobalValues();
using var first=new New_FixedLuaModuleLoader(Read,globals);
int module=first.Load(YpPath);
Check(module>0&&first.ModuleCount==1&&reads==1,"real_dependency_free_root");
var login=first.CaptureFunction(module,"on_player_login");
var logout=first.CaptureFunction(module,"on_player_logout");
Check(login.ModulePath==YpPath&&login.Function=="on_player_login","actual_function_identity");
first.ValidateFunction(login);first.ValidateFunction(logout);checks++;
Reject<InvalidOperationException>(()=>first.CaptureFunction(module,"missing_function"),"missing_function");
Reject<InvalidOperationException>(()=>first.CaptureFunction(module,"print"),"native_function_not_lua_handler");
first.ValidateFunction(login);checks++;
using(var second=new New_FixedLuaModuleLoader(Read,globals))
{
    int secondModule=second.Load(YpPath);
    second.ValidateFunction(second.CaptureFunction(secondModule,"on_player_login"));checks++;
    Reject<InvalidOperationException>(()=>second.ValidateFunction(login),"cross_vm_reference");
}
using(var targets=new New_IsolateExternalVmTargets(()=>new New_FixedLuaModuleLoader(Read,globals)))
{
    var receipt=targets.Prepare(YpPath);
    Check(receipt.Owner!=Guid.Empty&&receipt.Vm!=Guid.Empty&&receipt.Functions.SequenceEqual(new[]{"on_player_login","on_player_logout"}),"real_target_receipt");
    var again=targets.Inspect().Single();
    Check(again.Owner==receipt.Owner&&again.Vm==receipt.Vm&&again.Module==receipt.Module,"stable_actual_vm");
    Reject<InvalidOperationException>(()=>targets.Bind(Guid.NewGuid()),"partial_targets_do_not_authorize_registration");
    Reject<InvalidOperationException>(()=>targets.Prepare(YpPath),"no_recreate_receipt");
    targets.Dispose();targets.Dispose();
    Reject<ObjectDisposedException>(()=>targets.Inspect(),"target_retirement");
}
using(var failure=new New_IsolateExternalVmTargets(()=>new New_FixedLuaModuleLoader(_=>throw new IOException("actual_source_unavailable"),globals)))
{
    Reject<InvalidOperationException>(()=>failure.Prepare(YpPath),"failed_root_no_receipt");
    Reject<InvalidOperationException>(()=>failure.Inspect(),"failed_owner_closed");
}
checks+=ConstructionPlayerCases.Run(globals);
first.Dispose();first.Dispose();
Reject<ObjectDisposedException>(()=>first.ValidateFunction(login),"retired_function_owner");
Console.WriteLine($"PASS {checks} actual YP references and construction-without-Player checks; no watcher registration or handler execution");
