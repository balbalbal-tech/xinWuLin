using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
using Jianxia2.Server.GS.PlayerTaskSetter;
using Jianxia2.Server.GS.PlayerTaskStateBinding;
using Jianxia2.Server.GS.WalkStep;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private sealed class MobileBitTaskMemory:IExternal_PlayerCallbackMemory
    {
        private readonly BusinessServer host;private readonly MobilePlayerSenderLease lease;
        private readonly Peer peer;private readonly MobileSelection scope;
        private readonly NewMobileRuntimeRegistry registry;private readonly NewMobileRuntimeHandle runtime;
        private readonly Recovered_PlayerTaskConfiguration configuration;
        internal IExternal_PlayerTaskMissions Missions {get;}
        internal MobileBitTaskMemory(BusinessServer host,MobilePlayerSenderLease lease,Recovered_PlayerTaskConfiguration configuration)
        {
            this.host=host;this.lease=lease;this.configuration=configuration;
            peer=host.ValidateMobilePlayerSender(lease,requireReady:false);scope=peer.MobileWorld!;registry=scope.Registry;runtime=scope.Runtime!;
            Validate();Missions=registry.BindPlayerTaskMissionMapping(runtime);
        }
        private void Validate()
        {
            if(!Monitor.IsEntered(host._gate)||!ReferenceEquals(host.ValidateMobilePlayerSender(lease,requireReady:false),peer)||
                !ReferenceEquals(peer.MobileWorld,scope)||!ReferenceEquals(scope.Registry,registry)||
                !ReferenceEquals(lease.Registry,registry)||!ReferenceEquals(scope.Runtime,runtime)||
                !ReferenceEquals(lease.Runtime,runtime)||!ReferenceEquals(host.MobileTaskConfiguration,configuration))
                throw new InvalidOperationException("mobile_bit_task_owner_stale");
            var p=registry.InspectPlayerBacking(runtime);
            if(!ReferenceEquals(p.PlayerLifetime,lease.PlayerLifetime)||p.PlayerAddress!=lease.PlayerAddress||p.SlotGeneration!=runtime.SlotGeneration)
                throw new InvalidOperationException("mobile_bit_task_lifetime_stale");
            var live=host._store.State.AdventurePlayers[lease.Character];
            if(live.TaskInitializationVersion!=1||live.CharacterGeneration!=lease.CharacterGeneration)
                throw new InvalidOperationException("mobile_bit_task_fresh_policy_required");
        }
        internal void RequireEmptyMissions()
        {
            Validate();
            for(int i=0;i<36;i++)
                if(Missions.Map74401a(checked(lease.PlayerAddress+0x410),0,i)!=0)
                    throw new NotSupportedException("mobile_bit_task_nonempty_mission");
        }
        private ulong Slot=>checked(lease.PlayerAddress+0x68f8+3123*4);
        public uint Read32(ulong address)
        {
            Validate();
            if(address==checked(configuration.Address+3123*8))
                return unchecked((uint)configuration.Recovered_GetAccessAt7ed03c(3123));
            if(address==Slot||address==checked(lease.PlayerAddress+0x2fc))return registry.ReadPlayer32(runtime,address);
            throw new NotSupportedException("mobile_bit_task_read32_domain");
        }
        public ulong Read64(ulong address)
        {
            Validate();
            if(address==checked(lease.PlayerAddress+0x68f8+0x40808))return registry.ReadPlayer64(runtime,address);
            if(address==Recovered_PlayerPreCheckerCallbacks.GlobalVariableGot)return MobileTaskGlobalAddress;
            if(address==MobileTaskGlobalAddress+0x130b20)return MobileTaskNotificationSenderAddress;
            throw new NotSupportedException("mobile_bit_task_read64_domain");
        }
        public void Write32(ulong address,uint value)
        {
            Validate();if(address!=Slot)throw new NotSupportedException("mobile_bit_task_write_domain");
            RequireEmptyMissions();
            var live=host._store.State.AdventurePlayers[lease.Character];long revision=live.Revision;
            int expected=registry.InspectPlayerCurrentTaskValue(runtime,3123);
            // During the Store's unpublished hold the normal authority guard must
            // refuse other work. Only this exact synchronous publication callback
            // validates the captured owner without borrowing that broader authority.
            void ValidatePublication()
            {
                if(!Monitor.IsEntered(host._gate)||host._disposed||host._stop.IsCancellationRequested||peer.Stop.IsCancellationRequested||peer.IsClosing||
                    !host.HasLiveIdentity(peer)||peer.TravelTerminal||lease.Retired||!ReferenceEquals(lease.Host,host)||
                    !host._selected.TryGetValue(lease.Character,out var owner)||owner!=peer.Id||
                    !host._peers.TryGetValue(peer.Id,out var actual)||!ReferenceEquals(actual,peer)||
                    !ReferenceEquals(peer.MobileWorld,scope)||peer.WholeSelectionEpoch!=lease.SelectionEpoch||peer.Character!=lease.Character||
                    !ReferenceEquals(scope.PlayerConnection,lease)||!ReferenceEquals(host._mobilePlayerLinks[lease.Link],lease)||
                    !ReferenceEquals(scope.Registry,registry)||!ReferenceEquals(scope.Runtime,runtime)||
                    !host._store.State.Characters.TryGetValue(lease.Character,out var owned)||owned.Account!=peer.Account||
                    !ReferenceEquals(host._store.State.AdventurePlayers[lease.Character],live)||live.Revision!=revision||
                    live.CharacterGeneration!=lease.CharacterGeneration||live.TaskInitializationVersion!=1||
                    !registry.IsPlayerConnectionCurrent(runtime,lease,lease.Link))
                    throw new InvalidOperationException("mobile_bit_task_publication_stale");
                var p=registry.InspectPlayerBacking(runtime);
                if(!ReferenceEquals(p.PlayerLifetime,lease.PlayerLifetime)||p.PlayerAddress!=lease.PlayerAddress||p.SlotGeneration!=runtime.SlotGeneration)
                    throw new InvalidOperationException("mobile_bit_task_publication_lifetime");
            }
            try
            {
                host._store.CommitMobileBitTask(lease.Character,lease.CharacterGeneration,revision,expected,unchecked((int)value),ValidatePublication);
                Validate(); // No rollback/retry after a committed durable write.
            }
            catch
            {
                // The Store marks an attempted/uncertain replacement or an
                // unpublished durable proposal. Every live mobile peer must see
                // EOF; the generic JSON recovery mode alone keeps sockets open.
                // Definite pre-replace failures retain their existing behavior.
                if(host._store.WholeTransitionUnpublished)host.EnterMobileGlobalRecovery();
                throw;
            }
        }
    }
}
