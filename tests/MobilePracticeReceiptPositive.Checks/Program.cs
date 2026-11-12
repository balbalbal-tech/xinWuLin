using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.OrdinaryGrowth;

// All production types and validators come from the unchanged real Host project.
// This executable is a controlled schema fixture, NOT Host startup or Capture.
int count = 0;
void Check(string label, Action check)
{
    check();
    count++;
    Console.WriteLine("CHECK receipt_positive " + label);
}
void Must(bool value) { if (!value) throw new Exception("assertion_failed"); }
void Reject(Action action, string error)
{
    try { action(); }
    catch (InvalidDataException e) when (e.Message == error) { return; }
    throw new Exception("expected_exact_rejection:" + error);
}
OnlineState Fresh() => ReceiptPositiveRecipe.Build();
bool Read(OnlineState state, int generation = 1) =>
    MobilePracticeSkillPolicy.ReadValidatedAvailability39(state, 1, generation);
void Change(OnlineState state, Func<StoredMobilePracticeSkill, StoredMobilePracticeSkill> edit)
{
    var metric = state.MobileMetricRecords[1];
    state.MobileMetricRecords[1] = metric with { PracticeSkill = edit(metric.PracticeSkill!) };
}
Check("real_growth_validator_accepts_completed_fixture", () => OrdinaryGrowthService.Validate(Fresh()));
Check("real_growth_eligibility_accepts_fixed_domain", () => Must(MobileMetricGrowthPolicy.Eligible(Fresh(), 1)));
Check("real_nested_35_39_receipt_graph_validates", () => MobilePracticeSkillPolicy.Validate(Fresh()));
Check("real_read39_returns_true", () => Must(Read(Fresh())));
Check("real_read39_is_read_only", () =>
{
    var state = Fresh();
    byte[] before = JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json);
    Must(Read(state));
    Must(before.SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json)));
});
Check("validated_result_reaches_pure_verified_projection_not_capture", () =>
{
    var state = Fresh();
    var owner = new MobilePracticeAvailabilityOwner(1, 1, 1, state.Gameplay.Actors[1].Revision,
        state.AdventurePlayers[1].Revision, state.MobileMetricRecords[1].Revision);
    var view = MobilePracticeAvailabilityView.FromValidatedFacts(owner, Read(state), false, false);
    Must(view.Evidence == MobilePracticeEvidence.Verified && view.Persistent39Level == 1 &&
        view.Session39 == MobilePractice39Session.NotNegotiated);
});
Check("valid_owner_without_practice_is_false", () =>
{
    var state = Fresh();
    state.MobileMetricRecords[1] = state.MobileMetricRecords[1] with { PracticeSkill = null };
    Must(!Read(state));
});
Check("valid_35_prefix_without_39_is_false", () =>
{
    var state = Fresh(); Change(state, skill => skill.WenshuLearning!.Prefix); Must(!Read(state));
});
Check("real_generation_gate_rejects_mismatch", () =>
    Reject(() => Read(Fresh(), 2), "mobile_practice_actual_level2_growth_required"));
Check("real_wenshu_prefix_hash_rejects_tampering", () =>
{
    var state = Fresh();
    Change(state, skill => skill with { WenshuLearning = skill.WenshuLearning! with { PrefixSha256 = new string('0', 64) } });
    Reject(() => Read(state), "mobile_practice_wenshu_receipt");
});
Check("real_wenshu_contact_rejects_zero_creation_generation", () =>
{
    var state = Fresh();
    Change(state, skill => skill with { WenshuLearning = skill.WenshuLearning! with {
        Contact = skill.WenshuLearning!.Contact with { CreationGeneration = 0 } } });
    Reject(() => Read(state), "mobile_practice_supply_contact");
});
Check("real_final_resource_balance_rejects_tampering", () =>
{
    var state = Fresh(); Change(state, skill => skill with { Gas = 9 });
    Reject(() => Read(state), "mobile_practice_resource_balance");
});
if (count != 12) throw new Exception("assertion_count");
Console.WriteLine("PASS receipt_positive 12");

