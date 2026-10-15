using System.Runtime.InteropServices;
using System.Text;
namespace Jianxia2.BusinessScripts;

// NEW isolated non-game scope. Does not open PlayerEventDefinitions/Host Fire.
internal sealed class New_IsolatedEventDispatch : IDisposable
{
    private readonly object gate=new();
    private IntPtr owner;
    internal New_IsolatedEventDispatch(Func<long> readInitializationTime)
    {
        ArgumentNullException.ThrowIfNull(readInitializationTime);
        long time=readInitializationTime();
        if(time is < -9007199254740991L or > 9007199254740991L) throw new ArgumentOutOfRangeException(nameof(readInitializationTime));
        owner=Native.Create(time);if(owner==IntPtr.Zero)throw new InvalidOperationException("event_dispatch_create");
    }
    internal void LoadCenter(byte[] source)=>Center(source);
    internal void ExecuteCenter(string action)=>Center(Encoding.UTF8.GetBytes(action));
    private void Center(byte[] source){lock(gate){Guard();Check(Native.Center(owner,source,(nuint)source.Length));}}
    internal void LoadTarget(string path,byte[] source)=>Target(path,source,1);
    internal void ExecuteTarget(string path,string action)=>Target(path,Encoding.UTF8.GetBytes(action),0);
    private void Target(string path,byte[] source,int create){lock(gate){Guard();Path(path);Check(Native.Target(owner,path,source,(nuint)source.Length,create));}}
    internal int CaptureTargetFunction(string path,string name){lock(gate){Guard();Path(path);Name(name);Check(Native.Reference(owner,path,name,0,out int id));return id;}}
    internal void ValidateTargetFunction(string path,string name,int id){lock(gate){Guard();Path(path);Name(name);if(id<=0)throw new ArgumentOutOfRangeException(nameof(id));Check(Native.Reference(owner,path,name,id,out _));}}
    internal void RetireTarget(string path){lock(gate){Guard();Path(path);Check(Native.Retire(owner,path));}}
    internal int TargetErrorCount{get{lock(gate){Guard();return Native.Errors(owner);}}}
    internal string LastTargetError{get{lock(gate){Guard();return Marshal.PtrToStringUTF8(Native.TargetError(owner))??"";}}}
    private static void Path(string s){if(string.IsNullOrEmpty(s)||s.Contains('\0')||Encoding.UTF8.GetByteCount(s)>511)throw new ArgumentException("target_path_domain");}
    private static void Name(string s){if(string.IsNullOrEmpty(s)||s.Contains('\0')||Encoding.UTF8.GetByteCount(s)>127)throw new ArgumentException("target_name_domain");}
    private void Guard(){ObjectDisposedException.ThrowIf(owner==IntPtr.Zero,this);}
    private void Check(int code){if(code!=0)throw new InvalidOperationException($"event_dispatch_{code}: {Marshal.PtrToStringUTF8(Native.Error(owner))}");}
    public void Dispose(){lock(gate){if(owner!=IntPtr.Zero){Native.Close(owner);owner=IntPtr.Zero;}}}
    private static class Native
    {
        private const string Lib="event_dispatch_lua";
        [DllImport(Lib,EntryPoint="event_dispatch_create",CallingConvention=CallingConvention.Cdecl)]internal static extern IntPtr Create(long time);
        [DllImport(Lib,EntryPoint="event_dispatch_center",CallingConvention=CallingConvention.Cdecl)]internal static extern int Center(IntPtr owner,byte[] source,nuint length);
        [DllImport(Lib,EntryPoint="event_dispatch_target",CallingConvention=CallingConvention.Cdecl)]internal static extern int Target(IntPtr owner,[MarshalAs(UnmanagedType.LPUTF8Str)]string path,byte[] source,nuint length,int create);
        [DllImport(Lib,EntryPoint="event_dispatch_reference",CallingConvention=CallingConvention.Cdecl)]internal static extern int Reference(IntPtr owner,[MarshalAs(UnmanagedType.LPUTF8Str)]string path,[MarshalAs(UnmanagedType.LPUTF8Str)]string name,int check,out int id);
        [DllImport(Lib,EntryPoint="event_dispatch_retire",CallingConvention=CallingConvention.Cdecl)]internal static extern int Retire(IntPtr owner,[MarshalAs(UnmanagedType.LPUTF8Str)]string path);
        [DllImport(Lib,EntryPoint="event_dispatch_error",CallingConvention=CallingConvention.Cdecl)]internal static extern IntPtr Error(IntPtr owner);
        [DllImport(Lib,EntryPoint="event_dispatch_target_error",CallingConvention=CallingConvention.Cdecl)]internal static extern IntPtr TargetError(IntPtr owner);
        [DllImport(Lib,EntryPoint="event_dispatch_errors",CallingConvention=CallingConvention.Cdecl)]internal static extern int Errors(IntPtr owner);
        [DllImport(Lib,EntryPoint="event_dispatch_close",CallingConvention=CallingConvention.Cdecl)]internal static extern void Close(IntPtr owner);
    }
}
