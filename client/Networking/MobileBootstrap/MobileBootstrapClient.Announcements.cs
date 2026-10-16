using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
    // NEW bounded display-independent retention. Original channel1/flags0 only
    // adds a server chat cache entry; no modal UI or scrolling flags are implied.
    public const int SystemAnnouncementCapacity = 64;
    private readonly List<MobileSystemAnnouncement> _systemAnnouncements = [];
    private long _systemAnnouncementSequence;
    private long _systemAnnouncementConnection = -1;
    public IReadOnlyList<string> SystemAnnouncements
    {
        get { AdmitAnnouncementConnection(); return Array.AsReadOnly(_systemAnnouncements.Select(entry => entry.Text).ToArray()); }
    }
    public MobileSystemAnnouncementSnapshot SystemAnnouncementSnapshot
    {
        get { AdmitAnnouncementConnection(); return new(_milliseconds(), Array.AsReadOnly(_systemAnnouncements.ToArray())); }
    }
    private void AdmitAnnouncementConnection()
    {
        if (_systemAnnouncementConnection != ConnectionGeneration ||
            Phase is MobileBootstrapPhase.Disconnected or MobileBootstrapPhase.Failed || !Connection.Connected)
        {
            _systemAnnouncements.Clear();
            _systemAnnouncementSequence = 0;
            _systemAnnouncementConnection = ConnectionGeneration;
        }
    }
    private void ReceiveSystemAnnouncement(Packet packet)
    {
        string text = MobileWorldCodec.DecodeSystemAnnouncement(packet);
        AdmitAnnouncementConnection();
        if (_systemAnnouncementSequence == long.MaxValue) throw new InvalidDataException("mobile_announcement_sequence_exhausted");
        if (_systemAnnouncements.Count == SystemAnnouncementCapacity) _systemAnnouncements.RemoveAt(0);
        _systemAnnouncements.Add(new(++_systemAnnouncementSequence, _milliseconds(), text));
    }
}

// Local presentation metadata only; neither value is a wire field.
public sealed record MobileSystemAnnouncement(long Sequence, long ReceivedMilliseconds, string Text);
public sealed record MobileSystemAnnouncementSnapshot(long NowMilliseconds, IReadOnlyList<MobileSystemAnnouncement> Entries);
