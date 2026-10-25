
namespace Jianxia2.BusinessHost.StarterStory;

internal sealed record GsTaskCompletionCell(int TaskId,int Variable,int BitOrdinal,uint Mask);
internal enum GsTaskCompletionObservationKind { OutsideSourceDomain, UnknownWord, InvalidWord, KnownIncomplete, KnownComplete }
internal sealed record GsTaskCompletionObservation(GsTaskCompletionObservationKind Kind,GsTaskCompletionCell? Cell,int? SignedWord)
{
    // Unknown/invalid/unmapped is not false and must never authorize a negative predicate.
    internal bool? Completed=>Kind switch
    {GsTaskCompletionObservationKind.KnownComplete=>true,GsTaskCompletionObservationKind.KnownIncomplete=>false,_=>null};
}
internal sealed record GsTaskCompletionBinding(int TaskId,int SourceLine,string SourceOrigin,GsTaskCompletionCell? Cell,
    string MappingStatus,bool CurrentFreshProfileWordInitialized);

// Original tGtTask.tGtTaskID mapping, not a save migration or task-admission rule.
// The 40-word Lua array owns IDs1..1240; main-table row count is NOT a storage size.
internal static class GsTaskCompletionBitmap
{
    internal const int FirstVariable=3008,WordCount=40,BitsPerWord=31,MaximumTaskId=WordCount*BitsPerWord;
    internal static GsTaskCompletionCell? Map(int taskId)
    {
        if(taskId is <1 or >MaximumTaskId)return null;
        int zero=taskId-1,bit=zero%BitsPerWord+1;
        return new(taskId,FirstVariable+zero/BitsPerWord,bit,1u<<(bit-1));
    }
    // Native GetSaveVal reads signed32; GetBit extracts the ordinal's low bit.
    // Caller must supply authoritative owned state. Missing dictionary entries
    // remain unknown, even though native constructor-time storage was zeroed.
    internal static GsTaskCompletionObservation Observe(int taskId,IReadOnlyDictionary<int,long> authoritativeWords)
    {
        ArgumentNullException.ThrowIfNull(authoritativeWords);
        var cell=Map(taskId);
        if(cell is null)return new(GsTaskCompletionObservationKind.OutsideSourceDomain,null,null);
        if(!authoritativeWords.TryGetValue(cell.Variable,out long value))return new(GsTaskCompletionObservationKind.UnknownWord,cell,null);
        if(value is <int.MinValue or >int.MaxValue)return new(GsTaskCompletionObservationKind.InvalidWord,cell,null);
        int word=(int)value;
        return new((unchecked((uint)word)&cell.Mask)!=0?GsTaskCompletionObservationKind.KnownComplete:GsTaskCompletionObservationKind.KnownIncomplete,cell,word);
    }
    // Read-only source configuration view. The profile flag describes the declared
    // fresh onboarding key set, never initialization of a particular saved actor.
    internal static IReadOnlyList<GsTaskCompletionBinding> Project(IReadOnlyList<GsTaskSourceRow> mainRows,
        IReadOnlyCollection<int> freshProfileVariables)
    {
        ArgumentNullException.ThrowIfNull(mainRows);ArgumentNullException.ThrowIfNull(freshProfileVariables);
        if(mainRows.Count>4096)throw new InvalidDataException("task_bitmap_projection_budget");
        var initialized=freshProfileVariables.ToHashSet();
        var result=new List<GsTaskCompletionBinding>(mainRows.Count);
        foreach(var row in mainRows)
        {
            if(row.Table!="main")throw new InvalidDataException("task_bitmap_projection_table");
            var cell=Map(row.Id);
            result.Add(new(row.Id,row.Line,row.Origin,cell,cell is null?"outside-pinned-40-word-source-map":"mapped-source-cell",
                cell is not null&&initialized.Contains(cell.Variable)));
        }
        return result.AsReadOnly();
    }
}
