namespace Jianxia2.Client.Business;

// Local reading preference only. A remembered ID is never a task fact or authority.
public sealed class NewRecordedQuestJournalSelection
{
    uint? preferred;
    public uint? Selected { get; private set; }

    public void Present(IEnumerable<uint>? confirmedIds)
    {
        if (confirmedIds is null)
        {
            Selected = null;
            return;
        }
        var ids = confirmedIds.ToArray();
        Selected = preferred is uint id && ids.Contains(id) ? id : ids.Cast<uint?>().FirstOrDefault();
        preferred = Selected;
    }

    public void Select(uint id, IEnumerable<uint> confirmedIds)
    {
        if (confirmedIds.Contains(id)) preferred = Selected = id;
    }

    public void Clear() => preferred = Selected = null;
}
