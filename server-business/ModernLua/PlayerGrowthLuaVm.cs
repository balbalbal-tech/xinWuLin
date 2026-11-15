using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace Jianxia2.BusinessScripts;

// NEW isolated fixed-entry bridge; shares only the bounded scalar wire format.
// The host owns real state, prefix persistence and NEW/native-unknown semantics.
internal sealed class PlayerGrowthLuaVm : IDisposable
{
    private const int Capacity = 32768;
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int Callback(IntPtr context, IntPtr name, long player, IntPtr input, nuint length, IntPtr output, nuint capacity, out nuint outputLength);
    private readonly Callback _callback;
    private readonly Handle _handle;
    private readonly object _gate = new();
    private bool _active, _disposed;
    internal string? LastHostError { get; private set; }

    internal PlayerGrowthLuaVm(Func<WantedHostCall, WantedValue[]> host, nuint memoryLimit = 2 * 1024 * 1024, int instructionBudget = 100000)
    {
        ArgumentNullException.ThrowIfNull(host);
        RequireApi();
        _callback = (IntPtr _, IntPtr name, long player, IntPtr input, nuint length, IntPtr output, nuint capacity, out nuint outputLength) =>
        {
            outputLength = 0;
            try
            {
                if (length > Capacity || capacity != Capacity || input == IntPtr.Zero || output == IntPtr.Zero || name == IntPtr.Zero) throw new InvalidDataException("growth_abi_limit");
                byte[] data = new byte[(int)length]; Marshal.Copy(input, data, 0, data.Length);
                string operation = Marshal.PtrToStringUTF8(name) ?? throw new InvalidDataException("growth_api_name");
                if (operation.Length is < 1 or > 64 || operation.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '_')) throw new InvalidDataException("growth_api_name");
                WantedHostCall call = new(operation, player, WantedLuaVm.Decode(data));
                PlayerGrowthHostContract.ValidateCall(call);
                byte[] encoded = WantedLuaVm.Encode(host(call));
                Marshal.Copy(encoded, 0, output, encoded.Length); outputLength = (nuint)encoded.Length; return 0;
            }
            catch (Exception ex)
            {
                // No exception, Lua call or longjmp crosses reverse P/Invoke.
                LastHostError = "growth_host_callback_exception";
                try { LastHostError = ex.GetType().Name + ": " + ex.Message; } catch (Exception) { }
                return 1;
            }
        };
        _handle = new(Native.Create(_callback, IntPtr.Zero, memoryLimit, instructionBudget));
        if (_handle.IsInvalid) { _handle.Dispose(); throw new InvalidOperationException("growth_lua_create_failed"); }
        if (LuaVm.Version != "Lua 5.5.1") { _handle.Dispose(); throw new InvalidOperationException("growth_lua_version"); }
    }
    internal static void RequireApi()
    {
        int version;
        try { version = Native.ApiVersion(); }
        catch (Exception ex) when (ex is EntryPointNotFoundException or DllNotFoundException or BadImageFormatException)
        { throw new InvalidOperationException("growth_lua_api_unavailable", ex); }
        if (version != 1) throw new InvalidOperationException("growth_lua_api_version_unsupported");
    }
    internal LuaResult Load(byte[] source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return Protected(() => Native.Load(_handle, source, (nuint)source.Length));
    }
    internal LuaResult InvokeLevelUp(long player, int newLevel)
    {
        if (player <= 0) throw new ArgumentOutOfRangeException(nameof(player));
        if (newLevel is < 2 or > 99) throw new ArgumentOutOfRangeException(nameof(newLevel));
        return Protected(() => Native.RunLevelUp(_handle, player, newLevel));
    }
    internal static void RequireOrdinaryApi()
    {
        try { if (Native.OrdinaryApiVersion() != 1 || Native.OrdinaryExtendedApiVersion() != 2) throw new InvalidOperationException("ordinary_growth_lua_api_version"); }
        catch (Exception ex) when (ex is EntryPointNotFoundException or DllNotFoundException or BadImageFormatException)
        { throw new InvalidOperationException("ordinary_growth_lua_api_unavailable", ex); }
    }
    internal LuaResult InvokeOrdinaryLevelUp(long player, int targetLevel)
    {
        if (player <= 0 || targetLevel is < 2 or > 48) throw new ArgumentOutOfRangeException(nameof(targetLevel));
        return Protected(() => targetLevel <= 12 ? Native.RunOrdinaryLevelUp(_handle, player, targetLevel) : Native.RunOrdinaryExtendedLevelUp(_handle, player, targetLevel));
    }
    internal LuaResult InvokeTimer(long player)
    {
        if (player <= 0) throw new ArgumentOutOfRangeException(nameof(player));
        return Protected(() => Native.RunTimer(_handle, player));
    }
    internal nuint Memory { get { lock (_gate) { Guard(); return Native.Memory(_handle); } } }
    private LuaResult Protected(Func<int> operation)
    {
        lock (_gate)
        {
            Guard(); if (_active) throw new InvalidOperationException("growth_lua_reentry"); _active = true; LastHostError = null;
            try { int status = operation(); return new(status, status == 0 ? "" : Marshal.PtrToStringUTF8(Native.Error(_handle)) ?? "growth_lua_error"); }
            finally { _active = false; }
        }
    }
    private void Guard() { if (_disposed) throw new ObjectDisposedException(nameof(PlayerGrowthLuaVm)); }
    public void Dispose()
    {
        lock (_gate) { if (_disposed) return; if (_active) throw new InvalidOperationException("growth_lua_dispose_active"); _disposed = true; _handle.Dispose(); GC.KeepAlive(_callback); }
    }
    private sealed class Handle : SafeHandleZeroOrMinusOneIsInvalid
    {
        internal Handle(IntPtr pointer) : base(true) => SetHandle(pointer);
        protected override bool ReleaseHandle() { Native.Close(handle); return true; }
    }
    private static class Native
    {
        private const string Library = "business_lua";
        [DllImport(Library, EntryPoint = "growth_lua_ordinary_api_version", CallingConvention = CallingConvention.Cdecl)] internal static extern int OrdinaryApiVersion();
        [DllImport(Library, EntryPoint = "growth_lua_ordinary_extended_api_version", CallingConvention = CallingConvention.Cdecl)] internal static extern int OrdinaryExtendedApiVersion();
        [DllImport(Library, EntryPoint = "growth_lua_run_ordinary_extended_level_up", CallingConvention = CallingConvention.Cdecl)] internal static extern int RunOrdinaryExtendedLevelUp(Handle handle, long player, int targetLevel);
        [DllImport(Library, EntryPoint = "growth_lua_run_ordinary_level_up", CallingConvention = CallingConvention.Cdecl)] internal static extern int RunOrdinaryLevelUp(Handle handle, long player, int targetLevel);
        [DllImport(Library, EntryPoint = "growth_lua_create", CallingConvention = CallingConvention.Cdecl)] internal static extern IntPtr Create(Callback callback, IntPtr context, nuint limit, int budget);
        [DllImport(Library, EntryPoint = "growth_lua_api_version", CallingConvention = CallingConvention.Cdecl)] internal static extern int ApiVersion();
        [DllImport(Library, EntryPoint = "growth_lua_load", CallingConvention = CallingConvention.Cdecl)] internal static extern int Load(Handle handle, byte[] source, nuint length);
        [DllImport(Library, EntryPoint = "growth_lua_run_level_up", CallingConvention = CallingConvention.Cdecl)] internal static extern int RunLevelUp(Handle handle, long player, int newLevel);
        [DllImport(Library, EntryPoint = "growth_lua_run_timer", CallingConvention = CallingConvention.Cdecl)] internal static extern int RunTimer(Handle handle, long player);
        [DllImport(Library, EntryPoint = "growth_lua_error", CallingConvention = CallingConvention.Cdecl)] internal static extern IntPtr Error(Handle handle);
        [DllImport(Library, EntryPoint = "growth_lua_memory", CallingConvention = CallingConvention.Cdecl)] internal static extern nuint Memory(Handle handle);
        [DllImport(Library, EntryPoint = "growth_lua_close", CallingConvention = CallingConvention.Cdecl)] internal static extern void Close(IntPtr handle);
    }
}
