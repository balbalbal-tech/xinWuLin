using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryGrowth;
using Jianxia2.BusinessHost.OrdinaryProgression;
using Jianxia2.BusinessHost.Quest293Transactions;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.Quest294Transactions;

internal static class Quest294Validation
{
    internal static void RequireLoadedSource(Quest294SourceCatalog source)
    {
        if(source.ActualFileDigests.Count!=Quest294SourceCatalog.Files.Length||
            Quest294SourceCatalog.Files.Any(f=>!source.ActualFileDigests.ContainsKey(f.Path)))
            throw new InvalidDataException("quest294_loaded_sources_incomplete");
    }

    // Called by the whole-root validator. The established 293 validator still
    // validates its entire prerequisite chain. This validator does not call it
    // recursively; the XP-tail consumer incorporates only this validated event.
    internal static void Validate(OnlineState state,string fixedSourceSha256)
    {
        foreach(var (id,p) in state.AdventurePlayers)
        {
            if(p.Quest294 is not { } q)
            {
                continue;
            }
            if(p.Quest293Birth is not { } birth||!Quest293BirthPolicy.Known(birth.Identity,fixedSourceSha256)||
                p.RestCreation is not null||p.Sect!=1||p.Route!=0||q.Version!=1||
                p.Quest293?.Completion is not { } prerequisite||
                !Quest294SourceCatalog.SourceCompletionPredicate(p.Tasks.GetValueOrDefault(3017))||
                !state.Gameplay.Actors.TryGetValue(id,out var actor)||q.Acceptance is null)
                throw new InvalidDataException("quest294_schema");
            Check(q.Acceptance,OrdinaryQuest294Action.Accept,"",p,actor.Revision,birth,prerequisite.Sha256);
            var a=q.Acceptance.Data;
            if(a.Request.PlayerRevision<prerequisite.Data.PlayerRevision||a.Request.ActorRevision<prerequisite.Data.ActorRevision||
                a.UnixMs<prerequisite.Data.UnixMs||p.Tasks.GetValueOrDefault(3360)!=(p.Quest295?.Acceptance.Data.CounterAfter??a.CounterAfter))
                throw new InvalidDataException("quest294_prerequisite_order");
            int active=Enumerable.Range(2968,10).Count(slot=>p.Tasks[slot]==294);
            if(q.Completion is null)
            {
                if(active!=1||p.Tasks[a.ActiveSlot]!=294||(p.Tasks[3017]&Quest294SourceCatalog.CompletionMask)!=0)
                    throw new InvalidDataException("quest294_acceptance_partial");
            }
            else
            {
                Check(q.Completion,OrdinaryQuest294Action.Finish,q.Acceptance.Sha256,p,actor.Revision,birth,prerequisite.Sha256);
                var f=q.Completion.Data;
                if(active!=0||(p.Tasks[3017]&Quest294SourceCatalog.CompletionMask)==0||f.ActiveSlot!=a.ActiveSlot||
                    f.Request.RequestId==a.Request.RequestId||f.Request.ActorRevision<a.ActorRevision||
                    f.Request.PlayerRevision<a.PlayerRevision||f.UnixMs<a.UnixMs||f.GrowthCount<a.GrowthCount)
                    throw new InvalidDataException("quest294_completion_partial");
            }
        }
    }

    private static void Check(StoredQuest294Receipt receipt,OrdinaryQuest294Action action,string parent,
        StoredAdventurePlayer p,long actorRevision,Quest293BirthManifest birth,string prerequisite)
    {
        if(receipt.Data is not { } d||d.Request is not { } r||d.Action!=action||
            Quest294ReceiptCodec.Hash(d)!=receipt.Sha256||!AdventureInitialPolicy.HashValid(receipt.Sha256)||
            !OrdinaryGrowthPolicy.RequestValid(r.RequestId)||r.CharacterId!=p.CharacterId||r.Generation!=p.CharacterGeneration||
            r.Identity!=birth.Identity||r.Completion293Sha256!=prerequisite||
            r.AcceptanceSha256!=(action==OrdinaryQuest294Action.Accept?null:parent)||d.ParentReceiptSha256!=parent||
            d.BirthManifestSha256!=Quest293BirthPolicy.ManifestHash(birth)||r.ActorRevision<1||r.ActorRevision==long.MaxValue||
            r.PlayerRevision<1||r.PlayerRevision>=AdventureInitialPolicy.MaximumRevision||
            d.ActorRevision!=r.ActorRevision+1||d.PlayerRevision!=r.PlayerRevision+1||
            d.ActorRevision>actorRevision||d.PlayerRevision>p.Revision||d.ActiveSlot is <2968 or >2977||
            d.UnixMs<p.CreatedUtc.ToUnixTimeMilliseconds()||d.UnixMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()||
            !Quest294SourceCatalog.SourceReserveSatisfied(d.ObservedFreeCells,d.ObservedRemainingWeight)||
            d.CounterBefore!=(action==OrdinaryQuest294Action.Accept?1:2)||d.CounterAfter!=2||
            d.ExperienceBefore is <0 or >StarterStoryPolicy.ExperienceCap||
            d.ExperienceAfter!=(action==OrdinaryQuest294Action.Accept?d.ExperienceBefore:
                StarterStoryPolicy.AwardExperience(d.ExperienceBefore,Quest294SourceCatalog.RequestedExperience)))
            throw new InvalidDataException("quest294_receipt_schema");
        var history=p.OrdinaryGrowth?.Receipts??[];
        if(d.GrowthCount<0||d.GrowthCount>history.Count||
            d.GrowthSha256!=OrdinaryProgressionPolicy.HistoryDigest(history.Take(d.GrowthCount)))
            throw new InvalidDataException("quest294_growth_history");
        foreach(var g in history.Take(d.GrowthCount))
            if(!g.Timer.Completed||g.Timer.CompletedActorRevision>r.ActorRevision||
                g.Timer.CompletedPlayerRevision>r.PlayerRevision||g.Timer.CompletedUnixMs>d.UnixMs)
                throw new InvalidDataException("quest294_growth_before_receipt");
        foreach(var g in history.Skip(d.GrowthCount))
            if(g.ExpectedActorRevision<d.ActorRevision||g.ExpectedPlayerRevision<d.PlayerRevision||g.AcceptedUnixMs<d.UnixMs)
                throw new InvalidDataException("quest294_growth_after_receipt");
    }
}
