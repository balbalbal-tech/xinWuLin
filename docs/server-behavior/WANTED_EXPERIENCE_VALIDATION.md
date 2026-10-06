# Ordinary source experience: implementation and validation

Validation date:2026-10-06. This document records the implementation, source
boundaries and executed acceptance checks for ordinary source experience
accumulation. Source revisions are recorded in Git history and the per-run hash
manifests. Existing frozen combat reports remain separate historical evidence.

## Result and boundary

The optional `source-ordinary-exp-v1` mode lets an explicitly known ordinary actor
accumulate EXP through the next-level threshold. It clamps the stored balance at
2,000,000,000 and preserves the actor's actual level. It does not implicitly level
the actor, consume a next-level threshold, grant potential or invoke `OnLevelUp`.
Manual `LevelUp` remains unavailable.

Existing actors without imported experience facts retain
`explicit-known-no-level-change-v1`, including that mode's earlier threshold guard.
Supplying the new catalog path alone does not migrate an actor. A global policy may
coexist with actors still in legacy mode. Unknown class, predicate or global-cap
state is never silently converted to selector0, false predicates or a disabled cap.

This is a bounded implementation of the audited **actor EXP** transition. Native
shadow bookkeeping, logging and all original GS side effects remain outside the
claim. The replacement host's persistence/receipt guarantees are tested separately;
static instruction order is not proof of original durable transaction semantics.

## Source evidence

The preserved [finite evidence archive](wanted-experience-evidence/README.md)
contains original byte fragments, normalized disassembly annotations, exact
configuration bytes, source callback/excerpt, static vectors and an unchanged
verifier. It excludes the full executable and private fixtures.

The ordinary table comes from
[gs@5988037/settings/uplevel.txt](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/uplevel.txt):
1,383 GBK/LF bytes; Git blob `5bfe179827e1549ff43eb6aa71668dfb56fab64d`;
SHA256 `48253d936e687e54cc4c52d7e2f0ece05809a68f249178680cab5e43f8eb8511`.
The runtime independently pins all three identities and retains the100 immutable
data rows in physical order.

The audited `ModifyExp` wrapper `0xe576ff` calls ordinary mode-zero helper
`0x5c3346`, then returns the actor's current EXP. The actor balance is the signed64
field at `actor+0x1800`; actual `GetLevel` reads `actor+0xd6`. A separate pair of
bookkeeping fields has multi-level arithmetic, but is not the actual level/EXP
authority. The separately registered `LevelUp` wrapper calls helper `0x4e1040`;
that helper advances one level only after its own prerequisites, subtracts the
target-row threshold, grants the target-row potential, performs refresh work and
dispatches `OnLevelUp(newLevel)`.

For selector0 the loader uses physical row `targetLevel+1`, with
`T=column2+2,000,000,000×column3` and potential in column4. All column3 cells in the
pinned file are empty and take the loader's requested zero default. The native
threshold accessor permits1..100; the potential accessor permits1..99. Row100's
2e9 value is a storage cap, not permission to reach level100. The separate level-up
checks establish actual cap99.

## Supported ordinary award

The same trusted actor must have actual level1..99 and integral stored EXP0..2e9.
Its selector must be explicitly0, both native predicate facts must be known, and
the signed32-bit configured global cap must be explicitly supplied. The projection
admits finite strictly positive awards; the wanted caller separately verifies its
exact source request `GetLevel() × GetLevel() × 12`.

1. Clamp the wrapper's positive award to2e9 and truncate toward zero
2. If the configured cap is nonzero and actual level is at/above it, return unchanged EXP
3. Otherwise predicate5, then predicate6, each cause the same early actor-no-write return
4. With passing gates, add the integer delta and clamp actor EXP to the table's row100 cap
5. Return the new balance while leaving actual level unchanged

