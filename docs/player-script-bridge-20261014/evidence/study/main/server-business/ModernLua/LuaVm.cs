using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace Jianxia2.BusinessScripts;

internal readonly record struct HostCall(int Operation, long Player, long A, long B, long C, long D, byte[] Message);
internal readonly record struct HostReply(long One = 0, long Two = 0);
internal readonly record struct LuaResult(int Status, string Error) { public bool Success => Status == 0; }
internal readonly record struct DialogHostCall(int Operation, long Player, long A, long B, long C, long D, long E, byte[] Payload);
internal sealed record DialogHostReply(int Kind, int Count, long One=0, long Two=0, long Three=0, byte[]? Data=null)
{
    internal static DialogHostReply Nil => new(0,0);
    internal static DialogHostReply Integer(long value) => new(1,1,value);
    internal static DialogHostReply Position(long map,long x,long y) => new(1,3,map,x,y);
    internal static DialogHostReply Bytes(byte[] bytes) => new(2,0,Data:bytes);
}

// Deliberately internal: the public gameplay entry loads only its pinned module.
internal sealed class LuaVm : IDisposable
{
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate int Callback(IntPtr context, int operation, long player, long a, long b, long c, long d,
        IntPtr message, nuint length, out long one, out long two);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int DialogCallback(IntPtr context,int operation,long player,long a,long b,long c,long d,long e,
        IntPtr payload,nuint length,out int kind,out int count,out long one,out long two,out long three,
        IntPtr output,nuint capacity,out nuint outputLength);
    private readonly Callback? _callback;
    private readonly DialogCallback? _dialogCallback;
    private readonly Handle _handle;
    private readonly object _gate = new();
    private bool _active, _disposed;
    public string? LastHostError { get; private set; }
    public static string Version => Marshal.PtrToStringUTF8(Native.Version()) ?? "unknown";

