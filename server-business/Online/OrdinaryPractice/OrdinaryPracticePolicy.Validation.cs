using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost.OrdinaryPractice;
internal static partial class OrdinaryPracticePolicy
{
    internal static void Validate(OnlineState state)
    {
        foreach(var (id,p) in state.AdventurePlayers)
        {
            if(p.OrdinaryPractice is not{} r)continue;
            Require(OrdinaryCombat.Ordinary35UpgradePolicy.OwnerDomain(state,id)&&state.Gameplay.Actors.ContainsKey(id),"owner_domain");
            ValidateHistory(p,state.Gameplay.Actors[id].Revision);
            OrdinaryPracticeGrantPolicy.Validate(state,p);
            int remaining=OrdinaryStorage.OrdinaryStoragePolicy.ReservedRevisions(p)+FactionTravel.FactionTravelPolicy.ReservedRevisions(p);
            Require(p.Revision<=AdventureInitialPolicy.MaximumRevision-remaining&&state.Gameplay.Actors[id].Revision<=long.MaxValue-remaining,"revision_reserve");
            var first=r.Rounds[0];
            Require(first.ExpectedPlayerRevision==r.PrefixPlayer.Revision&&first.ExpectedActorRevision==r.PrefixActor.Revision&&
                first.PositionXQ16==r.PrefixPlayer.Position.XQ16&&first.PositionYQ16==r.PrefixPlayer.Position.YQ16,"admission_cut");
            // The first practice command itself owns this equal cut; all other history producers must follow it.
            OrdinaryCombat.SecondCombatLessonPolicy.ValidatePlayerHistory(p,r.PrefixPlayer,r.PrefixActor,r.PrefixCombat,first.StartedUnixMs,practiceAnchor:true);
            // A single finite pre-training anchor. No recursively captured training history.
            var character=state.Characters[id];var historical=new OnlineState{NextCharacterId=state.NextCharacterId,ActiveSkillWorld=state.ActiveSkillWorld};
            historical.Accounts.Add(character.Account,state.Accounts[character.Account]);historical.Characters.Add(id,character);
            historical.AdventurePlayers.Add(id,r.PrefixPlayer);historical.Gameplay.Actors.Add(id,r.PrefixActor);
            if(r.PrefixCombat is not null)historical.ActiveSkills.Add(id,r.PrefixCombat);
            foreach(var creation in state.AdventureCreations.Where(x=>x.Value.CharacterId==id))historical.AdventureCreations.Add(creation.Key,creation.Value);
            NpcLearningService.Validate(historical.Gameplay,true);AdventureCreationService.Validate(historical);
            OrdinaryGrowth.OrdinaryGrowthService.Validate(historical);OrdinaryCrafting.OrdinaryCraftingService.Validate(historical);StarterStoryService.Validate(historical);
            Quest295Transactions.Quest295Validation.Validate(historical,Quest293Transactions.Quest293BirthPolicy.SourceSha256);
            Quest294Transactions.Quest294Validation.Validate(historical,Quest293Transactions.Quest293BirthPolicy.SourceSha256);
            Quest293Transactions.Quest293Validation.Validate(historical,Quest293Transactions.Quest293BirthPolicy.SourceSha256);
            Quest283Transactions.Quest283Policy.Validate(historical);OrdinaryStorage.OrdinaryStoragePolicy.Validate(historical);Headgear.HeadgearPolicy.Validate(historical);
            if(r.PrefixCombat is not null)ActiveSkillService.ValidateCapturedWholeOwner(historical,id);
            Require(Quest283Transactions.Quest283SkillCompatibility.ExperienceFromPrefixAt(p,r.PrefixPlayer,p.Revision)==p.Experience,"experience_tail");
            foreach(var round in r.Rounds.Where(x=>x.SkillTimeline is not null))
            {
                var timeline=round.SkillTimeline!;
                Require(state.ActiveSkills.TryGetValue(id,out var combat)&&ActiveSkillService.PracticeSkillOwner(state,id,false),"skill_owner");
                Require(round.ExpectedPlayerRevision>p.Ordinary35Upgrade!.ExpectedPlayerRevision&&round.ExpectedActorRevision>p.Ordinary35Upgrade.ExpectedActorRevision,"skill_round_after_upgrade");
                var pending=combat!.Whole!.Casts.SingleOrDefault(c=>c.CastId==timeline.PendingCastId);
                Require(timeline.PendingCastId.Length==0?timeline.PendingImpactCommands==0:
                    pending is{Status:"pending"}&&combat.PendingCastId==pending.CastId&&pending.Intent.PracticeTarget?.RoundGeneration==round.Generation&&
                    timeline.PendingImpactCommands==pending.Slots.Count(x=>x.Status=="pending"),"skill_pending_reserve");
                var allEvents=combat.Whole.Casts.SelectMany(c=>c.Events).ToArray();
                foreach(var impact in timeline.Impacts)
                {
                    long activeCut=impact.SkillSource?.CombatRevisionBefore??impact.BasicSource!.CombatRevisionBefore;
                    Require(activeCut>0&&activeCut<=combat.Revision,"impact_active_cut");
                    // Every facet change before this exact cut is accounted for:
                    // canonical HP impacts use player order; status-only changes use
                    // their actual active revision, not the current generation.
                    long beforeImpacts=timeline.Impacts.Count(h=>h.Target==impact.Target&&h.ExpectedPlayerRevision<impact.ExpectedPlayerRevision);
                    var statuses=allEvents.Where(e=>e.PracticeTarget==impact.Target&&e.Kind is "FetterExpired" or "StageRejected").ToArray();
                    long beforeStatuses=statuses.Where(e=>e.Revision<=activeCut).Select(e=>e.Revision).Distinct().LongCount();
                    Require(impact.TargetRevisionBefore==checked(1+beforeImpacts+beforeStatuses),"impact_target_cut");
                    foreach(var e in allEvents)
                    {
                        if(e.Revision<=activeCut)
                            Require(e.ServerTimeMs<=impact.UnixMs&&(e.PlayerRevision==0||e.PlayerRevision<=impact.ExpectedPlayerRevision),"impact_before_event_cut");
                        else
                            Require(e.ServerTimeMs>=impact.UnixMs&&(e.PlayerRevision==0||e.PlayerRevision>=impact.ExpectedPlayerRevision+1),"impact_after_event_cut");
                    }

                    if(impact.SkillSource is{} source)
                    {
                        var cast=combat.Whole.Casts.SingleOrDefault(c=>c.CastId==source.CastId);
                        Require(cast is not null&&cast.Intent.PracticeTarget==impact.Target&&cast.Intent.CastSequence==source.CastSequence&&
                            cast.Slots.Any(slot=>slot.Slot==source.Slot&&slot.Status=="resolved"&&slot.ResolvedMs==impact.UnixMs),"skill_orphan_impact");
                    }
                    else
                    {
                        Require(!combat.Whole.Casts.Any(c=>c.Intent.PositionRevision<impact.ExpectedPlayerRevision&&
                            (c.Status=="pending"||c.CompletedMs>impact.UnixMs||c.Events.Last(x=>x.Kind=="Completed").PlayerRevision>impact.ExpectedPlayerRevision)),"skill_basic_pending");
                    }
                }
            }
            // Original task targets have already died. Practice cannot replace their history.
            Require(p.NoviceHunting is not null&&r.PrefixPlayer.NoviceHunting is not null,"original_owner");
            foreach(var old in r.PrefixPlayer.NoviceHunting.Rabbits)
            {
                var current=p.NoviceHunting.Rabbits.Single(x=>x.Id==old.Id);
                Require(current.Id==old.Id&&current.Hp==0&&current.DeathRevision==old.DeathRevision&&current.ExperienceBefore==old.ExperienceBefore&&current.ExperienceAfter==old.ExperienceAfter&&current.DropsTail==old.DropsTail,"original_death_prefix");
            }
        }
    }
}
