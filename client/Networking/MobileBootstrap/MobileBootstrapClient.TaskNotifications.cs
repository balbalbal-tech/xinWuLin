using Jianxia2.Shared;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
    public bool EnableTaskValueNotifications { get; }
    private bool _taskNotificationsAccepted;
    private long _taskNotificationConnection = -1, _taskNotificationAuthentication = -1;
    private uint _taskNotificationCharacter;
    private readonly Dictionary<uint, int> _taskNotifications = [];
    public bool TaskValueNotificationsAccepted => _taskNotificationsAccepted && Connection.Connected &&
        _taskNotificationConnection == ConnectionGeneration && _taskNotificationAuthentication == AuthenticationGeneration &&
        Phase is not (MobileBootstrapPhase.Disconnected or MobileBootstrapPhase.Failed);

    // A cache of received requested values only. Missing is unknown, including after reconnect.
    // No full task snapshot, server-current-value assertion, UI or quest callback is implied.
    public bool TryGetReceivedTaskValue(uint key, out int value)
    {
        if (key > ushort.MaxValue) throw new ArgumentOutOfRangeException(nameof(key));
        if (!TaskNotificationPlayerCurrent) { ClearTaskNotifications(); value = default; return false; }
        return _taskNotifications.TryGetValue(key, out value);
    }
    private bool TaskNotificationPlayerCurrent => TaskValueNotificationsAccepted && _selectingCharacter != 0 &&
        _taskNotificationCharacter == _selectingCharacter &&
        Phase is MobileBootstrapPhase.Selecting or MobileBootstrapPhase.Loading or MobileBootstrapPhase.AwaitingEnter or
            MobileBootstrapPhase.InMap or MobileBootstrapPhase.AwaitingLoad;

    private Versioned PrepareTaskNotificationRequest(ushort opcode, Versioned value)
    {
        if (opcode is Op.AuthLogin or Op.AuthRegister && value is AuthRequest auth)
        {
            if (auth.TaskValueNotifications && !EnableTaskValueNotifications)
                throw new InvalidOperationException("mobile_task_notification_not_enabled");
            return auth with { TaskValueNotifications = EnableTaskValueNotifications };
        }
        if (opcode == Op.AuthResume && value is ResumeRequest resume)
        {
            if (resume.TaskValueNotifications && !EnableTaskValueNotifications)
                throw new InvalidOperationException("mobile_task_notification_not_enabled");
            return resume with { TaskValueNotifications = EnableTaskValueNotifications };
        }
        return value;
    }
    private void AcceptTaskNotificationAuthentication(bool accepted)
    {
        _taskNotificationsAccepted = accepted;
        _taskNotificationConnection = ConnectionGeneration;
        _taskNotificationAuthentication = AuthenticationGeneration;
    }
    private void ClearTaskNotifications()
    { _taskNotifications.Clear(); _taskNotificationCharacter = 0; }
    private void RetireTaskNotificationAuthentication()
    { _taskNotificationsAccepted = false; ClearTaskNotifications(); }
    private void ReceiveTaskValueNotification(Packet packet)
    {
        var notification = TaskValueNotificationCodec.Decode(packet);
        // A locally requested retirement may leave an already-written old notification in flight.
        if (EnableTaskValueNotifications && Phase == MobileBootstrapPhase.Leaving) return;
        if (!TaskValueNotificationsAccepted || _selectingCharacter == 0 ||
            Phase is not (MobileBootstrapPhase.Selecting or MobileBootstrapPhase.Loading or MobileBootstrapPhase.AwaitingEnter or
                MobileBootstrapPhase.InMap or MobileBootstrapPhase.AwaitingLoad))
            throw new InvalidDataException("mobile_task_notification_owner_unavailable");
        if (_taskNotificationCharacter != _selectingCharacter)
        { ClearTaskNotifications(); _taskNotificationCharacter = _selectingCharacter; }
        _taskNotifications[notification.Key] = notification.RequestedValue;
    }
}
