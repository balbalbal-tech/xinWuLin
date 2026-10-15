using System.Runtime.InteropServices;
namespace Jianxia2.BusinessScripts;

// A reference to one actual Lua function in one living loaded module. It carries
// no public execution operation and cannot be fabricated by a caller.
public sealed class FixedLuaFunctionReference
{
    internal FixedLuaFunctionReference(Guid owner,int module,string path,string function,int reference)
    {Owner=owner;Module=module;ModulePath=path;Function=function;Reference=reference;}
    internal Guid Owner {get;}
    internal int Module {get;}
    internal int Reference {get;}
    public string ModulePath {get;}
    public string Function {get;}
}

public sealed partial class New_FixedLuaModuleLoader
{
    private readonly Guid _functionOwner=Guid.NewGuid();
    private readonly Dictionary<int,string> _loadedRoots=[];
    private readonly List<FixedLuaFunctionReference> _functionReferences=[];
    public FixedLuaFunctionReference CaptureFunction(int moduleId,string function)
    {
        lock(_gate)
        {
            RequireFunctionOwner();
            if(!_loadedRoots.TryGetValue(moduleId,out string? path)||string.IsNullOrEmpty(function)||function.Length>127||function.Any(c=>c>127||c==0))
                throw new InvalidOperationException("module_function_identity");
            _active=true;
            try
            {
                int status=FunctionNative.Capture(_handle,moduleId,function,out int reference);
                if(status!=0)throw new InvalidOperationException(Marshal.PtrToStringUTF8(Native.Error(_handle)),_failure);
                var result=new FixedLuaFunctionReference(_functionOwner,moduleId,path,function,reference);
                _functionReferences.Add(result);return result;
            }
            finally{_active=false;}
        }
    }
    public void ValidateFunction(FixedLuaFunctionReference reference)
    {
        ArgumentNullException.ThrowIfNull(reference);
        lock(_gate)
        {
            RequireFunctionOwner();
            if(reference.Owner!=_functionOwner||!_functionReferences.Any(x=>ReferenceEquals(x,reference))||!_loadedRoots.TryGetValue(reference.Module,out string? path)||path!=reference.ModulePath)
                throw new InvalidOperationException("module_function_owner");
            _active=true;
            try
            {
                if(FunctionNative.Validate(_handle,reference.Module,reference.Function,reference.Reference)!=0)
                    throw new InvalidOperationException(Marshal.PtrToStringUTF8(Native.Error(_handle)),_failure);
            }
            finally{_active=false;}
        }
    }
    private void RequireFunctionOwner()
    {
        ObjectDisposedException.ThrowIf(_handle==IntPtr.Zero,this);
        if(_active||_faulted)throw new InvalidOperationException("module_function_phase_closed");
    }
    private static class FunctionNative
    {
        [DllImport("fixed_module_lua",EntryPoint="module_loader_capture_function",CallingConvention=CallingConvention.Cdecl)]internal static extern int Capture(IntPtr vm,int module,[MarshalAs(UnmanagedType.LPUTF8Str)]string name,out int reference);
        [DllImport("fixed_module_lua",EntryPoint="module_loader_validate_function",CallingConvention=CallingConvention.Cdecl)]internal static extern int Validate(IntPtr vm,int module,[MarshalAs(UnmanagedType.LPUTF8Str)]string name,int reference);
    }
}
