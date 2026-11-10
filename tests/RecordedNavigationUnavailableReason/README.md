# NEW task-navigation unavailability reasons

The ordinary journal's disabled navigation now has an explanation in the first detail line and button tooltip: record not confirmed, task result uncertain, equipment pending/reconciliation, another interaction open, movement pending, or source target not verified. These are NEW explanations of existing gates, not recovered original strings. Original AutoPath/AutoWay waiting or silent-return behavior is not introduced.

## Permission and scope

A single RecordedTaskNavigationReadiness result determines both CanNavigate and its reason mapping. The original order, short-circuit evaluation and boolean outcome are preserved. The reason is not a capability: the original explicit navigation callback rechecks CanNavigate at click time. Displaying a reason never requests a read, waits automatically, changes routing, chooses a portal or sends an action.

Four production candidates are isolated in production-candidates with exact base hashes and diffs. TaskNavigation only moves its original boolean gate to the new availability partial; TaskJournal only adds the optional readonly reason delegate to its existing Open call; View shows the reason and retires that delegate with the view. Existing callers that omit it keep their previous behavior. The client uses default compilation for the added partial. Cross-map unique-source-portal selection is unchanged.

## Actual checks and boundaries

Pure first: 329 source-derived cases, 679 assertions. The exact old predicate is frozen as a differential baseline (only its test method name changes). Single gates, pairs and deterministic combinations match the candidate boolean result, exact evaluation trace and reason emptiness. Actual journal state remains unchanged, and changing a gate invalidates the next check. Peripheral owner fields and source-resolver outcomes are synthetic, not new authorization evidence.

Native first: 60 checks using the same candidate gate, actual state and View source. Physical explicit navigation works when allowed; an already-rendered enabled callback refuses after the gate changes. Fifteen concrete blocked states show their actual mapped reason, preserve precedence, issue no reads/actions, clear the old reason on recovery, and retire stale callbacks on owner loss. Reasons remain the first detail line at 1280×720 and 960×540. Existing callers without the optional delegate still work.

Both targets check actual PE/PDB/source identities and post-run pins. Native executes an explicit View/gate override; the two full Main wiring files are statically reviewed, not a complete Main build. No full Main/TCP/Host or rendered-pixel acceptance is claimed. The prior published progress74 View remains the required base; no earlier production feature is bundled as new scope.

## Guard and evidence

Pure: exit 0, 2.76 s, peak group/process 307996/157244 KiB, cumulative 4464640 bytes below 16 MiB. Native: exit 0, 6.27 s, peak 392676/296472 KiB, cumulative 38780928 bytes below 48 MiB. Both used initial 384-KiB preparation budgets and unchanged 120-second, 1024/768-MiB, disk and serial-lock guards. No bounded failure occurred; each lock was reacquired and released.

Only UTF-8 source snapshots, logs and audits are packaged. Records contain build paths/hashes, not credentials, binary assets or player saves. Actual compiled outputs remain in their cloud targets. Formal production has not been overwritten by packaging; apply only after verifying each required base hash.
