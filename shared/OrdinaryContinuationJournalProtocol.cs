using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

// Optional v1 read-only wire projection; not a save format or command contract.
public sealed record OrdinaryContinuationJournalSnapshot(
    [property:JsonRequired] int Version,
    [property:JsonRequired] uint CharacterId,
    [property:JsonRequired] int Generation,
    [property:JsonRequired] long Revision,
    [property:JsonRequired] IReadOnlyList<OrdinaryContinuationJournalRow> Rows);
public sealed record OrdinaryContinuationJournalRow(
    [property:JsonRequired] int TaskId,
    [property:JsonRequired] long AcceptedRevision,
    [property:JsonRequired] string AcceptanceSha256,
    [property:JsonRequired] string Phase,
    [property:JsonRequired] long CompletedRevision,
    [property:JsonRequired] string CompletionSha256,
    [property:JsonRequired] long Experience);

public static class OrdinaryContinuationJournalRules
{
    private static bool Hash(string? value)=>value is {Length:64}&&value.All(c=>char.IsAsciiHexDigit(c)&&!char.IsAsciiLetterUpper(c));
    public static bool Valid(StarterStoryState state)
    {
        if(state.ContinuationJournal is not {} s)return true; // older producer: unknown, not absence of gameplay
        if(s.Version!=1||s.CharacterId==0||s.Generation<1||s.Revision<1||
            s.CharacterId!=state.CharacterId||s.Generation!=state.Generation||s.Revision!=state.Revision||
            s.Rows is null||s.Rows.Count>4||!Quest283StoryRules.Valid(state))return false;
        if((s.Rows.Count==0)!=(state.Quest283 is null))return false;
        int[] ids=[283,293,294,295];long previousCompletion=0;
        for(int i=0;i<s.Rows.Count;i++)
        {
            var r=s.Rows[i];
            if(r is null||r.TaskId!=ids[i]||r.AcceptedRevision<=previousCompletion||r.AcceptedRevision>s.Revision||
                !Hash(r.AcceptanceSha256)||r.Phase is not ("accepted" or "completed"))return false;
            if(r.Phase=="accepted")
            {
                if(i!=s.Rows.Count-1||r.CompletedRevision!=0||r.CompletionSha256!=""||r.Experience!=0)return false;
            }
            else
            {
                if(r.CompletedRevision<=r.AcceptedRevision||r.CompletedRevision>s.Revision||
                    !Hash(r.CompletionSha256)||r.CompletionSha256==r.AcceptanceSha256||
                    r.Experience<0||r.Experience>(r.TaskId==283?500:20))return false;
                previousCompletion=r.CompletedRevision;
            }
            if(i==0&&(state.Quest283 is not {} q||q.Phase!=r.Phase||q.AcceptanceReceiptSha256!=r.AcceptanceSha256||
                q.CompletionReceiptSha256!=r.CompletionSha256||q.CompletionExperience!=r.Experience))return false;
        }
        return true;
    }
}
