using System.Security.Cryptography;
using System.Text;
using Jianxia2.Gs.EventCenterStatistics;

namespace Jianxia2.BusinessHost;

// Recovered KMis constructor/startup/interner/named lookup, restricted to the
// exact currently loaded script domain. Not the unrelated Player mission grid.
internal sealed class New_FiniteNpcMissionOwner : IDisposable
{
    private readonly SortedDictionary<uint,byte[]> _interned = new();
    private readonly SortedDictionary<uint,SortedDictionary<uint,SortedDictionary<int,List<object>>>> _registrations = new();
    private bool _disposed;
    internal object Scope { get; }
    internal Guid ScopeIdentity { get; }
    internal New_FiniteNpcMissionOwner(object scope,Guid scopeIdentity,string directory)
    {
        ArgumentNullException.ThrowIfNull(scope);
        Scope=scope;ScopeIdentity=scopeIdentity;
        byte[] init=ReadExact(directory,"script_init.txt","0850b8135836d26a8ae7d8907ce295dc7d352851");
        _=ReadExact(directory,"function_list.lua","8063c166c9cc29c7b1d22303fa834d90ea6df49c");
        // D78BD6 clears both trees, interns these exact six ELF tMisEventType
        // strings, then visits rows 3..last. The fixed two rows are disabled.
        foreach(string name in new[]{"event_kill_npc","event_use_item","event_talk_npc",
            "event_daily_clean","event_weekly_clean","event_server_start"})Intern(Encoding.ASCII.GetBytes(name));
        string[] rows=Encoding.Latin1.GetString(init).Split('\n');int records=0;
        foreach(string row in rows.Skip(2))
        {
            if(row.Trim('\r').Length==0)continue;
            string[] cells=row.TrimEnd('\r').Split('\t');
            if(cells.Length!=3||cells[2]!="0")throw new NotSupportedException("kmis_enabled_initializer_unsupported");
            records++;
        }
        if(records!=2)throw new InvalidDataException("kmis_fixed_initializer_rows");
    }
    private static byte[] ReadExact(string directory,string name,string oid)
    {
        using var file=new FileStream(Path.Combine(directory,name),FileMode.Open,FileAccess.Read,FileShare.Read);
        if(file.Length>4096)throw new InvalidDataException("kmis_fixed_resource_length");
        byte[] bytes=new byte[checked((int)file.Length)];file.ReadExactly(bytes);
        if(file.ReadByte()!=-1)throw new InvalidDataException("kmis_fixed_resource_changed");
        byte[] header=Encoding.ASCII.GetBytes("blob "+bytes.Length+"\0");
        using var hash=IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
        hash.AppendData(header);hash.AppendData(bytes);
        if(Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant()!=oid)
            throw new InvalidDataException("kmis_source_blob_mismatch:"+name);
        return bytes;
    }
    private uint Intern(ReadOnlySpan<byte> input)
    {
        ObjectDisposedException.ThrowIf(_disposed,this);
        int zero=input.IndexOf((byte)0);if(zero>=0)input=input[..zero];
        // NEW finite safe C-string domain, not an original GS buffer policy.
        if(input.Length>255)throw new NotSupportedException("kmis_name_byte_domain");
        byte[] lower=input.ToArray();
        for(int i=0;i<lower.Length;i++)if(lower[i]>=65&&lower[i]<=90)lower[i]+=32;
        uint hash=lower.Length==0?0:RecoveredString2Hash.Compute(lower);
        if(!_interned.ContainsKey(hash))_interned.Add(hash,input.ToArray());
        return hash;
    }
    internal int TriggerNamed(ReadOnlySpan<byte> eventName,ReadOnlySpan<byte> name,Func<int> readActualPlayerAvatarPrefix)
    {
        ObjectDisposedException.ThrowIf(_disposed,this);
        ArgumentNullException.ThrowIfNull(readActualPlayerAvatarPrefix);
        if(!eventName.SequenceEqual("event_talk_npc"u8)||name.IsEmpty)
            throw new NotSupportedException("kmis_finite_named_trigger_domain");
        uint eventHash=Intern(eventName),nameHash=Intern(name);
        // D7925E calls 4E3452/640600, reads actual avatar+74 and World+C
        // BEFORE looking at the registration tree, even when it is empty.
        int map=readActualPlayerAvatarPrefix();
        ObjectDisposedException.ThrowIf(_disposed,this);
        if(_registrations.TryGetValue(eventHash,out var names)&&names.TryGetValue(nameHash,out var maps)&&
            (maps.ContainsKey(0)||maps.ContainsKey(map)))
            throw new NotSupportedException("kmis_registered_callback_owner_unsupported");
        return 0;
    }
    // Any future dynamic loader must route registration here or explicitly
    // reject it. Never silently continue with the current empty-domain proof.
    internal void RequireRegistrationMutationSupported()
    {
        ObjectDisposedException.ThrowIf(_disposed,this);
        throw new NotSupportedException("kmis_dynamic_registration_outside_fixed_load_domain");
    }
    public void Dispose(){if(_disposed)return;_disposed=true;_registrations.Clear();_interned.Clear();}
}
