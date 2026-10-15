using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32.SafeHandles;

namespace Jianxia2.BusinessScripts;

public sealed class ArmoryWatchRegistration
{
    internal readonly object OwnerIdentity, TargetIdentity;
    internal ArmoryWatchRegistration(object owner, object target, string name, string file, string function, int? parameter, int count)
    { OwnerIdentity=owner;TargetIdentity=target;EventName=name;TargetFile=file;TargetFunction=function;Parameter=parameter;ReachedWatchCount=count; }
    public string EventName { get; }
    public string TargetFile { get; }
    public string TargetFunction { get; }
    public int? Parameter { get; }
    public int ReachedWatchCount { get; }
}

// NEW single-process, typed two-VM routing for one verified registration stage.
// It cannot fire events, complete Isolate initialization, or provide admission
// counts to Player/PreChecker. Its two VM identities never survive disposal.
public sealed partial class ArmoryWatcherRegistrationScope : IDisposable
{
    private readonly object _gate=new(), _ownerIdentity=new(), _targetIdentity=new();
    private readonly WatchCallback _callback;
    private readonly Dictionary<string,(string Function,int? Parameter)> _routes=new(StringComparer.Ordinal);
    private readonly List<string> _registrationOrder=[];
    private PlayerEventDefinitions? _center;
    private ModuleHandle? _module;
    private bool _initializing,_initialized,_disposed;
    private Exception? _callbackFailure;
    public const string TargetFile = VerifiedArmoryWatcherEntry.ModulePath;
    private static readonly IReadOnlyDictionary<string,(string Function,int? Parameter)> Expected =
        new Dictionary<string,(string,int?)>(StringComparer.Ordinal)
        {
            ["event_player_login"]=("__event_on_player_login_tsk_mgr__",null),
            ["event_player_new_day_check"]=("__event_on_player_new_day_check_tsk_mgr__",null),
            ["event_server_start"]=("_batch_watch_list_handler_1",1)
        };

    public ArmoryWatcherRegistrationScope(string verifiedResourceDirectory,Func<long> readInitializationTime)
        :this(verifiedResourceDirectory,readInitializationTime,null) {}

