using Jianxia2.BusinessHost;

// Controlled schema inputs only. These constructors are not a lesson writer,
// a saved player, authenticated contact, or Capture/Verified evidence.
internal static class MissileReceiptRecipe
{
    private const long Created = 1_700_000_000_000;
    internal static StoredMobilePracticeSkill Skill(OnlineState state) => state.MobileMetricRecords[1].PracticeSkill!;
    internal static void Put(OnlineState state, StoredMobilePracticeSkill skill) =>
        state.MobileMetricRecords[1] = state.MobileMetricRecords[1] with { PracticeSkill = skill };

    internal static OnlineState Base35()
    {
        // Reuse the published, byte-pinned recipe. Its valid 35 prefix is a
        // controlled input, not removal of a real player's previously learned 39.
        var state = ReceiptPositiveRecipe.Build();
        Put(state, Skill(state).WenshuLearning!.Prefix);
        return state;
    }

    internal static OnlineState With38()
    {
        var state = Base35();
        var prefix = Skill(state);
        var receipt = new MobilePracticeWeituoLearningReceipt(
            MobilePracticeSkillPolicy.WeituoPolicy, 1, 1, 2, 38, 1,
            "fixture-missile38", Created + 4000, new MobilePracticeSupplyContact("fixture-contact", 24849, 1), 234,
            MobilePracticeSkillPolicy.WeituoSourceSha256, MobilePracticeSkillPolicy.WeituoProfileSha256,
            prefix, MobilePracticeSkillPolicy.PracticeHash(prefix));
        Put(state, prefix with { WeituoLearning = receipt, WeituoSelectionSeed = 234 });
        return state;
    }

    internal static void Append41(OnlineState state)
    {
        var prefix = Skill(state);
        var receipt = new MobilePracticeDaxumiLearningReceipt(
            MobilePracticeSkillPolicy.DaxumiPolicy, 1, 1, 2, 41, 1,
            "fixture-missile41", Created + 5000, new MobilePracticeSupplyContact("fixture-contact", 24849, 1), 345,
            MobilePracticeSkillPolicy.DaxumiSourceSha256, MobilePracticeSkillPolicy.DaxumiProfileSha256,
            prefix, MobilePracticeSkillPolicy.PracticeHash(prefix));
        Put(state, prefix with { DaxumiLearning = receipt, DaxumiSelectionSeed = 345 });
    }

    internal static OnlineState With38And41()
    {
        var state = With38();
        Append41(state);
        return state;
    }

    internal static OnlineState With38And41And39()
    {
        var state = With38And41();
        var prefix = Skill(state);
        var receipt = new MobilePracticeWenshuLearningReceipt(
            MobilePracticeSkillPolicy.WenshuPolicy, 1, 1, 2, 39, 1,
            "fixture-missile39-last", Created + 6000, new MobilePracticeSupplyContact("fixture-contact", 24849, 1), 456,
            MobilePracticeSkillPolicy.WenshuSourceSha256, MobilePracticeSkillPolicy.WenshuProfileSha256,
            prefix, MobilePracticeSkillPolicy.PracticeHash(prefix));
        Put(state, prefix with { WenshuLearning = receipt, SelectionSeed = 456 });
        return state;
    }
}
