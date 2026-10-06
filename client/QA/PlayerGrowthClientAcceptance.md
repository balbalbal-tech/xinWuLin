# NEW manual player growth client

The production business scene now offers a NEW manual player growth page from
both the business screen and current wanted-combat screen. It displays the
server's actual level, stored experience, potential, HP and derived combat
profile, status effects, task values, reading speed, timer state, supported source
callback receipts and persistence status. Known 86→87 admission is separate from
EXP threshold readiness: only the server can authorize the one-step upgrade.
The page names the explicit NEW refresh/effect/byte/timer policies and retains the
incomplete original `originalLevelUp`, native formula and original UI boundaries.

The outbound `PlayerGrowthRequest` contains only ProfileGeneration, Revision,
LifecycleRevision, CombatRevision and ActorRevision, plus the normal protocol
version and request ID. The client never supplies a level, EXP amount, cost,
potential, stat value or actor identity. Repeated clicks cannot send a second
upgrade while the first is pending. Duplicate replies cannot repeat allocation.

Each response requires the current authenticated selected owner, connection,
authentication generation, character generation, page epoch, request ID/opcode,
strict complete JSON and coherent component revisions. Unknown growth context or
combat data remains visibly unknown. A push may display actual partial effects
or timer completion, but cannot acknowledge a pending upgrade or enable another
one. Explicit refresh retires the older request and reads state; it never retries
an uncertain mutation. Partial and unsaved effects remain visible as actual
server facts, separately from callback completion and save confirmation.

Entering growth retires any pending combat action, target selection, dialogue and
cosmetic replay. A derived-profile combat push also retires the old combat page
and requires a fresh server read before re-entry. Owner generation, logout and
disconnect retire all growth state. Observation floors survive ordinary page
navigation and reject pre-growth combat stats even with an otherwise equal
combat revision. Actor level changes retire the old combat/training presentation.

## Executed validation

The final clean rebuild on 2026-10-06 at 21:28 UTC used the existing .NET SDK
8.0.425, Godot .NET 4.6.3 and local NuGet cache. It included the completed deferred
resume and actual-warrant live QA code. The local-cache-only rebuild completed
with zero warnings and zero errors; package vulnerability auditing was disabled
for that offline restore. No packages or tools were installed. Client/shared
source and both runtime DLL hashes were verified unchanged before and after all
of the following tests.

All eight headless synthetic controller suites passed on this final binary,
with 1,483 assertions in total:

| Scene | Assertions |
|---|---:|
| PlayerGrowthEnvelopeAcceptance | 299 |
| WantedRecoveryEnvelopeAcceptance | 303 |
| WantedCombatEnvelopeAcceptance | 186 |
| WantedLifecycleEnvelopeAcceptance | 212 |
| WantedWarrantEnvelopeAcceptance | 263 |
| WantedTurnInEnvelopeAcceptance | 102 |
| WantedEnvelopeAcceptance | 54 |
| WantedExperienceEnvelopeAcceptance | 64 |

The new growth suite uses the production BusinessMain and GameConnection with
scripted loopback TCP and explicit receive-queue race injection. It covers absent
and malformed fields, quoted numbers, unknown/duplicate/noncanonical JSON,
identity and revision fences, actual status/receipt coherence, the exact outbound
field set, double clicks and duplicate replies, partial callback/unsaved state,
explicit refresh, timer pushes, reopening with old stats, actor reconciliation,
unknown legacy context/HP/EXP, logout, disconnect and derived-profile retirement.

Final logs, JSON reports, the aggregate summary and source/binary SHA256 manifest
are in `player-growth-final-results-20261006/`. The authoritative closure files
are `PlayerGrowthClientRegressionSummary.json` and
`PlayerGrowthClientValidationHashes.json`. The latter also verifies the original
entry, project and transport Git blob identities remain unchanged. The final
client DLL SHA256 is
`d27b76fe61ee58bdc29e6bcb1307d81ca9624b9c6b60e385ff8fa671d72c0372`.

The earlier eight-suite run, first-build audit-cache warnings and its earlier QA
binary fingerprints are retained unchanged in the local diagnostic directory
`player-growth-results-20261006/`, which is excluded from the qualified publication.
Those historical results are not relabeled as tests of this final DLL.

The separate real-host/source workflows retain their own fingerprints:
`../../tests/PlayerGrowthHost/results/live-final-v3-20261006/` records seven live
modes and 392 assertions, including both actual write-failure off-page resume
cases. `../../tests/PlayerGrowthHost/results/warrant-live-final-v2-20261006/`
records the actual source-warrant live mode and 95 assertions. Each directory
contains its own `runner.json` and `source-hashes.json`; those records establish
which source and binaries were used at that time. The final synthetic rebuild
does not alter or replace those historical real-host fingerprints.

Original assets, original UI rendering, full original GS parity, manual input
and gameplay footage were not tested in this client validation. No original GS
executable, stopped NPC16 branch or old-Lua branch was run.
