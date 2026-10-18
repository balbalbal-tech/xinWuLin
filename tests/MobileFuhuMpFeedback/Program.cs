using Jianxia2.Client.Networking.MobileBootstrap;

int checks = 0;
void Check(bool condition, string label) { if (!condition) throw new Exception(label); checks++; Console.WriteLine("PASS " + label); }
var unknown = MobileFuhuMpFeedback.Observe(null);
Check(unknown.State == MobileFuhuMpState.Unknown && unknown.CurrentMp is null && unknown.Detail.Contains("未同步"), "unknown does not invent zero MP");
Check(MobileFuhuMpFeedback.Observe(-1) == unknown && !MobileFuhuMpRequirement.IsSatisfied(null), "invalid or absent MP remains unavailable");
var zero = MobileFuhuMpFeedback.Observe(0);
Check(zero.State == MobileFuhuMpState.Insufficient && zero.CurrentMp == 0 && zero.Detail.Contains("记录0"), "known zero remains a real insufficient value");
var below = MobileFuhuMpFeedback.Observe(MobileFuhuMpRequirement.RequiredMp - 1);
Check(below.State == MobileFuhuMpState.Insufficient && below.Summary == "MP不足" && !MobileFuhuMpRequirement.IsSatisfied(below.CurrentMp), "one below existing requirement gives explicit insufficiency");
var exact = MobileFuhuMpFeedback.Observe(MobileFuhuMpRequirement.RequiredMp);
Check(exact.State == MobileFuhuMpState.Satisfied && MobileFuhuMpRequirement.IsSatisfied(exact.CurrentMp) && exact.Detail.Contains("其他条件") && !exact.Detail.Contains("可施放"), "exact threshold describes only the MP condition");
var large = MobileFuhuMpFeedback.Observe(long.MaxValue);
Check(large.State == MobileFuhuMpState.Satisfied && large.CurrentMp == long.MaxValue && !large.Detail.Contains("可施放"), "known high MP is displayed without subtraction or cast promise");
Check(new long?[] { null, -1, 0, 7, 8, 9, long.MaxValue }.All(mp => MobileFuhuMpRequirement.IsSatisfied(mp) == (mp is >= 8)), "extracted requirement preserves the prior cast predicate");
Check(MobileFuhuMpFeedback.Observe(null) == unknown && exact != unknown && below != exact, "fresh observations distinguish unknown insufficient and satisfied states");
Console.WriteLine($"FINALPASS {checks} Fuhu MP feedback checks; no network, casting or rendered UI claim");
