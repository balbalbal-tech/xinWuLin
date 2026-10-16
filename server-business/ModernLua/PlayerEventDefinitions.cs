using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32.SafeHandles;

namespace Jianxia2.BusinessScripts;

public sealed record PlayerEventDefinition(string Name, int Id, int FilterKeys, bool TeamEvent,
    int PlayerSwitchType, int? PlayerSwitchIndex, int InitialWatchCount);

// Owns the actual initialized Lua objects and the same persistent host registry
// written by their callbacks. This is not a live EventCenter/PreChecker provider.
public sealed partial class PlayerEventDefinitions : IDisposable
{
    private sealed class Registration(string name, int id)
    {
        internal readonly string Name = name;
        internal readonly int Id = id;
        internal int? SwitchIndex, InitialWatchCount;
        internal int CurrentWatchCount;
    }
    private readonly Dictionary<string, Registration> _registrations = new(StringComparer.Ordinal);
    private readonly object _gate = new();
    private readonly Callback _callback;
    private readonly Func<long> _readTime;
    private readonly Handle _handle;
    private bool _nativeDefinitionsLocked, _initialized, _disposed;
    private int _switchCount;
    private bool _watchSupport, _registeringWatch;
    private long? _initializationTime;
    private Exception? _callbackFailure;

    // readInitializationTime is mandatory: future GS integration must supply the
    // reached GetTime observation. It is never inferred from Frame/raw24/RegionT.
    public PlayerEventDefinitions(string verifiedResourceDirectory, Func<long> readInitializationTime)
    {
        ArgumentNullException.ThrowIfNull(readInitializationTime);
        _readTime = readInitializationTime;
        byte[] module = VerifiedPlayerEventEntry.Read(verifiedResourceDirectory);
        try
        {
            if (Native.ApiVersion() != 1) throw new InvalidOperationException("event_lua_api_version");
        }
        catch (Exception ex) when (ex is EntryPointNotFoundException or DllNotFoundException)
        {
            throw new InvalidOperationException("event_definitions_optional_native_api_unavailable", ex);
        }
        if (LuaVm.Version != "Lua 5.5.1") throw new InvalidOperationException("event_lua_version");
        _callback = OnNativeCall;
        _handle = new(Native.Create(_callback, IntPtr.Zero, 2 * 1024 * 1024, 100000));
        if (_handle.IsInvalid) { _handle.Dispose(); throw new InvalidOperationException("event_lua_create"); }
        try
        {
            Check(Native.Load(_handle, module, (nuint)module.Length));
            Check(Native.Initialize(_handle));
            if (!_nativeDefinitionsLocked || _initializationTime is null || _registrations.Count == 0 ||
                _registrations.Values.Any(x => x.InitialWatchCount is null))
                throw new InvalidOperationException("event_definitions_incomplete");
            _initialized = true;
        }
        catch { _handle.Dispose(); _registrations.Clear(); _disposed = true; throw; }
        finally { GC.KeepAlive(_callback); }
    }

    public bool WatchersLoaded { get { lock (_gate) { Guard(); return false; } } }
    public long InitializationTime { get { lock (_gate) { Guard(); return _initializationTime!.Value; } } }
    public IReadOnlyList<PlayerEventDefinition> Inspect()
    {
        lock (_gate)
        {
            Guard(); List<PlayerEventDefinition> result = [];
            foreach (Registration entry in _registrations.Values.OrderBy(x => x.Id))
            {
                int[] fields = new int[7];
                Check(Native.Inspect(_handle, entry.Name, fields));
                if (fields[0] != entry.Id || fields[4] < 0 ||
                    (fields[4] == 0 ? entry.InitialWatchCount!.Value : fields[4]) != entry.CurrentWatchCount || fields[5] != 1 || fields[6] != 1)
                    throw new InvalidOperationException("event_lua_registry_disagreement");
                result.Add(new(entry.Name, entry.Id, fields[1], fields[2] != 0, fields[3], entry.SwitchIndex, entry.InitialWatchCount!.Value));
            }
            return result.AsReadOnly();
        }
    }

