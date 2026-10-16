using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using Jianxia2.Gs.EventCenterStatistics;
using Microsoft.Win32.SafeHandles;
namespace Jianxia2.BusinessScripts;

public sealed record IsolateInitReceipt(Guid Owner,Guid Vm,string ModulePath,int Id,int WatchCount,string Phase);
public sealed record IsolateInitWatch(Guid Vm,string Event,string Path,string Function,string? Parameter);
public sealed record IsolatePreExportSnapshot(IReadOnlyList<IsolateInitReceipt> Receipts,IReadOnlyList<IsolateInitWatch> Watches,
    IReadOnlyDictionary<string,int> Counts,EventCenterStatisticsSnapshot Statistics,string AccessCode,string GDebugExpression,
    bool GDebugExportCompleted,bool ExportGraphCompleted,bool ModulesCompleted);

// NEW owned single-process routing for four actual registration-stage VMs.
// No public Fire/Watch API and no claim that step2/3 or all exports completed.
public sealed partial class IsolatePreExportScope:IDisposable
{
    private sealed class Module(int id,string path,byte[] source)
    {
        internal readonly int Id=id;internal readonly string Path=path;internal readonly byte[] Source=source;
        internal readonly Guid Identity=Guid.NewGuid();internal Callback Callback=null!;internal Vm Handle=null!;
        internal bool Initialized;internal int WatchCount;internal string? Access;
    }
    private readonly object _gate=new();private readonly Guid _identity=Guid.NewGuid();
    private readonly List<Module> _modules=[];private readonly List<IsolateInitReceipt> _receipts=[];private readonly List<IsolateInitWatch> _watches=[];
    private readonly RecoveredEventCenterStatistics _statistics=new();private PlayerEventDefinitions? _center;
    private Module? _current;private bool _disposed,_exporting,_completed;private Exception? _failure;
    public IsolatePreExportScope(string directory,Func<long> readInitializationTime):this(directory,readInitializationTime,false,false){}
    public static IsolatePreExportScope CreateFullExport(string directory,Func<long> readInitializationTime)=>new(directory,readInitializationTime,true,false);
    public static IsolatePreExportScope CreateForFirstThreeModuleCompletion(string directory,Func<long> readInitializationTime)=>new(directory,readInitializationTime,true,true);
    private IsolatePreExportScope(string directory,Func<long> readInitializationTime,bool fullBatch,bool phase3Capable,OriginalInitRequest? original=null)
    {
        _fullBatch=fullBatch;_phase3Capable=phase3Capable;
        try
        {
            if(Native.Version()!=1)throw new InvalidOperationException("isolate_init_native_version");
            _center=new(directory,readInitializationTime);_center.PrepareWatchSupport(VerifiedArmoryWatcherEntry.Read(directory).Center);
            byte[] support=[..VerifiedIsolateInitSupport.Read(directory),..VerifiedIsolateInitSupport.Steps(directory)];
            byte[] debug=[..Encoding.ASCII.GetBytes("\ngDebug="),..VerifiedGDebugEntry.Read(directory),..Encoding.ASCII.GetBytes("\n")];
            _center.PreparePreExport([..debug,..VerifiedIsolateInitSupport.Center(directory)],RecordFiltered);
            var export=fullBatch?VerifiedExportModuleEntry.Read(directory):VerifiedExportGDebugEntry.Read(directory);
            _modules.Add(new(1,VerifiedExportGDebugEntry.ModulePath,[..support,..VerifiedIsolateInitSupport.ExportConfiguration(directory),..export.ExportModule]));
            _modules.Add(new(2,VerifiedBaseHandlerRegistrationEntry.ModulePath,[..support,..VerifiedBaseHandlerRegistrationEntry.Read(directory)]));
            _modules.Add(new(3,VerifiedArmoryWatcherEntry.ModulePath,[..support,..VerifiedIsolateInitSupport.Armory(directory)]));
            _modules.Add(new(4,VerifiedOldSysRegistrationEntry.ModulePath,[..support,..VerifiedOldSysRegistrationEntry.Read(directory)]));
            if(original==null)_center.PrepareIsolateList(directory);
            byte[] phase3=phase3Capable?VerifiedIsolatePhase3Support.Read(directory):[];
            byte[] phase3Dependencies=phase3Capable?VerifiedIsolatePhase3Support.ReadDependencies(directory):[];
            foreach(Module m in _modules)
            {
                m.Callback=(IntPtr c,int op,IntPtr a,nuint an,IntPtr b,nuint bn,IntPtr d,nuint dn,IntPtr e,nuint en,out long value)=>OnCall(m,op,a,an,b,bn,d,dn,e,en,out value);
                m.Handle=new(Native.Create(m.Callback,IntPtr.Zero,2*1024*1024,200000));if(m.Handle.IsInvalid)throw new InvalidOperationException("isolate_init_create");
                _current=m;if(phase3Capable)Check(m,CompletionNative.Enable(m.Handle));
                byte[] source=phase3Capable?(m.Id==1?[..m.Source,..phase3]:[..phase3Dependencies,..m.Source,..phase3]):m.Source;
                Check(m,Native.Load(m.Handle,source,(nuint)source.Length));if(original==null)RegisterModuleList(m);_current=null;
            }
            if(original!=null){RunOriginalInitialization(directory,original);return;}
            _center.SortIsolateList();
            foreach(Module m in _modules) _center.CheckIsolateList(m.Id,m.Path,_moduleListViews[m.Identity]);
            foreach(Module m in _modules)
            {
                _current=m;Check(m,Native.Initialize(m.Handle,m.Id,m.Path));_center.RecordIsolateInitReturn(m.Id,m.Path,_moduleListViews[m.Identity]);m.Initialized=true;
                Check(m,Native.Inspect(m.Handle,out int count,out int executes));
                if(count!=m.WatchCount||count!=(m.Id==4?3:2)||executes!=(m.Id==1?(fullBatch?3:2):(phase3Capable?2:0)))throw new InvalidOperationException("isolate_init_receipt_disagreement");
                _receipts.Add(new(_identity,m.Identity,m.Path,m.Id,count,"PreStep1Registration"));_current=null;
            }
            GuardReceipts();
            if(fullBatch) RunFullExportSteps();
            else {_current=_modules[0];_exporting=true;try{Check(_current,Native.Export(_current.Handle));}finally{_exporting=false;_current=null;}}
            var stored=_center.InspectPreExport();if(stored.AccessCode!=_modules[0].Access||stored.Expression=="nil"||_statistics.Total!=(fullBatch?3UL:1UL)||_statistics.Filtered!=(fullBatch?3UL:1UL))
                throw new InvalidOperationException("isolate_gdebug_export_incomplete");
            _completed=true;
        }
        catch{Dispose();throw;}
    }
    private void GuardReceipts()
    {
        if(_npcTalkBorrow is {Active:true})throw new InvalidOperationException("npc_talk_active_scope");
        if(_receipts.Count!=4||_modules.Count!=4)throw new InvalidOperationException("isolate_preinit_receipts_missing");
        for(int i=0;i<4;i++){Module m=_modules[i];var receipt=_receipts[i];if(!m.Initialized||m.Handle.IsClosed||receipt.Owner!=_identity||receipt.Vm!=m.Identity||receipt.Id!=m.Id||receipt.ModulePath!=m.Path||receipt.Phase!="PreStep1Registration")throw new InvalidOperationException("isolate_receipt_lifetime");}
    }
    private void RecordFiltered()
    {
        GuardReceipts();if(!_exporting||_current!=_modules[0]||_settingKey is null||!AllowedExportKey(_settingKey)||!_filteredKeys.Add(_settingKey))throw new InvalidOperationException("isolate_fire_phase");
        _statistics.Record(1);
    }
    private int OnCall(Module m,int op,IntPtr a,nuint an,IntPtr b,nuint bn,IntPtr c,nuint cn,IntPtr d,nuint dn,out long result)
    {
        result=0;try
        {
            if(_disposed||_current!=m||m.Handle.IsClosed)throw new InvalidOperationException("isolate_vm_route_lifetime");
            string A=Text(a,an),B=Text(b,bn),C=Text(c,cn);string? D=d==IntPtr.Zero?null:Text(d,dn);
            if(op==1)
            {
                if(m.Initialized||_exporting||B!=m.Path)throw new InvalidOperationException("isolate_watch_identity");
                _center!.RegisterInitWatch(A,B,C,D);m.WatchCount++;_watches.Add(new(m.Identity,A,B,C,D));result=1;return 0;
            }
            if(op==2)
            {
                if(m.Initialized||m.Access!=null||A!=m.Id.ToString(CultureInfo.InvariantCulture))throw new InvalidOperationException("isolate_hash_identity");
                uint hash=RecoveredString2Hash.Compute(Encoding.ASCII.GetBytes(A));m.Access=hash.ToString(CultureInfo.InvariantCulture);result=hash;return 0;
            }
            GuardReceipts();if(!_exporting||m.Id!=1||!AllowedExportKey(A))throw new InvalidOperationException("isolate_export_route");
            if(op==3){if(B!=m.Access||C.Length!=0)throw new InvalidOperationException("isolate_access_code");_center!.SetPreExport(false,A,B,C);result=1;return 0;}
            if(op==4){if(C!=m.Access)throw new InvalidOperationException("isolate_access_owner");_settingKey=A;try{_center!.SetPreExport(true,A,B,C);}finally{_settingKey=null;}result=1;return 0;}
            throw new NotSupportedException("isolate_host_operation");
        }catch(Exception ex){_failure=ex;return 1;}
    }
    private static string Text(IntPtr p,nuint n){if(n>65536||(p==IntPtr.Zero&&n!=0))throw new InvalidDataException("isolate_callback_bytes");return p==IntPtr.Zero?string.Empty:Marshal.PtrToStringUTF8(p,checked((int)n))!;}
    private void Check(Module m,int status){if(status!=0)throw new InvalidOperationException("isolate_init_failed: "+Marshal.PtrToStringUTF8(Native.Error(m.Handle)),_failure);}
    public IsolatePreExportSnapshot Inspect()
    {
        lock(_gate){ObjectDisposedException.ThrowIf(_disposed,this);if(!_completed)throw new InvalidOperationException("isolate_preexport_incomplete");GuardReceipts();if(_oldSysCompleted)ValidateExternalRoutes();
            foreach(Module m in _modules){Check(m,Native.Inspect(m.Handle,out int n,out _));if(n!=m.WatchCount)throw new InvalidOperationException("isolate_watch_changed");}
            var stored=_center!.InspectPreExport();return new(_receipts.ToArray(),_watches.ToArray(),_center.InspectInitCounts(),_statistics.Snapshot(),stored.AccessCode,stored.Expression,true,_fullExportCompleted,_oldSysCompleted);}
    }
    public void Dispose(){lock(_gate){if(_disposed)return;if((_current!=null&&_completed)||_newdayFiring||_newdayLifecycle||_npcTalkBorrow is {Active:true})throw new InvalidOperationException("isolate_active_dispose");_disposed=true;foreach(Module m in _modules){m.Handle?.Dispose();GC.KeepAlive(m.Callback);}_center?.Dispose();_statistics.Dispose();_phase3Host?.Dispose();_externalTargets?.Dispose();_receipts.Clear();_watches.Clear();}}
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]private delegate int Callback(IntPtr context,int op,IntPtr a,nuint an,IntPtr b,nuint bn,IntPtr c,nuint cn,IntPtr d,nuint dn,out long value);
    private sealed class Vm:SafeHandleZeroOrMinusOneIsInvalid
    {
        internal Vm(IntPtr pointer):base(true){SetHandle(pointer);}
        protected override bool ReleaseHandle(){Native.Close(handle);return true;}
    }

    private static class Native
    {
        private const string Lib="business_lua";
        [DllImport(Lib,EntryPoint="isolate_init_api_version",CallingConvention=CallingConvention.Cdecl)]internal static extern int Version();
        [DllImport(Lib,EntryPoint="isolate_init_create",CallingConvention=CallingConvention.Cdecl)]internal static extern IntPtr Create(Callback cb,IntPtr context,nuint limit,int budget);
        [DllImport(Lib,EntryPoint="isolate_init_load",CallingConvention=CallingConvention.Cdecl)]internal static extern int Load(Vm vm,byte[] source,nuint length);
        [DllImport(Lib,EntryPoint="isolate_init_initialize",CallingConvention=CallingConvention.Cdecl)]internal static extern int Initialize(Vm vm,int id,[MarshalAs(UnmanagedType.LPUTF8Str)]string path);
        [DllImport(Lib,EntryPoint="isolate_init_inspect",CallingConvention=CallingConvention.Cdecl)]internal static extern int Inspect(Vm vm,out int watches,out int executes);
        [DllImport(Lib,EntryPoint="isolate_init_export_gdebug",CallingConvention=CallingConvention.Cdecl)]internal static extern int Export(Vm vm);
        [DllImport(Lib,EntryPoint="isolate_init_error",CallingConvention=CallingConvention.Cdecl)]internal static extern IntPtr Error(Vm vm);
        [DllImport(Lib,EntryPoint="isolate_init_close",CallingConvention=CallingConvention.Cdecl)]internal static extern void Close(IntPtr vm);
    }
}
