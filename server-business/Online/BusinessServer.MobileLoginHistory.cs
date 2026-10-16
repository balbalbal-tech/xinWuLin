using Jianxia2.Server.GS.WalkStep;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    // Runs after actual Prepare and all existing bind/pre-publication test hooks.
    // No object is sent here. The caller publishes only after this durable boundary.
    private bool CommitMobileLoginHistory(Peer peer,MobileSelection scope,NewMobileRuntimeRegistry registry,NewMobileRuntimeHandle runtime)
    {
        if(!Monitor.IsEntered(_gate)||peer.TokenHash is null||!_tickets.TryGetValue(peer.TokenHash,out var ticket)||
            ticket.Revoked||ticket.Account!=peer.Account||ticket.Expires<=Now||!MobileAuthority(peer))
            throw new InvalidOperationException("mobile_login_history_ticket");
        long generation=runtime.Input.CharacterGeneration;
        if(ticket.MobileLoginHistories.TryGetValue(scope.Character,out var existing))
        {
            if(existing.CharacterGeneration!=generation)throw new InvalidOperationException("mobile_login_history_ticket_generation_changed");
            registry.BindPlayerLoginHistory(runtime,existing.Previous,existing.Current);
            return false;
        }
        var admission=_store.PrepareMobileLoginHistory(scope.Character,generation,_time.GetUtcNow().ToUnixTimeSeconds());
        ticket.MobileLoginHistories.EnsureCapacity(ticket.MobileLoginHistories.Count+1);
        registry.BindPlayerLoginHistory(runtime,admission.Previous,admission.Current);
        _store.CommitMobileLoginHistory(scope.Character,admission);
        ticket.MobileLoginHistories.Add(scope.Character,admission);
        return true;
        // Publish still belongs to the caller. A later unexpected failure cannot
        // roll back an already replaced file and must not be reported as rollback.
    }
    internal int ReadMobileLastLoginTime(MobilePlayerSenderLease lease)
    {
        lock(_gate)
        {
            var peer=ValidateMobilePlayerSender(lease);var scope=peer.MobileWorld!;
            int result=scope.Registry.ReadPlayerLastLoginTime(scope.Runtime!);
            if(!ReferenceEquals(ValidateMobilePlayerSender(lease),peer)||!ReferenceEquals(peer.MobileWorld,scope))
                throw new InvalidOperationException("mobile_login_history_owner_retired");
            return result;
        }
    }
}
