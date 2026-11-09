namespace Jianxia2.Shared.ConfiguredWorld;

/// <summary>
/// NEW local, single-threaded UI precondition, not recovered server authorization.
/// Not wired to transport. Invalidate on close, disconnect, map/NPC change or reset.
/// A successful selection is only a received-list ordinal, never a travel permission.
/// </summary>
public sealed class NewMobilePanelSelection
{
    private Guid token;
    private ulong npc;
    private int count;
    public Guid Replace(ulong npcInstance, int receivedButtonCount)
    {
        Invalidate(); // Invalid replacement must also retire the prior panel.
        if (npcInstance == 0 || receivedButtonCount < 0 || receivedButtonCount > 256)
            throw new ArgumentOutOfRangeException(nameof(receivedButtonCount));
        npc = npcInstance;
        count = receivedButtonCount;
        token = Guid.NewGuid();
        return token;
    }
    public bool TryConsume(Guid snapshot, ulong npcInstance, int receivedOrdinal, out int replyOrdinal)
    {
        replyOrdinal = -1;
        if (token == Guid.Empty || snapshot != token || npcInstance != npc || receivedOrdinal < 0 || receivedOrdinal >= count)
            return false;
        replyOrdinal = receivedOrdinal;
        Invalidate();
        return true;
    }
    public void Invalidate() { token = Guid.Empty; npc = 0; count = 0; }
}