    internal LuaVm(Func<HostCall, HostReply> host, nuint memoryLimit = 2 * 1024 * 1024, int instructionBudget = 100000)
    {
        _callback = (IntPtr _, int op, long player, long a, long b, long c, long d, IntPtr msg, nuint len, out long one, out long two) =>
        {
            one = two = 0;
            try
            {
                if (len > 4096) throw new InvalidDataException("message_limit");
                byte[] bytes = new byte[(int)len];
                if (bytes.Length != 0) Marshal.Copy(msg, bytes, 0, bytes.Length);
                HostReply reply = host(new(op, player, a, b, c, d, bytes));
                one = reply.One; two = reply.Two; return 0;
            }
            catch (Exception ex)
            {
                // No exception, Lua API call, or longjmp crosses the managed ABI.
                LastHostError = "host_callback_exception";
                // Diagnostic properties can themselves throw (or formatting can
                // allocate). The constant fallback must survive that too.
                try { LastHostError = ex.GetType().Name + ": " + ex.Message; }
                catch (Exception) { /* Keep the allocation-free fallback. */ }
                return 1;
            }
        };
        _handle = new(Native.Create(_callback, IntPtr.Zero, memoryLimit, instructionBudget));
        if (_handle.IsInvalid) { _handle.Dispose(); throw new InvalidOperationException("lua_create_failed"); }
        if (Version != "Lua 5.5.1") { _handle.Dispose(); throw new InvalidOperationException("lua_version_mismatch"); }
    }
    internal static LuaVm CreateDialog(Func<DialogHostCall,DialogHostReply> host,nuint memoryLimit=2*1024*1024,int instructionBudget=100000)
        => new(host,true,memoryLimit,instructionBudget);
    private LuaVm(Func<DialogHostCall,DialogHostReply> host,bool dialogue,nuint memoryLimit,int instructionBudget)
    {
        if(!dialogue)throw new ArgumentException("dialog_profile_required");
        _dialogCallback=(IntPtr _,int op,long player,long a,long b,long c,long d,long e,IntPtr input,nuint length,
            out int kind,out int count,out long one,out long two,out long three,IntPtr output,nuint capacity,out nuint outputLength)=>
        {
            kind=count=0;one=two=three=0;outputLength=0;
            try
            {
                if(length>16384 || capacity>4096)throw new InvalidDataException("dialog_abi_limit");
                byte[] bytes=new byte[(int)length];if(bytes.Length>0)Marshal.Copy(input,bytes,0,bytes.Length);
                DialogHostReply reply=host(new(op,player,a,b,c,d,e,bytes));
                if(reply.Kind is <0 or >2 || (reply.Kind==1 && reply.Count is <1 or >3))throw new InvalidDataException("dialog_result_tag");
                if(reply.Kind==2)
                {
                    byte[] result=reply.Data??throw new InvalidDataException("missing_dialog_result");
                    if((nuint)result.Length>capacity)throw new InvalidDataException("dialog_result_limit");
                    if(result.Length>0)Marshal.Copy(result,0,output,result.Length);outputLength=(nuint)result.Length;
                }
                kind=reply.Kind;count=reply.Count;one=reply.One;two=reply.Two;three=reply.Three;return 0;
            }
            catch(Exception ex)
            {
                LastHostError="host_callback_exception";
                try { LastHostError=ex.GetType().Name+": "+ex.Message; }catch(Exception){}
                return 1;
            }
        };
        _handle=new(Native.CreateDialog(_dialogCallback,IntPtr.Zero,memoryLimit,instructionBudget));
        if(_handle.IsInvalid){_handle.Dispose();throw new InvalidOperationException("lua_create_failed");}
        if(Version!="Lua 5.5.1"){_handle.Dispose();throw new InvalidOperationException("lua_version_mismatch");}
    }
    internal LuaResult Load(byte[] text) => Protected(() => Native.Load(_handle, text, (nuint)text.Length));
    internal LuaResult Run(long player) => Protected(() => Native.Run(_handle, player));
    internal LuaResult RunDialog(long player,string entry) => Protected(()=>Native.RunDialog(_handle,player,entry));
    internal LuaResult RunTransfer(long player,long map,long x,long y)=>Protected(()=>Native.RunTransfer(_handle,player,map,x,y));
    internal nuint Memory { get { lock (_gate) { Guard(); return Native.Memory(_handle); } } }
    private LuaResult Protected(Func<int> call)
    {
        lock (_gate)
        {
            Guard(); if (_active) throw new InvalidOperationException("lua_reentry_rejected");
            _active = true; LastHostError = null;
            try
            {
                int status = call();
                string error = status == 0 ? "" : Marshal.PtrToStringUTF8(Native.Error(_handle)) ?? "native_error";
                return new(status, status < 0 && error.Length == 0 ? "invalid_runtime_operation" : error);
            }
            finally { _active = false; GC.KeepAlive(_callback); GC.KeepAlive(_dialogCallback); }
        }
    }
    private void Guard() { ObjectDisposedException.ThrowIf(_disposed, this); }
    public void Dispose()
    {
        lock (_gate)
        {
            if (_active) throw new InvalidOperationException("lua_close_during_call_rejected");
            if (_disposed) return;
            _handle.Dispose(); _disposed = true; GC.KeepAlive(_callback); GC.KeepAlive(_dialogCallback);
        }
    }
    private sealed class Handle : SafeHandleZeroOrMinusOneIsInvalid
    {
        internal Handle(IntPtr pointer) : base(true) => SetHandle(pointer);
        protected override bool ReleaseHandle() { Native.Close(handle); return true; }
    }
    private static class Native
    {
        private const string Library = "business_lua";
        [DllImport(Library, EntryPoint="business_lua_create", CallingConvention=CallingConvention.Cdecl)] internal static extern IntPtr Create(Callback callback, IntPtr context, nuint limit, int budget);
        [DllImport(Library, EntryPoint="business_lua_create_dialog", CallingConvention=CallingConvention.Cdecl)] internal static extern IntPtr CreateDialog(DialogCallback callback,IntPtr context,nuint limit,int budget);
        [DllImport(Library, EntryPoint="business_lua_load", CallingConvention=CallingConvention.Cdecl)] internal static extern int Load(Handle handle, byte[] text, nuint length);
        [DllImport(Library, EntryPoint="business_lua_run", CallingConvention=CallingConvention.Cdecl)] internal static extern int Run(Handle handle, long player);
        [DllImport(Library, EntryPoint="business_lua_run_dialog", CallingConvention=CallingConvention.Cdecl)] internal static extern int RunDialog(Handle handle,long player,[MarshalAs(UnmanagedType.LPUTF8Str)] string entry);
        [DllImport(Library, EntryPoint="business_lua_run_transfer", CallingConvention=CallingConvention.Cdecl)] internal static extern int RunTransfer(Handle handle,long player,long map,long x,long y);
        [DllImport(Library, EntryPoint="business_lua_error", CallingConvention=CallingConvention.Cdecl)] internal static extern IntPtr Error(Handle handle);
        [DllImport(Library, EntryPoint="business_lua_memory", CallingConvention=CallingConvention.Cdecl)] internal static extern nuint Memory(Handle handle);
        [DllImport(Library, EntryPoint="business_lua_version", CallingConvention=CallingConvention.Cdecl)] internal static extern IntPtr Version();
        [DllImport(Library, EntryPoint="business_lua_close", CallingConvention=CallingConvention.Cdecl)] internal static extern void Close(IntPtr handle);
    }
}
