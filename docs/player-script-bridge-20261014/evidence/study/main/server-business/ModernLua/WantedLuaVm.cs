using System.Buffers.Binary;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32.SafeHandles;

namespace Jianxia2.BusinessScripts;

// Internal, fixed-entry business adapter. Scalar tags retain nil and zero separately.
internal sealed record WantedValue(byte Kind, long Integer = 0, double Number = 0, byte[]? Bytes = null)
{
    internal static WantedValue Nil { get; } = new(0);
    internal static WantedValue Int(long value) => new(1, Integer: value);
    internal static WantedValue Num(double value) => new(2, Number: value);
    internal static WantedValue Bool(bool value) => new(3, Integer: value ? 1 : 0);
    internal static WantedValue String(byte[] value) => new(4, Bytes: value);
    internal long RequireInteger() => Kind == 1 ? Integer : Kind == 2 && double.IsFinite(Number) && Number >= long.MinValue && Number < 9223372036854775808d && Number == Math.Truncate(Number) ? checked((long)Number) : throw new InvalidDataException("wanted_integer_required");
    internal byte[] RequireBytes() => Kind == 4 && Bytes is not null ? Bytes : throw new InvalidDataException("wanted_string_required");
}
internal sealed record WantedHostCall(string Name, long Player, IReadOnlyList<WantedValue> Arguments);

internal sealed class WantedLuaVm : IDisposable
{
    private const int Capacity = 32768, ValueLimit = 16;
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int Callback(IntPtr context, IntPtr name, long player, IntPtr input, nuint length, IntPtr output, nuint capacity, out nuint outputLength);
    private readonly Callback _callback;
    private readonly Handle _handle;
    private readonly object _gate = new();
    private bool _active, _disposed;
    internal string? LastHostError { get; private set; }

