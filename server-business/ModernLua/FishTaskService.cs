using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jianxia2.BusinessScripts;

public readonly record struct ActorToken(long Id, int Generation);
public sealed record ActorSeed(long Id, int Generation, int BagSlots, long ExplicitTask149);
public sealed record BagItem(long InstanceId, int Genre, int Detail, int Particular, int Count);
public sealed record BusinessEvent(long Sequence, long Player, string Kind, long Value, string MessageBase64 = "");
public sealed record ExecutionResult(bool ScriptSucceeded, bool Saved, string ScriptError, string? HostError, string? StorageError);
public sealed class BusinessActor
{
    [JsonRequired]
    public long Id { get; set; }
    [JsonRequired]
    public int Generation { get; set; }
    [JsonRequired]
    public int BagSlots { get; set; }
    [JsonRequired]
    public Dictionary<int, long> Tasks { get; set; } = [];
    [JsonRequired]
    public List<BagItem> Inventory { get; set; } = [];
}
public sealed class BusinessState
{
    [JsonRequired]
    public string RuntimeMode { get; set; } = FishTaskService.Mode;
    [JsonRequired]
    public int Version { get; set; } = 1;
    [JsonRequired]
    public long NextItemId { get; set; } = 1;
    [JsonRequired]
    public long NextSequence { get; set; } = 1;
    [JsonRequired]
    public Dictionary<long, BusinessActor> Actors { get; set; } = [];
    [JsonRequired]
    public List<BusinessEvent> Events { get; set; } = [];
}

