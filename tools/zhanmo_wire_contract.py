#!/usr/bin/env python3
"""Prepare and independently validate the single-intent GS24 normal-wire fixture.

This reader never treats preparation, generated test vectors, static source checks,
headless node observation, or a PASS label alone as gameplay/pixel/audio proof.
"""
import argparse
import hashlib
import json
import math
from pathlib import Path

SCHEMA = "gs24-wire-prepared-v1"
BASE = "edc416ee7a5519ebce82333b6b2312d67179cf01"
ACTIONS = ["level-60", "learn-all-skills", "grant-equipment", "equip", "travel-out", "cast-skill", "travel-return"]
SOURCES = ["SkillVisual/Zhanmo/Source/zhanmo-m1.json", "SkillVisual/Zhanmo/Source/zhanmo-w1.json", "assets/audio/zmdf.ogg", "assets/skill_visual/zhanmo/dg_03_0.png"]
STAGES = ["registered", "town_ready", "level60_saved", "learn_all_saved", "equipment_granted", "knife_equipped", "field_ready", "slot8_bound", "ground_saved_stop", "target_selected", "single_hud_dispatched", "saved_cast", "natural_tail", "poll_no_replay", "returned", "logged_out"]
FORBIDDEN = {"password", "username", "credentials", "token", "access_token", "refreshtoken", "movementsession", "session"}
NAVIGATION_SHA = "554b8fee65899f0d2719b07ccbf88c0ef31923591c63219510ca8590ba57bb47"

class Rejected(ValueError):
    pass

def need(value, label):
    if not value:
        raise Rejected(label)

def digest(blob):
    return hashlib.sha256(blob).hexdigest()

def bounded(path, limit=64*1024*1024):
    with Path(path).open("rb") as f:
        blob = f.read(limit+1)
    need(len(blob) <= limit, "file_size_bound")
    return blob

def strict_load(blob):
    def pairs(items):
        obj = {}
        for k, v in items:
            need(k not in obj, "duplicate_json_key")
            obj[k] = v
        return obj
    return json.loads(blob, object_pairs_hook=pairs, parse_constant=lambda _: (_ for _ in ()).throw(Rejected("nonfinite_json")))

def clean(value):
    if isinstance(value, dict):
        for key, child in value.items():
            need(key.lower() not in FORBIDDEN, "sensitive_field_not_allowed")
            clean(child)
    elif isinstance(value, list):
        for child in value:
            clean(child)
    elif isinstance(value, float):
        need(math.isfinite(value), "nonfinite_observation")

def prepare(project, producer, target=105004):
    root = Path(project).resolve()
    need(target == 105004 or 105006 <= target <= 105040, "predeclared_humanoid_target")
    return dict(schema=SCHEMA, baseRevision=BASE, producerSha256=digest(bounded(producer)), skillId=24, level=1, slotIndex=7,
        weaponDetail=3, weaponParticular=2219, weaponMask=8, sourceClientSkillId=11036, sourceRangeMeters=1.44,
        map=105, deployment="new-combat-test-gs105-humanoid-field-v4", targetEntityId=target, targetModel="monster_10019",
        orderedActions=ACTIONS, sourceFiles={p:digest(bounded(root/p, 4*1024*1024)) for p in SOURCES},
        limits=dict(casts=1, groundMoves=1, frames=2048, secondsAfterDown=8),
        claims=dict(pixelsReviewed=False, audibilityTested=False, syntheticSaved=False, manualClock=False, originalDamageFormula=False))

