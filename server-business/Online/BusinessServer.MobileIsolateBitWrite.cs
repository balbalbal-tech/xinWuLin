using Jianxia2.BusinessScripts;
using Jianxia2.Server.GS.PlayerTaskSetter;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    // Server-only fixed original Lua function, borrowed from the actual baseHandler
    // VM. No new C2S task command or general positive-Player runner is exposed.
    internal void WriteMobileIsolateBitTask(MobilePlayerSenderLease lease,IsolatePreExportScope isolate,int bitIndex,int value)
    {
        lock(_gate)
        {
            var peer=ValidateMobilePlayerSender(lease,requireReady:false);
            if(!peer.TaskValueNotificationsAccepted)throw new NotSupportedException("mobile_task_notification_not_negotiated");
            if(bitIndex!=2||value is not (0 or 1)||!ReferenceEquals(isolate,_mobileTaskEventScope))
                throw new NotSupportedException("mobile_bit_task_scope_or_function_domain");
            var selection=peer.MobileWorld!;var runtime=selection.Runtime!;
            int index=lease.Registry.InspectPlayerBacking(runtime).PlayerPoolIndex;
            var configuration=MobileTaskConfiguration??throw new InvalidOperationException("mobile_task_configuration_missing");
            if(configuration.Recovered_GetAccessAt7ed03c(3123)!=11)
                throw new NotSupportedException("mobile_bit_task_source_access_changed");
            var memory=new MobileBitTaskMemory(this,lease,configuration);
            memory.RequireEmptyMissions();
            void Validate(int callbackPlayer)
            {
                if(callbackPlayer!=index||!ReferenceEquals(ValidateMobilePlayerSender(lease,requireReady:false),peer)||
                    !ReferenceEquals(peer.MobileWorld,selection)||!ReferenceEquals(selection.Runtime,runtime)||
                    !ReferenceEquals(isolate,_mobileTaskEventScope))
                    throw new InvalidOperationException("mobile_bit_task_callback_owner");
                var actual=lease.Registry.InspectPlayerBacking(runtime);
                if(!ReferenceEquals(actual.PlayerLifetime,lease.PlayerLifetime)||actual.PlayerAddress!=lease.PlayerAddress||actual.PlayerPoolIndex!=index)
                    throw new InvalidOperationException("mobile_bit_task_callback_player");
            }
            int Read(int key,int callbackPlayer)
            {
                Validate(callbackPlayer);
                if(key!=3123)throw new NotSupportedException("mobile_bit_task_read_key");
                int result=lease.Registry.InspectPlayerCurrentTaskValue(runtime,key);
                Validate(callbackPlayer);return result;
            }
            void Write(int key,int requested,int access,int callbackPlayer)
            {
                Validate(callbackPlayer);
                if(key!=3123||access!=11)throw new NotSupportedException("mobile_bit_task_write_contract");
                var setter=new Recovered_PlayerTaskSetter(memory,configuration,memory.Missions,
                    new MobileBitTaskEvents(this,lease,isolate),new UnsupportedChatTaskServices(),CreateMobileTaskNotificationSender(lease));
                _=setter.SetSaveVal7e6212(checked(lease.PlayerAddress+0x68f8),key,requested,1,access);
                Validate(callbackPlayer);
            }
            Validate(index);
            isolate.WriteCurrentPlayerBit(index,bitIndex,value,lease,Read,Write);
            Validate(index);
        }
    }
    private sealed class MobileBitTaskEvents(BusinessServer host,MobilePlayerSenderLease lease,IsolatePreExportScope scope):IExternal_PlayerTaskEvents
    {
        public ulong GetCenterD6d65a()
        {
            _=host.ValidateMobilePlayerSender(lease,requireReady:false);
            if(!ReferenceEquals(scope,host._mobileTaskEventScope))throw new InvalidOperationException("mobile_bit_task_center_owner");
            return MobileTaskCenterAddress;
        }
        public void DispatchD6d774(ulong center,ulong owner,string format,string name,int key,int oldValue,int requested)
        {
            _=host.ValidateMobilePlayerSender(lease,requireReady:false);
            if(center!=MobileTaskCenterAddress||owner!=lease.PlayerAddress||key!=3123||
                format!=Recovered_PlayerTaskSetter.ChangeFormat||name!=Recovered_PlayerTaskSetter.ChangeEvent||
                !ReferenceEquals(scope,host._mobileTaskEventScope))
                throw new InvalidOperationException("mobile_bit_task_event_contract");
            _=scope.DispatchTaskValueChangeFromBitWrite(lease,key,oldValue,requested);
            _=host.ValidateMobilePlayerSender(lease,requireReady:false);
        }
    }
}
