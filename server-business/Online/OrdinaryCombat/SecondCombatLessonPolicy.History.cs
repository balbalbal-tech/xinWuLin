using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.StarterTown;
using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost.OrdinaryCombat;

internal static partial class SecondCombatLessonPolicy
{
    internal static long LatestRecordedTime(StoredAdventurePlayer p,StoredActiveSkillOwner? owner)
    {
        IEnumerable<long> times=new[]{p.CreatedUtc.ToUnixTimeMilliseconds(),owner?.OrdinaryTraining?.LearnedUnixMs??0};
        times=times.Concat(owner?.Whole?.Casts.SelectMany(c=>c.Events.Select(e=>e.ServerTimeMs))??[])
            .Concat(owner?.Whole?.TargetLifecycle.Select(x=>x.ServerTimeMs)??[])
            .Concat(owner?.GasRecoveries?.Receipts.Select(x=>x.AcceptedUnixMs)??[])
            .Append(OrdinaryEarlyGasRecoveryPolicy.LatestTime(owner?.EarlyGasRecovery))
            .Concat(owner?.DummyRenewals?.Receipts.Select(x=>x.AcceptedUnixMs)??[])
            .Concat((p.OrdinaryGrowth?.Receipts??[]).SelectMany(x=>new[]{x.AcceptedUnixMs,x.Timer.CompletedUnixMs}))
            .Concat((p.OrdinaryCrafting?.Receipts??[]).SelectMany(x=>new[]{x.StartedUnixMs,x.TerminalUnixMs}))
            .Concat(OrdinaryCrafting.OrdinaryCraftingRestHistory.Times(p))
            .Concat((p.StarterTraining?.Hits??[]).Select(x=>x.UnixMs))
            .Concat((p.NoviceHunting?.Hits??[]).Select(x=>x.UnixMs))
            .Concat((p.NoviceHunting?.Combat?.Receipts??[]).Select(x=>x.UnixMs))
            .Concat(new[]{p.OrdinaryProgression?.AcceptedUnixMs??0,Quest283Transactions.Quest283SkillCompatibility.LatestQuestTime(p)});
        times=times.Concat((p.HeadgearFocus?.Receipts??[]).Select(x=>x.UnixMs));
        times=times.Concat(OrdinaryPractice.OrdinaryPracticePolicy.Times(p));
        times=times.Append(p.Ordinary36Upgrade?.AcceptedUnixMs??0);
        times=times.Concat(OrdinarySparring.OrdinarySparringPolicy.Times(p)).Concat((p.BandageUses?.Receipts??[]).Select(x=>x.AcceptedUnixMs));
        times=times.Concat(OrdinaryLethalTraining.OrdinaryLethalTrainingHistory.CutsOrEmpty(p.LethalTraining).Select(x=>x.UnixMs));
        times=times.Concat((p.LoafDiscards?.Receipts??[]).Select(x=>x.AcceptedUnixMs));
        times=times.Concat(OrdinaryRetaliation.OrdinaryRetaliationPrefix.Cuts(p.Retaliation).Select(x=>x.UnixMs));
        return times.Max();
    }
    private static void Prefix<T>(IReadOnlyList<T> current,IReadOnlyList<T> before,string code)
    {
        Require(current.Count>=before.Count,code+"_count");
        for(int i=0;i<before.Count;i++)Require(Hash(current[i])==Hash(before[i]),code);
    }
    private static void Entries<T>(Dictionary<int,T> current,Dictionary<int,T> before,string code)
    {foreach(var (key,value) in before)Require(current.TryGetValue(key,out var retained)&&Hash(retained)==Hash(value),code);}

