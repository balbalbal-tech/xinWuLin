using System.Runtime.InteropServices;
namespace Jianxia2.BusinessScripts;

public sealed partial class New_FixedLuaModuleLoader
{
    internal void ExecuteNormalSubsystemInitialization(FixedLuaFunctionReference function,Func<int,int,int> set,Action<byte[]> print)
    {
        ArgumentNullException.ThrowIfNull(set);ArgumentNullException.ThrowIfNull(print);
        lock(_gate)
        {
            RequireFunctionOwner();
            if(function.ModulePath!=RecoveredNormalSubsystemSwitch.SourcePath||function.Function!="SystemSwitchInitialize")
                throw new InvalidOperationException("normal_subsystem_initializer_identity");
            ValidateFunction(function);_active=true;_failure=null;
            NormalSwitchSetter setter=(IntPtr context,int index,int status,out int result)=>
            {
                result=0;
                try{if(context!=IntPtr.Zero||!_active||!Monitor.IsEntered(_gate))throw new InvalidOperationException("normal_subsystem_setter_owner");result=set(index,status);return 0;}
                catch(Exception error){_failure??=error;return 1;}
            };
            NormalSwitchPrint printer=(IntPtr context,IntPtr text,nuint length)=>
            {
                try
                {
                    if(context!=IntPtr.Zero||!_active||!Monitor.IsEntered(_gate)||text==IntPtr.Zero||length>4096)
                        throw new InvalidOperationException("normal_subsystem_print_owner");
                    byte[] bytes=new byte[(int)length];Marshal.Copy(text,bytes,0,bytes.Length);print(bytes);return 0;
                }
                catch(Exception error){_failure??=error;return 1;}
            };
            try
            {
                int status=NormalSwitchNative.Initialize(_handle,function.Module,function.Reference,setter,printer,IntPtr.Zero);
                if(status!=0||_failure is not null)throw new InvalidOperationException("normal_subsystem_initializer_failed: "+Marshal.PtrToStringUTF8(Native.Error(_handle)),_failure);
            }
            catch{_faulted=true;throw;}
            finally{_active=false;GC.KeepAlive(setter);GC.KeepAlive(printer);}
        }
    }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]private delegate int NormalSwitchSetter(IntPtr context,int index,int status,out int result);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]private delegate int NormalSwitchPrint(IntPtr context,IntPtr text,nuint length);
    private static class NormalSwitchNative
    {
        [DllImport("fixed_module_lua",EntryPoint="module_loader_normal_subsystem_initialize",CallingConvention=CallingConvention.Cdecl)]
        internal static extern int Initialize(IntPtr vm,int module,int reference,NormalSwitchSetter set,NormalSwitchPrint print,IntPtr context);
    }
}
