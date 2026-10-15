using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
using Jianxia2.Server.GS.PlayerPreCheckerLeaves;
using Jianxia2.Server.GS.PlayerTaskSetter;
using Jianxia2.Server.GS.PlayerTaskStateBinding;
using Jianxia2.Server.GS.WalkStep;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private Recovered_PlayerPreCheckerLeaves CreateMobileChatTaskLeaves(MobilePlayerSenderLease lease)
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("mobile_chat_host_gate_required");
        var configuration=MobileTaskConfiguration??throw new InvalidOperationException("mobile_task_configuration_missing");
        var chat=MobileChatConfiguration??throw new InvalidOperationException("mobile_chat_configuration_missing");
        var binding=new MobileChatTaskMemory(this,lease,configuration);
        // NEW finite-domain admission, before the original leaf. This is not a
        // substitute for its subsequent fresh configuration/task/mission reads.
        if(chat.TaskValue!=2012||configuration.Recovered_GetAccessAt7ed03c(2012)!=0)
            throw new NotSupportedException("mobile_chat_task_configuration_domain");
        binding.RequireEmptyMissions();
        var unsupported=new UnsupportedChatTaskServices();
        return new(new NewMobileChatControllerMemory(binding,chat),configuration,binding.Missions,
            unsupported,unsupported,unsupported);
    }
    private sealed class MobileChatTaskMemory:IExternal_PlayerCallbackMemory
    {
        private readonly BusinessServer host;private readonly MobilePlayerSenderLease lease;
        private readonly Peer peer;private readonly MobileSelection scope;
        private readonly NewMobileRuntimeRegistry registry;private readonly NewMobileRuntimeHandle runtime;
        private readonly Recovered_PlayerTaskConfiguration configuration;
        internal IExternal_PlayerTaskMissions Missions {get;}
        internal MobileChatTaskMemory(BusinessServer host,MobilePlayerSenderLease lease,Recovered_PlayerTaskConfiguration configuration)
        {
            this.host=host;this.lease=lease;this.configuration=configuration;
            peer=host.ValidateMobilePlayerSender(lease);scope=peer.MobileWorld!;registry=scope.Registry;runtime=scope.Runtime!;
            Validate();Missions=registry.BindPlayerTaskMissionMapping(runtime);
        }
        private void Validate()
        {
            if(!Monitor.IsEntered(host._gate)||!ReferenceEquals(host.ValidateMobilePlayerSender(lease),peer)||
                !ReferenceEquals(peer.MobileWorld,scope)||!ReferenceEquals(scope.Registry,registry)||
                !ReferenceEquals(lease.Registry,registry)||!ReferenceEquals(scope.Runtime,runtime)||
                !ReferenceEquals(lease.Runtime,runtime)||!ReferenceEquals(host.MobileTaskConfiguration,configuration))
                throw new InvalidOperationException("mobile_chat_task_owner_stale");
            var p=registry.InspectPlayerBacking(runtime);
            if(!ReferenceEquals(p.PlayerLifetime,lease.PlayerLifetime)||p.PlayerAddress!=lease.PlayerAddress||p.SlotGeneration!=runtime.SlotGeneration)
                throw new InvalidOperationException("mobile_chat_task_lifetime_stale");
            var live=host._store.State.AdventurePlayers[lease.Character];
            if(live.TaskInitializationVersion!=1||live.CharacterGeneration!=lease.CharacterGeneration)
                throw new InvalidOperationException("mobile_chat_task_fresh_policy_required");
        }
        internal void RequireEmptyMissions()
        {
            Validate();
            for(int i=0;i<36;i++)
                if(Missions.Map74401a(checked(lease.PlayerAddress+0x410),0,i)!=0)
                    throw new NotSupportedException("mobile_chat_task_nonempty_mission");
        }
        private ulong Slot=>checked(lease.PlayerAddress+0x68f8+2012*4);
        public uint Read32(ulong address)
        {
            Validate();
            if(address==checked(configuration.Address+2012*8))
                return unchecked((uint)configuration.Recovered_GetAccessAt7ed03c(2012));
            if(address==Slot||address==checked(lease.PlayerAddress+0x2fc))return registry.ReadPlayer32(runtime,address);
            throw new NotSupportedException("mobile_chat_task_read32_domain");
        }
        public ulong Read64(ulong address)
        {
            Validate();
            if(address==checked(lease.PlayerAddress+0x68f8+0x40808))return registry.ReadPlayer64(runtime,address);
            throw new NotSupportedException("mobile_chat_task_read64_domain");
        }
        public void Write32(ulong address,uint value)
        {
            Validate();if(address!=Slot)throw new NotSupportedException("mobile_chat_task_write_domain");
            RequireEmptyMissions();
            var live=host._store.State.AdventurePlayers[lease.Character];long revision=live.Revision;
            int expected=registry.InspectPlayerCurrentTaskValue(runtime,2012);
            // During the Store's unpublished hold the normal authority guard must
            // refuse other work. Only this exact synchronous publication callback
            // validates the captured owner without borrowing that broader authority.
            void ValidatePublication()
            {
                if(!Monitor.IsEntered(host._gate)||host._disposed||host._stop.IsCancellationRequested||peer.Stop.IsCancellationRequested||peer.IsClosing||
                    !host.HasLiveIdentity(peer)||peer.TravelTerminal||lease.Retired||!ReferenceEquals(lease.Host,host)||
                    !host._selected.TryGetValue(lease.Character,out var owner)||owner!=peer.Id||
                    !host._peers.TryGetValue(peer.Id,out var actual)||!ReferenceEquals(actual,peer)||
                    !ReferenceEquals(peer.MobileWorld,scope)||!scope.Ready||peer.WholeSelectionEpoch!=lease.SelectionEpoch||peer.Character!=lease.Character||
                    !ReferenceEquals(scope.PlayerConnection,lease)||!ReferenceEquals(host._mobilePlayerLinks[lease.Link],lease)||
                    !ReferenceEquals(scope.Registry,registry)||!ReferenceEquals(scope.Runtime,runtime)||
                    !host._store.State.Characters.TryGetValue(lease.Character,out var owned)||owned.Account!=peer.Account||
                    !ReferenceEquals(host._store.State.AdventurePlayers[lease.Character],live)||live.Revision!=revision||
                    live.CharacterGeneration!=lease.CharacterGeneration||live.TaskInitializationVersion!=1||
                    !registry.IsPlayerConnectionCurrent(runtime,lease,lease.Link))
                    throw new InvalidOperationException("mobile_chat_task_publication_stale");
                var p=registry.InspectPlayerBacking(runtime);
                if(!ReferenceEquals(p.PlayerLifetime,lease.PlayerLifetime)||p.PlayerAddress!=lease.PlayerAddress||p.SlotGeneration!=runtime.SlotGeneration)
                    throw new InvalidOperationException("mobile_chat_task_publication_lifetime");
            }
            host._store.CommitMobileChatTask(lease.Character,lease.CharacterGeneration,revision,expected,unchecked((int)value),ValidatePublication);
            Validate(); // No rollback/retry after a committed durable write.
        }
    }
    private sealed class UnsupportedChatTaskServices:IExternal_PlayerTaskEvents,IExternal_PlayerTaskDiagnostics,IExternal_PlayerTaskNativeSender
    {
        public ulong GetCenterD6d65a()=>throw new NotSupportedException("chat_needSync_must_be_zero");
        public void DispatchD6d774(ulong center,ulong owner,string format,string name,int key,int old,int requested)=>throw new NotSupportedException("chat_event_unavailable");
        public void LogF6029c(int level,string message)=>throw new NotSupportedException("chat_access_mismatch_outside_admission");
        public void Diagnostic8d5b38(int kind,string message)=>throw new NotSupportedException("chat_diagnostic_unavailable");
        public void Invoke(ulong sender,int recipient,ReadOnlySpan<byte> packet)=>throw new NotSupportedException("chat_native_sender_unavailable");
    }
}
