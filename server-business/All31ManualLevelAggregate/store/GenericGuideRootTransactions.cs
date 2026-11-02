using G = XinWuLin.GenericNewQuest;
namespace XinWuLin.All31ManualLevel.Persistence;

// In-process, single-use capability. Never deserialize a guide visit from the wire.
public sealed class GenericGuideRootCapability
{
    internal GenericGuideRootCapability(G.GuideVisitCapability evidence, CombatQuestSnapshot root, AggregateLease owner)
    { Evidence = evidence; Root = root.AggregateSha256; Revision = root.StoreRevision; Owner = owner; }
    internal readonly G.GuideVisitCapability Evidence;
    internal readonly string Root;
    internal readonly long Revision;
    internal readonly AggregateLease Owner;
}

public sealed partial class FreshCombatQuestStore
{
    private GenericGuideRootCapability? genericGuideCapability;

    public GenericGuideRootCapability PrepareGenericGuideVisit(AggregateLease owner, CombatQuestSnapshot expected, uint quest)
    {
        lock (gate)
        {
            RequireLease(owner); CheckExpected(expected);
            if (current.PlayerLife?.Hp == 0) throw Conflict("generic_dead_owner");
            var session = RequireGeneric(owner);
            genericCapability = null; genericGuideCapability = null; levelOperationBusy = true;
            try
            {
                session.Expected = current;
                var proof = session.Core!.PrepareGuideVisit(quest);
                return genericGuideCapability = new(proof, current, owner);
            }
            finally { levelOperationBusy = false; }
        }
    }

    public G.OperationResult ConfirmGenericGuideVisit(AggregateLease owner, CombatQuestSnapshot expected, GenericGuideRootCapability capability)
    {
        lock (gate)
        {
            RequireLease(owner);
            var issued = genericGuideCapability; genericGuideCapability = null;
            if (issued is null || !ReferenceEquals(issued, capability) || !ReferenceEquals(owner, issued.Owner))
                throw Conflict("generic_guide_capability_foreign_retired");
            CheckExpected(expected);
            if (current.PlayerLife?.Hp == 0) throw Conflict("generic_dead_owner");
            if (issued.Root != current.AggregateSha256 || issued.Revision != current.StoreRevision)
                throw Conflict("generic_guide_full_root_cas");
            var session = RequireGeneric(owner); levelOperationBusy = true;
            try
            {
                session.Expected = current;
                var result = session.Core!.ConfirmGuideVisit(issued.Evidence);
                if (result.Status == "OutcomeUnknown") { IsFaulted = true; session.OutcomeUnknown = true; }
                return result;
            }
            finally { levelOperationBusy = false; }
        }
    }

    public void CancelGenericGuideVisit(AggregateLease owner)
    {
        lock (gate)
        {
            RequireLease(owner); genericGuideCapability = null;
            RequireGeneric(owner).Core!.CancelContact();
        }
    }

    private static G.GuideRootObservation GuideObservation(CombatQuestSnapshot root)
        => new(Projection(root), root.StoreRevision, root.AggregateSha256,
            root.Position.X, root.Position.Y, root.Position.Z);

    private static void ValidateGuideActive(G.Deployment deployment, CombatQuestSnapshot before,
        G.GuideRootObservation observed, uint quest, string instance, string source, G.GuideSourceTarget target)
    {
        if (observed != GuideObservation(before)) throw Conflict("guide_exact_previous_root_required");
        var definition = G.ReviewedGuideDeployment.RequireGuide(deployment, quest);
        var aggregate = before.GenericRoot?.Transaction.After ?? throw Conflict("guide_active_partition_required");
        var accepted = aggregate.Quests.SingleOrDefault(q => q.QuestId == quest);
        if (definition.Primitive != "Guide" || definition.Guide != target ||
            definition.SourceSha256 != source || accepted is null || accepted.InstanceId != instance ||
            accepted.SourceSha256 != source || accepted.Phase != G.QuestPhase.Active || accepted.Progress != 0 ||
            aggregate.GuideVisits.Any(v => v.QuestId == quest) || aggregate.CharacterId != before.CharacterId ||
            aggregate.DeploymentSha256 != deployment.Sha256 || !observed.World.Alive)
            throw Conflict("guide_source_active_instance_required");
        // Eligibility includes the completed prerequisite and its exact source-bound reward receipt.
        G.KillRootRecoveryRules.Eligible(definition, observed.World, aggregate);
    }

    // Created only while replaying the already hash-validated consecutive root history.
    // An arbitrary older root or a self-hashed claimed observation cannot satisfy this binding.
    private sealed class HistoricalGuideAuthority(G.Deployment deployment, CombatQuestSnapshot previous)
        : G.IGuideRootProofAuthority
    {
        public G.GuideRootObservation ReadCurrent() => GuideObservation(previous);
        public void RequireDirectPreviousRoot(G.GuideRootObservation expected)
        { if (expected != ReadCurrent()) throw Conflict("guide_history_not_direct_previous_root"); }
        public void RequireActiveInstance(G.GuideRootObservation root, uint quest, string instance,
            string source, G.GuideSourceTarget target)
            => ValidateGuideActive(deployment, previous, root, quest, instance, source, target);
    }
}