    // Independent historical replay establishes that the capture was valid. These
    // reciprocal fences additionally establish that it is THIS current history's
    // prefix, rather than a different independently valid branch with new hashes.
    internal static void ValidatePlayerHistory(StoredAdventurePlayer p,StoredAdventurePlayer old,LearningActor actor,
        StoredActiveSkillOwner? owner,long learnedUnixMs,bool practiceAnchor=false)
    {
        OrdinarySparring.OrdinarySparringPolicy.RequireRetainedPrefix(p,old,actor.Revision,learnedUnixMs);
        OrdinaryRetaliation.OrdinaryRetaliationPrefix.RequireRetainedPrefix(p,old,actor.Revision,learnedUnixMs);
        OrdinaryLethalTraining.OrdinaryLethalTrainingValidation.RequireRetained(p,old,actor.Revision,learnedUnixMs);
        OrdinaryBandageUse.OrdinaryBandageUsePolicy.RequireRetainedPrefix(p,old,actor.Revision,learnedUnixMs);
        Ordinary36UpgradePolicy.RequireRetainedPrefix(p,old,actor.Revision,owner,learnedUnixMs);
        if(!practiceAnchor)OrdinaryPractice.OrdinaryPracticePolicy.RequireRetainedPrefix(p,old,actor.Revision,learnedUnixMs);
        Quest283Transactions.Quest283SkillCompatibility.RequireRetainedQuestPrefix(p,old,actor.Revision,learnedUnixMs);
        HeadgearFocus.HeadgearFocusHistory.RequireRetainedPrefix(p,old,actor.Revision,learnedUnixMs);
        Quest283Transactions.Quest283SkillCompatibility.RequireExperienceFromPrefix(p,old);
        long revision=old.Revision;
        Require(p.RestCreation==old.RestCreation,"rest_creation_prefix");
        Require(LatestRecordedTime(old,owner)<=learnedUnixMs,"prefix_clock_fence");
        Require(Hash(p.CityTour)==Hash(old.CityTour)&&Hash(p.StarterTraining)==Hash(old.StarterTraining)&&
            FactionTravel.FactionTravelPolicy.RetainsHistory(p,old,actor.Revision,learnedUnixMs)&&
            p.Inventory.NextInstanceId>=old.Inventory.NextInstanceId,"player_source_prefix");
        var growth=old.OrdinaryGrowth?.Receipts;
        Require(growth is null||growth.All(x=>x.Timer.Completed),"prefix_growth_pending");
        if(old.OrdinaryGrowth is{} previousGrowth)
        {
            Require(p.OrdinaryGrowth is not null,"growth_owner_prefix");
            var retained=Copy(p.OrdinaryGrowth);retained.Receipts=Copy(previousGrowth.Receipts);
            // Only the explicit extension at the first level13 receipt may change
            // container policy/version. Never normalize source/module or receipt data.
            if(previousGrowth.PolicyId==OrdinaryGrowth.OrdinaryGrowthPolicy.Id&&previousGrowth.Version==1&&
                previousGrowth.Receipts.Count is >=1 and <=11&&
                p.OrdinaryGrowth.PolicyId==OrdinaryGrowth.OrdinaryGrowthPolicy.ExtendedId&&p.OrdinaryGrowth.Version==2&&
                p.OrdinaryGrowth.Receipts.Count>=12&&p.OrdinaryGrowth.Receipts[11].TargetLevel==13)
            { retained.PolicyId=previousGrowth.PolicyId;retained.Version=previousGrowth.Version; }
            Require(Hash(retained)==Hash(previousGrowth),"growth_owner_prefix");
            Prefix(p.OrdinaryGrowth.Receipts,previousGrowth.Receipts,"growth_receipt_prefix");
        }
        foreach(var receipt in (p.OrdinaryGrowth?.Receipts??[]).Skip(growth?.Count??0))
            Require(receipt.ExpectedPlayerRevision>revision&&receipt.ExpectedActorRevision>actor.Revision&&receipt.AcceptedUnixMs>=learnedUnixMs,"growth_after_lesson");
        if(old.OrdinaryCrafting is{} previousCraft)
        {
            Require(previousCraft.Receipts.All(x=>x.Status!="pending")&&(previousCraft.RestReceipts??[]).All(x=>x.Status!="pending")&&p.OrdinaryCrafting is not null,"craft_owner_prefix");
            var retained=Copy(p.OrdinaryCrafting);retained.Receipts=Copy(previousCraft.Receipts);retained.Stamina=previousCraft.Stamina;retained.RestReceipts=Copy(previousCraft.RestReceipts);
            Require(Hash(retained)==Hash(previousCraft)&&(p.RestCreation is not null||p.OrdinaryCrafting.Stamina<=previousCraft.Stamina),"craft_owner_prefix");
            Prefix(p.OrdinaryCrafting.Receipts,previousCraft.Receipts,"craft_receipt_prefix");
            Prefix(p.OrdinaryCrafting.RestReceipts??[],previousCraft.RestReceipts??[],"rest_receipt_prefix");
        }
        else if(p.OrdinaryCrafting is{} newCraft)
            Require(newCraft.AdoptionPlayerRevision>revision&&newCraft.AdoptionActorRevision>actor.Revision,"craft_adoption_after_lesson");
        foreach(var receipt in (p.OrdinaryCrafting?.Receipts??[]).Skip(old.OrdinaryCrafting?.Receipts.Count??0))
            Require(receipt.ExpectedPlayerRevision>revision&&receipt.ExpectedActorRevision>actor.Revision&&receipt.StartedUnixMs>=learnedUnixMs,"craft_after_lesson");
        foreach(var rest in (p.OrdinaryCrafting?.RestReceipts??[]).Skip(old.OrdinaryCrafting?.RestReceipts?.Count??0))
            Require(rest.Start.PlayerRevision>revision&&rest.Start.ActorRevision>actor.Revision&&rest.StartedUtcMs>=learnedUnixMs,"rest_after_lesson");
        OrdinaryStorage.OrdinaryBandageDiscardPolicy.RequireRetainedPrefix(p,old,actor.Revision,revision);
        OrdinaryLoafDiscard.OrdinaryLoafDiscardPolicy.RequireRetainedPrefix(p,old,actor.Revision,revision,learnedUnixMs);
        OrdinaryStorage.OrdinaryBagEmptyMovePolicy.RequireRetainedPrefix(p,old,actor.Revision,revision);
        OrdinaryStorage.OrdinaryBagMovePolicy.RequireRetainedPrefix(p,old,actor.Revision,revision);
        if(old.OrdinaryStorage is{} previousStorage)
        {
            Require(p.OrdinaryStorage is not null,"storage_owner_prefix");
            var retained=Copy(p.OrdinaryStorage);retained.Receipts=Copy(previousStorage.Receipts);
            retained.EmptyMoves=previousStorage.EmptyMoves is null?null:Copy(previousStorage.EmptyMoves);
            retained.BagMoves=previousStorage.BagMoves is null?null:Copy(previousStorage.BagMoves);
            Require(Hash(retained)==Hash(previousStorage),"storage_owner_prefix");
            Prefix(p.OrdinaryStorage.Receipts,previousStorage.Receipts,"storage_receipt_prefix");
        }
        else if(p.OrdinaryStorage is{} newStorage)Require(newStorage.AdoptionRevision>revision,"storage_adoption_after_lesson");
        foreach(var receipt in (p.OrdinaryStorage?.Receipts??[]).Skip(old.OrdinaryStorage?.Receipts.Count??0))
            Require(receipt.ExpectedPlayerRevision>revision&&receipt.ExpectedActorRevision>actor.Revision,"storage_after_lesson");
        if(old.HeadgearUse is not null)Require(Hash(p.HeadgearUse)==Hash(old.HeadgearUse),"headgear_prefix");
        else if(p.HeadgearUse is{} hat)Require(hat.ExpectedPlayerRevision>revision&&hat.ExpectedActorRevision>actor.Revision,"headgear_after_lesson");
        if(old.OrdinaryProgression is not null)Require(Hash(p.OrdinaryProgression)==Hash(old.OrdinaryProgression),"progression_prefix");
        else if(p.OrdinaryProgression is{} progression)
            Require(progression.ExpectedPlayerRevision>revision&&progression.ExpectedActorRevision>actor.Revision&&progression.AcceptedUnixMs>=learnedUnixMs,"progression_after_lesson");
        ValidateTownHistory(p,old);
        var previous=old.NoviceHunting;
        if(previous is not null)
        {
            Require(p.NoviceHunting is not null,"novice_owner_prefix");var current=p.NoviceHunting;
            Require(current.SourceCatalogSha256==previous.SourceCatalogSha256&&current.CharacterId==previous.CharacterId&&current.Generation==previous.Generation&&
                current.Version>=previous.Version&&current.NextAttackUnixMs>=previous.NextAttackUnixMs,"novice_owner_prefix");
            Entries(current.Acceptances,previous.Acceptances,"novice_acceptance_prefix");Entries(current.Completions,previous.Completions,"novice_completion_prefix");
            Prefix(current.Hits,previous.Hits,"novice_hit_prefix");
            foreach(var rabbit in previous.Rabbits)
            {
                var retained=current.Rabbits.Single(x=>x.Id==rabbit.Id);
                Require(retained.DropsTail==rabbit.DropsTail&&retained.Hp<=rabbit.Hp&&
                    (rabbit.DeathRevision==0||retained.DeathRevision==rabbit.DeathRevision&&retained.ExperienceBefore==rabbit.ExperienceBefore&&retained.ExperienceAfter==rabbit.ExperienceAfter)&&
                    (rabbit.PickupRevision==0||retained.PickupRevision==rabbit.PickupRevision&&retained.ItemInstance==rabbit.ItemInstance),"rabbit_lifecycle_prefix");
                if(rabbit.DeathRevision==0&&retained.DeathRevision!=0)Require(retained.DeathRevision>revision,"rabbit_death_after_lesson");
                if(rabbit.PickupRevision==0&&retained.PickupRevision!=0)Require(retained.PickupRevision>revision,"rabbit_pickup_after_lesson");
            }
            if(previous.Combat is{} combat)
            {
                Require(current.Combat is not null,"live_owner_prefix");var retained=Copy(current.Combat);
                retained.Receipts=Copy(combat.Receipts);retained.Targets=Copy(combat.Targets);
                Require(Hash(retained)==Hash(combat),"live_owner_prefix");
                Prefix(current.Combat.Receipts,combat.Receipts,"live_receipt_prefix");
                foreach(var (key,facet) in combat.Targets)Require(current.Combat.Targets[key].Revision>=facet.Revision,"rabbit_target_revision_prefix");
            }
        }
        if(p.NoviceHunting is{} novice)
        {
            foreach(var x in novice.Acceptances.Where(x=>previous?.Acceptances.ContainsKey(x.Key)!=true))Require(x.Value>revision,"novice_acceptance_after_lesson");
            foreach(var x in novice.Completions.Where(x=>previous?.Completions.ContainsKey(x.Key)!=true))Require(x.Value.Revision>revision,"novice_completion_after_lesson");
            foreach(var x in novice.Hits.Skip(previous?.Hits.Count??0))Require(x.Revision>revision&&x.UnixMs>=learnedUnixMs,"novice_hit_after_lesson");
            if(novice.Combat is{} live)
            {
                if(previous?.Combat is null)Require(live.PromotionRevision>revision&&live.PrefixPlayer.Revision>revision,"live_promotion_after_lesson");
                foreach(var x in live.Receipts.Skip(previous?.Combat?.Receipts.Count??0))
                    Require(x.Revisions.PlayerBefore>revision&&x.Revisions.ActorBefore>actor.Revision&&x.Revisions.ActiveBefore>(owner?.Revision??0)&&x.UnixMs>=learnedUnixMs,"live_receipt_after_lesson");
            }
        }
    }
    private static void ValidateTownHistory(StoredAdventurePlayer p,StoredAdventurePlayer old)
    {
        long revision=old.Revision;
        Require(p.RestCreation==old.RestCreation,"rest_creation_prefix");var previous=old.StarterTown;
        if(previous is not null)
        {
            Require(p.StarterTown is not null,"town_owner_prefix");var current=p.StarterTown;
            var retained=Copy(current);retained.Acceptances=Copy(previous.Acceptances);retained.Completions=Copy(previous.Completions);
            retained.OmittedActions=Copy(previous.OmittedActions);retained.TeacherVisitRevision=previous.TeacherVisitRevision;
            retained.TeamCheckpoint=Copy(previous.TeamCheckpoint);retained.TeamEvents=Copy(previous.TeamEvents);retained.Team=Copy(previous.Team);
            Require(Hash(retained)==Hash(previous)&&
                (previous.TeacherVisitRevision==0||current.TeacherVisitRevision==previous.TeacherVisitRevision),"town_owner_prefix");
            Entries(current.Acceptances,previous.Acceptances,"town_acceptance_prefix");Entries(current.Completions,previous.Completions,"town_completion_prefix");
            Prefix(current.OmittedActions,previous.OmittedActions,"town_omission_prefix");
            long compacted=current.TeamCheckpoint.AppliedEvents-previous.TeamCheckpoint.AppliedEvents;
            Require(compacted>=0&&current.TeamCheckpoint.ThroughRevision>=previous.TeamCheckpoint.ThroughRevision,"team_checkpoint_prefix");
            int skipped=(int)Math.Min(compacted,previous.TeamEvents.Count);var remaining=previous.TeamEvents.Skip(skipped).ToArray();
            Prefix(current.TeamEvents,remaining,"team_event_prefix");
            if(compacted==0)Require(Hash(current.TeamCheckpoint)==Hash(previous.TeamCheckpoint),"team_checkpoint_prefix");
            else if(compacted<=previous.TeamEvents.Count)
            {
                var last=previous.TeamEvents[skipped-1];
                StoredSoloTeam? team=last.Action=="create"?new(last.TeamId,StarterTownPolicy.TeamId,p.CharacterId,p.CharacterGeneration,last.PlayerRevision,
                    new[]{new StoredSoloTeamMember(p.CharacterId,p.CharacterGeneration)}):null;
                Require(current.TeamCheckpoint.ThroughRevision==last.PlayerRevision&&Hash(current.TeamCheckpoint.Team)==Hash(team),"team_checkpoint_prefix");
            }
            else Require(current.TeamCheckpoint.ThroughRevision>revision,"team_checkpoint_after_lesson");
            foreach(var e in current.TeamEvents.Skip(remaining.Length))Require(e.PlayerRevision>revision,"team_event_after_lesson");
        }
        if(p.StarterTown is{} town)
        {
            foreach(var x in town.Acceptances.Where(x=>previous?.Acceptances.ContainsKey(x.Key)!=true))Require(x.Value>revision,"town_acceptance_after_lesson");
            foreach(var x in town.Completions.Where(x=>previous?.Completions.ContainsKey(x.Key)!=true))Require(x.Value.PlayerRevision>revision,"town_completion_after_lesson");
            foreach(var x in town.OmittedActions.Skip(previous?.OmittedActions.Count??0))Require(x.PlayerRevision>revision,"town_omission_after_lesson");
            if((previous?.TeacherVisitRevision??0)==0&&town.TeacherVisitRevision!=0)Require(town.TeacherVisitRevision>revision,"town_visit_after_lesson");
            if(previous is null)Require(town.TeamCheckpoint.ThroughRevision>revision&&town.TeamEvents.All(e=>e.PlayerRevision>revision),"team_adoption_after_lesson");
        }
    }
}
