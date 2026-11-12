using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;

// Every validator/ownership query below is the actual production method.
// Negative checks accept only the exact intended InvalidDataException message.
if (args.Length != 1) throw new ArgumentException("fresh loaded-assemblies output path required");
int count = 0;
void Check(string label, Action check)
{
    check();
    count++;
    Console.WriteLine("CHECK missile_receipt_positive " + label);
}
void Must(bool value) { if (!value) throw new Exception("assertion_failed"); }
void Reject(Action action, string error)
{
    try { action(); }
    catch (InvalidDataException e) when (e.Message == error) { return; }
    throw new Exception("expected_exact_rejection:" + error);
}
bool Read(OnlineState state) => MobilePracticeSkillPolicy.ReadValidatedAvailability39(state, 1, 1);
void Change(OnlineState state, Func<StoredMobilePracticeSkill, StoredMobilePracticeSkill> edit) =>
    MissileReceiptRecipe.Put(state, edit(MissileReceiptRecipe.Skill(state)));
byte[] Bytes(OnlineState state) => JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json);

Check("real_base35_has_no_missile_lessons", () =>
{
    var state = MissileReceiptRecipe.Base35();
    MobilePracticeSkillPolicy.Validate(state);
    Must(!MobilePracticeSkillPolicy.OwnsRoot(MissileReceiptRecipe.Skill(state), 38) &&
         !MobilePracticeSkillPolicy.OwnsRoot(MissileReceiptRecipe.Skill(state), 41));
});
Check("real_38_validator_accepts_and_owns_only38", () =>
{
    var state = MissileReceiptRecipe.With38();
    MobilePracticeSkillPolicy.Validate(state);
    Must(MobilePracticeSkillPolicy.OwnsRoot(MissileReceiptRecipe.Skill(state), 38) &&
         !MobilePracticeSkillPolicy.OwnsRoot(MissileReceiptRecipe.Skill(state), 41));
});
Check("real_read39_validates38_before_false", () => Must(!Read(MissileReceiptRecipe.With38())));
Check("real_38_validation_is_read_only", () =>
{
    var state = MissileReceiptRecipe.With38(); var before = Bytes(state);
    MobilePracticeSkillPolicy.Validate(state); Must(!Read(state));
    Must(before.SequenceEqual(Bytes(state)));
});
Check("real_38_then41_validators_accept_and_own_both", () =>
{
    var state = MissileReceiptRecipe.With38And41();
    MobilePracticeSkillPolicy.Validate(state);
    Must(MobilePracticeSkillPolicy.OwnsRoot(MissileReceiptRecipe.Skill(state), 38) &&
         MobilePracticeSkillPolicy.OwnsRoot(MissileReceiptRecipe.Skill(state), 41));
});
Check("real_read39_validates38_and41_before_false", () => Must(!Read(MissileReceiptRecipe.With38And41())));
Check("real_json_roundtrip_retains_valid38_and41", () =>
{
    var state = MissileReceiptRecipe.With38And41();
    var original = Bytes(state);
    var copy = JsonSerializer.Deserialize<OnlineState>(original, BusinessStore.Json) ?? throw new Exception("null_roundtrip");
    MobilePracticeSkillPolicy.Validate(copy);
    Must(MobilePracticeSkillPolicy.OwnsRoot(MissileReceiptRecipe.Skill(copy), 38) &&
         MobilePracticeSkillPolicy.OwnsRoot(MissileReceiptRecipe.Skill(copy), 41) && original.SequenceEqual(Bytes(copy)));
});
Check("real_38_41_39_graph_returns_read39_true", () => Must(Read(MissileReceiptRecipe.With38And41And39())));
Check("real_38_41_39_read_is_read_only", () =>
{
    var state = MissileReceiptRecipe.With38And41And39(); var before = Bytes(state);
    Must(Read(state)); Must(before.SequenceEqual(Bytes(state)));
});
Check("real41_rejects_missing38_prerequisite", () =>
{
    var state = MissileReceiptRecipe.Base35(); MissileReceiptRecipe.Append41(state);
    Reject(() => Read(state), "mobile_practice_daxumi_receipt");
});
Check("real38_rejects_missing_selector", () =>
{
    var state = MissileReceiptRecipe.With38(); Change(state, skill => skill with { WeituoSelectionSeed = null });
    Reject(() => Read(state), "mobile_practice_selector_missing");
});
Check("real41_rejects_final_selector_mismatch", () =>
{
    var state = MissileReceiptRecipe.With38And41(); Change(state, skill => skill with { DaxumiSelectionSeed = 346 });
    Reject(() => Read(state), "mobile_practice_resource_balance");
});
Check("real38_rejects_prefix_hash_tampering", () =>
{
    var state = MissileReceiptRecipe.With38();
    Change(state, skill => skill with { WeituoLearning = skill.WeituoLearning! with { PrefixSha256 = new string('0', 64) } });
    Reject(() => Read(state), "mobile_practice_weituo_receipt");
});
Check("real41_recurses_into_rehashed_invalid38_prefix", () =>
{
    var state = MissileReceiptRecipe.With38And41();
    Change(state, skill =>
    {
        var old = skill.DaxumiLearning!;
        var invalidPrefix = old.Prefix with { WeituoLearning = old.Prefix.WeituoLearning! with { SourceSha256 = new string('0', 64) } };
        return skill with { DaxumiLearning = old with { Prefix = invalidPrefix,
            PrefixSha256 = MobilePracticeSkillPolicy.PracticeHash(invalidPrefix) } };
    });
    Reject(() => Read(state), "mobile_practice_weituo_receipt");
});
Check("real41_rejects_removed_current38", () =>
{
    var state = MissileReceiptRecipe.With38And41();
    Change(state, skill => skill with { WeituoLearning = null, WeituoSelectionSeed = null });
    Reject(() => Read(state), "mobile_practice_other_lesson_prefix");
});
Check("real41_rejects_different_individually_valid38", () =>
{
    // Prove that this alternate 38 receipt is valid by itself first; failure of
    // the combined graph must be the cross-lesson preservation gate, not 38 syntax.
    var standalone = MissileReceiptRecipe.With38();
    Change(standalone, skill => skill with { WeituoLearning = skill.WeituoLearning! with { OperationId = "fixture-alternate38" } });
    MobilePracticeSkillPolicy.Validate(standalone);
    var state = MissileReceiptRecipe.With38And41();
    Change(state, skill => skill with { WeituoLearning = MissileReceiptRecipe.Skill(standalone).WeituoLearning });
    Reject(() => Read(state), "mobile_practice_other_lesson_prefix");
});
if (count != 16) throw new Exception("assertion_count");
// Record the managed assemblies actually observed, not every reference DLL.
// Force metadata/hash/JSON initialization, then require a stable observed set.
for (int attempt = 0; ; attempt++)
{
    if (attempt == 4) throw new Exception("loaded_assembly_snapshot_unstable");
    Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
    var rows = assemblies.OrderBy(a => a.FullName, StringComparer.Ordinal).Select(a => new
    {
        fullName = a.FullName, dynamicAssembly = a.IsDynamic,
        mvid = a.ManifestModule.ModuleVersionId.ToString("D"), path = a.Location,
        bytes = a.Location.Length == 0 ? (long?)null : new FileInfo(a.Location).Length,
        sha256 = a.Location.Length == 0 ? null : Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(a.Location))).ToLowerInvariant()
    }).ToArray();
    byte[] manifest = JsonSerializer.SerializeToUtf8Bytes(rows);
    if (!assemblies.ToHashSet().SetEquals(AppDomain.CurrentDomain.GetAssemblies())) continue;
    using var stream = new FileStream(args[0], FileMode.CreateNew, FileAccess.Write, FileShare.None);
    stream.Write(manifest);
    break;
}
Console.WriteLine("PASS missile_receipt_positive 16");
