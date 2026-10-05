using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace Jianxia2.BusinessScripts;

internal readonly record struct HostCall(int Operation, long Player, long A, long B, long C, long D, byte[] Message);
internal readonly record struct HostReply(long One = 0, long Two = 0);
internal readonly record struct LuaResult(int Status, string Error) { public bool Success => Status == 0; }

// Deliberately internal: the public gameplay entry loads only its pinned module.
internal sealed class LuaVm : IDisposable
{
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate int Callback(IntPtr context, int operation, long player, long a, long b, long c, long d,
        IntPtr message, nuint length, out long one, out long two);
    private readonly Callback _callback;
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
    internal LuaResult Load(byte[] text) => Protected(() => Native.Load(_handle, text, (nuint)text.Length));
    internal LuaResult Run(long player) => Protected(() => Native.Run(_handle, player));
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
            finally { _active = false; GC.KeepAlive(_callback); }
        }
    }
    private void Guard() { ObjectDisposedException.ThrowIf(_disposed, this); }
    public void Dispose()
    {
        lock (_gate)
        {
            if (_active) throw new InvalidOperationException("lua_close_during_call_rejected");
            if (_disposed) return;
            _handle.Dispose(); _disposed = true; GC.KeepAlive(_callback);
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
        [DllImport(Library, EntryPoint="business_lua_load", CallingConvention=CallingConvention.Cdecl)] internal static extern int Load(Handle handle, byte[] text, nuint length);
        [DllImport(Library, EntryPoint="business_lua_run", CallingConvention=CallingConvention.Cdecl)] internal static extern int Run(Handle handle, long player);
        [DllImport(Library, EntryPoint="business_lua_error", CallingConvention=CallingConvention.Cdecl)] internal static extern IntPtr Error(Handle handle);
        [DllImport(Library, EntryPoint="business_lua_memory", CallingConvention=CallingConvention.Cdecl)] internal static extern nuint Memory(Handle handle);
        [DllImport(Library, EntryPoint="business_lua_version", CallingConvention=CallingConvention.Cdecl)] internal static extern IntPtr Version();
        [DllImport(Library, EntryPoint="business_lua_close", CallingConvention=CallingConvention.Cdecl)] internal static extern void Close(IntPtr handle);
    }
}
