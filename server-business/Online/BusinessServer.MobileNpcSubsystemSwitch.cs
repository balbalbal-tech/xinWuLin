using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private RecoveredNormalSubsystemSwitch? _mobileNpcTalkSubsystemSwitch;
    private bool _mobileNpcTalkSubsystemInitializing;

    // Explicit integration-domain installation; the normal Host does not create
    // a synthetic switch word or load a new script VM implicitly.
    internal NormalSubsystemInitializationReceipt InitializeMobileNpcTalkSubsystemSwitch(
        string directory,New_FreshTaskGlobalValues globals,Action<byte[]> print)
    {
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed,this);
            if(_mobileOptions?.EnableNpcDialogueTest!=true||!MobileBoundedPortalLifetimeEnabled)
                throw new NotSupportedException("mobile_original_npc_talk_test_domain_required");
            if(_mobileNpcTalkSubsystemSwitch is not null||_mobileNpcTalkSubsystemInitializing)
                throw new InvalidOperationException("npc_talk_subsystem_install_repeated");
            _mobileNpcTalkSubsystemInitializing=true;
            RecoveredNormalSubsystemSwitch? candidate=null;
            try
            {
                candidate=RecoveredNormalSubsystemSwitch.Create(directory,globals,print);
                var receipt=candidate.Initialize();
                ObjectDisposedException.ThrowIf(_disposed,this);
                _mobileNpcTalkSubsystemSwitch=candidate;candidate=null;
                return receipt;
            }
            finally{_mobileNpcTalkSubsystemInitializing=false;candidate?.Dispose();}
        }
    }
    internal int ReadMobileNpcTalkSubSystemOpen(IsolatePreExportScope scope,MobilePlayerSenderLease lease,int index)
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("npc_talk_subsystem_host_gate");
        _=ValidateMobilePlayerSender(lease);
        if(!ReferenceEquals(scope,_mobileTaskEventScope))throw new InvalidOperationException("npc_talk_subsystem_scope");
        int player=lease.Registry.InspectPlayerBacking(lease.Runtime).PlayerPoolIndex;
        _=scope.RequireNpcTalkPlayer(player,NpcTalkPhase.TargetMain,0);
        int value=(_mobileNpcTalkSubsystemSwitch??throw new NotSupportedException("npc_talk_subsystem_owner_unavailable")).Read(index);
        _=scope.RequireNpcTalkPlayer(player,NpcTalkPhase.TargetMain,0);
        _=ValidateMobilePlayerSender(lease);
        return value;
    }
}
