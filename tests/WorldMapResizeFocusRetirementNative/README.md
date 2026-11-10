# Pending resize after interrupted held key

Status: candidate PASS65 across six scenarios. Production not yet integrated by this worker. The initial plan follows; see docs/world-map-ui/resize-focus-retirement-20261110/RESULTS.md for actual runs, preserved failures and limits.

The current View records Enter/Tab/Space and pointer holds to postpone a passive layout rebuild. PointWalk focus-out retirement invalidates gameplay pointer intentions, but does not clear pending resize key holds. This fixture uses native Viewport.PushInput Enter, real window resize and actual Control focus. ApplicationFocusOut is explicitly injected through Node.Notification, without a key-up. This is a component hypothesis, not evidence that an operating system drops key-up events.

Expected behavior: after focus is moved away from editing and no pointer is held, the pending resize must eventually rebuild. Three gameplay event counters must remain zero. The baseline observation is saved before the expected-behavior assertion. No private fields, rewritten predicates, full Main or server are used.

32 current production files plus Probe are SHA-pinned and matched against the built PDB; PE/PDB and loaded module identities are checked. Original donor assets are linked only at guarded prepare time after hash verification. The existing map guard remains 60s, group768MiB, process512MiB, cumulative32MiB; shared runtime.lock and disk preflight2415919104/stop2281701376 bytes. Await coordinator slot before the first attempt; retain every failed result and compiled artifact.
