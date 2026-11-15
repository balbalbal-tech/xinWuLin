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
