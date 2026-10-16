using System.Runtime.InteropServices;
namespace Jianxia2.BusinessScripts;

public sealed record IsolatePhaseReceipt(Guid Owner,Guid Vm,string ModulePath,int Step,string? ImportedKey);
public sealed record IsolateImportSnapshot(IReadOnlyList<IsolatePhaseReceipt> Exports,IReadOnlyList<IsolatePhaseReceipt> Imports,
    IReadOnlyList<string> ExportedKeys,bool FullStep1Completed,bool ImportsCompleted,bool Faulted,bool ModulesCompleted);

public sealed partial class IsolatePreExportScope
{
    private readonly bool _fullBatch;
    private readonly HashSet<string> _filteredKeys=new(StringComparer.Ordinal);
    private readonly List<IsolatePhaseReceipt> _exportSteps=[],_importSteps=[];
    private readonly Dictionary<Module,GetGdataCallback> _importCallbacks=[];
    private readonly Dictionary<Module,int> _importRoutes=[];
    private string? _settingKey;
    private bool _fullExportCompleted,_importing,_importsCompleted,_phaseFaulted;
    private bool AllowedExportKey(string key)=>key=="gDebug"||(_fullBatch&&(key=="gVal2String"||key=="gInherit"));
    private void RunFullExportSteps()
    {
        _exporting=true;
        try
        {
            foreach(Module m in _modules)
            {
                _current=m;Check(m,StepNative.Step(m.Handle,1));Check(m,StepNative.Inspect(m.Handle,out int step,out int imports));
                if(step!=1||imports!=0)throw new InvalidOperationException("isolate_export_phase_disagreement");
                _exportSteps.Add(new(_identity,m.Identity,m.Path,1,null));
            }
            if(!_filteredKeys.SetEquals(["gDebug","gVal2String","gInherit"]))throw new InvalidOperationException("isolate_export_key_set");
            foreach(string key in _filteredKeys)
            {
                var stored=_center!.InspectStoredGdata(key);
                if(stored.AccessCode!=_modules[0].Access||stored.Expression.Length==0||stored.Expression.AsSpan().SequenceEqual("nil"u8))throw new InvalidOperationException("isolate_export_storage");
            }
            Check(_modules[0],StepNative.Inherit(_modules[0].Handle));_fullExportCompleted=true;
        }
        finally{_exporting=false;_current=null;}
    }
    // Continues these same center/module VMs. Never upgrades/replays an already
    // bound gDebug-only batch, and never advances to step3 implicitly.
    public void ImportVerifiedGDebug()
    {
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed,this);GuardReceipts();
            if(!_completed||!_fullExportCompleted||_exportSteps.Count!=4||_importsCompleted||_importing||_phaseFaulted)
                throw new InvalidOperationException("isolate_full_step1_required_or_phase_closed");
            _importing=true;
            try
            {
                foreach(Module m in _modules)
                {
                    GetGdataCallback callback=(IntPtr context,IntPtr name,nuint nl,IntPtr target,nuint tl,IntPtr output,nuint capacity,out nuint length)=>OnImport(m,context,name,nl,target,tl,output,capacity,out length);
                    _importCallbacks.Add(m,callback);_importRoutes.Add(m,0);_current=m;
                    Check(m,StepNative.Callback(m.Handle,callback,IntPtr.Zero));Check(m,StepNative.Step(m.Handle,2));
                    Check(m,StepNative.Inspect(m.Handle,out int step,out int imports));
                    if(step!=2||imports!=1||_importRoutes[m]!=1)throw new InvalidOperationException("isolate_import_phase_disagreement");
                    _importSteps.Add(new(_identity,m.Identity,m.Path,2,"gDebug"));
                }
                _importsCompleted=true;
            }
            catch{_phaseFaulted=true;throw;}
            finally{_importing=false;_current=null;GC.KeepAlive(_importCallbacks);}
        }
    }
    private int OnImport(Module module,IntPtr context,IntPtr name,nuint nl,IntPtr target,nuint tl,IntPtr output,nuint capacity,out nuint length)
    {
        length=0;
        try
        {
            GuardReceipts();if(context!=IntPtr.Zero||_disposed||!_importing||_phaseFaulted||_current!=module||module.Handle.IsClosed||_importRoutes[module]!=0||output==IntPtr.Zero)
                throw new InvalidOperationException("isolate_import_vm_lifetime");
            string key=Text(name,nl),path=Text(target,tl);
            if(key!="gDebug"||path!=module.Path||_exportSteps.Count!=4)throw new InvalidOperationException("isolate_import_source_identity");
            // The center's original get_gdata formats the actual current stored
            // expression. No assumption about Lua pairs serialization order.
            byte[] code=_center!.GetStoredGdata(key,path);if((nuint)code.Length>capacity)throw new InvalidDataException("isolate_import_code_budget");
            Marshal.Copy(code,0,output,code.Length);length=(nuint)code.Length;_importRoutes[module]++;return 0;
        }
        catch(Exception ex){_failure=ex;return 1;}
    }
    public IsolateImportSnapshot InspectImports()
    {
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed,this);GuardReceipts();
            if(_importing||_exporting||_completing)throw new InvalidOperationException("isolate_phase_active");
            if(_oldSysCompleted)ValidateExternalRoutes();
            foreach(var receipt in _importSteps)
            {
                Module m=_modules.Single(x=>x.Identity==receipt.Vm);
                if(receipt.Owner!=_identity||receipt.ModulePath!=m.Path||receipt.Step!=2||receipt.ImportedKey!="gDebug")throw new InvalidOperationException("isolate_import_receipt_identity");
                Check(m,StepNative.Inspect(m.Handle,out int step,out int imports));if(step<2||step>3||imports!=1)throw new InvalidOperationException("isolate_import_receipt_state");
            }
            return new(_exportSteps.ToArray(),_importSteps.ToArray(),_filteredKeys.Order(StringComparer.Ordinal).ToArray(),_fullExportCompleted,_importsCompleted,_phaseFaulted,_oldSysCompleted);
        }
    }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]private delegate int GetGdataCallback(IntPtr context,IntPtr name,nuint nameLength,IntPtr target,nuint targetLength,IntPtr code,nuint capacity,out nuint length);
    private static class StepNative
    {
        [DllImport("business_lua",EntryPoint="isolate_init_import_callback",CallingConvention=CallingConvention.Cdecl)]internal static extern int Callback(Vm vm,GetGdataCallback callback,IntPtr context);
        [DllImport("business_lua",EntryPoint="isolate_init_step",CallingConvention=CallingConvention.Cdecl)]internal static extern int Step(Vm vm,int step);
        [DllImport("business_lua",EntryPoint="isolate_init_step_inspect",CallingConvention=CallingConvention.Cdecl)]internal static extern int Inspect(Vm vm,out int step,out int imports);
        [DllImport("business_lua",EntryPoint="isolate_init_inspect_inherit",CallingConvention=CallingConvention.Cdecl)]internal static extern int Inherit(Vm vm);
    }
}
