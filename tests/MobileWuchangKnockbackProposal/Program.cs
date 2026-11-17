using Jianxia2.BusinessHost.ActiveSkills;
using static Jianxia2.BusinessHost.ActiveSkills.MobileWuchangKnockbackProposal;

var target = new TargetPose(8, 28732, 7, 11, 3, new(10, 20), false);
var hit = new CommittedHit("cast-4-impact-1", 28, 1, true, false, 12, 132);
bool Contains(Point p) => p.X is >= 0 and <= 100 && p.Z is >= 0 and <= 100;
bool Segment(Point from, Point to) => Contains(from) && Contains(to);

Check(TryPlan(hit, target, new(9, 20), Contains, Segment, out var planned), "valid committed Wuchang hit plans push-away");
Check(planned!.Destination == new Point(10.5, 20), "temporary 0.5m profile pushes away from caster");
Check(MatchesCurrent(planned, target, false), "exact target generation/session/revision can consume proposal");
Check(!MatchesCurrent(planned, target with { Generation = 8 }, false), "replacement target generation rejected");
Check(!MatchesCurrent(planned, target with { Session = 12 }, false), "new world session rejected");
Check(!MatchesCurrent(planned, target with { Revision = 4 }, false), "changed pose revision rejected");
Check(!MatchesCurrent(planned, target with { Position = new(10, 20.1) }, false), "changed target position rejected");
Check(!MatchesCurrent(planned, target with { Moving = true }, false), "moving target rejected");
Check(!MatchesCurrent(planned, target, true), "cancelled operation rejected");
Check(!TryPlan(hit with { Committed = false }, target, new(9, 20), Contains, Segment, out _), "uncommitted hit rejected");
Check(!TryPlan(hit with { Cancelled = true }, target, new(9, 20), Contains, Segment, out _), "cancelled cast rejected");
Check(!TryPlan(hit with { Damage = 0 }, target, new(9, 20), Contains, Segment, out _), "zero-damage hit rejected");
Check(!TryPlan(hit with { HpAfter = 0 }, target, new(9, 20), Contains, Segment, out _), "lethal hit rejected");
Check(!TryPlan(hit with { ImpactOrdinal = 2 }, target, new(9, 20), Contains, Segment, out _), "follow-up ordinal rejected");
Check(!TryPlan(hit with { SourceSkillId = 35 }, target, new(9, 20), Contains, Segment, out _), "other skill rejected");
Check(!TryPlan(hit, target with { MapId = 25 }, new(9, 20), Contains, Segment, out _), "other map rejected");
Check(!TryPlan(hit, target with { Uid = 28733 }, new(9, 20), Contains, Segment, out _), "other target rejected");
Check(!TryPlan(hit, target with { Generation = 0 }, new(9, 20), Contains, Segment, out _), "unknown target generation rejected");
Check(!TryPlan(hit, target with { Revision = 0 }, new(9, 20), Contains, Segment, out _), "unknown pose revision rejected");
Check(!TryPlan(hit, target with { Moving = true }, new(9, 20), Contains, Segment, out _), "moving target cannot be displaced");
Check(!TryPlan(hit, target with { Position = new(double.NaN, 20) }, new(9, 20), Contains, Segment, out _), "non-finite target rejected");
Check(!TryPlan(hit, target, target.Position, Contains, Segment, out _), "coincident caster and target rejected");
Check(!TryPlan(hit, target with { Position = new(0.2, 20) }, new(1.2, 20), Contains, Segment, out _), "map-edge destination rejected");
Check(!TryPlan(hit, target, new(9, 20), Contains, (_, _) => false, out _), "blocked navigation segment rejected");
Console.WriteLine("Mobile Wuchang knockback proposal checks passed (24 assertions; planner only, no runtime movement).");

static void Check(bool value, string name)
{
    if (!value) throw new InvalidOperationException(name);
}