    // Narrow internal stage used only by the owned Armory registration scope.
    // No public registration/dispatch API; a failure makes the enclosing scope
    // dispose both VMs rather than exposing a partially registered center.
    internal void PrepareWatchSupport(byte[] verifiedSource)
    {
        lock (_gate)
        {
            Guard(); if (_watchSupport) throw new InvalidOperationException("event_watch_support_repeated");
            Check(Native.LoadWatchSupport(_handle, verifiedSource, (nuint)verifiedSource.Length));
            _watchSupport = true;
        }
    }
    internal void RegisterArmoryWatch(string eventName, string targetFile, string targetFunction, int? parameter)
    {
        lock (_gate)
        {
            Guard(); if (!_watchSupport || _registeringWatch) throw new InvalidOperationException("event_watch_stage");
            _registeringWatch = true;
            try { Check(Native.RegisterWatch(_handle, eventName, targetFile, targetFunction, parameter.HasValue ? 1 : 0, parameter ?? 0)); }
            finally { _registeringWatch = false; }
        }
    }
    internal (string File, string Function, int? Parameter, int Count) InspectArmoryWatch(string eventName)
    {
        lock (_gate)
        {
            Guard(); if (!_watchSupport) throw new InvalidOperationException("event_watch_support_missing");
            byte[] file = new byte[256], function = new byte[128]; int[] fields = new int[3];
            Check(Native.InspectWatch(_handle, eventName, file, function, fields));
            if (!_registrations.TryGetValue(eventName, out var entry) || fields[0] != entry.CurrentWatchCount)
                throw new InvalidOperationException("event_watch_count_disagreement");
            return (Encoding.ASCII.GetString(file.AsSpan(0, Array.IndexOf(file, (byte)0))),
                Encoding.ASCII.GetString(function.AsSpan(0, Array.IndexOf(function, (byte)0))),
                fields[1] == 0 ? null : fields[2], fields[0]);
        }
    }

