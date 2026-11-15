// Exact production method; explicit value-only storage doubles.
using Jianxia2.Shared;
internal sealed class StoredActiveSkillOwner { public string PendingCastId=""; public WholeValue? Whole; public List<ActiveSkillEvent> Events=[]; }
internal sealed class WholeValue { public List<CastValue> Casts=[]; }
internal sealed class CastValue { public string CastId=""; public ActiveSkillCastRequest Intent=new(); public List<ActiveSkillEvent> Events=[]; }
internal static class SnapshotSlice {
    internal static ActiveSkillEvent[] WholeSnapshotEvents(StoredActiveSkillOwner s)
    {
        var required=s.PendingCastId.Length==0?Array.Empty<ActiveSkillEvent>():s.Whole!.Casts.Single(c=>c.CastId==s.PendingCastId).Events.ToArray();
        // V2 carries a full life reference and a matching target directory.
        // Bound optional history to16 (pending prefixes have <=16 events);
        // persistent cast history and the 32-cast admission cap are unchanged.
        int historyLimit=s.Whole!.Casts.Any(c=>c.Intent.PracticeTarget is not null)?16:32;
        var keep=required.ToDictionary(e=>e.EventId);
        foreach(var e in s.Events.AsEnumerable().Reverse())
        {
            if(keep.ContainsKey(e.EventId))continue;
            if(keep.Count>=historyLimit)break;
            keep[e.EventId]=e;
            if(WireJson.Encode(keep.Values.ToArray()).Length>24*1024){keep.Remove(e.EventId);break;}
        }
        return keep.Values.OrderBy(e=>e.EventId).ToArray();
    }
}
