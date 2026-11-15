using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryGrowth;
using Jianxia2.BusinessHost.OrdinaryProgression;
using Jianxia2.BusinessHost.Quest293Planning;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.Quest293Transactions;

internal static class Quest293Validation
{
    internal static void RequireLoadedSource(Quest293SourceCatalog source)
    {
        // Loaded file digests are provenance diagnostics, not a resource admission gate.
        // Parsing and bounded reads are enforced by the catalog; receipt/source-version
        // identities remain independently validated below.
        if(source.ActualFileDigests.Count!=Quest293SourceCatalog.Files.Length||
            Quest293SourceCatalog.Files.Any(f=>!source.ActualFileDigests.ContainsKey(f.Path)))
            throw new InvalidDataException("quest293_source_files_not_loaded");
    }

    // Called by the whole-root validator. The established 283 validator still
    // validates its entire prerequisite chain. This validator does not call it
    // recursively; the XP-tail consumer incorporates only this validated event.
    internal static void Validate(OnlineState state,string fixedSourceSha256)
    {
        foreach(var (id,p) in state.AdventurePlayers)
        {
            if(p.Quest293 is not { } q)
            {
                if(p.Quest293Birth is not null&&p.Tasks.GetValueOrDefault(3360)!=0)throw new InvalidDataException("quest293_unearned_counter");
                continue;
            }
            if(p.Quest293Birth is not { } birth||!Quest293BirthPolicy.Known(birth.Identity,fixedSourceSha256)||
                p.RestCreation is not null||p.Sect!=1||p.Route!=0||q.Version!=1||
                p.Quest283?.Completion is not { } prerequisite||
                !Quest293SourceCatalog.SourceCompletionPredicate(p.Tasks.GetValueOrDefault(3017))||
                !state.Gameplay.Actors.TryGetValue(id,out var actor)||q.Acceptance is null)
                throw new InvalidDataException("quest293_schema");
            Check(q.Acceptance,OrdinaryQuest293Action.Accept,"",p,actor.Revision,birth,prerequisite.Sha256);
            var a=q.Acceptance.Data;
            if(a.Request.PlayerRevision<prerequisite.Data.PlayerRevision||a.Request.ActorRevision<prerequisite.Data.ActorRevision||
                a.UnixMs<prerequisite.Data.UnixMs||p.Tasks.GetValueOrDefault(3360)!=(p.Quest295?.Acceptance.Data.CounterAfter??p.Quest294?.Acceptance.Data.CounterAfter??a.CounterAfter))
                throw new InvalidDataException("quest293_prerequisite_order");
            int active=Enumerable.Range(2968,10).Count(slot=>p.Tasks[slot]==293);
            if(q.Completion is null)
            {
                if(active!=1||p.Tasks[a.ActiveSlot]!=293||(p.Tasks[3017]&Quest293SourceCatalog.CompletionMask)!=0)
                    throw new InvalidDataException("quest293_acceptance_partial");
            }
            else
            {
                Check(q.Completion,OrdinaryQuest293Action.Finish,q.Acceptance.Sha256,p,actor.Revision,birth,prerequisite.Sha256);
                var f=q.Completion.Data;
                if(active!=0||(p.Tasks[3017]&Quest293SourceCatalog.CompletionMask)==0||f.ActiveSlot!=a.ActiveSlot||
                    f.Request.RequestId==a.Request.RequestId||f.Request.ActorRevision<a.ActorRevision||
                    f.Request.PlayerRevision<a.PlayerRevision||f.UnixMs<a.UnixMs||f.GrowthCount<a.GrowthCount)
                    throw new InvalidDataException("quest293_completion_partial");
            }
        }
    }

    private static void Check(StoredQuest293Receipt receipt,OrdinaryQuest293Action action,string parent,
        StoredAdventurePlayer p,long actorRevision,Quest293BirthManifest birth,string prerequisite)
    {
        if(receipt.Data is not { } d||d.Request is not { } r||d.Action!=action||
            Quest293ReceiptCodec.Hash(d)!=receipt.Sha256||!AdventureInitialPolicy.HashValid(receipt.Sha256)||
            !OrdinaryGrowthPolicy.RequestValid(r.RequestId)||r.CharacterId!=p.CharacterId||r.Generation!=p.CharacterGeneration||
            r.Identity!=birth.Identity||r.Completion283Sha256!=prerequisite||
            r.AcceptanceSha256!=(action==OrdinaryQuest293Action.Accept?null:parent)||d.ParentReceiptSha256!=parent||
            d.BirthManifestSha256!=Quest293BirthPolicy.ManifestHash(birth)||r.ActorRevision<1||r.ActorRevision==long.MaxValue||
            r.PlayerRevision<1||r.PlayerRevision>=AdventureInitialPolicy.MaximumRevision||
            d.ActorRevision!=r.ActorRevision+1||d.PlayerRevision!=r.PlayerRevision+1||
            d.ActorRevision>actorRevision||d.PlayerRevision>p.Revision||d.ActiveSlot is <2968 or >2977||
            d.UnixMs<p.CreatedUtc.ToUnixTimeMilliseconds()||d.UnixMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()||
            !Quest293SourceCatalog.SourceReserveSatisfied(d.ObservedFreeCells,d.ObservedRemainingWeight)||
            d.CounterBefore!=(action==OrdinaryQuest293Action.Accept?0:1)||d.CounterAfter!=1||
            d.ExperienceBefore is <0 or >StarterStoryPolicy.ExperienceCap||
            d.ExperienceAfter!=(action==OrdinaryQuest293Action.Accept?d.ExperienceBefore:
                StarterStoryPolicy.AwardExperience(d.ExperienceBefore,Quest293SourceCatalog.RequestedExperience)))
            throw new InvalidDataException("quest293_receipt_schema");
        var history=p.OrdinaryGrowth?.Receipts??[];
        if(d.GrowthCount<0||d.GrowthCount>history.Count||
            d.GrowthSha256!=OrdinaryProgressionPolicy.HistoryDigest(history.Take(d.GrowthCount)))
            throw new InvalidDataException("quest293_growth_history");
        foreach(var g in history.Take(d.GrowthCount))
            if(!g.Timer.Completed||g.Timer.CompletedActorRevision>r.ActorRevision||
                g.Timer.CompletedPlayerRevision>r.PlayerRevision||g.Timer.CompletedUnixMs>d.UnixMs)
                throw new InvalidDataException("quest293_growth_before_receipt");
        foreach(var g in history.Skip(d.GrowthCount))
            if(g.ExpectedActorRevision<d.ActorRevision||g.ExpectedPlayerRevision<d.PlayerRevision||g.AcceptedUnixMs<d.UnixMs)
                throw new InvalidDataException("quest293_growth_after_receipt");
    }
}
