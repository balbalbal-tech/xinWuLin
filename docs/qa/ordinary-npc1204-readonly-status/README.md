# Source NPC 1204: saved-state observation only

This change adds a read-only projection for the existing ordinary default quest 1204. It does not add a quest action, capability, opcode, save schema, reward write or source-menu choice. The Host receives the already compiled/verified ordinary deployment from the normal negotiated save binding, then reads one aggregate snapshot's `GenericRoot.Transaction.After`. Exact source NPC identity, definition/source/deployment identity, phase/progress and matching reward receipt are required. Missing or inconsistent facts yield `UnsupportedOrUnknown`, never an invented Available state. Completion uses the definition's reward receipt—not total/current available XP.

The original NPC status request's connection/world/menu/source checks remain in place. Quests 1201–1203 retain their original observer; 1205+ remain unknown. The Client's only acceptance change explicitly permits known 1204 rows after the existing scope/source-menu and `ExecutionEnabled=false` guards. Known saved state is not proof of current contact, action eligibility or permission to accept/submit a quest.

## Actual combined-build evidence

| Independent branch | Main checks | Main seconds | Observation |
|---|---:|---:|---|
| Complete E1 record-74 source | 29 | 13.184 | Active shown as Accepted at the actual source publisher |
| Complete E2 record-79 source | 29 | 12.716 | Completed shown at the actual source verifier |

Both new-combination Main windows pass strict relay and independent complete-prefix Store checks. They use normal selection and real NPC clicks, observe the exact reply reason in the existing visible read-only NPC body, retain the original source choices byte-for-byte, keep all execution flags false, and close without reopening. No task choice/Inspect/Prepare or reward action is used for observation. Normal Resume advances these independent sources to records 76 and 81 respectively; the read/display/close boundaries retain the same aggregate root. These are separate branches, not a new completion or reward earned by reading.

Two independent actual trusted-TCP Host branches each perform 14 status reads, including wrong scope/source/generation/replay negatives and a final serialized read barrier, with no aggregate write after normal Resume. These socket tests are not lobby/Main UI coverage. Host pure tests pass 90 assertions and Client state/body tests 46; **Ready/AwaitingSubmit is synthetic pure coverage only**, not an actual stored Ready UI window.

Full Host build passes in 162.30 seconds. The first full Client build fails in 99.45 seconds because five embedded assets are missing from the QA copy; that failure is retained. Exact central assets are restored and an independent 98.66-second retry passes without a source workaround. Build, driver and Main timings are distinct.

## Ordinary launch integration

`Start-ConfiguredWorld.ps1` now defaults this existing read-only NPC-status option on only when all four ordinary switches are enabled (All31Combat, All31SourceMotion, ManualLevel and CharacterDirectory), no explicit NpcStatus value was supplied, and none of the fourteen excluded legacy/experimental profile switches is active. Explicit `-NpcStatus:$false` wins. Original NPC-source prerequisites and the same argument emitter for both ends remain unchanged. There is no BAT change or new launcher.

The script has source review and 63 translated-static-predicate assertions only: PowerShell/BAT execution was unavailable and is **not tested**. Actual Main/TCP runs explicitly enable the existing CLI option; they do not prove Windows launch-script execution. NPC status is not warning/renderer enablement; default warning capability remains null with zero warning frames in these tests.

## Compatibility and limits

The initial Host-only proposal was insufficient: old Client `947fd100…` rejected known 1204 rows. The explicit Client whitelist is necessary and tested in the new combination. The previous `947fd100…` 31-map matrix remains unchanged and is not reassigned to these new Host/Client binaries. This release does not claim new-combination all-map coverage, quest-action coverage or original GS parity. Headless body/node checks are not pixel-renderer acceptance; renderer remains HOLD.

The four Host/Client source files match the actual runtime stage; the fifth product file is the separately reviewed launch script. The previous four manifest-cache sources are unchanged. All seven original safe evidence files are included verbatim; no raw saves, private role identifiers or credentials are published. Publication is not a CI pass.
