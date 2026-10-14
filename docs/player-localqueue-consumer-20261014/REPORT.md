# Isolated Player local data-event consumer

## Implemented scope

Recovered `4e72c0` plus thin `4cd056` and `4cd0e0` queue wrappers, in a new `PlayerLocalQueueConsumer` module and console regression project. Existing `IntrusiveLists` and `PlayerPreCheckerCallbacks` files are unchanged from fixed main `ba3ee95f840c21762610032d084eac8ac1a353b2`. In particular, tag 2 calls the existing `AttemptSaveQueue4cd16a`; it is not duplicated.

Static provenance: original study SHA256 `33cb4209a2cc0b0d0fb6d7287f3d480fb17e73f0777a8b5a060778c3166221db`; six ASM files, 1,540 instruction bytes and 41 call sites independently compared with the original ELF. The original GS was read only, never executed.

The implementation starts with the real persistent local-list First query, even if the list is empty. Flag 10 short-circuits flag 40. If either is set, the entry-only gate preserves `signed(low32(global+24 - Player+5fc8)) <= 29`. Global +24 is a raw counter with unresolved writer and units. It is not the accepted-frame counter at +1c and the threshold is not labeled frames or seconds.

An overdue nonempty list logs the captured tag, freshly tests flag 40 then flag 10, and passes the printf arguments in exchanging/quitting/tag order. Dispatch then reads the tag again. Known tags unlink the captured node before their specific reached reads/calls:

- Tag 0 invokes mandatory whole-function `PrepareRemovePlayer4cbb50`; the normal return is ignored.
- Tag 2 invokes the existing save-queue wrapper. It independently resolves a Player and uses that Player's +5fa0 node. The dequeued event node can be a different node.
- Tags 1 and 3 independently resolve NPC using the fresh Player +178 value. With a nonnull NPC, a fresh Player index goes through the PLAYER pool. The wrappers require a nonnull Player and an unlinked resolved +5fa0 node, then append to distinct global queues +130ac0 and +130af0. These queues remain distinct from save +130a38 and local Player +5f70.
- Only successful tag 1/3 enqueue runs `5a9398(savedNPC,0x200,1)`, `4dcea8(originalPlayer,0x10,1)`, then `4e3538(originalPlayer,1)`. NPC identity is saved across helper callbacks.

Every known branch, including normal helper failure or null NPC, performs fresh First, then fresh raw global +24 read, then Player +5fc8 write. The captured First result controls the next iteration. No next-node snapshot and no per-node entry-gate recheck are introduced. Callbacks may change list membership, payloads, counters and flags; those mutations become visible at the actual subsequent source read/query sites.

## Explicit integration boundaries

Mandatory synchronous providers supply storage, PLAYER/NPC resolution, diagnostics, `4cbb50`, NPC flag/effect `5a9398`, Player flag setter `4dcea8`, and `4e3538`. No permissive production default exists. An unavailable reached provider throws; a legitimate zero pool result is distinct from missing integration. Mandatory providers are not eagerly called before their source reach points.

`4cbb50` remains a whole-function external boundary. Its one-level ASM and diagnostic strings are retained for review. This module does not invent a 1..1799 range guard, recover its `4ccfcc` operation, or claim real quit/flush/save completion. Likewise, the wider implementations of `4e3538` and `5a9398` are not recovered here.

The existing `New_PlayerQueueObjects` supplies fixed source-address-to-object identities. `New_PlayerEventPayloads` adds an immutable reverse node-to-source-address association checked against that same map; every payload DWORD +24 read is live. It rejects missing, conflicting, duplicate, sentinel or overflowed associations instead of synthesizing a tag.

The mandatory local-list resolver is NEW binding plumbing and must return the exact persistent list mapped at the requested address. Every resolution is checked before the unchanged `Recovered_FirstAt4f23a8` method is called. Tests inject failure at this binding boundary and verify committed-prefix behavior. They do not claim that valid managed First itself can throw. Replacing list identity is rejected as a NEW binding error, never used to simulate a native path.

## Deliberate managed differences

- Unknown native stable tags loop indefinitely without unlink, refresh or timestamp. `New_UnsupportedPlayerEventException` is an explicit NEW finite refusal. It leaves the captured node and completion timestamp untouched; prior completed iterations remain committed.
- Every call requires an explicit nonnegative `newIterationBudget`, with no hidden default. `New_PlayerEventIterationBudgetException` is NEW safety behavior before the next dispatch; it preserves the completed prefix and captured next node. Repeated reinsertion can reach it. It is not a native queue or cadence limit. Negative budget rejection is NEW input validation before source execution.
- Existing intrusive-list reciprocal ownership, sentinel, topology and node-capacity guards remain unchanged. Checked opaque-address arithmetic and stable mapping checks are additional managed-domain limits. No malformed native-memory equivalence is claimed.
- Exceptions do not trigger rollback. Already unlinked nodes, enqueues, side effects and previous timestamps stay committed. A timestamp for the current iteration is reached only after branch callbacks and fresh First. A failing provider can itself have committed effects before throwing; the module neither catches nor compensates for them.
- Caller serialization and no reentrant consumer invocation are required. Synchronous mutation of valid list membership and storage at callback boundaries is supported.

## Verification and retained artifacts

See `TEST_EVIDENCE.md`, `BUILD_INPUTS.json`, `FIXED_MAIN_DEPENDENCIES.json`, `PDB_CLOSURE.json`, static-verification log and negative-control logs. Final Debug and Release runs use the restored production source. All PDB documents are retained and checksum-matched; DLL CodeView IDs and embedded SHA256 checksums bind those PDBs to the actual assemblies. `ARTIFACTS.json` identifies the executable, dependency DLL/PDB pairs and runtime metadata retained in the candidate.

Builds use .NET SDK 8.0.425 serially, `-m:1 -nr:false -p:UseSharedCompilation=false`, no external packages, and explicit build-server shutdown. The exact overlay contains only the new module/tests and bounded evidence documents. Fixed-main dependencies and the isolated `NuGet.Config` are build inputs, not replacement overlays.

This is an isolated recovered consumer, not Host integration, an HP85 producer, a mobile packet mapping, a database consumer, a complete Player lifecycle or an original-GS runtime validation.