/// <summary>
/// NEW isolated C# business adapter. Only the verified OnDeath success flow is
/// source-equivalent. Dispatch attribution, capacity failures and save policy are NEW.
/// </summary>
public sealed class FishTaskService : IDisposable
{
    public const string Mode = "gs-business-lua55-fish149-v1";
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true, UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow };
    private readonly object _gate = new();
    private readonly LuaVm _vm;
    private readonly string _file;
    private readonly FileStream _lease;
    private readonly BusinessState _state;
    private ActorToken? _current;
    private bool _disposed;
    internal Action<HostCall>? BeforeHostCall { get; set; }
    internal Action? BeforeSave { get; set; }
    public static string RuntimeVersion => LuaVm.Version;

    public FishTaskService(string dataDirectory, string saveDirectory, IReadOnlyList<ActorSeed>? newActors = null)
    {
        // Verify sources before making a save directory or opening the runtime.
        byte[] module = VerifiedEntry.Read(dataDirectory);
        Directory.CreateDirectory(saveDirectory);
        if (File.Exists(Path.Combine(saveDirectory, "state.json"))) throw new InvalidDataException("existing_demo_save_directory_rejected");
        _file = Path.Combine(saveDirectory, "business-state.json");
        _lease = new FileStream(Path.Combine(saveDirectory, "business-state.lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        try
        {
            if (File.Exists(_file))
            {
                if (newActors is not null) throw new InvalidOperationException("cannot_reseed_existing_save");
                _state = JsonSerializer.Deserialize<BusinessState>(BoundedFile.Read(_file, 8 * 1024 * 1024), Json) ?? throw new InvalidDataException("empty_save");
            }
            else
            {
                if (newActors is null || newActors.Count == 0) throw new InvalidOperationException("explicit_new_actors_required");
                _state = new();
                foreach (ActorSeed seed in newActors)
                    _state.Actors.Add(seed.Id, new() { Id = seed.Id, Generation = seed.Generation, BagSlots = seed.BagSlots, Tasks = new() { [149] = seed.ExplicitTask149 } });
            }
            Validate(_state);
            _vm = new(Dispatch);
            try
            {
                LuaResult loaded = _vm.Load(module);
                if (!loaded.Success) throw new InvalidOperationException(loaded.Error);
                if (newActors is not null) Save();
            }
            catch { _vm.Dispose(); throw; }
        }
        catch { _lease.Dispose(); throw; }
    }
    public BusinessState Snapshot()
    {
        lock (_gate) { Guard(); return JsonSerializer.Deserialize<BusinessState>(JsonSerializer.SerializeToUtf8Bytes(_state, Json), Json)!; }
    }
    public ExecutionResult ReplayOnDeath(ActorToken actor)
    {
        lock (_gate)
        {
            Guard();
            if (_current is not null) throw new InvalidOperationException("business_reentry_rejected");
            if (!_state.Actors.TryGetValue(actor.Id, out BusinessActor? player) || player.Generation != actor.Generation)
                throw new InvalidOperationException("unknown_or_stale_actor");
            _current = actor;
            LuaResult result;
            try { result = _vm.Run(actor.Id); }
            finally { _current = null; }
            // NEW policy: persist the observable prefix on both success and error.
            // The shared snapshot also includes earlier unsaved effects from any
            // actor. No claim that GS used this checkpoint or failure policy.
            try { Save(); return new(result.Success, true, result.Error, _vm.LastHostError, null); }
            catch (Exception ex) { return new(result.Success, false, result.Error, _vm.LastHostError, ex.GetType().Name + ": " + ex.Message); }
        }
    }
    private HostReply Dispatch(HostCall call)
    {
        if (_current is not ActorToken token || call.Player != token.Id || !_state.Actors.TryGetValue(token.Id, out BusinessActor? actor) || actor.Generation != token.Generation)
            throw new InvalidOperationException("host_actor_context_mismatch");
        BeforeHostCall?.Invoke(call);
        switch (call.Operation)
        {
            case 1:
                if (call.A != 149 || !actor.Tasks.TryGetValue(149, out long value)) throw new InvalidOperationException("task_state_unproven_or_absent");
                return new(value);
            case 2:
                if (call.A != 149) throw new InvalidOperationException("unsupported_task");
                actor.Tasks[149] = call.B; Emit(actor.Id, "task149", call.B); return new();
            case 3:
                if (call.A != 2 || call.B != 0 || call.C != 304 || call.D != 1) throw new InvalidOperationException("unsupported_item_request");
                // NEW finite bag policy: failure returns 0 and makes no item.
                // The original script ignores it and continues its two messages.
                if (actor.Inventory.Count >= actor.BagSlots) return new(0, 0);
                long id = _state.NextItemId++;
                actor.Inventory.Add(new(id, 2, 0, 304, 1)); Emit(actor.Id, "item-added", id); return new(1, id);
            case 4: Emit(actor.Id, "Msg2Player", 0, Convert.ToBase64String(call.Message)); return new();
            case 5: Emit(actor.Id, "TaskTip", 0, Convert.ToBase64String(call.Message)); return new();
            default: throw new InvalidOperationException("unknown_host_operation");
        }
    }
    private void Emit(long player, string kind, long value, string message = "") => _state.Events.Add(new(_state.NextSequence++, player, kind, value, message));
    private void Save()
    {
        BeforeSave?.Invoke(); Validate(_state);
        byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(_state, Json);
        if (bytes.Length > 8 * 1024 * 1024) throw new InvalidDataException("save_size_limit");
        string temporary = _file + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (FileStream stream = new(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None)) { stream.Write(bytes); stream.Flush(true); }
            File.Move(temporary, _file, true);
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
    }
    private static void Validate(BusinessState state)
    {
        if (state.RuntimeMode != Mode || state.Version != 1) throw new InvalidDataException("save_mode_or_version_mismatch");
        if (state.Actors is null || state.Events is null || state.Actors.Count is < 1 or > 1000 || state.NextItemId <= 0 || state.NextSequence <= 0)
            throw new InvalidDataException("invalid_business_save");
        HashSet<long> items = []; long maximum = 0;
        foreach (var pair in state.Actors)
        {
            BusinessActor actor = pair.Value;
            if (actor is null || pair.Key <= 0 || pair.Key != actor.Id || actor.Generation <= 0 || actor.BagSlots is < 0 or > 1000 || actor.Tasks is null || actor.Inventory is null || actor.Inventory.Count > actor.BagSlots)
                throw new InvalidDataException("invalid_actor_save");
            foreach (BagItem item in actor.Inventory)
            {
                if (item is null || item.InstanceId <= 0 || !items.Add(item.InstanceId) || item.Genre != 2 || item.Detail != 0 || item.Particular != 304 || item.Count != 1)
                    throw new InvalidDataException("invalid_inventory_save");
                maximum = Math.Max(maximum, item.InstanceId);
            }
        }
        if (state.NextItemId <= maximum) throw new InvalidDataException("invalid_next_item_id");
        long sequence = 0;
        foreach (BusinessEvent entry in state.Events)
        {
            if (entry is null || entry.Sequence != ++sequence || !state.Actors.ContainsKey(entry.Player) || entry.Kind is not ("task149" or "item-added" or "Msg2Player" or "TaskTip"))
                throw new InvalidDataException("invalid_event_save");
            byte[] message = Convert.FromBase64String(entry.MessageBase64);
            if (message.Length > 4096) throw new InvalidDataException("invalid_saved_message");
        }
        if (state.NextSequence != sequence + 1) throw new InvalidDataException("invalid_next_sequence");
    }
    public static string DisplayMessage(BusinessEvent entry)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        return Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback).GetString(Convert.FromBase64String(entry.MessageBase64));
    }
    private void Guard() { ObjectDisposedException.ThrowIf(_disposed, this); }
    public void Dispose()
    {
        lock (_gate)
        {
            if (_current is not null) throw new InvalidOperationException("business_close_during_call_rejected");
            if (_disposed) return;
            _vm.Dispose(); _lease.Dispose(); _disposed = true;
        }
    }
}
