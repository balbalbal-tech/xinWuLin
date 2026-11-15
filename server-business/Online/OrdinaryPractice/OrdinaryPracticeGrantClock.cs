using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Quest283Transactions;
using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost.OrdinaryPractice;
internal static class OrdinaryPracticeGrantClock
{
    // Independent of rabbit promotion: raw-basic first-ten owners must also reject
    // a forged grant sharing any existing producer's real player or actor revision.
    internal static void RequireDistinct(StoredAdventurePlayer p,LearningActor a,StoredActiveSkillOwner s,StoredPracticeGrant grant)
        =>RequireDistinctCuts(p,a,s,grant.ExpectedPlayerRevision,grant.ExpectedActorRevision,0);
    internal static void RequireUpgrade36Distinct(StoredAdventurePlayer p,LearningActor a,StoredActiveSkillOwner s,OrdinaryCombat.StoredOrdinary36Upgrade receipt)
        =>RequireDistinctCuts(p,a,s,receipt.ExpectedPlayerRevision,receipt.ExpectedActorRevision,1);
    internal static void RequireSparringDistinct(StoredAdventurePlayer p,LearningActor a,StoredActiveSkillOwner? s,long playerCut,long actorCut)
        =>RequireDistinctCuts(p,a,s,playerCut,actorCut,2);
    internal static void RequireBandageUseDistinct(StoredAdventurePlayer p,LearningActor a,StoredActiveSkillOwner? s,long playerCut,long actorCut)
        =>RequireDistinctCuts(p,a,s,playerCut,actorCut,3);
    internal static void RequireRetaliationDistinct(StoredAdventurePlayer p,LearningActor a,StoredActiveSkillOwner? s,long playerCut,long actorCut)
        =>RequireDistinctCuts(p,a,s,playerCut,actorCut,4);
    internal static void RequireLethalDistinct(StoredAdventurePlayer p,LearningActor a,StoredActiveSkillOwner? s,long playerCut,long actorCut)
        =>RequireDistinctCuts(p,a,s,playerCut,actorCut,5);
    internal static void RequireLoafDiscardDistinct(StoredAdventurePlayer p,LearningActor a,StoredActiveSkillOwner? s,long playerCut,long actorCut)
        =>RequireDistinctCuts(p,a,s,playerCut,actorCut,6);
    private static void RequireDistinctCuts(StoredAdventurePlayer p,LearningActor a,StoredActiveSkillOwner? s,long playerCut,long actorCut,int family)
    {
        var knownPlayerChanges = (p.NoviceHunting?.Acceptances.Values.AsEnumerable()??[]).Concat(p.NoviceHunting?.Completions.Values.Select(q => q.Revision)??[])
            .Concat(p.NoviceHunting?.Rabbits.Where(r => r.PickupRevision > 0).Select(r => r.PickupRevision)??[])
            .Concat((p.OrdinaryGrowth?.Receipts ?? []).Select(g => checked(g.ExpectedPlayerRevision + 1)))
            .Concat((p.OrdinaryGrowth?.Receipts ?? []).Where(g => g.Timer.Completed).Select(g => g.Timer.CompletedPlayerRevision))
            .Concat((p.OrdinaryCrafting?.Receipts ?? []).Select(r => checked(r.ExpectedPlayerRevision + 1)))
            .Concat((p.OrdinaryCrafting?.Receipts ?? []).Where(r => r.Status != "pending").Select(r => r.TerminalPlayerRevision))
            .Concat((p.OrdinaryStorage?.Receipts ?? []).Select(r => checked(r.ExpectedPlayerRevision + 1)))
            .Concat(new[] { p.HeadgearUse is { } hat ? checked(hat.ExpectedPlayerRevision + 1) : 0,
                p.OrdinaryProgression is { } progression ? checked(progression.ExpectedPlayerRevision + 1) : 0,
                p.OrdinaryStorage?.AdoptionRevision ?? 0,
                s?.SecondLesson is{} lesson?checked(lesson.Receipt.ExpectedPlayerRevision+1):0 });
        var knownActorChanges = (p.OrdinaryGrowth?.Receipts ?? []).Select(g => checked(g.ExpectedActorRevision + 1))
            .Concat((p.OrdinaryGrowth?.Receipts ?? []).Where(g => g.Timer.Completed).Select(g => g.Timer.CompletedActorRevision))
            .Concat((p.OrdinaryCrafting?.Receipts ?? []).Select(r => checked(r.ExpectedActorRevision + 1)))
            .Concat((p.OrdinaryCrafting?.Receipts ?? []).Where(r => r.Status != "pending").Select(r => r.TerminalActorRevision))
            .Concat((p.OrdinaryStorage?.Receipts ?? []).Select(r => checked(r.ExpectedActorRevision + 1)))
            .Concat(new[] { p.HeadgearUse is { } headgear ? checked(headgear.ExpectedActorRevision + 1) : 0,
                p.OrdinaryProgression is { } profile ? checked(profile.ExpectedActorRevision + 1) : 0,
                s?.SecondLesson is{} second?checked(second.Receipt.ExpectedActorRevision+1):0 });
        knownPlayerChanges = knownPlayerChanges.Concat(Quest283SkillCompatibility.Receipts(p).Select(q => q.PlayerRevision));
        knownActorChanges = knownActorChanges.Concat(Quest283SkillCompatibility.Receipts(p).Select(q => q.ActorRevision));
        knownPlayerChanges=knownPlayerChanges.Concat(OrdinaryCrafting.OrdinaryCraftingRestHistory.PlayerChanges(p));
        knownActorChanges=knownActorChanges.Concat(OrdinaryCrafting.OrdinaryCraftingRestHistory.ActorChanges(p));
        knownPlayerChanges=knownPlayerChanges.Concat((p.HeadgearFocus?.Receipts??[]).Select(r=>r.PlayerRevisionAfter));
        knownActorChanges=knownActorChanges.Concat((p.HeadgearFocus?.Receipts??[]).Select(r=>r.ActorRevisionAfter));
        if(p.Ordinary35Upgrade is{} upgrade)
        {
            knownPlayerChanges=knownPlayerChanges.Append(checked(upgrade.ExpectedPlayerRevision+1));
            knownActorChanges=knownActorChanges.Append(checked(upgrade.ExpectedActorRevision+1));
        }
        if(family!=1&&p.Ordinary36Upgrade is{} secondUpgrade)
        {knownPlayerChanges=knownPlayerChanges.Append(checked(secondUpgrade.ExpectedPlayerRevision+1));knownActorChanges=knownActorChanges.Append(checked(secondUpgrade.ExpectedActorRevision+1));}
        if(family!=0&&p.OrdinaryPractice?.Grant is{} priorGrant)
        {knownPlayerChanges=knownPlayerChanges.Append(checked(priorGrant.ExpectedPlayerRevision+1));knownActorChanges=knownActorChanges.Append(checked(priorGrant.ExpectedActorRevision+1));}
        knownActorChanges=knownActorChanges.Concat((a.CashHistory?.Receipts??[]).Select(x=>x.Change.ActorRevisionAfter));
        knownPlayerChanges=knownPlayerChanges.Concat((p.BandageDiscards?.Receipts??[]).Select(r=>checked(r.Command.ExpectedPlayerRevision+1)));
        knownActorChanges=knownActorChanges.Concat((p.BandageDiscards?.Receipts??[]).Select(r=>checked(r.Command.ExpectedActorRevision+1)));
        knownPlayerChanges=knownPlayerChanges.Concat((p.OrdinaryPractice?.Rounds??[]).SelectMany(r=>new[]{checked(r.ExpectedPlayerRevision+1)}.Concat(r.Hits.Select(h=>checked(h.ExpectedPlayerRevision+1))).Concat((r.SkillTimeline?.Impacts??[]).Select(h=>checked(h.ExpectedPlayerRevision+1)))));
        knownActorChanges=knownActorChanges.Concat((p.OrdinaryPractice?.Rounds??[]).SelectMany(r=>new[]{checked(r.ExpectedActorRevision+1)}.Concat(r.Hits.Select(h=>checked(h.ExpectedActorRevision+1))).Concat((r.SkillTimeline?.Impacts??[]).Select(h=>checked(h.ExpectedActorRevision+1)))));
        knownPlayerChanges=knownPlayerChanges.Concat((p.OrdinaryStorage?.BagMoves?.Receipts??[]).Select(r=>checked(r.Command.ExpectedPlayerRevision+1)));
        knownActorChanges=knownActorChanges.Concat((p.OrdinaryStorage?.BagMoves?.Receipts??[]).Select(r=>checked(r.Command.ExpectedActorRevision+1)));
        knownPlayerChanges=knownPlayerChanges.Concat((p.OrdinaryStorage?.EmptyMoves?.Receipts??[]).Select(r=>checked(r.Command.ExpectedPlayerRevision+1)));
        knownActorChanges=knownActorChanges.Concat((p.OrdinaryStorage?.EmptyMoves?.Receipts??[]).Select(r=>checked(r.Command.ExpectedActorRevision+1)));
        knownPlayerChanges=knownPlayerChanges.Concat((s?.Whole?.Casts.SelectMany(c=>c.Events).Select(e=>e.PlayerRevision)??[]));
        knownActorChanges=knownActorChanges.Concat((s?.Whole?.Casts.SelectMany(c=>new[]{c.RabbitAdmissionActorRevision,c.PracticeAdmissionActorRevision,c.HeadgearFocus is{} f?checked(f.ActorRevision+1):0})??[]));
        if(p.NoviceHunting?.Combat is{} combat)
        {knownPlayerChanges=knownPlayerChanges.Concat(combat.Receipts.Select(x=>x.Revisions.PlayerAfter));knownActorChanges=knownActorChanges.Concat(combat.Receipts.Select(x=>x.Revisions.ActorAfter));}
        knownPlayerChanges=knownPlayerChanges.Concat((s is null?Array.Empty<StoredOrdinaryDummyRenewal>():OrdinaryDummyRenewalPolicy.Receipts(s)).Select(r=>checked(r.Intent.ExpectedPlayerRevision+1)))
            .Concat(OrdinaryGasRecoveryPolicy.Receipts(s?.GasRecoveries).Select(r=>checked(r.Intent.ExpectedPlayerRevision+1)))
            .Concat(s?.EarlyGasRecovery is{} earlyP?new[]{checked(earlyP.Intent.ExpectedPlayerRevision+1)}:Array.Empty<long>());
        knownActorChanges=knownActorChanges.Concat((s is null?Array.Empty<StoredOrdinaryDummyRenewal>():OrdinaryDummyRenewalPolicy.Receipts(s)).Select(r=>checked(r.Intent.ExpectedActorRevision+1)))
            .Concat(OrdinaryGasRecoveryPolicy.Receipts(s?.GasRecoveries).Select(r=>checked(r.Intent.ExpectedActorRevision+1)))
            .Concat(s?.EarlyGasRecovery is{} earlyA?new[]{checked(earlyA.Intent.ExpectedActorRevision+1)}:Array.Empty<long>());
        knownPlayerChanges=knownPlayerChanges.Concat(new[]{s?.OrdinaryTraining is{} first?checked(first.ExpectedPlayerRevision+1):0})
            .Concat(p.StarterTown?.Acceptances.Values.AsEnumerable()??[]).Concat(p.StarterTown?.Completions.Values.Select(x=>x.PlayerRevision)??[])
            .Concat(p.StarterTown?.TeamEvents.Select(x=>x.PlayerRevision)??[]).Append(p.StarterTown?.TeacherVisitRevision??0);
        knownActorChanges=knownActorChanges.Append(s?.OrdinaryTraining is{} firstActor?checked(firstActor.ExpectedActorRevision+1):0);
        if(family!=3)
        {knownPlayerChanges=knownPlayerChanges.Concat((p.BandageUses?.Receipts??[]).Select(x=>checked(x.Command.ExpectedPlayerRevision+1)));knownActorChanges=knownActorChanges.Concat((p.BandageUses?.Receipts??[]).Select(x=>checked(x.Command.ExpectedActorRevision+1)));}
        if(family!=2)
        {knownPlayerChanges=knownPlayerChanges.Concat(OrdinarySparring.OrdinarySparringPolicy.Changes(p).Select(x=>x.Player));knownActorChanges=knownActorChanges.Concat(OrdinarySparring.OrdinarySparringPolicy.Changes(p).Select(x=>x.Actor));}
        if(family!=4)
        {knownPlayerChanges=knownPlayerChanges.Concat(OrdinaryRetaliation.OrdinaryRetaliationPrefix.Cuts(p.Retaliation).Select(x=>checked(x.PlayerBefore+1)));knownActorChanges=knownActorChanges.Concat(OrdinaryRetaliation.OrdinaryRetaliationPrefix.Cuts(p.Retaliation).Select(x=>checked(x.ActorBefore+1)));}
        if(family!=5)
        {knownPlayerChanges=knownPlayerChanges.Concat(OrdinaryLethalTraining.OrdinaryLethalTrainingHistory.CutsOrEmpty(p.LethalTraining).Select(x=>checked(x.PlayerBefore+1)));knownActorChanges=knownActorChanges.Concat(OrdinaryLethalTraining.OrdinaryLethalTrainingHistory.CutsOrEmpty(p.LethalTraining).Select(x=>checked(x.ActorBefore+1)));}
        if(family!=6)
        {knownPlayerChanges=knownPlayerChanges.Concat((p.LoafDiscards?.Receipts??[]).Select(x=>checked(x.Command.ExpectedPlayerRevision+1)));knownActorChanges=knownActorChanges.Concat((p.LoafDiscards?.Receipts??[]).Select(x=>checked(x.Command.ExpectedActorRevision+1)));}
        if(knownPlayerChanges.Contains(checked(playerCut+1))||knownActorChanges.Contains(checked(actorCut+1)))
            throw new InvalidDataException(family==6?"ordinary_loaf_discard_revision_collision":family==5?"ordinary_lethal_revision_collision":family==4?"ordinary_retaliation_revision_collision":family==3?"ordinary_bandage_use_revision_collision":family==2?"ordinary_sparring_revision_collision":family==1?"ordinary36_revision_collision":"practice_grant_revision_collision");
    }
}
