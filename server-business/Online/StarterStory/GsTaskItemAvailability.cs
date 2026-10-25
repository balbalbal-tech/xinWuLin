namespace Jianxia2.BusinessHost.StarterStory;

// Native getter projection: unsigned8/unsigned8/unsigned16 source key;
// stack and optional filter fields are signed16 in the count helper.
internal sealed record GsTaskNativeItem(byte Genre,byte Detail,ushort Particular,short Stack,short FilterField);
internal sealed record GsTaskNativeItemRecord(int RecordId,int Location,GsTaskNativeItem? ResolvedItem);
internal sealed record GsTaskItemCountObservation(int? Count,string Status)
{
    internal bool? Meets(int required)=>Count is {} count?count>=required:null;
}

// NEW pure projection of GetItemCount's default-filter count, NOT a host
// inventory adapter, source-state authority, item deletion or task admission.
internal static class GsTaskItemAvailability
{
    internal const int SourceItemRoom=2;
    internal static GsTaskItemCountObservation CountDefault(int genre,int detail,int particular,
        IReadOnlyList<GsTaskNativeItemRecord> explicitRecords,bool traversalComplete)
    {
        ArgumentNullException.ThrowIfNull(explicitRecords);
        if(!traversalComplete)return new(null,"unknown-incomplete-traversal");
        if(explicitRecords.Count>4096)return new(null,"unsupported-projection-budget"); // NEW defensive budget
        var seen=new HashSet<int>();int count=0;
        foreach(var record in explicitRecords)
        {
            if(record is null||record.RecordId<=0||!seen.Add(record.RecordId))return new(null,"invalid-record-traversal");
            if(record.Location!=SourceItemRoom||record.ResolvedItem is not {} item)continue;
            // Compare the raw query integers against zero-extended native keys.
            // Do not truncate query values, translate genre aliases or wildcard -1.
            if(item.Genre!=genre||item.Detail!=detail||item.Particular!=particular)continue;
            try{count=checked(count+(genre==0?1:item.Stack));}
            catch(OverflowException){return new(null,"unsupported-count-overflow");}
        }
        return new(count,"known-default-filter-count");
    }
}
