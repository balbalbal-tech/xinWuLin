using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.BusinessHost.OrdinaryGrowth;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.MobileWorldProtocol;
using SourceReply=Jianxia2.BusinessHost.StarterStory.StarterStoryReply;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private bool MobileStarter261Enabled=>MobileManualLevelUpEnabled&&_mobileOptions?.EnableStarter261==true;
    private StarterStoryService? _mobileStarter261=>MobileStarter261Enabled?_starterStory:null;
    private bool AcceptMobileStarter261(Peer peer,bool requested)=>requested&&peer.ManualLevelUpAccepted&&
        MobileStarter261Enabled&&_starterStory is not null;

    private string? MobileStarter261Admission(StarterStoryCaller caller)
    {
        if(!MobileStarter261Enabled||_starterStory is null||!_peers.TryGetValue(caller.OwnerToken,out var peer)||
            !peer.Starter261Accepted||peer.Account!=caller.Account||peer.Character!=caller.CharacterId||
            !_selected.TryGetValue(caller.CharacterId,out long selected)||selected!=peer.Id||
            !_store.State.AdventurePlayers.TryGetValue(caller.CharacterId,out var player)||
            player.CharacterGeneration!=caller.Generation)return "mobile_starter_owner_required";
        if(!AllBusinessSaved)return "starter_existing_save_pending";
        return MobileManualGrowthAdmission(peer,new OrdinaryGrowthCaller(caller.CharacterId,caller.Generation,caller.Account,caller.OwnerToken),true);
    }

    private SourceReply ExecuteMobileStarter261Mutation(Peer peer,StarterStoryMobileCapability capability,bool finishing,Func<SourceReply> execute)
    {
        ArgumentNullException.ThrowIfNull(execute);
        if(!Monitor.IsEntered(_gate)||_mobileGrowthLease is not null||peer.MobileWorld?.PlayerConnection is not{} lease||
            !ReferenceEquals(ValidateMobilePlayerSender(lease),peer))throw new InvalidOperationException("mobile_starter_execution_owner");
        long before=_store.State.AdventurePlayers[lease.Character].Experience;
        // Validate the complete compatibility reward BEFORE service cloning,
        // action application, durable commit or publication. Post-commit checks
        // remain contract assertions, never the first reward admission gate.
        if(_mobileStarter261!.MobileTaskCapability(capability.TaskId,out var current)!="" || current!=capability)
            return new(false,AllBusinessSaved,"mobile_starter_capability_stale",null,[]);
        if(finishing && (before!=0 || capability.FinishExperience!=StarterStoryMobileLegacyProfile.FinishExperience))
            return new(false,AllBusinessSaved,"mobile_starter_reward_domain",null,[]);
        long expected=finishing?checked(before+capability.FinishExperience):before;
        _mobileGrowthLease=lease;
        try
        {
            var result=execute();
            if(_store.WholeTransitionUnpublished||_starterStory?.Faulted==true)
            {EnterMobileGlobalRecovery();return result;}
            if(result.Accepted)
            {
                if(!result.Saved||!AllBusinessSaved||!ReferenceEquals(ValidateMobilePlayerSender(lease),peer)||peer.MobileWorld is not{} scope)
                    throw new InvalidOperationException("mobile_starter_publication_owner");
                long after=_store.State.AdventurePlayers[lease.Character].Experience;
                if(after!=expected)throw new InvalidOperationException("mobile_starter_reward_contract");
                if(after!=before)
                {
                    // NEW cross-version mapping of this actual original reward;
                    // no QuestLog instance or original mobile quest completion is implied.
                    SendMobile(peer,AttributeCodec.Encode(AttributeCodec.CreateMasked(85,scope.Hero,ObjectPropertyType.Hero,[new(22,checked((ulong)after))])));
                }
            }
            return result;
        }
        catch
        {
            if(_store.WholeTransitionUnpublished||_starterStory?.Faulted==true)EnterMobileGlobalRecovery();
            throw;
        }
        finally {_mobileGrowthLease=null;}
    }
}