    // Deliberately no Fire, cross-VM Send, watch registration, or dispatch-count
    // getter. InitialWatchCount describes only EventImpl:_init's actual writes.
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int Callback(IntPtr context, int operation, IntPtr name, nuint length, int count, out long value);
    private int OnNativeCall(IntPtr context, int operation, IntPtr name, nuint length, int count, out long value)
    {
        value = 0;
        try
        {
            if (operation == 5) return OnPreExportFire(name, length, count, out value);
            if (_disposed || (_initialized && !_registeringWatch)) throw new InvalidOperationException("event_registration_phase");
            if (_initialized && operation != 3) throw new InvalidOperationException("event_registration_operation");
            if (operation == 4)
            {
                if (name != IntPtr.Zero || length != 0 || _initializationTime is not null)
                    throw new InvalidOperationException("event_time_observation");
                value = _readTime();
                if (value < -9007199254740991L || value > 9007199254740991L)
                    throw new NotSupportedException("event_time_binary64_domain");
                _initializationTime = value; return 0;
            }
            if (name == IntPtr.Zero || length is 0 or > 127) throw new InvalidDataException("event_name_length");
            byte[] bytes = new byte[(int)length]; Marshal.Copy(name, bytes, 0, bytes.Length);
            if (bytes.Any(x => x is 0 or > 127)) throw new NotSupportedException("event_name_ascii_domain");
            string key = Encoding.ASCII.GetString(bytes);
            if (operation == 1)
            {
                // d6e14c: before count publication, fresh name => map size+1.
                if (_nativeDefinitionsLocked || _registrations.ContainsKey(key))
                    throw new InvalidOperationException("event_definition_rejected");
                var entry = new Registration(key, checked(_registrations.Count + 1));
                _registrations.Add(key, entry); value = entry.Id; return 0;
            }
            if (!_registrations.TryGetValue(key, out Registration? existing))
                throw new InvalidOperationException("event_registration_missing");
            if (operation == 2)
            {
                // d6e568: switches precede SetEventWatchCount's lock; count+1.
                if (_nativeDefinitionsLocked || existing.SwitchIndex is not null)
                    throw new InvalidOperationException("event_switch_rejected");
                existing.SwitchIndex = checked(++_switchCount); value = existing.SwitchIndex.Value; return 0;
            }
            if (operation == 3)
            {
                // d6e452: the first reached nonnegative count locks definitions.
                if (count < 0 || _switchCount == 0 || (!_registeringWatch && existing.InitialWatchCount is not null))
                    throw new InvalidOperationException("event_initial_count_rejected");
                _nativeDefinitionsLocked = true;
                if (!_registeringWatch) existing.InitialWatchCount = count;
                existing.CurrentWatchCount = count; value = count; return 0;
            }
            throw new NotSupportedException("event_host_operation");
        }
        catch (Exception ex) { _callbackFailure = ex; return 1; }
    }
    private void Check(int status)
    {
        if (status != 0)
            throw new InvalidOperationException("event_lua_failed: " + (Marshal.PtrToStringUTF8(Native.Error(_handle)) ?? status.ToString()), _callbackFailure);
    }
    private void Guard() { ObjectDisposedException.ThrowIf(_disposed, this); if(_npcTalkRunning) throw new InvalidOperationException("npc_talk_active_owner"); if (!_initialized) throw new InvalidOperationException("event_definitions_not_initialized"); }
    public void Dispose()
    {
        lock (_gate)
        {
            if (_disposed) return;
            if(_npcTalkRunning) throw new InvalidOperationException("npc_talk_active_dispose");
            _handle.Dispose(); _disposed = true; _registrations.Clear(); GC.KeepAlive(_callback);
        }
    }
    private sealed class Handle : SafeHandleZeroOrMinusOneIsInvalid
    {
        internal Handle(IntPtr pointer) : base(true) { SetHandle(pointer); }
        protected override bool ReleaseHandle() { Native.Close(handle); return true; }
    }
    private static class Native
    {
        private const string Library = "business_lua";
        [DllImport(Library, EntryPoint="event_lua_watch_support", CallingConvention=CallingConvention.Cdecl)] internal static extern int LoadWatchSupport(Handle handle, byte[] source, nuint length);
        [DllImport(Library, EntryPoint="event_lua_register_watch", CallingConvention=CallingConvention.Cdecl)] internal static extern int RegisterWatch(Handle handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string eventName, [MarshalAs(UnmanagedType.LPUTF8Str)] string file, [MarshalAs(UnmanagedType.LPUTF8Str)] string function, int hasParameter, int parameter);
        [DllImport(Library, EntryPoint="event_lua_inspect_watch", CallingConvention=CallingConvention.Cdecl)] internal static extern int InspectWatch(Handle handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string eventName, [Out] byte[] file256, [Out] byte[] function128, [Out] int[] fields3);
        [DllImport(Library, EntryPoint="event_lua_api_version", CallingConvention=CallingConvention.Cdecl)] internal static extern int ApiVersion();
        [DllImport(Library, EntryPoint="event_lua_create", CallingConvention=CallingConvention.Cdecl)] internal static extern IntPtr Create(Callback callback, IntPtr context, nuint limit, int budget);
        [DllImport(Library, EntryPoint="event_lua_load", CallingConvention=CallingConvention.Cdecl)] internal static extern int Load(Handle handle, byte[] source, nuint length);
        [DllImport(Library, EntryPoint="event_lua_initialize", CallingConvention=CallingConvention.Cdecl)] internal static extern int Initialize(Handle handle);
        [DllImport(Library, EntryPoint="event_lua_inspect", CallingConvention=CallingConvention.Cdecl)] internal static extern int Inspect(Handle handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string name, [Out, MarshalAs(UnmanagedType.LPArray, SizeConst=7)] int[] fields);
        [DllImport(Library, EntryPoint="event_lua_error", CallingConvention=CallingConvention.Cdecl)] internal static extern IntPtr Error(Handle handle);
        [DllImport(Library, EntryPoint="event_lua_close", CallingConvention=CallingConvention.Cdecl)] internal static extern void Close(IntPtr handle);
    }
}
