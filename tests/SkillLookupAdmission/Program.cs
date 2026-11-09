using System.Text.Json;
using Jianxia2.Server.GS.SkillLookupAdmission;

int checks = 0;
void Check(bool condition, string description)
{
    checks++;
    if (!condition) throw new InvalidDataException(description);
}
Mode0SkillLookupDecision Eval(int? index, int? level, int? maximum, bool reached = true)
    => Recovered_Mode0SkillLookupAdmission.Evaluate(new(reached, index, level, maximum));
var samples = new List<object>();
void Sample(string name, Mode0SkillLookupDecision value, Mode0SkillLookupDisposition expected, uint pc,
    bool index, bool level, bool maximum)
{
    Check(value == new Mode0SkillLookupDecision(expected, pc, index, level, maximum), name);
    Check(!value.GrantsRuntimeAuthority, name + " never grants execution");
    samples.Add(new { name, decision = value });
}
Sample("default has no mode0 observation", Recovered_Mode0SkillLookupAdmission.Evaluate(default),
    Mode0SkillLookupDisposition.Mode0EntryUnavailable, 0x6c047f, false, false, false);
Sample("entry missing despite supplied successful-looking scalars", Eval(662, 2, 20, false),
    Mode0SkillLookupDisposition.Mode0EntryUnavailable, 0x6c047f, false, false, false);
Sample("unknown index is not a failed lookup", Eval(null, 2, 20),
    Mode0SkillLookupDisposition.ManagerIndexUnavailable, 0x6c0493, false, false, false);
Sample("zero index short circuits missing later observations", Eval(0, null, null),
    Mode0SkillLookupDisposition.ReturnNullNonPositiveIndex, 0x6c0499, true, false, false);
Sample("negative index uses signed comparison", Eval(int.MinValue, 2, int.MaxValue),
    Mode0SkillLookupDisposition.ReturnNullNonPositiveIndex, 0x6c0499, true, false, false);
Sample("missing level remains unavailable", Eval(1, null, 20),
    Mode0SkillLookupDisposition.RequestedLevelUnavailable, 0x6c04a3, true, false, false);
Sample("zero level rejects before maximum read", Eval(1, 0, null),
    Mode0SkillLookupDisposition.ReturnNullNonPositiveLevel, 0x6c04da, true, true, false);
Sample("negative level rejects before maximum read", Eval(1, int.MinValue, null),
    Mode0SkillLookupDisposition.ReturnNullNonPositiveLevel, 0x6c04da, true, true, false);
Sample("missing manager maximum does not become table MaxLevel", Eval(1, 12, null),
    Mode0SkillLookupDisposition.ManagerMaximumUnavailable, 0x6c04d2, true, true, false);
Sample("explicit maximum1 rejects level12", Eval(1, 12, 1),
    Mode0SkillLookupDisposition.ReturnNullAboveManagerMaximum, 0x6c04da, true, true, true);
Sample("explicit expanded maximum12 permits cache check only", Eval(1, 12, 12),
    Mode0SkillLookupDisposition.CacheLookupBoundary, 0x6c04e4, true, true, true);
Sample("original701 observed metadata reaches cache boundary", Eval(662, 2, 20),
    Mode0SkillLookupDisposition.CacheLookupBoundary, 0x6c04e4, true, true, true);
Sample("maxint equality has no subtraction overflow", Eval(int.MaxValue, int.MaxValue, int.MaxValue),
    Mode0SkillLookupDisposition.CacheLookupBoundary, 0x6c04e4, true, true, true);
Sample("negative maximum does not unsigned-wrap", Eval(1, int.MaxValue, int.MinValue),
    Mode0SkillLookupDisposition.ReturnNullAboveManagerMaximum, 0x6c04da, true, true, true);

int[] boundaries = [int.MinValue, -65536, -1, 0, 1, 2, 12, 20, 21, 65535, int.MaxValue];
int vectors = 0;
foreach (int index in boundaries)
foreach (int level in boundaries)
foreach (int maximum in boundaries)
{
    var actual = Eval(index, level, maximum);
    // Signed machine-branch predicates, widened to long to avoid an accidental
    // int32 subtraction implementation becoming its own oracle.
    long indexSign = Math.Sign((long)index), levelSign = Math.Sign((long)level);
    long comparison = (long)maximum - level;
    var expected = indexSign != 1 ? Mode0SkillLookupDisposition.ReturnNullNonPositiveIndex
        : levelSign != 1 ? Mode0SkillLookupDisposition.ReturnNullNonPositiveLevel
        : comparison < 0 ? Mode0SkillLookupDisposition.ReturnNullAboveManagerMaximum
        : Mode0SkillLookupDisposition.CacheLookupBoundary;
    Check(actual.Disposition == expected && !actual.GrantsRuntimeAuthority, "signed boundary matrix");
    Check(actual.ObservedIndexConsumed && actual.ObservedLevelConsumed == (index > 0) &&
        actual.ObservedMaximumConsumed == (index > 0 && level > 0), "short-circuit observation order");
    vectors++;
}
var report = new { status = "PASS", checks, signedBoundaryVectors = vectors, namedCases = samples,
    scope = "Pure recovered mode0 admission leaf only; no manager lookup, cache allocation, initialization, skill grant, original executable, Host, client or gameplay." };
Console.WriteLine(JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