A negative nonzero global cap also blocks admitted positive actual levels under
the signed comparison. These known native gate returns let the original quest
source continue; they are not failed rewards invented by the host. At an already
capped balance, passing gates still correspond to the add/write/clamp path even
though `AppliedDelta=0`. A positive fraction below1 has the distinct projection
code `ordinary_exp_actor_projection_fraction_truncated_to_zero`; this is not a
claim of a complete native no-op. Zero, negative and nonfinite awards, unsupported
selectors and invalid balances/levels produce explicit projection-domain errors,
not assertions of original general refusal semantics.

`RequestedDelta` is the wrapper's bounded integer. `AppliedDelta=After-Before` is
the real stored change, including partial saturation or zero for a gate. The
source still issues its own messages and later effects in its original order;
the source's requested-amount message does not imply the balance grew by that
amount. The later source `GetLevel` observes the same unchanged actual actor.

| Level86 case | EXP before | Requested | Applied | EXP after |
| --- | ---: | ---: | ---: | ---: |
| Exact threshold | 477,675,627 | 88,752 | 88,752 | 477,764,379 |
| Already ready | 477,764,379 | 88,752 | 88,752 | 477,853,131 |
| Saturation | 1,999,999,999 | 88,752 | 1 | 2,000,000,000 |
| Already capped | 2,000,000,000 | 88,752 | 0 | 2,000,000,000 |
| Known gate denial | 477,675,627 | 88,752 | 0 | 477,675,627 |

All rows retain actual level86. `T(87)=477,764,379` and `P(87)=11`; this feature
never consumes that threshold or awards those potential points.

## Explicit stopped-store import

The new import adds context to an **already existing owned combat actor**. It does
not create an account, actor, HP/EXP state, quest completion or death. Stop the
server first; `BusinessStore` must obtain its ordinary exclusive store lock. There
is no network import endpoint. A single invocation accepts one offline import
mode and an input file bounded at512KiB.

All JSON fields shown below are required, including zero and false values.
Property names use the actual case-sensitive production schema. Unknown members
are rejected. The allowed provenance strings are `new-test-fixture`,
`trusted-existing-state` and `new-host-policy`; observations must be nonblank,
at most512 characters, with no control characters.

This schema example assumes an explicitly created isolated fixture actor1234,
generation1 and current combat revision7. Replace those identity/revision fields
and observations with the **actual verified** state for the intended store. The
zero cap and false predicates here are deliberately declared fixture facts, not
assumed original defaults or values inferred from a healthy HP bar.

```json
{
  "Version": 1,
  "Policy": {
    "Version": 1,
    "ProvenanceKind": "new-test-fixture",
    "Observation": "NEW isolated fixture deliberately configured with global award cap0.",
    "ConfiguredGlobalCap": 0,
    "CatalogSha256": "48253d936e687e54cc4c52d7e2f0ece05809a68f249178680cab5e43f8eb8511"
  },
  "Players": [
    {
      "CharacterId": 1234,
      "CharacterGeneration": 1,
      "ExpectedCombatRevision": 7,
      "Facts": {
        "Selector": 0,
        "Predicate5": false,
        "Predicate6": false,
        "Observation": "NEW isolated actor explicitly assigned ordinary selector0 and both predicates false.",
        "ProvenanceKind": "new-test-fixture"
      }
    }
  ]
}
```

The batch requires1..100 distinct players, matching ownership, generation and
combat revision, actual level1..99, matching observed level and EXP0..2e9. It
rejects missing facts, other selectors, existing actor facts, stale revisions,
interrupted/recovery-blocked source state and unfinished death receipts. The one
global policy may be installed once or supplied identically for another actor;
any differing established policy is rejected, including changed provenance text.

The importer validates the whole batch on a private whole-state clone. It changes
only the global policy if absent, selected actors' facts, derived
`NextLevelExperience=T(actualLevel+1)` and selected combat revision increment. It
preserves existing actual level, HP, EXP and all other game effects. Shared/world
capacity reservations and atomic snapshot replacement are enforced before the
proposal becomes current. Omitting a catalog on later startup, providing a changed
catalog or tampering with the derived threshold fails admission.

