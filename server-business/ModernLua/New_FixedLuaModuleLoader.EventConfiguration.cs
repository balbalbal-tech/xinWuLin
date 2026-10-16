using System.Runtime.InteropServices;
using Recovered.GS.Configuration;
namespace Jianxia2.BusinessScripts;

public sealed partial class New_FixedLuaModuleLoader
{
    private New_FixedEventConfiguration? _eventConfiguration;
    private EventConfigurationCallback? _eventValueCallback;
    // Actual startup snapshot shared by participating VMs; install before roots.
    public void EnableEventConfiguration(New_FixedEventConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_handle==IntPtr.Zero,this);
            if(_active||_faulted||_eventConfiguration!=null||Native.Count(_handle)!=0)
                throw new InvalidOperationException("module_event_configuration_install_phase");
            try
            {
                if(EventConfigurationNative.Version()!=1)throw new InvalidOperationException("module_loader_native_event_configuration_version");
                _eventConfiguration=configuration;_eventValueCallback=ReadEventConfiguration;_active=true;
                if(EventConfigurationNative.Install(_handle,_eventValueCallback,IntPtr.Zero)!=0)
                {
                    _faulted=true;
                    throw new InvalidOperationException("module_event_configuration_install_failed: "+Marshal.PtrToStringUTF8(Native.Error(_handle)),_failure);
                }
            }
            catch(EntryPointNotFoundException ex)
            {
                _faulted=true;
                throw new InvalidOperationException("module_loader_native_event_configuration_required: rebuild fixed_module_lua with matching module_loader_event_configuration.inc",ex);
            }
            finally{_active=false;GC.KeepAlive(_eventValueCallback);}
        }
    }
    private int ReadEventConfiguration(IntPtr context,int operation,double argument,out int result)
    {
        result=0;
        try
        {
            if(context!=IntPtr.Zero||!Monitor.IsEntered(_gate)||!_active||_handle==IntPtr.Zero||_eventConfiguration==null)
                throw new InvalidOperationException("module_event_configuration_callback_lifetime");
            if(operation==0)result=_eventConfiguration.Count;
            else if(operation==1)
            {
                // Original CVTTSD2SI: out-of-range/NaN -> signed indefinite.
                double truncated=Math.Truncate(argument);
                int index=double.IsFinite(truncated)&&truncated>=int.MinValue&&truncated<=int.MaxValue
                    ?(int)truncated:int.MinValue;
                result=_eventConfiguration.GetOpen(index);
            }
            else throw new InvalidOperationException("module_event_configuration_operation");
            return 0;
        }
        catch(Exception ex){_failure=ex;return 1;}
    }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int EventConfigurationCallback(IntPtr context,int operation,double argument,out int result);
    private static class EventConfigurationNative
    {
        [DllImport("fixed_module_lua",EntryPoint="module_loader_event_configuration_version",CallingConvention=CallingConvention.Cdecl)]
        internal static extern int Version();
        [DllImport("fixed_module_lua",EntryPoint="module_loader_install_event_configuration",CallingConvention=CallingConvention.Cdecl)]
        internal static extern int Install(IntPtr owner,EventConfigurationCallback callback,IntPtr context);
    }
}
