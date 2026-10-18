namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    internal (object Creation,Jianxia2.Server.GS.WalkStep.OrdinaryNpcInspection Runtime,int DelayFrames) InspectMobileCombatRespawnWait(uint targetUid=28732)
    {
        lock(_gate)
        {
            var entry=_mobileOrdinaryMaps?.Find(8,targetUid)??throw new InvalidOperationException("combat_auto_inspect_target");
            return(entry.CreationIdentity,entry.Creature.InspectRuntime(),entry.Creature.ReadPracticeRespawnDelay());
        }
    }
    // Called once after all accepted-frame map visits and portal completion.
    // Source action6 owns eligibility; this NEW owner rebuild replaces only its
    // unsupported continuation. No wall clock and no player-contact requirement.
    private void CompleteMobileCombatAutomaticRebuild()
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("combat_auto_rebuild_gate");
        if((!MobileCombatPracticeEnabled&&!MobileBladeRootCombatEnabled)||_unpublishedRecoveryRequired||!AllBusinessSaved||_mobileOrdinaryMaps is not{} maps)return;
        var due=maps.ForMap(8).Select(entry=>(Entry:entry,Due:entry.Creature.CapturePracticeRespawnDue()))
            .Where(item=>item.Due is not null).ToArray();
        foreach(var item in due)
        {
            if(!ReferenceEquals(maps.Find(8,item.Entry.Subject.SourceNpcId),item.Entry))continue;
            // Retain the same source deadline/blocked receipt if a real current
            // cast has not yet become terminal. No premature consumption.
            if(MobileCombatReplacementBlocked(item.Entry))continue;
            item.Entry.Creature.ValidatePracticeRespawnDue(item.Due!);
            ReplaceMobileCombatPracticeTarget(item.Entry);
        }
    }
}
