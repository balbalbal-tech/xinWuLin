namespace Jianxia2.BusinessScripts;

public sealed record IsolateExternalVmReceipt(Guid Owner,Guid Vm,string Path,int Module,
    IReadOnlyList<string> Functions);

// NEW lifetime owner for the original oldSys targets. Preparation constructs a
// real root and retains its actual Lua functions. It never registers or invokes
// a watch. The caller supplies the fixed-source loader's verified source reader.
public sealed class New_IsolateExternalVmTargets : IDisposable
{
    private sealed record TargetContract(string Path,string[] Functions);
    private sealed class Target(New_FixedLuaModuleLoader loader,int module,string path)
    {
        internal readonly New_FixedLuaModuleLoader Loader=loader;
        internal readonly int Module=module;
        internal readonly string Path=path;
        internal readonly Guid Identity=Guid.NewGuid();
        internal readonly Dictionary<string,FixedLuaFunctionReference> Functions=new(StringComparer.Ordinal);
    }
    private static readonly TargetContract[] Contracts=
    [
        new(@"\script\global\autoexec.lua",["handle_event"]),
        new(@"\script\global\playerloginin.lua",["handle_event"]),
        new(@"\script\global\playerlogout.lua",["handle_event"]),
        new(@"\script\global\offlinelive.lua",["handle_event"]),
        new(@"\script\global\player_death_punish.lua",["handle_event"]),
        new(@"\script\missions\yp\vn\server_start.lua",["on_server_start"]),
        new(@"\script\missions\yp\vn\player_login.lua",["on_player_login","on_player_logout"]),
        new(@"\script\equip_shop\equip_shop.lua",["on_weekly_clear"])
    ];
    private readonly object _gate=new();
    private readonly Guid _identity=Guid.NewGuid();
    private readonly Func<New_FixedLuaModuleLoader> _createOwnedVm;
    private readonly Dictionary<string,Target> _targets=new(StringComparer.Ordinal);
    private Guid? _boundScope;
    private bool _active,_faulted,_disposed;

    public New_IsolateExternalVmTargets(Func<New_FixedLuaModuleLoader> createOwnedVm)
    {
        _createOwnedVm=createOwnedVm??throw new ArgumentNullException(nameof(createOwnedVm));
    }

    // Preparing a later target is allowed; original registration order is a
    // separate operation and cannot be advanced by this receipt.
    public IsolateExternalVmReceipt Prepare(string exactPath)
    {
        lock(_gate)
        {
            Guard();
            if(_boundScope.HasValue)throw new InvalidOperationException("external_vm_already_bound");
            TargetContract contract=Contracts.SingleOrDefault(x=>x.Path==exactPath)
                ??throw new NotSupportedException("external_vm_path");
            if(_targets.ContainsKey(exactPath))throw new InvalidOperationException("external_vm_already_prepared");
            _active=true;New_FixedLuaModuleLoader? loader=null;
            try
            {
                loader=_createOwnedVm()??throw new InvalidOperationException("external_vm_factory_null");
                if(_targets.Values.Any(x=>ReferenceEquals(x.Loader,loader)))
                {loader=null;throw new InvalidOperationException("external_vm_factory_reused_owner");}
                int module=loader.Load(exactPath);
                var target=new Target(loader,module,exactPath);
                foreach(string name in contract.Functions)
                {
                    FixedLuaFunctionReference function=loader.CaptureFunction(module,name);
                    loader.ValidateFunction(function);
                    target.Functions.Add(name,function);
                }
                _targets.Add(exactPath,target);loader=null;
                return Receipt(target);
            }
            catch{_faulted=true;CloseTargets();throw;}
            finally{loader?.Dispose();_active=false;}
        }
    }

    public IReadOnlyList<IsolateExternalVmReceipt> Inspect()
    {
        lock(_gate)
        {
            Guard();
            foreach(Target target in _targets.Values)Validate(target);
            return Array.AsReadOnly(Contracts.Where(x=>_targets.ContainsKey(x.Path))
                .Select(x=>Receipt(_targets[x.Path])).ToArray());
        }
    }

    // Only an actual scope in this assembly can take the completed target set.
    // No boolean or caller-created receipt can authorize external registration.
    internal void Bind(Guid scope)
    {
        lock(_gate)
        {
            Guard();
            if(scope==Guid.Empty||_boundScope.HasValue||_targets.Count!=Contracts.Length)
                throw new InvalidOperationException("external_vm_set_incomplete");
            foreach(TargetContract contract in Contracts)
            {
                Target target=_targets[contract.Path];Validate(target);
                if(target.Functions.Count!=contract.Functions.Length)
                    throw new InvalidOperationException("external_vm_function_set");
            }
            _boundScope=scope;
        }
    }

    internal FixedLuaFunctionReference Require(Guid scope,string path,string function)
    {
        lock(_gate)
        {
            Guard();
            if(_boundScope!=scope||!_targets.TryGetValue(path,out Target? target)||
                !target.Functions.TryGetValue(function,out FixedLuaFunctionReference? reference))
                throw new InvalidOperationException("external_vm_route_identity");
            target.Loader.ValidateFunction(reference);return reference;
        }
    }

    private IsolateExternalVmReceipt Receipt(Target target)=>new(_identity,target.Identity,target.Path,
        target.Module,Array.AsReadOnly(target.Functions.Keys.ToArray()));
    private static void Validate(Target target)
    {
        foreach(FixedLuaFunctionReference function in target.Functions.Values)
        {
            if(function.ModulePath!=target.Path||function.Module!=target.Module)
                throw new InvalidOperationException("external_vm_loaded_root_identity");
            target.Loader.ValidateFunction(function);
        }
    }
    private void Guard()
    {
        ObjectDisposedException.ThrowIf(_disposed,this);
        if(_active||_faulted)throw new InvalidOperationException("external_vm_phase_closed");
    }
    public void Dispose()
    {
        lock(_gate)
        {
            if(_disposed)return;
            if(_active)throw new InvalidOperationException("external_vm_active_dispose");
            _disposed=true;CloseTargets();
        }
    }
    private void CloseTargets()
    {
        _boundScope=null;
        foreach(Target target in _targets.Values)target.Loader.Dispose();
        _targets.Clear();
    }
}
