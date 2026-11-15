using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.OrdinaryCombat;

// An explicit NEW, finite practice profile. These are combat-lesson inputs, not
// a player's birth attributes, original native slots or a passive33 result.
// It grants nothing by itself: authenticated contact, validated task273 history,
// generation/revision fences and the atomic learning receipt belong to the host.
internal static class OrdinaryCombatTrainingPolicy
{
    internal const int Version = 1;
    internal const string Id = OrdinaryCombatContract.Policy;
    internal const string GsSourceCommit = "5988037fa7f800370581c30c23d3b12a37655a9c";
    internal const string Namespace = OrdinaryCombatContract.Namespace;
    internal const string Provenance = "NEW ordinary local martial-teacher practice after completed task273. " +
        "Free GS35 base/effective L1 only; no original Shaolin teacher acquisition, faction/route change, " +
        "skill33/34, quest302, five-attribute baseline, ResetProperty or passive effects. " +
        "Fixed lesson combat inputs and gas10/targetHP120; source35/177 factors with NEW whole-cast clock/cleanup. " +
        "Empty equipment or the real source262 bracer only; its stat bonuses are not consumed by the lesson. " +
        "HP, EXP, potential and inventory remain in their existing authorities. Original fully completed skills=0.";
    internal const int SkillId = OrdinaryCombatContract.SkillId, SkillLevel = OrdinaryCombatContract.SkillLevel, MinimumPlayerLevel = 1,
        PrerequisiteTaskId = 273, InitialGas = 10, MaxGas = 10, TargetMaxHp = 120;
    internal const string TeacherContact = OrdinaryCombatContract.Contact;

    // This immutable record deliberately sets every input. Do not inherit future
    // QA defaults silently. Profile equality below rejects any saved drift,
    // including clocks, RNG contracts and child/modifier flags.
    internal static LuohanQaProfile Profile { get; } = new()
    {
        Policy = Id,
        ProbabilityRngContract = "source-u32-lcg-3877-29573-v1",
        SubRngContract = "retained-three-byte-sub-rng-v1",
        LevelPolicy = "new-root-frozen-child-current-level-v1",
        Attack = 100,
        Hit = 100,
        Dodge = 50,
        FixedDefense = 20,
        PercentDefense = 30,
        Penetration = 10,
        EffectiveLevelDifference = 0,
        GasPercent = 0,
        GasReduction = 0,
        SubAttribute9f = 0,
        SubAdd105 = 0,
        SubAddE3 = 0,
        SubRecordSigned16 = 0,
        SubByteBonus = 0,
        Child178Available = true,
        FetterImmunity = 0,
        TargetMaxHp = TargetMaxHp,
        Admit177 = true,
        Admit178 = true,
        Clock = new()
        {
            Version = "new-luohan-clock-cleanup-v1",
            FirstImpactMs = 400,
            MainSpacingMs = 500,
            ChildOneMainMs = 900,
            ChildTwoMainMs = 1400,
            CooldownMs = 2000,
            FetterMs = 2000,
            CancelOnMovement = true,
            CancelOnLogout = true
        }
    };

    internal static bool IsProfileValid(LuohanQaProfile? profile) => profile == Profile;

    // Shape admission only. The host must additionally replay committed cast
    // debits against InitialGas and match the existing player's canonical owner.
    // This method never creates, refills, clamps, repairs or migrates resources.
    internal static bool IsResourceShapeValid(StoredActiveResources? resources) =>
        resources is { Policy: Id, MaxGas: MaxGas, GasReductionSlot10e: 0 } &&
        resources.Gas is >= 0 and <= MaxGas;

    // Real task273 completion normally follows equipping the task262 bracer.
    // Keeping that item is compatible with fixed lesson inputs; assigning its
    // unclosed original bonuses is not. Other equipped objects remain outside
    // this finite profile. Full inventory/quest provenance is validated by its
    // existing owner, not inferred from a client-supplied item ID here.
    internal static bool IsEquipmentSupported(OnlineState state,StoredAdventurePlayer player)
    {
        var inventory=player.Inventory;
        if(!inventory.Equipment.ContainsKey(Jianxia2.Shared.OrdinaryHeadgearFocusDefinitions.EquipmentLocation))return IsEquipmentSupported(inventory);
        if(!HeadgearFocus.HeadgearBirthPolicy.Authorised(state,player)||!state.Gameplay.Actors.TryGetValue(player.CharacterId,out var actor))return false;
        try {HeadgearFocus.HeadgearFocusHistory.Validate(player,actor.Revision);}
        catch(InvalidDataException){return false;}
        long id=inventory.Equipment[Jianxia2.Shared.OrdinaryHeadgearFocusDefinitions.EquipmentLocation];
        if(!inventory.Items.TryGetValue(id,out var item)||!Headgear.HeadgearPolicy.OwnedCap(player,item)||!Headgear.HeadgearPolicy.IsCap(item,2))return false;
        // Read-only view for the unchanged legacy bracer gate; no canonical collection is mutated.
        return IsEquipmentSupported(new StoredAdventureInventory{Equipment=inventory.Equipment.Where(x=>x.Key!=Jianxia2.Shared.OrdinaryHeadgearFocusDefinitions.EquipmentLocation).ToDictionary(x=>x.Key,x=>x.Value),
            Items=inventory.Items,BagSlots=inventory.BagSlots,StorageSlots=inventory.StorageSlots});
    }
    internal static bool IsEquipmentSupported(StoredAdventureInventory? inventory)
    {
        if (inventory?.Equipment is null || inventory.Items is null || inventory.BagSlots is null) return false;
        if (inventory.Equipment.Count == 0) return true;
        if (inventory.Equipment.Count != 1 ||
            !inventory.Equipment.TryGetValue(StarterStoryCatalog.RewardEquipmentSlot, out long id) || id <= 0 ||
            !inventory.Items.TryGetValue(id, out var item) || item is null ||
            inventory.BagSlots.Contains(id) || inventory.StorageSlots?.Contains(id) == true) return false;
        return item.InstanceId == id && item.Generation > 0 && item.Quantity == 1 &&
            item.Genre == StarterStoryCatalog.RewardGenre && item.Detail == StarterStoryCatalog.RewardDetail &&
            item.Particular == StarterStoryCatalog.RewardParticular && item.Name == StarterStoryCatalog.RewardName &&
            item.Weight == StarterStoryCatalog.RewardWeight && item.RequiredLevel == StarterStoryCatalog.RewardRequiredLevel &&
            item.EquipmentSlot == StarterStoryCatalog.RewardEquipmentSlot &&
            item.SourceCatalogSha256 == StarterStoryCatalog.SourceSha256;
    }
}