    internal WantedLuaVm(Func<WantedHostCall, WantedValue[]> host, nuint memoryLimit = 2 * 1024 * 1024, int instructionBudget = 100000)
    {
        ArgumentNullException.ThrowIfNull(host);
        _callback = (IntPtr _, IntPtr name, long player, IntPtr input, nuint length, IntPtr output, nuint capacity, out nuint outputLength) =>
        {
            outputLength = 0;
            try
            {
                if (length > Capacity || capacity != Capacity || input == IntPtr.Zero || output == IntPtr.Zero || name == IntPtr.Zero) throw new InvalidDataException("wanted_abi_limit");
                byte[] data = new byte[(int)length]; Marshal.Copy(input, data, 0, data.Length);
                string operation = Marshal.PtrToStringUTF8(name) ?? throw new InvalidDataException("wanted_api_name");
                if (operation.Length is <1 or >64 || operation.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '_')) throw new InvalidDataException("wanted_api_name");
                var result = host(new(operation, player, Decode(data)));
                byte[] encoded = Encode(result); Marshal.Copy(encoded, 0, output, encoded.Length); outputLength = (nuint)encoded.Length; return 0;
            }
            catch (Exception ex)
            {
                // No exception, Lua API or longjmp may escape reverse P/Invoke.
                LastHostError = "wanted_host_callback_exception";
                try { LastHostError = ex.GetType().Name + ": " + ex.Message; } catch (Exception) { }
                return 1;
            }
        };
        _handle = new(Native.Create(_callback, IntPtr.Zero, memoryLimit, instructionBudget));
        if (_handle.IsInvalid) { _handle.Dispose(); throw new InvalidOperationException("wanted_lua_create_failed"); }
        if (LuaVm.Version != "Lua 5.5.1") { _handle.Dispose(); throw new InvalidOperationException("wanted_lua_version"); }
    }
    internal LuaResult Load(byte[] source) => Protected(() => Native.Load(_handle, source, (nuint)source.Length));
    // NEW world-mode startup admission only. This probes a fixed, side-effect-free
    // ABI export; it neither allocates a VM nor invokes a simulated death.
    internal static void RequireDeathApi()
    {
        int version;
        try { version = Native.DeathApiVersion(); }
        catch (Exception ex) when (ex is EntryPointNotFoundException or DllNotFoundException or BadImageFormatException)
        { throw new InvalidOperationException("wanted_death_api_unavailable", ex); }
        if (version != 1) throw new InvalidOperationException("wanted_death_api_version_unsupported");
    }
    // NEW feature-only startup probe; no VM, source execution or host observations.
    internal static void RequireWarrantApi()
    {
        int version;
        try { version = Native.WarrantApiVersion(); }
        catch (Exception ex) when (ex is EntryPointNotFoundException or DllNotFoundException or BadImageFormatException)
        { throw new InvalidOperationException("wanted_warrant_api_unavailable", ex); }
        if (version != 1) throw new InvalidOperationException("wanted_warrant_api_version_unsupported");
    }
    internal LuaResult Invoke(long player, string entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        // Native C strings end at NUL; reject aliases before marshalling.
        if(entry.Contains('\0'))throw new ArgumentException("wanted_entry_contains_nul",nameof(entry));
        return Protected(() => Native.Run(_handle, player, entry));
    }
    // NEW fixed death dispatcher. A trusted host supplies the generation-bound dead
    // index; C creates its source-compatible decimal string inside lua_pcall.
    internal LuaResult InvokeDeath(long player, int deadNpcIndex)
    {
        if (player <= 0) throw new ArgumentOutOfRangeException(nameof(player));
        if (deadNpcIndex <= 0) throw new ArgumentOutOfRangeException(nameof(deadNpcIndex));
        return Protected(() => Native.RunDeath(_handle, player, deadNpcIndex));
    }
    // Only the trusted host-held source triple crosses this fixed ABI. Lua performs
    // the source +3 offset; no callback text or arbitrary function name is accepted.
    internal LuaResult InvokeWarrantTravel(long player, int map, int x, int y)
    {
        if (player <= 0) throw new ArgumentOutOfRangeException(nameof(player));
        return Protected(() => Native.RunWarrantTravel(_handle, player, map, x, y));
    }
    internal nuint Memory { get { lock (_gate) { Guard(); return Native.Memory(_handle); } } }
    private LuaResult Protected(Func<int> operation)
    {
        lock (_gate)
        {
            Guard(); if (_active) throw new InvalidOperationException("wanted_lua_reentry"); _active = true; LastHostError = null;
            try { int status = operation(); return new(status, status == 0 ? "" : Marshal.PtrToStringUTF8(Native.Error(_handle)) ?? "wanted_lua_error"); }
            finally { _active = false; }
        }
    }
    private void Guard() { if (_disposed) throw new ObjectDisposedException(nameof(WantedLuaVm)); }
    public void Dispose()
    {
        lock (_gate) { if (_disposed) return; if (_active) throw new InvalidOperationException("wanted_lua_dispose_active"); _disposed = true; _handle.Dispose(); GC.KeepAlive(_callback); }
    }
    internal static WantedValue[] Decode(byte[] bytes)
    {
        if (bytes.Length is <4 or >Capacity) throw new InvalidDataException("wanted_frame_length");
        int offset = 4; uint count = BinaryPrimitives.ReadUInt32LittleEndian(bytes);
        if (count > ValueLimit) throw new InvalidDataException("wanted_value_count"); var values = new WantedValue[count];
        ReadOnlySpan<byte> Read(int count)
        {
            if (count < 0 || offset > bytes.Length - count) throw new InvalidDataException("wanted_frame_truncated");
            var result = bytes.AsSpan(offset, count); offset += count; return result;
        }
        for (int i = 0; i < values.Length; i++)
        {
            byte kind = Read(1)[0];
            values[i] = kind switch
            {
                0 => WantedValue.Nil,
                1 => WantedValue.Int(BinaryPrimitives.ReadInt64LittleEndian(Read(8))),
                2 => WantedValue.Num(BitConverter.Int64BitsToDouble(BinaryPrimitives.ReadInt64LittleEndian(Read(8)))),
                3 => new(3, Integer: Read(1)[0]),
                4 => WantedValue.String(ReadString()),
                _ => throw new InvalidDataException("wanted_value_tag")
            };
            if (kind == 2 && !double.IsFinite(values[i].Number) || kind == 3 && values[i].Integer is not (0 or 1)) throw new InvalidDataException("wanted_scalar_domain");
        }
        if (offset != bytes.Length) throw new InvalidDataException("wanted_frame_trailing"); return values;
        byte[] ReadString() { uint n = BinaryPrimitives.ReadUInt32LittleEndian(Read(4)); if (n > 4096) throw new InvalidDataException("wanted_string_limit"); return Read((int)n).ToArray(); }
    }
    internal static byte[] Encode(IReadOnlyList<WantedValue> values)
    {
        if (values is null || values.Count > ValueLimit) throw new InvalidDataException("wanted_value_count");
        using var stream = new MemoryStream(); using var writer = new BinaryWriter(stream, Encoding.UTF8, true); writer.Write((uint)values.Count);
        foreach (var value in values)
        {
            if (value is null) throw new InvalidDataException("wanted_null_value"); writer.Write(value.Kind);
            switch (value.Kind)
            {
                case 0: break;
                case 1: writer.Write(value.Integer); break;
                case 2: if (!double.IsFinite(value.Number)) throw new InvalidDataException("wanted_finite_number"); writer.Write(value.Number); break;
                case 3: if (value.Integer is not (0 or 1)) throw new InvalidDataException("wanted_boolean"); writer.Write((byte)value.Integer); break;
                case 4: var data = value.RequireBytes(); if (data.Length > 4096) throw new InvalidDataException("wanted_string_limit"); writer.Write((uint)data.Length); writer.Write(data); break;
                default: throw new InvalidDataException("wanted_value_tag");
            }
            if (stream.Length > Capacity) throw new InvalidDataException("wanted_frame_limit");
        }
        return stream.ToArray();
    }
    private sealed class Handle : SafeHandleZeroOrMinusOneIsInvalid
    {
        internal Handle(IntPtr pointer) : base(true) => SetHandle(pointer);
        protected override bool ReleaseHandle() { Native.Close(handle); return true; }
    }
    private static class Native
    {
        private const string Library = "business_lua";
        [DllImport(Library, EntryPoint = "wanted_lua_create", CallingConvention = CallingConvention.Cdecl)] internal static extern IntPtr Create(Callback callback, IntPtr context, nuint limit, int budget);
        [DllImport(Library, EntryPoint = "wanted_lua_load", CallingConvention = CallingConvention.Cdecl)] internal static extern int Load(Handle handle, byte[] source, nuint length);
        [DllImport(Library, EntryPoint = "wanted_lua_run", CallingConvention = CallingConvention.Cdecl)] internal static extern int Run(Handle handle, long player, [MarshalAs(UnmanagedType.LPUTF8Str)] string entry);
        [DllImport(Library, EntryPoint = "wanted_lua_death_api_version", CallingConvention = CallingConvention.Cdecl)] internal static extern int DeathApiVersion();
        [DllImport(Library, EntryPoint = "wanted_lua_run_death", CallingConvention = CallingConvention.Cdecl)] internal static extern int RunDeath(Handle handle, long player, int deadNpcIndex);
        [DllImport(Library, EntryPoint = "wanted_lua_warrant_api_version", CallingConvention = CallingConvention.Cdecl)] internal static extern int WarrantApiVersion();
        [DllImport(Library, EntryPoint = "wanted_lua_run_warrant_travel", CallingConvention = CallingConvention.Cdecl)] internal static extern int RunWarrantTravel(Handle handle, long player, int map, int x, int y);
        [DllImport(Library, EntryPoint = "wanted_lua_error", CallingConvention = CallingConvention.Cdecl)] internal static extern IntPtr Error(Handle handle);
        [DllImport(Library, EntryPoint = "wanted_lua_memory", CallingConvention = CallingConvention.Cdecl)] internal static extern nuint Memory(Handle handle);
        [DllImport(Library, EntryPoint = "wanted_lua_close", CallingConvention = CallingConvention.Cdecl)] internal static extern void Close(IntPtr handle);
    }
}