def check_prepared(p):
    expected = {"schema", "baseRevision", "producerSha256", "skillId", "level", "slotIndex", "weaponDetail", "weaponParticular", "weaponMask", "sourceClientSkillId", "sourceRangeMeters", "map", "deployment", "targetEntityId", "targetModel", "orderedActions", "sourceFiles", "limits", "claims"}
    need(set(p) == expected, "prepared_exact_keys")
    need(p["schema"] == SCHEMA and p["baseRevision"] == BASE, "prepared_schema_base")
    for key, val in dict(skillId=24, level=1, slotIndex=7, weaponDetail=3, weaponParticular=2219, weaponMask=8, sourceClientSkillId=11036, sourceRangeMeters=1.44, map=105, deployment="new-combat-test-gs105-humanoid-field-v4", targetModel="monster_10019").items():
        need(type(p[key]) is type(val) and p[key] == val, "prepared_"+key)
    need(type(p["targetEntityId"]) is int and (p["targetEntityId"] == 105004 or 105006 <= p["targetEntityId"] <= 105040), "prepared_target")
    need(p["orderedActions"] == ACTIONS, "prepared_order")
    need(set(p["sourceFiles"]) == set(SOURCES), "prepared_source_keys")
    for sha in [p["producerSha256"], *p["sourceFiles"].values()]:
        need(isinstance(sha, str) and len(sha) == 64 and all(c in "0123456789abcdef" for c in sha), "prepared_digest")
    need(p["limits"] == dict(casts=1, groundMoves=1, frames=2048, secondsAfterDown=8), "prepared_limits")
    need(p["claims"] == dict(pixelsReviewed=False, audibilityTested=False, syntheticSaved=False, manualClock=False, originalDamageFormula=False) and all(type(v) is bool for v in p["claims"].values()), "prepared_claims")
    clean(p)

def validate_navigation(rows):
    """Check recorded geometry, not independent original-navigation topology.

    The actual C# producer checks every segment with original ContainsSegment.
    This reader binds that record to its source hash and the one real move.
    """
    plans = [row for row in rows if row["moment"] == "original_navigation_plan"]
    need(len(plans) == 1, "one_original_navigation_plan")
    plan = plans[0]
    need(set(plan) == {"moment", "navigationSha", "origin", "destination", "path", "pathLength", "maximumWaypoints", "maximumPathLength"}, "navigation_plan_exact_keys")
    need(plan["navigationSha"] == NAVIGATION_SHA, "original_navigation_sha")
    need(all(type(plan[key]) is int and plan[key] == 256 for key in ("maximumWaypoints", "maximumPathLength")), "navigation_original_limits")
    def vector(value):
        need(type(value) is dict and set(value) == {"X", "Y", "Z"}, "navigation_vector_shape")
        need(all(type(n) in (int, float) and abs(n) <= 3.4028234663852886e38 and math.isfinite(n) for n in value.values()), "navigation_finite_coordinates")
        need(value["Y"] == 0, "navigation_ground_y_zero")
        return (value["X"], value["Y"], value["Z"])
    origin = vector(plan["origin"]); destination = vector(plan["destination"])
    need(type(plan["path"]) is list and 1 <= len(plan["path"]) <= 256, "navigation_waypoint_bound")
    path = [vector(point) for point in plan["path"]]
    need(math.dist(path[-1], destination) < .0001, "navigation_last_waypoint_destination")
    length = plan["pathLength"]
    need(type(length) in (int, float) and 0 < length <= 256 and math.isfinite(length), "navigation_path_length_bound")
    total = sum(math.dist(a, b) for a, b in zip([origin] + path, path))
    need(0 < total <= 256 and abs(total - length) < .001, "navigation_recomputed_path_length")
    releases = [row for row in rows if row["moment"] == "after_ground_release"]
    stops = [row for row in rows if row["moment"] == "saved_stop"]
    need(len(releases) == len(stops) == 1, "navigation_one_release_and_stop")
    need(math.dist(destination, vector(releases[0]["chosen"])) < .02, "navigation_destination_real_click")
    need(math.dist(destination, vector(stops[0]["position"])) < .02, "navigation_destination_saved_stop")

