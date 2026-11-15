using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.BusinessHost.OrdinaryGrowth;
using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost.ActiveSkills;
internal sealed partial class ActiveSkillService
{
    internal static void ValidateOrdinary36UpgradePrefix(OnlineState current,uint id,StoredAdventurePlayer player,LearningActor actor,StoredActiveSkillOwner owner)
    {
        RequireWhole(owner.SecondLesson is not null&&owner.Ordinary36Upgrade is null&&player.Ordinary36Upgrade is null&&owner.Ordinary35Upgrade is not null&&player.Ordinary35Upgrade is not null&&actor.CashHistory is not null&&current.Characters.TryGetValue(id,out _)&&current.Accounts.ContainsKey(current.Characters[id].Account),"ordinary36_paid_prefix");
        var character=current.Characters[id];var historical=new OnlineState{NextCharacterId=current.NextCharacterId,ActiveSkillWorld=current.ActiveSkillWorld};
        historical.Accounts.Add(character.Account,current.Accounts[character.Account]);historical.Characters.Add(id,character);
        historical.AdventurePlayers.Add(id,player);historical.Gameplay.Actors.Add(id,actor);historical.ActiveSkills.Add(id,owner);
        foreach(var creation in current.AdventureCreations.Where(x=>x.Value.CharacterId==id))historical.AdventureCreations.Add(creation.Key,creation.Value);
        NpcLearningService.Validate(historical.Gameplay,true);AdventureCreationService.Validate(historical);OrdinaryGrowthService.Validate(historical);
        OrdinaryCrafting.OrdinaryCraftingService.Validate(historical);StarterStoryService.Validate(historical);
        Quest295Transactions.Quest295Validation.Validate(historical,Quest293Transactions.Quest293BirthPolicy.SourceSha256);
        Quest294Transactions.Quest294Validation.Validate(historical,Quest293Transactions.Quest293BirthPolicy.SourceSha256);
        Quest293Transactions.Quest293Validation.Validate(historical,Quest293Transactions.Quest293BirthPolicy.SourceSha256);
        Quest283Transactions.Quest283Policy.Validate(historical);
        OrdinaryStorage.OrdinaryStoragePolicy.Validate(historical);Headgear.HeadgearPolicy.Validate(historical);
        ValidateWholeOwner(historical,id,owner);
    }
}
