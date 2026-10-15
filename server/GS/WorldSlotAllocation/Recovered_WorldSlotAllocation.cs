using System.Collections.ObjectModel;
using System.Globalization;
using Recovered.GS.Configuration;
using Jianxia2.Server.GS.Maps;

namespace Jianxia2.Server.GS.WorldSlotAllocation;

public sealed record Recovered_WorldLoadRequest(int Slot, int MapId, int Assignment, int MatchedLocalIndex);

/// <summary>Caller supplies the actual successfully loaded object, never a fabricated success flag.</summary>
public sealed record Recovered_LoadedWorld<T>(Recovered_MapDescriptor Descriptor, T Owner) where T : class;
public sealed record Recovered_WorldSlot<T>(int Index, int MapId, Recovered_MapDescriptor Descriptor, T Owner) where T : class;

/// <summary>
/// 6E7430 allocation order and 6E6FB8 map lookup. Deployment bytes and loading are explicit.
/// This is not a KSubWorld implementation or a claim about the historic server's loaded slots.
/// </summary>
public sealed class Recovered_WorldSlotAllocation<T> where T : class
{
    private readonly List<Recovered_WorldSlot<T>> _slots = [];
    private readonly int _capacity;
    private bool _started, _complete;
    public ReadOnlyCollection<Recovered_WorldSlot<T>> Slots { get; }
    public bool IsComplete => _complete;

    public Recovered_WorldSlotAllocation(int capacity)
    {
        if (capacity is < 1 or > 4096) throw new ArgumentOutOfRangeException(nameof(capacity), "NEW bounded allocation");
        _capacity = capacity;
        Slots = _slots.AsReadOnly();
    }

    public void Load(byte[] worldset, int serverCount, IReadOnlyList<int> localServerIndices,
        Func<Recovered_WorldLoadRequest, Recovered_LoadedWorld<T>?> loadActualWorld)
    {
        ArgumentNullException.ThrowIfNull(worldset);
        ArgumentNullException.ThrowIfNull(localServerIndices);
        ArgumentNullException.ThrowIfNull(loadActualWorld);
        _ = Recovered_MapInputs.WorldsetPath(serverCount);
        if (localServerIndices.Count is < 1 or > 16 || localServerIndices.Any(x => x < 1 || x > serverCount))
            throw new ArgumentException("NEW supported local-server subset", nameof(localServerIndices));
        if (_started) throw new InvalidOperationException("Allocation is single-use, including a failed load run.");
        byte[] bytes = (byte[])worldset.Clone();
        int[] local = localServerIndices.ToArray();
        var keys = OrderedWorldKeys(bytes);
        var ini = new KIniFile(bytes);
        _started = true;
        foreach (byte[] key in keys)
        {
            if (_slots.Count == _capacity) break;
            if (!key.AsSpan().StartsWith("World_"u8)) continue; // Original logs malformed prefix and continues.
            if (!int.TryParse(System.Text.Encoding.ASCII.GetString(key.AsSpan(6)), NumberStyles.None,
                CultureInfo.InvariantCulture, out int mapId))
                throw new FormatException("NEW safe nonnegative decimal map-ID domain");
            var raw = ini.Recovered_GetString("WorldList"u8, key, capacity: 256);
            if (raw.Status != 1) continue;
            int[] assignments = Recovered_MapInputs.ParseDefinedDecimalList(raw.Recovered_CopyBytes(), serverCount);
            foreach (int assignment in assignments)
            {
                int localIndex = Array.IndexOf(local, assignment);
                if (localIndex < 0) continue;
                var request = new Recovered_WorldLoadRequest(_slots.Count, mapId, assignment, localIndex);
                var loaded = loadActualWorld(request);
                if (loaded is null) continue; // 6E79D3 failure: try the next assignment, same slot.
                if (loaded.Owner is null || loaded.Descriptor is null || loaded.Descriptor.MapId != mapId)
                    throw new InvalidOperationException("Actual loaded object does not match requested map identity.");
                _slots.Add(new(request.Slot, mapId, loaded.Descriptor, loaded.Owner));
                break; // 6E7B42 -> 6E7B5E: success advances slot and the WorldList key.
            }
        }
        _complete = true;
    }

    public int FindWorldIndex(int mapId)
    {
        if (!_complete) throw new InvalidOperationException("Actual world allocation has not completed.");
        foreach (var slot in _slots) if (slot.MapId == mapId) return slot.Index;
        return -1;
    }

    // F578D6 first insertion appends (+18), an existing hash replaces only its value;
    // F5889C returns first/next linked key. Match the existing plain-byte KIni subset.
    private static List<byte[]> OrderedWorldKeys(byte[] bytes)
    {
        if (bytes.Length > 1_048_576 || Array.IndexOf(bytes, (byte)0) >= 0)
            throw new FormatException("NEW bounded, NUL-free plain INI domain");
        uint wanted = KIniFile.Recovered_Hash("[WorldList]"u8);
        byte[] section = "[MAIN]"u8.ToArray();
        HashSet<uint> seen = [];
        List<byte[]> keys = [];
        int offset = 0;
        while (offset < bytes.Length)
        {
            int begin = offset;
            while (offset < bytes.Length && bytes[offset] is not (10 or 13)) offset++;
            ReadOnlySpan<byte> line = bytes.AsSpan(begin, offset - begin);
            if (offset < bytes.Length) offset++;
            if (line.IsEmpty) continue;
            byte first = line[0];
            if (first == (byte)'[') { section = line[..Math.Min(63, line.Length)].ToArray(); continue; }
            if (first is not (>= 65 and <= 90 or >= 97 and <= 122 or >= 48 and <= 57 or 36 or 46 or 95 or 45)) continue;
            int equals = line.IndexOf((byte)'=');
            if (equals < 0) throw new FormatException("Accepted INI key has no '='.");
            if (KIniFile.Recovered_Hash(section) != wanted) continue;
            var key = line[..equals];
            if (key.Length is < 1 or > 79 || key.ContainsAnyInRange((byte)128, byte.MaxValue))
                throw new FormatException("NEW bounded ASCII WorldList keys");
            if (seen.Add(KIniFile.Recovered_Hash(key)))
            {
                if (keys.Count == 4096) throw new FormatException("NEW WorldList key budget exceeded");
                keys.Add(key.ToArray());
            }
        }
        return keys;
    }
}