    public ArmoryWatcherRegistrationScope(string verifiedResourceDirectory,Func<long> readInitializationTime, ArmoryGdataImportOptions? gdataImport)
    {
        ArgumentNullException.ThrowIfNull(readInitializationTime);
        var source=VerifiedArmoryWatcherEntry.Read(verifiedResourceDirectory);
        try { if(Native.ApiVersion()!=1)throw new InvalidOperationException("armory_watch_api_version"); }
        catch(Exception ex) when(ex is EntryPointNotFoundException or DllNotFoundException)
        {throw new InvalidOperationException("armory_optional_native_api_unavailable",ex);}
        _callback=OnWatch;
        _gdataOptions=gdataImport;
        try
        {
            _center=new(verifiedResourceDirectory,readInitializationTime);
            _center.PrepareWatchSupport(source.Center);
            _module=new(Native.Create(_callback,IntPtr.Zero,2*1024*1024,100000));
            if(_module.IsInvalid)throw new InvalidOperationException("armory_watch_create");
            Check(Native.Load(_module,source.Module,(nuint)source.Module.Length));
            if(gdataImport is not null) PrepareGdataImport(verifiedResourceDirectory);
            _initializing=true;
            try {Check(Native.Initialize(_module));}finally{_initializing=false;}
            if(_routes.Count!=Expected.Count)throw new InvalidOperationException("armory_registration_incomplete");
            Check(Native.Inspect(_module));
            if(gdataImport is not null) CompleteGdataImport();
            _initialized=true;
            _=Inspect();
        }
        catch {Dispose();throw;}
        finally {GC.KeepAlive(_callback);GC.KeepAlive(_getGdataCallback);GC.KeepAlive(_gdataLogCallback);}
    }
    public string GdataState {get {lock(_gate){Guard();return _gdataImported ? "VerifiedSeedImported" : "ImportsNotLoaded";}}}
    public bool ModuleInitializationCompleted {get {lock(_gate){Guard();return false;}}}
    public bool WatchersLoaded {get {lock(_gate){Guard();return false;}}}
    public IReadOnlyList<ArmoryWatchRegistration> Inspect()
    {
        lock(_gate)
        {
            Guard();Check(Native.Inspect(_module!));
            // The center still owns the same actual definitions/handler tables.
            _=_center!.Inspect();List<ArmoryWatchRegistration> result=[];
            foreach(string name in _registrationOrder)
            {
                var pair=new KeyValuePair<string,(string Function,int? Parameter)>(name,Expected[name]);
                var value=_center.InspectArmoryWatch(pair.Key);
                if(value.File!=TargetFile||value.Function!=pair.Value.Function||value.Parameter!=pair.Value.Parameter||value.Count!=1||!_routes.TryGetValue(pair.Key,out var route)||route!=pair.Value)
                    throw new InvalidOperationException("armory_route_state_disagreement");
                result.Add(new(_ownerIdentity,_targetIdentity,pair.Key,value.File,value.Function,value.Parameter,value.Count));
            }
            return result.AsReadOnly();
        }
    }
    // A receipt is not an execution capability. This checks its exact live owner
    // and target function references; it never invokes the business callback.
    public void ValidateTarget(ArmoryWatchRegistration registration)
    {
        ArgumentNullException.ThrowIfNull(registration);
        lock(_gate)
        {
            Guard();
            if(!ReferenceEquals(registration.OwnerIdentity,_ownerIdentity)||!ReferenceEquals(registration.TargetIdentity,_targetIdentity)||
                !_routes.TryGetValue(registration.EventName,out var route)||registration.TargetFile!=TargetFile||
                route.Function!=registration.TargetFunction||route.Parameter!=registration.Parameter)
                throw new InvalidOperationException("armory_stale_or_foreign_vm_route");
            Check(Native.Inspect(_module!));
        }
    }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int WatchCallback(IntPtr context,IntPtr eventName,nuint eventLength,IntPtr file,nuint fileLength,IntPtr function,nuint functionLength,int hasParameter,int parameter);
    private int OnWatch(IntPtr context,IntPtr eventName,nuint eventLength,IntPtr file,nuint fileLength,IntPtr function,nuint functionLength,int hasParameter,int parameter)
    {
        try
        {
            if(context!=IntPtr.Zero||!_initializing||_initialized||_disposed||_module is null||_module.IsInvalid||_module.IsClosed||_center is null)
                throw new InvalidOperationException("armory_dead_vm_route");
            string name=ReadAscii(eventName,eventLength,127),target=ReadAscii(file,fileLength,255),fn=ReadAscii(function,functionLength,127);
            if(hasParameter is not (0 or 1))throw new InvalidDataException("armory_parameter_marker");
            int? p=hasParameter==0?null:parameter;
            if(target!=TargetFile||!Expected.TryGetValue(name,out var expected)||expected.Function!=fn||expected.Parameter!=p||_routes.ContainsKey(name))
                throw new InvalidOperationException("armory_registration_domain");
            // Native target-side WatchEvent has already checked that fn is an
            // actual function in this executing VM. This call enters a different
            // live Lua state and executes the original center add method.
            _center.RegisterArmoryWatch(name,target,fn,p);
            _routes.Add(name,(fn,p));_registrationOrder.Add(name);return 0;
        }
        catch(Exception ex){_callbackFailure=ex;return 1;}
    }
    private static string ReadAscii(IntPtr pointer,nuint length,int maximum)
    {
        if(pointer==IntPtr.Zero||length==0||length>(nuint)maximum)throw new InvalidDataException("armory_route_string");
        byte[] bytes=new byte[(int)length];Marshal.Copy(pointer,bytes,0,bytes.Length);
        if(bytes.Any(x=>x is 0 or >127))throw new InvalidDataException("armory_route_ascii");
        return Encoding.ASCII.GetString(bytes);
    }
    private void Check(int status)
    {if(status!=0)throw new InvalidOperationException("armory_lua_failed: "+Marshal.PtrToStringUTF8(Native.Error(_module!)),_callbackFailure);}
    private void Guard(){ObjectDisposedException.ThrowIf(_disposed,this);if(!_initialized)throw new InvalidOperationException("armory_registration_not_initialized");}
    public void Dispose()
    {
        lock(_gate)
        {
            if(_disposed)return;
            if(_diagnosingGdata)throw new InvalidOperationException("armory_gdata_active_call");
            _disposed=true;_initializing=false;_routes.Clear();_registrationOrder.Clear();
            try{_module?.Dispose();}finally{_center?.Dispose();GC.KeepAlive(_callback);GC.KeepAlive(_getGdataCallback);GC.KeepAlive(_gdataLogCallback);}
        }
    }
    private sealed class ModuleHandle:SafeHandleZeroOrMinusOneIsInvalid
    {
        internal ModuleHandle(IntPtr value):base(true){SetHandle(value);}
        protected override bool ReleaseHandle(){Native.Close(handle);return true;}
    }
    private static class Native
    {
        private const string Library="business_lua";
        [DllImport(Library,EntryPoint="armory_watch_api_version",CallingConvention=CallingConvention.Cdecl)]internal static extern int ApiVersion();
        [DllImport(Library,EntryPoint="armory_watch_create",CallingConvention=CallingConvention.Cdecl)]internal static extern IntPtr Create(WatchCallback cb,IntPtr ctx,nuint limit,int budget);
        [DllImport(Library,EntryPoint="armory_watch_load",CallingConvention=CallingConvention.Cdecl)]internal static extern int Load(ModuleHandle vm,byte[] bytes,nuint length);
        [DllImport(Library,EntryPoint="armory_watch_initialize",CallingConvention=CallingConvention.Cdecl)]internal static extern int Initialize(ModuleHandle vm);
        [DllImport(Library,EntryPoint="armory_watch_inspect",CallingConvention=CallingConvention.Cdecl)]internal static extern int Inspect(ModuleHandle vm);
        [DllImport(Library,EntryPoint="armory_watch_error",CallingConvention=CallingConvention.Cdecl)]internal static extern IntPtr Error(ModuleHandle vm);
        [DllImport(Library,EntryPoint="armory_watch_close",CallingConvention=CallingConvention.Cdecl)]internal static extern void Close(IntPtr vm);
    }
}