## Actual CLI

Commands below run from the repository root with an already built .NET8 host,
the approved native business-Lua bridge and verified map package. Substitute the
explicit approved save/import/map paths; no player defaults are created by them.

Stopped import through the production entry:

```sh
dotnet server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll \
  --data-dir /approved/existing-save \
  --maps /approved/maps_s.pak \
  --wanted-lifecycle-data server-business/Online/WantedQuest \
  --wanted-experience-data server-business/Online/WantedCombat/ExperienceSources \
  --import-wanted-experience /approved/known-experience-import.json
```

It returns `mode="trusted-offline-known-experience-context-import"` and the actual
imported character IDs. The stopped experience import requires lifecycle data and
maps, but does not require a combat-config flag because it operates on existing
validated combat state.

Start the source lifecycle/world-combat runtime for that existing profile:

```sh
dotnet server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll \
  --business-data server-business/ModernLua/data/npc-learning \
  --data-dir /approved/existing-save \
  --maps /approved/maps_s.pak --port 9001 \
  --wanted-lifecycle-data server-business/Online/WantedQuest \
  --wanted-combat-config config/wanted-combat-v1.json \
  --wanted-death-data server-business/Online/WantedCombat/DeathSources \
  --wanted-experience-data server-business/Online/WantedCombat/ExperienceSources
```

This matches the production option wiring exercised by the dedicated host fixture.
If using `server/bin/Debug/net8.0/Jianxia2.Server.dll` instead, add
`--business-runtime` to route to the same `BusinessEntry`; omit that switch for
the direct BusinessHost DLL. Existing separate legacy dialogue/turn-in profiles
still require their matching source options. These examples use the canonical
lifecycle profile. The business server listens on loopback only.

## Executed validation checkpoints

These checkpoints record their own source/binary hashes and scope. Later test
additions do not retroactively change a previous run's pass count. Builds/tests
must run serially under the shared lease; no original GS execution is involved.

| Checkpoint | Verified result | Evidence |
| --- | --- | --- |
| Exact source + pure actor projection | 845 assertions;20 static award vectors;100 rows; build0 warnings/errors | [Rules suite](../../tests/WantedExperienceRules/README.md) |
| Stopped-store authority import | 249 assertions; build0 warnings/errors | [Import suite](../../tests/WantedExperienceImport/README.md) and its `results/` |
| Real production TCP/source workflow, final expanded suite | 12 scenarios,501 assertions; source/binary hashes stable; private fixtures removed | [TCP report](../../tests/WantedExperienceHost/results/tcp-final-20261006/report.json), [runner](../../tests/WantedExperienceHost/results/tcp-final-20261006/runner.json) |
| Client controller + existing regressions | 638 assertions:574 prior regressions +64 experience checks; build0 warnings/errors | [Client verification](../../client/QA/WantedExperienceVerification.json) |
| Real server → Godot controller, historical five-mode checkpoint | 623 assertions; source/binary hashes stable during that run; headless | [Live runner](../../tests/WantedExperienceHost/results/live-20261006-1443/runner.json) |
| Repository-only evidence verification | 27 finite ranges,5 registrations,100 rows,21 static vectors/33 steps | [Archive result](wanted-experience-evidence/archive-verification-result.json) |
| Direct restart around EXP persistence failure | Two scenarios,90 assertions in the focused run; also included in the final expanded TCP suite | [Fault report](../../tests/WantedExperienceHost/results/persistence-corrected-20261006/report.json), [runner](../../tests/WantedExperienceHost/results/persistence-corrected-20261006/runner.json) |
| Final real rendered experience run, exact86 | 127 assertions; stable source/binary hashes, persisted readback, restarted authentication and private cleanup | [Render runner](../../tests/WantedExperienceHost/results/render-20261006-exact86/runner.json), [exact86 host result](../../tests/WantedExperienceHost/results/render-20261006-exact86/exact86/runner.json) |
| Affected server compatibility | Five suites,1,986 assertions; default server build0 warnings/errors;410 tracked source files unchanged | [Compatibility verification](../../tests/WantedExperienceHost/results/compatibility-20261006-1505/verification.json), [default build log](../../tests/WantedExperienceHost/results/compatibility-20261006-1505/default-server-build.log) |

