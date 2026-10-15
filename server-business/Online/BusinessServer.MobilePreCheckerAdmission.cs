using Jianxia2.Server.GS.PlayerTaskStateBinding;
namespace Jianxia2.BusinessHost;

// NEW diagnostic snapshot, never a reusable execution capability or native
// qualification result. A coordinator must re-evaluate the exact live Player.
internal sealed record MobilePlayerPreCheckerAdmission(uint Character,long CharacterGeneration,
    long RegistrationGeneration,IReadOnlyList<string> Missing,IReadOnlyList<string> Undetermined)
{
    internal bool ReadyForCoordinator=>Missing.Count==0&&Undetermined.Count==0;
}
public sealed partial class BusinessServer
{
    internal MobilePlayerPreCheckerAdmission InspectMobilePlayerPreCheckerAdmission(uint character)
    {
        lock(_gate)
        {
            if(!_selected.TryGetValue(character,out long peerId)||!_peers.TryGetValue(peerId,out var peer)||
                peer.MobileWorld is not{PlayerConnection:{} lease,Runtime:{} runtime} scope||scope.Character!=character||
                !TryValidateMobilePlayerSender(lease,out var actual,requireReady:false)||!ReferenceEquals(actual,peer))
                throw new InvalidOperationException("mobile_prechecker_admission_stale_selection");
            var missing=new List<string>();var undetermined=new List<string>();
            if(!scope.Ready)missing.Add("lifecycle:player-not-ready");
            if(MobileTaskConfiguration?.New_LoadPhase!=New_TaskConfigurationLoadPhase.CompletedWithTable)
                missing.Add("provider:loaded-task-configuration");
            int? ReadTask(int key)
            {
                try{return scope.Registry.InspectPlayerCurrentTaskValue(runtime,key);}
                catch(New_PlayerTaskValueUnavailableException e)when(e.Key==key)
                {missing.Add($"task:{key}:{e.Reason}");return null;}
            }
            // WorkA reaches the chat task independently of flag8000. This is
            // only a readiness read; it never runs 9e6a6a or its task setter.
            if(MobileChatConfiguration is not {} chat)missing.Add("provider:loaded-chat-controller-configuration");
            else if(chat.TaskValue!=0 && chat.TaskValue is >=0 and <=65535)
                _=ReadTask(chat.TaskValue);
            // Invalid signed keys produce0 in the original getter; key0 is
            // skipped by the earlier manager-key guard.
            var backing=scope.Registry.InspectPlayerBacking(runtime);
            uint flags=scope.Registry.ReadPlayer32(runtime,backing.PlayerAddress+0x8720c);
            if((flags&0x8000)==0)
            {
                int? countdown=ReadTask(825);
                if(countdown is null)undetermined.Add("task:826:prefix-branch-requires-current-825");
                else if(countdown==0) _=ReadTask(826);
                else undetermined.Add("task:826:future-zero-branch-must-be-rechecked");
                _=ReadTask(2598); // WorkB current-date comparison
                _=ReadTask(2597); // periodic/date-change path required for full enablement
            }
            else undetermined.Add("tasks:flag8000-currently-skips:must-recheck-if-flags-change");
            // Explicit inventory of Host bindings absent in this build. Recovered
            // modules or fresh storage alone are not registered live providers.
            missing.AddRange(new[]{
                "provider:worldset-prerequisites-and-region-player-stage-not-bound",
                "provider:complete-player-lifetime-memory-and-segments-not-bound",
                "provider:native-task-load-and-mission-event-dispatch-not-bound",
                "provider:segment-date-and-global-counters-not-bound-to-player-runner",
                "provider:global-save-event-queues-and-consumer-boundaries-not-bound",
                "provider:player-special-offline-exits-and-native-senders-not-bound"});
            return new(character,lease.CharacterGeneration,lease.RegistrationGeneration,
                missing.AsReadOnly(),undetermined.AsReadOnly());
        }
    }
}