def validate_witness(w, saved, operation):
    need(w["schema"] == "gs24-native-wire-witness-v1" and w["status"] == "PASS" and w["error"] is None, "witness_status")
    for key in ("complete", "preCastPendingObserved", "preCastNoFeedback", "feedbackDueObserved", "poseMatchesSource", "sourceGeometryObserved", "soundNodeObserved", "animationNatural", "animationInvalid", "trailNatural", "soundFinished", "soundExited"):
        need(w[key] is True, "witness_"+key)
    rows=w["frames"]
    need(3 <= len(rows) <= 2048 and len(rows) == w["frameCount"], "bounded_frame_count")
    frames=[r for r in rows if r["moment"] == "frame"]
    need(len(frames) >= 3 and all(b["frame"] == a["frame"]+1 for a,b in zip(frames,frames[1:])), "every_process_frame_recorded")
    need(all(b["ticks"] >= a["ticks"] for a,b in zip(frames,frames[1:])), "frame_wall_monotonic")
    after=saved["after"]; target=after["target"]; death=target["Hp"] == 0
    pending=[r for r in frames if r.get("module") and r["module"]["Age"] < .666 and r["adapter"]["pending"]]
    due=[r for r in frames if r.get("module") and r["module"]["Age"] >= .666 and r["module"]["CastDue"] and not r["adapter"]["pending"]]
    need(pending and due, "observed_both_cast_point_sides")
    for r in pending:
        need(r["canonical"]["saved"] is True and r["canonical"]["targetHp"] == target["Hp"] and r["canonical"]["targetRevision"] == target["Revision"], "canonical_hp_updated_before_visual_cast")
        need(r["target"]["Dead"] is False and all(r["adapter"][k] == 0 for k in ("impact","hurt","death","damageText","missText")), "no_early_native_feedback")
        need(r["lastResult"]["operationId"] == operation and r["lastResult"]["sourceClientSkillId"] == 11036 and r["lastResult"]["FeedbackDeferred"] is True, "actual_pending_adapter_operation")
    miss=any(e["Kind"] == "Miss" for e in saved["events"])
    for r in due:
        need(r["canonical"]["targetHp"] == target["Hp"] and r["target"]["Dead"] is death, "native_life_at_visual_cast")
        need(r["adapter"]["hurt"] == (1 if not miss and not death else 0) and r["adapter"]["death"] == int(death) and r["adapter"]["damageText"] == (0 if miss else 1) and r["adapter"]["missText"] == int(miss), "authoritative_hit_miss_feedback_counts")
        need(r["lastResult"]["TargetReactionPlayed"] is (not miss and not death) and r["lastResult"]["TargetDeathPlayed"] is death, "authoritative_native_reaction_death_priority")
        need(r["adapter"]["chant"] == 1 and r["adapter"]["impact"] == 0 and r["adapter"]["sounds"] == 1, "one_chant_no_fabricated_impact")
    samples=[r for r in frames if r.get("animation") and not r["animation"]["Finished"] and r["animation"]["Age"] > 0]
    need(samples, "actual_pose_samples_required")
    distinct=set()
    for r in samples:
        a=r["animation"]; poses=a["trackPoses"]
        need(a["BoundTrackCount"] == 123 and len(poses) == 41 and len({p["sourcePath"] for p in poses}) == 41, "actual123_bindings41_poses")
        for p in poses:
            need(len(p["position"]) == 3 and len(p["rotation"]) == 4 and len(p["scale"]) == 3, "pose_dimensions")
            need(max(p["positionError"],p["rotationError"],p["scaleError"]) < .0001, "actual_pose_matches_original_curve")
        distinct.add(json.dumps([p["rotation"] for p in poses],sort_keys=True))
    need(len(distinct)>1, "actual_pose_progressed")
    geometries=[r["geometry"] for r in frames if r.get("geometry") and r["geometry"].get("meshMatchesObservedGeometry")]
    need(geometries and all(g["realVertices"] == 90 and g["realIndices"] == 348 and len(g["vertices"]) == 90 and len(g["indices"]) == 348 for g in geometries), "actual_original_trail_geometry")
    events=w["events"]
    need([e["kind"] for e in events].count("sampler_added") == 1 and [e["kind"] for e in events].count("trail_added") == 1 and [e["kind"] for e in events].count("sound_added") == 1, "one_original_node_each")
    need(any(e["kind"] == "sampler_exiting" and e["details"]["natural"] and e["details"]["Age"] >= 1 for e in events), "actual_sampler_natural_end")
    need(any(e["kind"] == "sound_finished" for e in events) and any(e["kind"] == "sound_exiting" and e["details"]["finished"] for e in events), "actual_sound_natural_end")
    return {"canonicalDeathBeforeVisual":death,"hitObserved":not any(e["Kind"] == "Miss" for e in saved["events"]),"everyFrameSamples":len(frames),"poseFrames":len(samples)}

