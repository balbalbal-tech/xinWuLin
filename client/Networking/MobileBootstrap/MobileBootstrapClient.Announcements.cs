using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
    // NEW bounded display-independent retention. Original channel1/flags0 only
    // adds a server chat cache entry; no modal UI or scrolling flags are implied.
    public const int SystemAnnouncementCapacity = 64;
    private readonly List<string> _systemAnnouncements = [];
    private long _systemAnnouncementConnection = -1;
    public IReadOnlyList<string> SystemAnnouncements
    {
        get { AdmitAnnouncementConnection(); return Array.AsReadOnly(_systemAnnouncements.ToArray()); }
    }
    private void AdmitAnnouncementConnection()
    {
        if (_systemAnnouncementConnection != ConnectionGeneration ||
            Phase is MobileBootstrapPhase.Disconnected or MobileBootstrapPhase.Failed || !Connection.Connected)
        {
            _systemAnnouncements.Clear();
            _systemAnnouncementConnection = ConnectionGeneration;
        }
    }
    private void ReceiveSystemAnnouncement(Packet packet)
    {
        string text = MobileWorldCodec.DecodeSystemAnnouncement(packet);
        AdmitAnnouncementConnection();
        if (_systemAnnouncements.Count == SystemAnnouncementCapacity) _systemAnnouncements.RemoveAt(0);
        _systemAnnouncements.Add(text);
    }
}
