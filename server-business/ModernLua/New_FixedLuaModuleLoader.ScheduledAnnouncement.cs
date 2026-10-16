using System.Runtime.InteropServices;
namespace Jianxia2.BusinessScripts;

// A distinct original-byte identity; never put GBK paths in UTF8 string references.
internal sealed record ScheduledByteFunction(Guid Owner,int Module,uint ScriptId,byte[] Path,int Reference);
public sealed partial class New_FixedLuaModuleLoader
{
    private readonly Dictionary<uint,ScheduledByteFunction> _scheduledRoots=[];
    internal ScheduledByteFunction PrepareScheduledAnnouncement(byte[] exactPath,uint scriptId)
    {
        lock(_gate)
        {
            RequireFunctionOwner();
            if(exactPath.Length is 0 or >511||exactPath.Contains((byte)0))throw new InvalidDataException("scheduled_byte_path_domain");
            if(_scheduledRoots.TryGetValue(scriptId,out var existing))
            {
                if(!existing.Path.AsSpan().SequenceEqual(exactPath))throw new InvalidDataException("scheduled_byte_hash_collision");
                return existing;
            }
            _active=true;_failure=null;
            try
            {
                byte[] terminated=new byte[exactPath.Length+1];exactPath.CopyTo(terminated,0);
                if(ScheduledNative.Load(_handle,terminated,out int module)!=0)throw new InvalidOperationException(Marshal.PtrToStringUTF8(Native.Error(_handle)),_failure);
                if(FunctionNative.Capture(_handle,module,"main",out int reference)!=0)throw new InvalidOperationException(Marshal.PtrToStringUTF8(Native.Error(_handle)),_failure);
                var result=new ScheduledByteFunction(_functionOwner,module,scriptId,(byte[])exactPath.Clone(),reference);
                _scheduledRoots.Add(scriptId,result);return result;
            }
            catch{_faulted=true;throw;}
            finally{_active=false;}
        }
    }
    internal bool ExecuteScheduledAnnouncement(ScheduledByteFunction function,Action<byte[]> broadcast,Action<string> logLuaFailure)
    {
        ArgumentNullException.ThrowIfNull(broadcast);ArgumentNullException.ThrowIfNull(logLuaFailure);
        lock(_gate)
        {
            RequireFunctionOwner();
            if(function.Owner!=_functionOwner||!_scheduledRoots.TryGetValue(function.ScriptId,out var owned)||!ReferenceEquals(owned,function))throw new InvalidOperationException("scheduled_byte_function_owner");
            _active=true;_failure=null;
            AnnouncementCallback callback=(context,text,length)=>
            {
                try
                {
                    if(context!=IntPtr.Zero||!_active||text==IntPtr.Zero||length is 0 or >=512)throw new InvalidDataException("scheduled_broadcast_owner");
                    byte[] raw=new byte[(int)length];Marshal.Copy(text,raw,0,raw.Length);broadcast(raw);return 0;
                }
                catch(Exception ex){_failure=ex;return 1;}
            };
            try
            {
                if(FunctionNative.Validate(_handle,function.Module,"main",function.Reference)!=0)throw new InvalidOperationException("scheduled_function_identity_changed");
                int status=ScheduledNative.Execute(_handle,function.Module,function.ScriptId,function.Reference,callback,IntPtr.Zero,out int result);
                if(status!=0||_failure!=null)throw new InvalidOperationException("scheduled_execution_provider_failed",_failure);
                if(result==0)logLuaFailure(Marshal.PtrToStringUTF8(Native.Error(_handle))??"scheduled Lua failure");
                return result!=0;
            }
            catch(EntryPointNotFoundException ex){_faulted=true;throw new InvalidOperationException("scheduled_announcement_native_rebuild_required",ex);}
            catch{_faulted=true;throw;}
            finally{_active=false;GC.KeepAlive(callback);}
        }
    }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]private delegate int AnnouncementCallback(IntPtr context,IntPtr text,nuint length);
    private static class ScheduledNative
    {
        [DllImport("fixed_module_lua",EntryPoint="module_loader_load",CallingConvention=CallingConvention.Cdecl)]internal static extern int Load(IntPtr vm,byte[] path,out int module);
        [DllImport("fixed_module_lua",EntryPoint="module_loader_scheduled_main",CallingConvention=CallingConvention.Cdecl)]internal static extern int Execute(IntPtr vm,int module,uint hash,int reference,AnnouncementCallback send,IntPtr context,out int result);
    }
}
