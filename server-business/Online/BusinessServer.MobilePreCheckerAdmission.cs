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
                try{return _mobileRegistry!.InspectPlayerCurrentTaskValue(runtime,key);}
                catch(New_PlayerTaskValueUnavailableException e)when(e.Key==key)
                {missing.Add($"task:{key}:{e.Reason}");return null;}
            }
            var backing=_mobileRegistry!.InspectPlayerBacking(runtime);
            uint flags=_mobileRegistry.ReadPlayer32(runtime,backing.PlayerAddress+0x8720c);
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
