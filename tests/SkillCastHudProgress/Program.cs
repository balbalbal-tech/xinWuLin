using Jianxia2.Client.UI;
using Jianxia2.Shared;

int assertions = 0;
void Check(bool condition, string name)
{
    assertions++;
    if (!condition) throw new InvalidOperationException("assertion failed: " + name);
}

var cast = new ActiveSkillEvent(1, "35-1-1-1", "Cast", 35, 177, 1, 0,
    1, 1, 100, 1, 2, "casting", 1000, 0, 90, 90, 10, 9, 0, 0, 0, "new-test");
var state = new ActiveSkillState
{
    CharacterId = 1,
    Generation = 1,
    PendingCastId = cast.CastId,
    PendingImpactAtMs = 1400,
    ServerTimeMs = 1100,
    Events = [cast]
};

Check(SkillCastHudProgress.TryCreate(state, 1200, out var halfway), "active cast projects progress");
Check(halfway.SkillId == 35, "progress binds to accepted skill id");
Check(halfway.DurationMs == 400 && halfway.RemainingMs == 200, "uses server cast and impact timestamps");
Check(Math.Abs(halfway.Fraction - 0.5f) < 0.001f, "progress fraction");
Check(halfway.Label == "施放 0.2", "visible remaining-time label");

Check(SkillCastHudProgress.TryCreate(state, 1500, out var awaiting), "accepted cast remains visible until server resolves it");
Check(awaiting.RemainingMs == 0 && awaiting.Fraction == 1 && awaiting.Label == "等待命中", "full bar waits for authoritative outcome");
Check(!SkillCastHudProgress.TryCreate(state with { PendingCastId = "" }, 1200, out _), "resolved cast clears progress");
Check(!SkillCastHudProgress.TryCreate(state with { Events = [] }, 1200, out _), "missing accepted event fails closed");
Check(!SkillCastHudProgress.TryCreate(state with { PendingImpactAtMs = cast.ServerTimeMs }, 1200, out _), "invalid interval fails closed");

Console.WriteLine($"PASS server-projected skill cast HUD progress ({assertions} assertions)");