The final TCP checkpoint contains eight complete source workflows, import/startup
admission scenarios and two persistence-failure/direct-restart cases. It supersedes
the earlier10-scenario/404-assertion checkpoint without rewriting that report. It
uses authenticated production TCP, original source officer
acceptance, trusted host arrival, actual combat HP/death, source-created companions,
source rewards, original officer turn-in, disk reload and restarted authentication.
It also checks source gate denials and a second actor retaining legacy mode.
It never seeds a completed task or death. The source branch after the third
`GetLevel` confirms unchanged actual level86; the test seam controls only existing
source draw choices and does not change combat RNG.

The five Godot modes are `exact86`, `already-ready`, `capped`, `gate-cap` and
`gate-predicate`. Each uses the production controller and real host for
acceptance/combat/turn-in/relogin, with an independent stopped-store check. Private
credentials, tokens, saves and connection files are removed by the runners;
published reports are sanitized. Reports must be read at their exact checkpoint,
not treated as proof of later edits or complete GS parity.

The historical five-mode run and the final rendered run have matching production
server/client source and DLL hashes. Their complete manifests are **not identical**:
the later run adds `PersistenceFaultTests.cs`; `tests/WantedExperienceHost/Program.cs`,
`run_tcp.py` and the host test DLL changed for those additional fault cases. The
[historical hashes](../../tests/WantedExperienceHost/results/live-20261006-1443/source-hashes.json)
and [final rendered hashes](../../tests/WantedExperienceHost/results/render-20261006-exact86/source-hashes.json)
preserve that distinction. The623 headless assertions and127 rendered assertions
are separate executed checkpoints, not a claim that every file belonged to one
unchanged test build.

The final `exact86` run renders the real Godot window and original model assets
using the established NEW target mapping and QA HUD. Its41.366667-second H.264
recording has1,241 frames at30fps,1180×812. Inspected video frames at3.0s and40.5s
show stored EXP477,675,627→477,764,379, actual level86 in both, and an explicit
manual-upgrade-unavailable message. The production TCP workflow completes actual
main/three-companion deaths and source officer turn-in, then verifies restarted
authentication and persisted EXP. This establishes rendered experience behavior
for that case; it does not establish original UI or NPC-model parity, a native GS
runtime, manual mouse operation or explicit LevelUp support.

Media is delivered separately rather than linked to an executor-local file. These
content identities let a recipient verify the delivered files without treating a
non-repository path as a public artifact:

| Media filename | Bytes | SHA256 |
| --- | ---: | --- |
| `wanted-experience-real-server.mp4` | 1,762,454 | `94854d3831c650aa85940a96fc276431e25f7245845053d0bbe25b4256b7a128` |
| `wanted-experience-real-host-idle.png` | 137,216 | `1040c34538c09b00efafc791b4c58da48385ca2fb00a1d48270483984de78a61` |
| `wanted-experience-real-host-complete.png` | 199,774 | `7b5583b032fcde48994e40a323129ca0fa7587f12560bc998990d88fc109ea3f` |

The final compatibility pass independently ran WantedWorld179 assertions,
WantedWorldSourceHost8 scenarios/510 assertions, WantedLifecycleHost21/464,
WantedTurnInHost12/150 and BusinessHost20/683: five suites totaling1,986 assertions.
Every suite built and exited successfully; the full default server build had zero
warnings/errors. All410 tracked source identities stayed unchanged during the pass,
and its private directory was removed. These checks preserve the existing server
workflows alongside the optional source-EXP mode; they do not broaden the native
semantics or visual claims above.