def validate_result(r, prepared, prepared_sha):
    check_prepared(prepared);clean(r)
    need(r["schema"] == "gs24-wire-live-result-v1" and r["status"] == "PASS", "live_result_not_pass")
    for key in ("inputsVerifiedAtEnd","nativeTown","nativeField","returned","loggedOut","savedObserved","pollObserved","cleanupComplete"):
        need(r[key] is True, "required_"+key)
    cleanup=r["cleanupEvidence"]
    need(cleanup["Passed"] is True and cleanup["Error"] is None and all(cleanup[k] is True for k in ("Retired","LoadsQuiescent","ConnectionClosed","MainFreed","AdventureFreed","StationFreed","UiFreed")) and cleanup["AdventureLoads"] == cleanup["StationLoads"] == 0, "actual_owned_cleanup")
    need(r["error"] is None and r["observerFailure"] is None and r["inputDiagnosticFailure"] is None, "no_hidden_failure")
    need(r["prepared"]["ManifestSha256"] == prepared_sha and r["prepared"]["TargetEntityId"] == prepared["targetEntityId"], "result_prepared_binding")
    need(r["producer"]["Sha256"] == prepared["producerSha256"] and r["producer"]["Mvid"] == r["producer"]["DiskMvid"], "runtime_producer_binding")
    need(r["scope"]["actualHostTcp"] is True and r["scope"]["normalMain"] is True and r["scope"]["oneContinuousClient"] is True, "actual_wire_scope")
    for key in ("syntheticSaved","directAdapterPlay","manualSourceClock","pixelsReviewed","audibilityTested","originalFormulaClaimed","wireTraceClaimed"):
        need(r["scope"][key] is False, "overclaim_"+key)
    need([s["name"] for s in r["stages"]] == STAGES and [s["ordinal"] for s in r["stages"]] == list(range(len(STAGES))), "strict_stage_order")
    ops=r["operations"]
    need([q["Action"] for q in ops] == ACTIONS and len({q["OperationId"] for q in ops}) == 7 and r["businessMutations"] == 8, "strict_operation_order_no_retry")
    cast=ops[5]
    need(cast["SkillId"] == 24 and cast["SkillLevel"] == 1 and cast["TargetId"] == prepared["targetEntityId"], "one_exact_cast")
    gestures=r["inputGestures"]
    original_skill_controls=("OrdinarySkillsOpen", "OriginalSkillPage1", "OriginalStudy104", "CombatTestSkillLevel1", "CombatTestBindSlot8")
    positions=[]
    for control in original_skill_controls:
        hits=[i for i,g in enumerate(gestures) if g["label"]==control]
        need(len(hits)==1, "original_skill_ui_exact_control_"+control)
        positions.append(hits[0])
    need(positions==sorted(positions), "original_skill_ui_pointer_order")
    need(not any(g["label"] in ("CombatTestSkillFilterAll", "CombatTestSkillNextPage", "CombatTestLearnedSkill24") for g in gestures), "retired_skill_ui_not_used")
    need(gestures and all(g["physicalDownCount"] == 1 and g["downStarted"] is True and g["returned"] is True for g in gestures), "one_down_per_completed_gesture")
    for label in ("ground_move","target_selection","gs24_original_hud"):
        need(sum(g["label"] == label for g in gestures) == 1, "single_"+label)
    stop=[m for m in r["movementRows"] if m["moment"] == "saved_stop"]
    need(len(stop) == 1 and stop[0]["Saved"] is True and stop[0]["Moving"] is False and 0 < stop[0]["distance"] < 1.44, "one_saved_stopped_source_range")
    validate_navigation(r["movementRows"])
    selections=r["selectionRows"]
    need(len(selections) == 1 and selections[0]["downs"] == 1 and selections[0]["commandsBefore"] == selections[0]["commandsAfter"] and selections[0]["movesBefore"] == selections[0]["movesAfter"] and selections[0]["pendingAttack"] is False, "selection_without_default_attack")
    need(len(r["savedRows"]) == 1, "single_saved_group")
    s=r["savedRows"][0];events=s["events"];before=s["before"];after=s["after"]
    need(s["operationId"] == cast["OperationId"] and s["LastCombatVisualCaptureReason"] == "context_captured" and s["LastCombatVisualCaptureSkillId"] == 24, "actual_main_context_captured")
    impacts=[e for e in events if e["Kind"] in ("Damage","Miss")];need(len(impacts)==1,"single_authoritative_impact");impact=impacts[0];miss=impact["Kind"] == "Miss"
    kinds=["Cast",impact["Kind"]]+([] if miss else ["Hurt"])+(["Death"] if after["target"]["Hp"] == 0 else ["PlayerDeath" if after["Hp"] == 0 else "Retaliation"])+["Completed"]
    need([e["Kind"] for e in events] == kinds and all(e["OperationId"] == cast["OperationId"] and e["SkillId"] == 24 and e["SkillLevel"] == 1 and e["TargetId"] == cast["TargetId"] and e["TargetGeneration"] == cast["TargetGeneration"] for e in events), "exact_saved_event_group")
    need(all(b["EventId"] == a["EventId"]+1 for a,b in zip(events,events[1:])), "contiguous_events")
    need(impact["HpBefore"] == before["target"]["Hp"] and impact["HpAfter"] == after["target"]["Hp"] == impact["HpBefore"]-impact["Damage"], "canonical_hp_arithmetic")
    need((impact["Damage"] == 0 and impact["HpAfter"] == impact["HpBefore"]) if miss else impact["Damage"] > 0, "miss_not_fabricated_hit")
    need(r["missed"] is miss and r["damage"] == impact["Damage"], "reported_hit_branch")
    for key in ("ActorRevision","PlayerRevision","Revision"):
        need(after[key] > before[key], "saved_revision_"+key)
    need(after["target"]["Revision"] == before["target"]["Revision"]+1 and after["Mana"] == before["Mana"]-1 and after["Stamina"] == before["Stamina"]-1, "one_saved_debit_and_revision")
    summary=validate_witness(r["witness"],s,cast["OperationId"])
    return dict(status="PASS",schema="gs24-wire-independent-reader-v1",**summary,pixelsReviewed=False,audibilityTested=False,wireTraceClaimed=False)

