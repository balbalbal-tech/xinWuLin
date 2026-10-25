namespace Jianxia2.BusinessHost.StarterStory;

internal enum GsTaskWordPresence { Missing, InvalidSigned32, Present }
internal sealed record GsTaskWordDiagnostic(int Variable,GsTaskWordPresence Presence,int? SignedValue);

// NEW read-only structural diagnostics, not a proof of origin, a fresh-character
// default, a save migration, or permission to execute any task predicate.
internal sealed class GsTaskSnapshotDiagnostics
{
    internal IReadOnlyList<GsTaskWordDiagnostic> CompletionWords { get; }
    internal IReadOnlyList<GsTaskWordDiagnostic> ActiveSlotWords { get; }
    internal bool HasAllCompletionWords=>CompletionWords.All(x=>x.Presence==GsTaskWordPresence.Present);
    internal bool HasAllActiveSlotWords=>ActiveSlotWords.All(x=>x.Presence==GsTaskWordPresence.Present);
    internal bool HasAllRequiredWords=>HasAllCompletionWords&&HasAllActiveSlotWords;
    private GsTaskSnapshotDiagnostics(IReadOnlyList<GsTaskWordDiagnostic> completion,IReadOnlyList<GsTaskWordDiagnostic> slots)
    {CompletionWords=completion;ActiveSlotWords=slots;}
    internal static GsTaskSnapshotDiagnostics Inspect(IReadOnlyDictionary<int,long> explicitWords)
    {
        ArgumentNullException.ThrowIfNull(explicitWords);
        IReadOnlyList<GsTaskWordDiagnostic> Read(int start,int count)
        {
            var result=new GsTaskWordDiagnostic[count];
            for(int i=0;i<count;i++)
            {
                int key=start+i;
                result[i]=!explicitWords.TryGetValue(key,out long value)?new(key,GsTaskWordPresence.Missing,null):
                    value is <int.MinValue or >int.MaxValue?new(key,GsTaskWordPresence.InvalidSigned32,null):
                    new(key,GsTaskWordPresence.Present,(int)value);
            }
            return Array.AsReadOnly(result);
        }
        // gtask_head: forty completion words; four blocks of ten active-slot
        // words (task IDs, trigger counts, trigger states, extra values).
        return new(Read(GsTaskCompletionBitmap.FirstVariable,GsTaskCompletionBitmap.WordCount),Read(2968,40));
    }
}