The two persistence cases induce a write failure at the actual source `ModifyExp`
boundary, after real acceptance and lethal combat. The fault remains installed
through shutdown; the test does not repair or flush an in-memory prefix before
restarting. Before the EXP commit, the durable balance is477,675,627; after that
commit but before its completion checkpoint, it is477,764,379. In both cases actual
level stays86, `PendingEffect=ModifyExp` and the death receipt remains `dispatching`.
The directly reopened disk state and newly authenticated host retain the same
durable prefix, block the interrupted source route, and make zero source calls
after restart. No companion, spirit or officer reward is fabricated, and no second
EXP award occurs. This proves fail-closed preservation at these tested boundaries;
it does not claim automatic recovery/completion of the interrupted quest.

To reproduce the already implemented suites after a serial build:

```sh
dotnet build tests/WantedExperienceRules/WantedExperienceRules.Tests.csproj \
  -m:1 --disable-build-servers /p:UseSharedCompilation=false
dotnet tests/WantedExperienceRules/bin/Debug/net8.0/WantedExperienceRules.Tests.dll .
dotnet build tests/WantedExperienceImport/WantedExperienceImport.Tests.csproj \
  -m:1 --disable-build-servers /p:UseSharedCompilation=false
dotnet tests/WantedExperienceImport/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll .
dotnet build tests/WantedExperienceHost/WantedExperienceHost.Tests.csproj \
  -m:1 --disable-build-servers /p:UseSharedCompilation=false
python3 tests/WantedExperienceHost/run_tcp.py \
  --dotnet /approved/dotnet --native-directory /approved/wanted-death-native-api1 \
  --maps /approved/maps_s.pak --output /fresh/results/tcp
```

The TCP runner's optional `--persistence-only` selects the two EXP
write-failure/direct-restart cases. Use a fresh
output directory for every run. Client and live runner commands are documented in
[client acceptance](../../client/QA/WantedExperienceAcceptance.md) and
[host acceptance](../../tests/WantedExperienceHost/README.md). An actual rendered
run requires the existing approved display and the explicit `--render` mode;
passing a headless run never supplies screenshots or video evidence.

## Remaining explicit LevelUp work

Do not implement automatic leveling or a UI upgrade action from this table alone.
The remaining separate feature must establish and implement:

- The authorized explicit request/command route, actual forbid state and any
  supported target-row condition string
- Native stat/state refresh calls from `0x5a94c2`, including the real attribute
  getter/setter effects; no level×30 or other invented HP/MP formula
- A real one-level transition with threshold subtraction, remainder preservation,
  target-row potential grant and same-authority level/EXP persistence
- The complete `OnLevelUp(newLevel)` script/VM route, trigger2024 and timer state,
  task3510 destiny state, poison-immunity state, task1538 byte update and actual
  PK/fight-state handling, including the source's conditional relocation
- Callback dispatch/completion/failure semantics and synchronization; native
  writes occur before dispatch, so atomic rollback must not be assumed

For L86→87 specifically, the callback's source destiny row uses74, with the real
current task3510 value. At99, `ForbitLevelUp(1)` is requested by the source callback.
These facts describe outstanding requirements, not behavior this feature performs.
The client reports threshold readiness honestly, labels row100 as storage cap at
actual level99, and exposes no fake upgrade button, level100 permission or local
EXP/level mutation.

## 后续有限成长入口

本报告的原普通经验累积仍不自动升级。后续[NEW手动86→87成长](PLAYER_GROWTH_VALIDATION.md)已另行验收原表经验扣除、潜能增加、明确自有刷新和有限真实回调。它没有把本报告中未闭合的原生刷新／全等级／全职业语义改成已证事实。
