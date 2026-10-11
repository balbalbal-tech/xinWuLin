using Jianxia2.BusinessScripts;
using Jianxia2.BusinessHost.CombatTestPassive.CapacityV3;
using System.Text.Json;
using Jianxia2.BusinessHost.CombatTestPassive;

namespace Jianxia2.BusinessHost;
internal sealed partial class BusinessStore
{
    // Assigned only by the concrete v2 Host coordinator. An initialized owner can
    // never pass Write while the actual source/HP replay hook is absent.
    internal Action<OnlineState>? ValidatePassive1228Extra { get; set; }
    private static OnlineState ReadPassive1228AwareSnapshot(byte[] bytes,bool explicitV2,bool explicitV3=false)
    {
        // Validate the actual cold-read buffer before deserialization can erase
        // duplicate keys or supply constructor defaults for omitted fields.
        if(explicitV2)ValidatePassive1228RawBudget(bytes);
        using var document=JsonDocument.Parse(bytes,new(){MaxDepth=64});
        var root=document.RootElement;
        if(explicitV3)return Capacity1228HostSnapshotCodec.DecodeExact(bytes);
        if(Capacity1228HostSnapshotCodec.IsV3(root))throw new InvalidDataException("capacity_v3_explicit_mode_required");
        bool v2=root.ValueKind==JsonValueKind.Object&&root.EnumerateObject().Any(p=>
            p.Name=="Passive1228World"&&p.Value.ValueKind!=JsonValueKind.Null||
            p.Name=="Mode"&&p.Value.ValueKind==JsonValueKind.String&&p.Value.GetString()==Passive1228StoredWorld.OnlineMode||
            p.Name=="Version"&&p.Value.ValueKind==JsonValueKind.Number&&p.Value.TryGetInt32(out var version)&&version==2);
        if(v2)
        {
            if(!explicitV2)ValidatePassive1228RawBudget(bytes);
            Passive1228StoredWorld.ValidateRawSnapshot(root);
        }
        return JsonSerializer.Deserialize<OnlineState>(bytes,Json)??throw new InvalidDataException("empty_world_save");
    }
    private static void ValidatePassive1228RawBudget(byte[] bytes)
    {
        if(bytes.Length is <=0 or >Passive1228StoredWorld.MaximumBytes)
            throw new InvalidDataException("passive1228_raw_snapshot_budget");
        try{_=new System.Text.UTF8Encoding(false,true).GetString(bytes);}
        catch(System.Text.DecoderFallbackException e){throw new InvalidDataException("passive1228_raw_snapshot_utf8",e);}
    }
    private void ConfigurePassive1228Open(bool enabled,bool existing,long createdUnixMs)
    {
        if(!enabled)
        {
            if(State.Passive1228World is not null||State.Mode==Passive1228StoredWorld.OnlineMode||State.Version==2)
                throw new InvalidDataException("passive1228_explicit_v2_mode_required");
            return;
        }
        if(existing)
        {
            if(State.Passive1228World is null||State.Mode!=Passive1228StoredWorld.OnlineMode||State.Version!=2)
                throw new InvalidDataException("passive1228_existing_v1_migration_forbidden");
            return;
        }
        if(createdUnixMs<0||State.Accounts.Count!=0||State.Characters.Count!=0||State.AdventurePlayers.Count!=0||State.Gameplay.Actors.Count!=0)
            throw new InvalidDataException("passive1228_fresh_empty_save_required");
        string world=Guid.NewGuid().ToString("N");
        State.Mode=Passive1228StoredWorld.OnlineMode;State.Version=2;
        State.CombatTestWorld=new(){WorldId=world,CreatedUnixMs=createdUnixMs};
        State.Passive1228World=new(){WorldId=world,CreatedUnixMs=createdUnixMs};
    }
    internal byte[] ReadCapacity1228SavedBuffer()
    {
        if(State.Capacity1228World is null||WholeTransitionUnpublished||SecondLessonUnpublished||HasPreparedWholeHold||
            HasUnpublishedDurableSnapshot?.Invoke()==true||HasIncompleteSourceSlice?.Invoke()==true||PendingWantedMapEntry is not null)
            throw new InvalidOperationException("capacity_v3_complete_saved_snapshot_required");
        var raw=BoundedFile.Read(_file,Capacity1228ByteBudget.WholeLimit);
        var actual=Capacity1228HostSnapshotCodec.DecodeExact(raw);
        if(ActiveSkills.PreparedWholeTransition.Fingerprint(actual)!=ActiveSkills.PreparedWholeTransition.Fingerprint(State))
            throw new InvalidOperationException("capacity_v3_saved_file_differs_from_live");
        return raw;
    }
    private void ConfigureCapacity1228Open(bool existing,long createdUnixMs)
    {
        if(existing){Capacity1228HostSnapshotCodec.ValidateEnvelope(State);return;}
        if(createdUnixMs<0||State.Accounts.Count!=0||State.Characters.Count!=0||State.AdventurePlayers.Count!=0||State.Gameplay.Actors.Count!=0)
            throw new InvalidDataException("capacity_v3_fresh_empty_save_required");
        string world=Guid.NewGuid().ToString("N");State.Version=3;State.Mode=CapacityMeasuredTicket.RuntimeMode;
        State.CombatTestWorld=new(){WorldId=world,CreatedUnixMs=createdUnixMs};
        State.Capacity1228World=new(){WorldId=world,CreatedUnixMs=createdUnixMs};
    }
    private void ValidatePassive1228ForWrite(OnlineState candidate)
    {
        if(candidate.Capacity1228World is not null)
        {
            Capacity1228HostSnapshotCodec.ValidateEnvelope(candidate);
            // No unfinished gameplay hook may publish even an unselected owner's
            // ordinary operation without all-owner whole/reservation validation.
            var capacityValidator=ValidatePassive1228Extra;
            if(candidate.Capacity1228World.Owners.Count>0&&capacityValidator is null)
                throw new InvalidOperationException("capacity_v3_real_host_replay_not_installed");
            capacityValidator?.Invoke(candidate);
            Capacity1228HostColdBridge.RequireProtectedEncoding(candidate);
            return;
        }
        Passive1228StoredWorld.ValidateEnvelope(candidate);
        if(candidate.Passive1228World is not{Owners.Count:>0})return;
        var validator=ValidatePassive1228Extra??throw new InvalidOperationException("passive1228_real_host_replay_not_installed");
        validator(candidate);
    }
}
