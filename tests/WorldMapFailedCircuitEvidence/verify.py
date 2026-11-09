"""Validate saved failure evidence, never replay a route or relax a budget."""
import argparse
import copy
import hashlib
import json
import math
from pathlib import Path

PORTALS = ["NEW-source-portal:14:248", "NEW-source-portal:12:242",
           "NEW-source-portal:14:250", "NEW-source-portal:35:305"]
NAMES = ["static-timing-analysis.json", "bounded-result.json", "failed-position.json", "output.txt"]


def require(ok, label):
    if not ok:
        raise ValueError(label)


def number(value):
    require(type(value) in (int, float) and math.isfinite(value), "finite real number")
    return value


def close(a, b):
    return math.isclose(number(a), number(b), rel_tol=1e-12, abs_tol=1e-12)


def verify(data):
    timing, result, position, log = data
    require(type(result["exit"]) is int and result["exit"] == 1, "saved run failed")
    require(result["bounded_failure"] is None, "no recorded outer guard trigger")
    require(0 < number(result["elapsed_seconds"]) <= 60, "recorded elapsed within outer limit")
    require(0 < number(result["peak_group_rss_kib"]) <= 2048 * 1024, "recorded group RSS")
    require(0 < number(result["peak_process_rss_kib"]) <= 1024 * 1024, "recorded process RSS")
    require(result["command"][-1] == "--bianjing-tianbo-circuit", "same failed circuit")
    require(timing["speed"] == 6 and timing["clientContactRadius"] == 1.8, "unchanged movement constants")
    require(timing["wholeProbeDeadlineSeconds"] == 30, "whole-probe deadline")
    legs = timing["legs"]
    require([x["portal"] for x in legs] == PORTALS, "exact four original portal keys and order")
    total = 0.0
    for leg in legs:
        start, end = leg["start"], leg["portalPosition"]
        require(len(start) == len(end) == 2, "two-dimensional recorded geometry")
        distance = math.hypot(number(end[0]) - number(start[0]), number(end[1]) - number(start[1]))
        seconds = max(0.0, distance - timing["clientContactRadius"]) / timing["speed"]
        require(close(distance, leg["euclideanDistance"]), "recorded distance arithmetic")
        require(close(seconds, leg["idealMovementSecondsAfterContactRadius"]), "recorded leg arithmetic")
        total += seconds
    require(close(total, timing["idealMovementSeconds"]), "recorded total arithmetic")
    require(total > 30, "optimistic movement work exceeds probe budget; not a wall-clock proof")
    pos = position["position"]
    require((pos["clientMapId"], pos["runtimeMapId"], pos["mapEpoch"], pos["revision"]) ==
            (14, 1000014, 4, 7), "partial saved position, not completed cold reopen")
    require(close(pos["x"], 53.67707506542593) and close(pos["z"], 14.99034711245173), "retained failure position")
    require("Not a passing cold-reopen report" in position["note"], "failure status retained")
    require(log.count("Build succeeded.") == 2, "two builds, not a passing runtime")
    require(log.count("0 Warning(s)") == 2 and log.count("0 Error(s)") == 2, "saved build results")
    require("System.TimeoutException: bounded actual Host response" in log, "saved inner timeout")
    require("Unhandled exception. System.Exception: Godot same-connection travel persisted and cold reopened" in log,
            "saved failed final assertion")
    return total


def load(path):
    raw = path.read_bytes()
    require(0 < len(raw) < 1024 * 1024, "small evidence input")
    return raw


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("evidence", type=Path)
    parser.add_argument("probe", type=Path)
    parser.add_argument("report", type=Path)
    args = parser.parse_args()
    raw = [load(args.evidence / name) for name in NAMES]
    data = [*(json.loads(x) for x in raw[:3]), raw[3].decode()]
    total = verify(data)
    probe = load(args.probe)
    expected = data[0]["sourceSha256"]["tests/WorldMapMainPortalDispatch/Probe.cs"]
    require(hashlib.sha256(probe).hexdigest() == expected, "same recorded Probe bytes")
    text = probe.decode()
    require(text.count("var deadline=DateTime.UtcNow.AddSeconds(30);") == 1, "single original deadline initialization")
    require(text.index("var deadline=") < text.index("async Task<Packet> Read()") < text.index("for(int leg="),
            "deadline outside Read and itinerary loop")
    mutations = [
        ("success relabel", lambda d: d[1].update(exit=0)),
        ("outer guard trigger", lambda d: d[1].update(bounded_failure="timeout")),
        ("larger deadline", lambda d: d[0].update(wholeProbeDeadlineSeconds=60)),
        ("movement acceleration", lambda d: d[0].update(speed=12)),
        ("reordered portal", lambda d: d[0]["legs"].reverse()),
        ("altered distance", lambda d: d[0]["legs"][0].update(euclideanDistance=1)),
        ("false final epoch", lambda d: d[2]["position"].update(mapEpoch=6)),
        ("missing timeout", lambda d: d.__setitem__(3, d[3].replace("System.TimeoutException: bounded actual Host response", ""))),
        ("nonfinite elapsed", lambda d: d[1].update(elapsed_seconds=float("nan"))),
    ]
    for label, mutate in mutations:
        candidate = copy.deepcopy(data)
        mutate(candidate)
        try:
            verify(candidate)
        except ValueError:
            continue
        raise AssertionError("mutation accepted: " + label)
    report = {"status": "SAVED_FAILURE_EVIDENCE_CONSISTENT_NOT_RUNTIME_PASS",
              "idealMovementSeconds": total, "negativeChecks": [x[0] for x in mutations],
              "inputSha256": {name: hashlib.sha256(value).hexdigest() for name, value in zip(NAMES, raw)},
              "probeSha256": expected,
              "limits": ["No route replay, build, original data re-decode or runtime test.",
                         "Recorded coordinates checked arithmetically, not independently reproven from WorldDB.",
                         "Receipt limits are checked; this is not independent proof of guard enforcement.",
                         "Discrete ticks and missing per-leg timestamps prevent a wall-clock impossibility claim.",
                         "No production defect, full itinerary success or source-heading implementation is established."]}
    with args.report.open("x") as output:
        json.dump(report, output, indent=2, allow_nan=False)
        output.write("\n")
    print("PASS saved failure evidence consistency and", len(mutations), "rejected mutations; NOT a runtime pass")


if __name__ == "__main__":
    main()
