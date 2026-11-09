# Saved failed-circuit evidence consistency

This small static verifier answers only whether the saved Bianjing/Tianbo circuit
failure report is internally consistent with its arithmetic, partial position,
build/error log, and the exact recorded Probe bytes. It does not retry the failed
four-leg itinerary, modify the deadline, change source geometry/speed, or turn a
failed runtime into a passing acceptance result.

Inputs are the existing local `docs/map-bianjing-tianbo-circuit-20261108` evidence
and `tests/WorldMapMainPortalDispatch/Probe.cs`. They remain unchanged. This tool
does not publish the uncommitted failed candidate or imply that the evidence is
included in a clean clone. Its report records input hashes; retain the original
local evidence to reproduce the check.

Run only under the existing shared `runtime.lock` and unchanged `run_bounded.py`
guard after obtaining the coordinated test slot. Command inside the guard:

`python3 tests/WorldMapFailedCircuitEvidence/verify.py docs/map-bianjing-tianbo-circuit-20261108 tests/WorldMapMainPortalDispatch/Probe.cs <fresh-report.json>`

Nine negative mutations reject false success, a recorded outer timeout, a larger
deadline, acceleration, reordered portals, altered arithmetic, an incorrect final
epoch, removal of the timeout message, and a nonfinite duration. Neither packet
silence nor a production defect is inferred. The 30.122631-second ideal movement
sum is not a precise discrete-tick wall-clock lower bound.

## Recorded validation

The single guarded run passed in 0.25 seconds with exit 0 and no guard trigger;
all nine altered records were rejected. See `report.json`, `validation.log`, and
`validation.log.result.json`. The guard sampled this short-lived process at only
216 KiB RSS; that sampling value must not be treated as its exact memory peak.
The original failed candidate and evidence were neither replayed nor modified.