def read_directory(directory, manifest):
    directory=Path(directory);raw=bounded(manifest,65536);p=strict_load(raw)
    need(not (directory/"first-failure.json").exists(), "first_failure_present")
    admission=strict_load(bounded(directory/"admission.json"));observed=strict_load(bounded(directory/"raw-observations.json"));result=strict_load(bounded(directory/"RESULT.json"))
    need(admission["status"] == "ADMITTED" and admission["validatedBeforeControllerCreated"] is True and admission["businessControllerCreated"] is False and admission["businessMutations"] == 0, "precontroller_admission")
    need(admission["prepared"]["ManifestSha256"] == digest(raw) and observed["schema"] == "gs24-wire-raw-v1", "raw_admission_identity")
    # Exact JSON objects (including numeric/bool types), array length and order.
    # Object member ordering alone is immaterial to the independent join.
    joined = ("operations", "savedRows", "stages", "witness", "movementRows", "inputGestures", "selectionRows")
    need(all(json.dumps(observed[key], sort_keys=True, separators=(",", ":")) == json.dumps(result[key], sort_keys=True, separators=(",", ":")) for key in joined), "raw_preassert_result_consistency")
    clean(observed);return validate_result(result,p,digest(raw))

def main():
    ap=argparse.ArgumentParser();sub=ap.add_subparsers(dest="command",required=True)
    q=sub.add_parser("prepare");q.add_argument("--project",required=True);q.add_argument("--producer",required=True);q.add_argument("--output",required=True);q.add_argument("--target",type=int,default=105004)
    q=sub.add_parser("read");q.add_argument("--directory",required=True);q.add_argument("--manifest",required=True)
    args=ap.parse_args()
    try:
        if args.command == "prepare":
            value=prepare(args.project,args.producer,args.target);check_prepared(value);blob=(json.dumps(value,ensure_ascii=False,indent=2)+"\n").encode()
            with Path(args.output).open("xb") as f:f.write(blob)
            print(json.dumps({"status":"PREPARED_NOT_RUN","manifestSha256":digest(blob),"target":args.target}))
        else:print(json.dumps(read_directory(args.directory,args.manifest),ensure_ascii=False))
    except (Rejected,ValueError,KeyError,TypeError,OSError,IndexError) as error:
        print(json.dumps({"status":"REJECTED","reason":str(error) if isinstance(error,Rejected) else type(error).__name__}));raise SystemExit(1)

if __name__ == "__main__":main()
