namespace Jianxia2.BusinessHost;
internal sealed partial class New_CanonicalCreatureState
{
    internal int ReadPracticeRespawnDelay()=>SourceDisplayOnly?throw new InvalidOperationException("source_display_respawn_disabled"):runtime.ReadPracticeRespawnDelay();
    internal sealed record PracticeRespawnDue(New_CanonicalCreatureState Owner,object Creation,object Root,uint Frame,int Deadline);
    internal PracticeRespawnDue? CapturePracticeRespawnDue()
    {
        if(SourceDisplayOnly||!live||(ConfiguredSpawn is null?!Jianxia2.Shared.MobileOrdinaryDefinitions.IsCombatPracticeTarget(8,configuration.SpawnId,true,true):Role!=Jianxia2.Shared.MobileConfiguredSpawnRole.CombatMonster)||configuration.PrototypeId!=1183)return null;
        var due=runtime.CapturePracticeRespawnDue();
        return due is null?null:new(this,creation,due.RootLifetime,due.Frame,due.Deadline);
    }
    internal void ValidatePracticeRespawnDue(PracticeRespawnDue expected)
    {
        var current=CapturePracticeRespawnDue();
        if(current is null||!ReferenceEquals(expected.Owner,this)||!ReferenceEquals(current.Creation,expected.Creation)||
            !ReferenceEquals(current.Root,expected.Root)||current.Frame!=expected.Frame||current.Deadline!=expected.Deadline)
            throw new InvalidOperationException("practice_respawn_due_identity_changed");
    }
}
