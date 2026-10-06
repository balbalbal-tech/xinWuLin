# Source ordinary experience: real host acceptance

This NEW isolated fixture imports explicit level86 player state into a stopped,
exclusive private store. It then uses the production TCP server, real source officer
acceptance, trusted host arrival, source target dialogue, actual HP combat, original
main and companion death scripts, and original officer turn-in. It never imports a
completed task, target, death receipt or reward. Combat RNG is untouched. Only the
existing friend-test source draw seam selects the defeat/companion/reward branches.

The optional source policy is installed only through `ImportWantedExperience` using
explicit selector0, predicate5, predicate6, configured global cap and pinned catalog
facts. A second actor deliberately has no new facts and must retain legacy mode.
All scenarios keep actual level86, including source code reached after the third
`GetLevel` call. Manual `LevelUp` remains unavailable.

TCP scenarios:

- Exact threshold: 477675627 + 88752 = 477764379 = T(87)
- Already ready: 477764379 + 88752 = 477853131, with actual level still86
- Saturation: 1999999999 + 88752 is stored as2000000000
- Already capped:2000000000 stays2000000000, without rejecting the quest
- Known configured cap86, predicate5, and predicate6 each deny actor XP while the
  original task completion, messages, companions, spirit reward and turn-in continue
- Legacy no-context state keeps its declared threshold and original mode
- Missing or malformed source context, catalog mismatch, duplicate owner, stale
  generation/revision and attempted established-facts replacement fail atomically
- Every real workflow checks cross-owner/stale requests, network context forgery,
  replay, stopped-store reload, and restarted authenticated production host state
- Two additional real death scenarios hold write failures through shutdown: before
  the first XP commit and after that commit but before its next source checkpoint.
  Each directly reopens the last successful disk prefix in a new store and server;
  it never repairs the failed process. The disk retains `PendingEffect=ModifyExp`,
  actual level86, a dispatching death, zero companions, and exactly the appropriate
  XP balance. Fresh authenticated TCP requests cannot replay source XP or companions

Fixtures use random local credentials in mode0700 directories and mode0600 live
connection files. Credentials, dialogue tokens, saves, signals and raw logs are never
exported. Reports contain sanitized assertions and source/binary/native SHA256 closure.

Build and run only under the shared serial build/runtime lease:

```sh
dotnet build tests/WantedExperienceHost/WantedExperienceHost.Tests.csproj \
  -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false
python3 tests/WantedExperienceHost/run_tcp.py \
  --dotnet /approved/dotnet --native-directory /approved/wanted-death-native-api1 \
  --maps /approved/maps_s.pak --output /fresh/results/tcp
```

The separate live runner uses the already-built production Godot controller and
`res://QA/WantedExperienceLiveAcceptance.tscn` against a real host. Its five modes are
`exact86`, `already-ready`, `capped`, `gate-cap`, and `gate-predicate`. Each performs
full real acceptance/combat/turn-in/relogin and independent host disk reload.

```sh
python3 tests/WantedExperienceHost/run_godot_live.py \
  --dotnet /approved/dotnet --godot /approved/Godot \
  --native-directory /approved/wanted-death-native-api1 \
  --maps /approved/maps_s.pak --output /fresh/results/live --mode all
```

For actual window capture, run from the approved existing display with `--render`
and one mode. Rendered evidence uses the provisional target mapping; it does not
claim original NPC appearance, original UI, full native side effects or GS parity.

Verification results belong in fresh output directories. This document describes
the test contract; only a successful runner report establishes a verified run.

## Verified TCP checkpoint

`results/tcp-first-20261006/runner.json` records a successful10-scenario,
404-assertion run: eight complete real source workflows plus atomic import and
startup-authority cases. The explicit serial build completed with zero warnings or
errors. Source, executed binaries and native fingerprints remained stable during
the run; the private runner directory and all nested fixtures were removed. The
live Godot evidence is separate and is not implied by this TCP checkpoint.

The expanded final suite is recorded in `results/tcp-final-20261006/`:12 scenarios,
501 assertions,128 stable source/binary/native fingerprints, and verified private
cleanup. Its two persistence-failure cases independently retain477675627 before
the XP commit and477764379 after it, with zero source calls after direct restart.
The focused two-case check also passed90 assertions in
`results/persistence-corrected-20261006/`. Add `--persistence-only` to `run_tcp.py`
to run those cases alone. Assertion counts vary with actual unmodified combat RNG.
