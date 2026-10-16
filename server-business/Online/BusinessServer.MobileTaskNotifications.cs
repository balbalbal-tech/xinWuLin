using Jianxia2.Server.GS.PlayerTaskSetter;
using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // NEW logical function-table entry owned by this Host, not an ELF pointer.
    // The identity of the Host and exact Player registration remain mandatory.
    private const ulong MobileTaskGlobalAddress=0x5441534b10000000;
    private const ulong MobileTaskCenterAddress=0x5441534b20000000;
    private IsolatePreExportScope? _mobileTaskEventScope; // borrowed; each use revalidates the real owner
    private const ulong MobileTaskNotificationSenderAddress=0x5441534b00000001;
    private bool AcceptTaskValueNotifications(Peer peer,bool requested)=>
        requested&&peer.MobileBootstrap&&MobileMetricEnabled&&_mobileOptions?.EnableTaskValueNotifications==true;

    private IExternal_PlayerTaskNativeSender CreateMobileTaskNotificationSender(MobilePlayerSenderLease lease)
        =>new New_PlayerTaskNotificationSender(new MobileTaskNotificationSink(this,lease));

    internal void BindMobileTaskNotificationEventScope(IsolatePreExportScope scope)
    {
        ArgumentNullException.ThrowIfNull(scope);
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed,this);
            if(!MobileMetricEnabled||_mobileTaskEventScope!=null)throw new InvalidOperationException("mobile_task_event_scope_binding");
            if(!scope.InspectOriginalInitialization().Finished)throw new InvalidOperationException("mobile_task_event_scope_incomplete");
            _mobileTaskEventScope=scope;
        }
    }
    // Test-only actual setter entry. Real persisted task2012, real configuration,
    // mission owner and native callback chain; no socket command exposes it.
    internal int SetMobileTaskNotificationForTest(uint character,int requested,int needSync,bool enforceFeatureAdmission=true)
    {
        lock(_gate)
        {
            if(!_selected.TryGetValue(character,out long id)||!_peers.TryGetValue(id,out var peer)||
                peer.MobileWorld?.PlayerConnection is not {} lease)
                throw new InvalidOperationException("mobile_task_test_player_missing");
            if(enforceFeatureAdmission&&needSync!=0&&!peer.TaskValueNotificationsAccepted)throw new NotSupportedException("mobile_task_notification_not_negotiated");
            var configuration=MobileTaskConfiguration??throw new InvalidOperationException("mobile_task_configuration_missing");
            var memory=new MobileChatTaskMemory(this,lease,configuration);
            memory.RequireEmptyMissions();
            var diagnostics=new UnsupportedChatTaskServices();
            var setter=new Recovered_PlayerTaskSetter(memory,configuration,memory.Missions,
                new MobileTaskNotificationEvents(this,lease),diagnostics,CreateMobileTaskNotificationSender(lease));
            return setter.SetSaveVal7e6212(checked(lease.PlayerAddress+0x68f8),2012,requested,needSync,0);
        }
    }
    internal int ReadMobileTaskNotificationForTest(uint character)
    {
        lock(_gate)
        {
            if(!_selected.TryGetValue(character,out long id)||!_peers.TryGetValue(id,out var peer)||
                peer.MobileWorld?.PlayerConnection is not {} lease)
                throw new InvalidOperationException("mobile_task_test_player_missing");
            _=ValidateMobilePlayerSender(lease,requireReady:false);
            return lease.Registry.InspectPlayerCurrentTaskValue(lease.Runtime,2012);
        }
    }
    private sealed class MobileTaskNotificationEvents(BusinessServer host,MobilePlayerSenderLease lease):IExternal_PlayerTaskEvents
    {
        private IsolatePreExportScope? captured;
        public ulong GetCenterD6d65a()
        {
            _=host.ValidateMobilePlayerSender(lease,requireReady:false);
            captured=host._mobileTaskEventScope??throw new NotSupportedException("mobile_task_change_event_owner_unavailable");
            return MobileTaskCenterAddress;
        }
        public void DispatchD6d774(ulong center,ulong owner,string format,string name,int key,int old,int requested)
        {
            _=host.ValidateMobilePlayerSender(lease,requireReady:false);
            if(center!=MobileTaskCenterAddress||owner!=lease.PlayerAddress||format!=Recovered_PlayerTaskSetter.ChangeFormat||
                name!=Recovered_PlayerTaskSetter.ChangeEvent||captured is null||!ReferenceEquals(captured,host._mobileTaskEventScope))
                throw new InvalidOperationException("mobile_task_change_event_identity");
            // The actual native count-zero branch returns before reading any Player
            // script context. This is not a positive-Player Lua callback substitute.
            _=captured.DispatchTaskValueChangeFiltered(key,old,requested);
            _=host.ValidateMobilePlayerSender(lease,requireReady:false);
        }
    }

    private sealed class MobileTaskNotificationSink(BusinessServer host,MobilePlayerSenderLease lease)
        :IExternal_PlayerTaskNotificationSink
    {
        public void SendRequestedTaskValue(ulong capturedSender,int recipient,int key,int requested)
        {
            if(!Monitor.IsEntered(host._gate))throw new InvalidOperationException("mobile_task_notification_host_gate");
            if(capturedSender!=MobileTaskNotificationSenderAddress||recipient!=lease.Link)
                throw new InvalidOperationException("mobile_task_notification_sender_or_recipient");
            // Loading is a valid original send domain. Do not require Ready or AOI.
            Peer peer=host.ValidateMobilePlayerSender(lease,requireReady:false);
            if(peer.IsClosing)throw new InvalidOperationException("mobile_task_notification_closing");
            if(!peer.TaskValueNotificationsAccepted)throw new NotSupportedException("mobile_task_notification_not_negotiated");
            var packet=Jianxia2.Shared.TaskValueNotificationCodec.Encode(checked((uint)key),requested);
            // Queue retains exact ticket, selection stamp and session stamp.
            // No request replay capture and no current-value reread/deduplication.
            peer.Enqueue(Jianxia2.Shared.FrameCodec.Encode(packet.Opcode,packet.Payload));
        }
    }
}
