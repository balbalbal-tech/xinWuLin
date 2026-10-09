#!/usr/bin/env python3
"""Validate fresh native-process records; does not launch SDK/Godot or change resource files.

Input JSON: {"runs": [ {"case": "baseline|missing-gltf|restored-gltf|...",
"runId": "fresh32hex", "processId": 123, "exitCode": 0, "log": "/absolute/log",
"logSha256": "64hex"} ]}. Each missing case must immediately precede its own
fresh restoration. A source failure in a different asset cannot pass a negative.
"""
import argparse
import hashlib
import json
import re
from pathlib import Path

DEPENDENCIES = {"gltf": "npc_10052.gltf", "bin": "npc_10052.bin", "png": "textures/bed17843a58ed6a5.png"}
EXPECTED_ORDER = ["baseline", "missing-gltf", "restored-gltf", "missing-bin", "restored-bin", "missing-png", "restored-png", "missing-manifest", "restored-manifest"]


def verify_run(record, text):
    case, run_id, pid = record["case"], record["runId"], record["processId"]
    if case not in EXPECTED_ORDER or not re.fullmatch(r"[0-9a-f]{32}", run_id) or not isinstance(pid, int) or pid <= 0:
        raise ValueError("invalid_process_identity")
    if record["exitCode"] != 0:
        raise ValueError("native_process_failed")
    lines = text.splitlines()
    passed = [line for line in lines if line.startswith("XUANMING_PRESENCE_NATIVE_PASS ")]
    if len(passed) != 1 or f"runId={run_id} processId={pid}" not in passed[0]:
        raise ValueError("run_identity_not_bound_to_result")
    if any("XUANMING_PRESENCE_NATIVE_FAILED" in line for line in lines):
        raise ValueError("probe_failed")
    failures = [line for line in lines if line.startswith(("ADVENTURE_PRESENTATION_FAILED ", "ADVENTURE_ACTOR_PRESENTATION_FAILED "))]
    if case.startswith("missing-"):
        kind = case.removeprefix("missing-")
        if len(failures) != 1:
            raise ValueError("one_specific_failure_required")
        failure = failures[0]
        if kind == "manifest":
            if "missingAsset= missingManifest=True" not in passed[0] or not failure.startswith("ADVENTURE_ACTOR_PRESENTATION_FAILED ") or "res://assets/characters/npc_10052.gltf" not in failure or "model-not-in-source-manifest" not in failure:
                raise ValueError("wrong_manifest_failure")
        else:
            resource = DEPENDENCIES[kind]
            if f"missingAsset={resource} missingManifest=False" not in passed[0] or not failure.startswith("ADVENTURE_PRESENTATION_FAILED ") or f"asset_read_failed:assets/characters/{resource}:" not in failure:
                raise ValueError("wrong_missing_dependency_failure")
    else:
        if failures or "missingAsset= missingManifest=False" not in passed[0] or not any("three_original_native_npcs_loaded_before_ready" in line for line in lines):
            raise ValueError("restoration_is_not_clean_three_actor_positive")
    return {"case": case, "runId": run_id, "processId": pid, "passed": True}


def verify_matrix(records):
    if [row["case"] for row in records] != EXPECTED_ORDER:
        raise ValueError("require_fresh_positive_after_each_omission")
    if len({row["runId"] for row in records}) != len(records) or len({row["processId"] for row in records}) != len(records):
        raise ValueError("process_or_run_reused")
    if len({str(Path(row["log"]).resolve()) for row in records}) != len(records):
        raise ValueError("log_reused")
    result = []
    for row in records:
        raw = Path(row["log"]).read_bytes()
        if hashlib.sha256(raw).hexdigest() != row["logSha256"]:
            raise ValueError("log_hash_changed")
        result.append(verify_run(row, raw.decode("utf-8", errors="replace")))
    return result


if __name__ == "__main__":
    parser = argparse.ArgumentParser(); parser.add_argument("input", type=Path); parser.add_argument("output", type=Path)
    args = parser.parse_args()
    if args.output.exists(): raise SystemExit("fresh_output_required")
    result = verify_matrix(json.loads(args.input.read_text())["runs"])
    args.output.write_text(json.dumps({"status": "pass", "runs": result, "scope": "Fresh synthetic-World native source/Ready matrix only; no actual Host or GUI screenshot claim."}, indent=2) + "\n")
