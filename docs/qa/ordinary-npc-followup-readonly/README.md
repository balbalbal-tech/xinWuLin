# Ordinary NPC saved-state observations: tasks 1205–1208

Five product files extend the existing read-only status path: Talk 1207, Kill 1205/1208, Guide 1206, their session dispatch, and the Client's explicit known-task whitelist. The already published 1204 observer, Host deployment injection, source menu, UI body, protocol, launcher and save schema remain unchanged. This release has source/pure/codec/full-build evidence only: **no actual Main/TCP/gameplay window for the final combination or new tasks 1205–1208 has been run.**

## Trust and authority boundaries

The normal Host injects an already verified ordinary deployment and reads one locked current Store snapshot. Store recovery validates aggregate bytes, complete transition/death/GuideVisit history and publishes immutable current state; the observer does not reopen history, reconcile deaths, Inspect/Prepare, grant capabilities, commit roots or issue rewards. Exact NPC identity/source role, deployment, quest source, instance and phase/progress must agree. Missing or contradictory data produces UNKNOWN, not Available or current action eligibility.

- Talk 1207: Active progress 0, Ready progress 1, or Completed progress 1 with its unique exact reward receipt. Its source career mask is 8, unlike 1204's mask 4; old 1204 fixtures do not establish real-character eligibility for 1207.
- Kill 1205/1208: target count 3; Active progress 0–2, Ready 3, Completed 3 with the exact definition/source/instance/XP receipt. Stored progress is not a new kill credit or proof of a newly played kill sequence.
- Guide 1206: target count 1 and reward definition 650. Active requires no GuideVisit; Ready/Completed require one matching source/instance/full target and canonical visit receipt, plus the appropriate reward condition. Historical visit epoch/pose is not compared to the current session as if it were current action authority. An unrelated orphan visit must remain UNKNOWN.

The Client still requires its original connection/view/world/NPC/menu/source matches and execution-disabled guards. Tasks outside the explicit whitelist, including 1209+, remain UNKNOWN-only. Source choices and all execution permissions are unchanged.

## Executed evidence, not gameplay claims

| Layer | Recorded assertions / cases |
|---|---|
| Talk 1207 pure | Host 112; intermediate Client 94 |
| Kill pure | Host 200; intermediate Client 136 |
| Intermediate Kill bridge | 16 cases / 128 assertions |
| Guide pure | Host 129; final Client 180 |
| Final Host → production codec → Client state → body bridge | 22 cases / 170 assertions |

New-task positive states are explicitly synthetic pure data. Authentic source catalogs/definitions and production code are used, but these fixtures are not recovered lawful new-task histories and introduce no fake committed deaths/visits. Older complete real 1204 roots support legacy/missing-new-task regression only. The final bridge uses actual Host-generated reasons through the production codec and Client/body model; it is not a network or actual Main rendering window. Intermediate Client counts belong to intermediate source versions, not separately run final binaries.

The final five-source stage passes one full Host build in **167.63 seconds** and one full Client build in **97.65 seconds**, each with zero warnings/errors, under the original bounded single-worker build settings. Exact source and binary pins are in `evidence/`: Client `60508307…`, Host `a8819820…`, both Shared `fdeab32e…`. Full compilation is not game execution. Neither the older `947fd100…` 31-map matrix nor the `492…/f871…` actual 1204 windows is reassigned to this combination. Renderer remains HOLD.

## Failures preserved

The evidence retains four QA failure records: the initial 1207 invalid-role expectation, two Kill diagnostic-fingerprint failures on default/null arrays before calling the observer, and the Guide CS0121 helper compilation ambiguity. Repairs changed test diagnostics/expectations, not product behavior to make tests pass. The source-review orphan-visit correction was frozen before the superseded Guide draft ran. See the original failure boundaries and source lineage for precise pins; none is silently presented as an original PASS.

## Included test sources

`tests/` contains ten exact executed Program/project files: three Host pure suites, the final Client suite and the final bridge. They intentionally preserve their original QA-layout references, package/DLL dependencies and command-line complete-root inputs. They are review/reproduction witnesses **not promised runnable from an arbitrary clean checkout**. No unexecuted portable-project rewrite is substituted. Final Client tests cover earlier source scopes, so redundant intermediate Client test copies are omitted; original test hashes/results remain in the safe summary.

This package contains five product files, ten test files, six unchanged safe evidence files and this README. No raw save, real role identifier or credential is published. Clearly synthetic `unit-only-menu-token` values in tests are fixtures, not authentication secrets. Publication is not a CI pass.
