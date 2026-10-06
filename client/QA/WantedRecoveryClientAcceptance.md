# NEW manual downed recovery client

The production business scene now has a NEW manual recovery page, reachable from
the business screen and current wanted-combat screen. It displays the server's
availability code, current HP/MaxHp, actual actor coordinates, task/reputation,
save status and historical recovery effect flags separately. A missing legacy
checkpoint remains unknown and disables the action. The policy is explicitly
`new-manual-downed-safe-return-v1`; this does not recover an original GS revival
rule, original resurrection UI, or missing UI resources.

`WantedRecoveryRequest` sends only the five server-issued revisions, plus the
normal version/request ID. HP, destination, cash, task state, time and rewards
are not client inputs. The server decides whether recovery is currently allowed.

Entering recovery retires the old target request, dialogue, selection, view and
cosmetic replay. Character/authentication/connection replacement does the same.
Committed actor movement also retires an open combat view. Actor, combat,
recovery and lifecycle revision floors survive page navigation within the same
owner generation. A `Changed` update can show actual effects but cannot consume
a pending request or enable another recovery. Refresh explicitly retires an
older request and reads state; it never resends an uncertain recovery operation.

## Executed validation

The final client build used .NET SDK 8.0.425 and Godot .NET 4.6.3. It completed
with zero warnings and zero errors. The fresh candidate initially lacked NuGet
asset files; restoring from the existing local package cache resolved that
environment prerequisite. No additional packages or tools were downloaded.

All seven headless synthetic controller suites passed on the final binary:

| Scene | Assertions |
|---|---:|
| WantedRecoveryEnvelopeAcceptance | 303 |
| WantedCombatEnvelopeAcceptance | 186 |
| WantedLifecycleEnvelopeAcceptance | 212 |
| WantedWarrantEnvelopeAcceptance | 263 |
| WantedTurnInEnvelopeAcceptance | 102 |
| WantedEnvelopeAcceptance | 54 |
| WantedExperienceEnvelopeAcceptance | 64 |

The recovery suite uses production `BusinessMain`/`GameConnection` with scripted
loopback TCP and explicit receive-queue race injection. It checks missing and
malformed fields, duplicate/noncanonical JSON, owner/connection/authentication/
epoch fences, phase/flag coherence, double clicks, the exact outbound field set,
partial cancellation and return effects, HP0 plus unsaved state, replay rejection,
reopen monotonicity, unknown HP and legacy checkpoint, logout and disconnect.

The logs, JSON reports, aggregate summary and final source/binary SHA256 manifest
are in `recovery-results-20261006/`. The manifest records every client/shared C#
source, project files and built client/shared DLLs used for these results.

## Limits

These are synthetic protocol/controller checks. They do not prove real-host
recovery, original source execution, loaded original UI, rendered death clips,
manual input or real gameplay footage. The separate
`WantedRecoveryLiveAcceptance` scene belongs to the real-host acceptance path;
its results must be assessed independently. No original GS executable, stopped
NPC16 branch or old-Lua branch was run by this client validation.
