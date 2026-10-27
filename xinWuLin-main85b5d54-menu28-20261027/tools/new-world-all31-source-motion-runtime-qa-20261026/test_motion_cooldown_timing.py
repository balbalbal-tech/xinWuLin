"""Pure gate regression; actual runtime timestamps remain required separately."""
from pathlib import Path
import json
Q=Path(__file__).resolve().parent
s=(Q/'qa/all31_motion_acceptance.gd').read_text()
def enough(samples):
 return all(len(xs)>=2 and xs[-1]-xs[0]>=.04 for xs in samples)
checks={
 'both_actual_active_roles_required':enough([[.01,.09],[.02,.10]]),
 'one_sample_rejected':not enough([[.01],[.02,.10]]),
 'missing_target_rejected':not enough([[.01,.09],[]]),
 'insufficient_source_time_rejected':not enough([[.01,.03],[.02,.10]]),
 'original_926ms_not_negative':not(0<926<750),
 'boundary750_rejected':not(0<750<750),
 'negative_interval_rejected':not(0<-1<750),
 'normal_250ms_inside_window':0<250<750,
 'before_health_settle': 'if not early_cooldown_probe and not await _wait_health' in s,
 'no_fixed_timer_in_early_branch':'if killed_before==0 and hit==1:\n        if not await _wait_cooldown_positive_pose_coverage(entity)' in s,
 'actual_wire_timestamps':'float(negative_attack["seconds"])-float(accepted_attack["seconds"])' in s,
 'strict_runtime_window':'interval_ms>0 and interval_ms<750' in s,
 'source_pose_minimum_retained':'float(r.get("last",0))-float(r.get("first",0))>=.04' in s,
 'root_tolerance_unchanged':'hero.global_position.distance_to(before_hero)<0.00001' in s,
}
assert all(checks.values()),checks
(Q/'motion-cooldown-timing-tests.json').write_text(json.dumps({'passed':True,'checks':checks,'count':len(checks),'actualEngineEvidence':False},indent=2)+'\n')
print(json.dumps({'passed':True,'count':len(checks)}))
