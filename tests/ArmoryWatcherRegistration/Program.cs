using Jianxia2.BusinessScripts;
using System.Runtime.InteropServices;
using System.Text;
string resources=Path.GetFullPath(args[0]);
if(args.Length==2&&args[1]=="--definitions-only-native")
{
    using var old=new PlayerEventDefinitions(resources,()=>1234);
    if(old.Inspect().Count!=43)throw new Exception("existing definitions unavailable");
    try {using var unsupported=new ArmoryWatcherRegistrationScope(resources,()=>1234);}
    catch(InvalidOperationException ex)when(ex.Message=="armory_optional_native_api_unavailable")
    {if(old.Inspect().Count!=43)throw new Exception("optional constructor damaged old VM");Console.WriteLine("PASS definitions-only native compatibility");return;}
    throw new Exception("old optional DLL unexpectedly had Armory API");
}
int checks=0,timeReads=0;
void Check(bool c,string message){if(!c)throw new Exception(message);checks++;}
void Reject<T>(Action a,string message)where T:Exception{try{a();}catch(T){checks++;return;}throw new Exception(message);}
using var scope=new ArmoryWatcherRegistrationScope(resources,()=>{timeReads++;return TimeProvider.System.GetUtcNow().ToUnixTimeSeconds();});
var registrations=scope.Inspect();
Check(timeReads==1,"one actual center initialization");
Check(registrations.Count==3,"actual task-prefix plus system registration count");
Check(registrations.Select(x=>x.EventName).SequenceEqual(new[]{"event_player_login","event_player_new_day_check","event_server_start"}),"source invocation order");
Check(registrations.All(x=>x.TargetFile==ArmoryWatcherRegistrationScope.TargetFile&&x.ReachedWatchCount==1),"real center target/count writes");
Check(registrations[0].TargetFunction=="__event_on_player_login_tsk_mgr__"&&registrations[0].Parameter is null,"actual task login target");
Check(registrations[1].TargetFunction=="__event_on_player_new_day_check_tsk_mgr__"&&registrations[1].Parameter is null,"actual task new-day target");
Check(registrations[2].TargetFunction=="_batch_watch_list_handler_1"&&registrations[2].Parameter==1,"real batch handler row index");
Check(scope.GdataState=="ImportsNotLoaded"&&!scope.ModuleInitializationCompleted&&!scope.WatchersLoaded,"stage does not fabricate Gdata/module/global completion");
foreach(var r in registrations){scope.ValidateTarget(r);Check(true,"same live VM target function references retained");}
Check(scope.Inspect().Select(x=>(x.EventName,x.TargetFunction,x.Parameter)).SequenceEqual(registrations.Select(x=>(x.EventName,x.TargetFunction,x.Parameter))),"inspection not registration replay");
Check(typeof(ArmoryWatcherRegistrationScope).GetMethods().All(x=>x.Name is not("Fire" or "FireEvent" or "ReadDispatchWatchCount")),"no business firing or admission count API");
using(var other=new ArmoryWatcherRegistrationScope(resources,()=>2222))
{
    Reject<InvalidOperationException>(()=>other.ValidateTarget(registrations[0]),"same filename new VM never accepts old receipt");
    Check(other.Inspect().Count==3,"independent live target scope");
}
Reject<InvalidOperationException>(()=>{using var fail=new ArmoryWatcherRegistrationScope(resources,()=>throw new InvalidDataException("clock unavailable"));},"required dependency failure closes private scope");
using(var fresh=new ArmoryWatcherRegistrationScope(resources,()=>3333))Check(fresh.Inspect().Count==3,"failed construction did not leave routed state");
// Native negative: a missing target is rejected before the managed route callback.
int routeCalls=0;bool rejectRoute=false;
Native.Callback cb=(IntPtr c,IntPtr e,nuint el,IntPtr f,nuint fl,IntPtr fn,nuint nl,int has,int p)=>{routeCalls++;return rejectRoute?1:0;};
void NativeReject(string source,string marker)
{
    IntPtr vm=Native.Create(cb,IntPtr.Zero,65536,1000);Check(vm!=IntPtr.Zero,"native target allocated");
    try
    {
        byte[] b=Encoding.ASCII.GetBytes(source);Check(Native.Load(vm,b,(nuint)b.Length)==0,"negative definitions compile");
        Check(Native.Initialize(vm)!=0&&Marshal.PtrToStringUTF8(Native.Error(vm))!.Contains(marker),"unsupported operation fails explicitly: "+marker);
        Check(Native.Initialize(vm)==-1,"failed target initialization cannot retry dirty VM");
    }
    finally{Native.Close(vm);GC.KeepAlive(cb);}
}
NativeReject("function __prepare_armory_watchers() WatchEvent('event_player_login','armory','missing_callback') end","armory_unsupported_global: missing_callback");
NativeReject("function __prepare_armory_watchers() SendScript2VM('other','business()') end","armory_unsupported_global: SendScript2VM");
Check(routeCalls==0,"missing callbacks and cross-VM business never report route success");
rejectRoute=true;
NativeReject("function actual_callback() end function __prepare_armory_watchers() WatchEvent('event_player_login','armory','actual_callback') end","armory_route_failed_1");
Check(routeCalls==1,"real target with failed host route does not initialize successfully");
scope.Dispose();scope.Dispose();
Reject<ObjectDisposedException>(()=>scope.ValidateTarget(registrations[0]),"disposed target receipt rejected");
Reject<ObjectDisposedException>(()=>scope.Inspect(),"disposed center cannot expose old handlers");
Console.WriteLine($"PASS {checks} actual Armory registration checks; 3 watchers, two live VMs, no Fire/module completion");
static class Native
{
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]internal delegate int Callback(IntPtr c,IntPtr e,nuint el,IntPtr f,nuint fl,IntPtr fn,nuint nl,int has,int p);
    [DllImport("business_lua",EntryPoint="armory_watch_create",CallingConvention=CallingConvention.Cdecl)]internal static extern IntPtr Create(Callback cb,IntPtr ctx,nuint limit,int budget);
    [DllImport("business_lua",EntryPoint="armory_watch_load",CallingConvention=CallingConvention.Cdecl)]internal static extern int Load(IntPtr vm,byte[] source,nuint length);
    [DllImport("business_lua",EntryPoint="armory_watch_initialize",CallingConvention=CallingConvention.Cdecl)]internal static extern int Initialize(IntPtr vm);
    [DllImport("business_lua",EntryPoint="armory_watch_error",CallingConvention=CallingConvention.Cdecl)]internal static extern IntPtr Error(IntPtr vm);
    [DllImport("business_lua",EntryPoint="armory_watch_close",CallingConvention=CallingConvention.Cdecl)]internal static extern void Close(IntPtr vm);
}
