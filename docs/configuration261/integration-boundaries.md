# Configuration 261 integration boundaries

Scope and verification contract for batch 261. Base: batch 260 commit `43c6100bb1a42cf5fc7e968de64983fbbed49bdd`. Individual lane checks do not establish a combined pass.

## Authority

Gameplay sources are the complete original GS tables and Lua at `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`. Client worlddb projections are not substitutes for missing gameplay fields. Generated client/shared projections may be rebuilt from trusted configuration; that is distinct from adding handwritten behavior for each content ID.

Keep three categories separate: original GS values, explicitly NEW adapters/policies, and frozen legacy protocol or save constraints. No original GS executable is run. Unknown provenance stays unknown; this batch does not re-label existing spawn files as proven GS sources.

## What this batch changes, and what it does not

- Skills: seven blade-root costs use the version-2 source-generation chain through actual debit. Catalog 45 and policies 51/52/53 are separate from historical catalogs 9–44 and policies 48/49/50. The isolated source 2-to-9 test demonstrates propagation, not a production change to original GS costs. This is not proof that every skill or every combat mechanic is complete.
- Medicine: a versioned execution profile controls the supported immediate percentage effects. The production original percentage stays unchanged. NEW 61/62 tests are separate from source provenance. Legacy grants, receipts and v1 wire bytes retain their interpretation. The original native formula body remains unproven; this work reuses the documented existing implementation.
- NPCs: complete GS base attributes feed the existing ordinary stationary single-target unarmed path. NEW health multipliers 1/2/3 produce 144/288/432 for the admitted source template. Every active/archive domain must retain the same supported template/display binding. No expansion to all combat modes is claimed. Cold start validates histories and domains but creates a fresh full-health NPC; wounded live NPC HP was not persisted by this subsystem.
- Tasks: supported source actions and conditions determine the admitted task flow and its derived experience budget. The existing reward capability vocabulary remains 10/20/40/80/160/300/500, and growth remains level 1 to 2. Arbitrary AddExp values are not yet generic. Original production admission still contains task 261; task 262 with 20 EXP is an independently identified NEW test fixture. Task-flow v2 requires an explicitly new world directory and a trusted catalog-bound local marker, without changing global OnlineState.Version.
- Equipment: full-table source fields can produce a separately authorized new inventory instance and equipment projection. The NEW type/appearance mapping is an adapter, not proof of the original visual identity. Stage 261A covers inventory, wearing, base contribution and cold read. New configured weapons are not admitted to the old combat formula: a new cast while wearing one is rejected before resource debit. Historical receipts must not roll back the currently worn item.

## Legal profiles, not an imaginary all-features profile

Root blade costs, root medicine and configured equipment have a supported integration test profile. NPC health-v2 uses its existing restricted basic/practice path. Task-flow v2 uses its separate starter/manual, non-combat profile. Do not remove admission guards to force all five features onto the same character. Unsupported combinations must fail before gameplay or save mutation.

## Shared integration requirements

1. Server feature decisions must all validate before account/session/selection mutation. Password and account lookup logic must not be duplicated by stacked lane patches.
2. Client authentication must preflight all domains without assignments, then commit once. Failure, disconnect and logout clear accepted capabilities independently of ordinary map/scope retirement. Failed replies must not publish a fresh token or successful UI state.
3. Configured equipment membership is proven by the validated ledger/view, never by a type whitelist or an instance-ID threshold. Full inventory checks and visible equipment subset checks have different responsibilities.
4. The old keepalive/control result decoder remains strict. The richer configured-selection reply uses a negotiated, bounded dedicated decoder with pending-request and character matching.
5. Legacy root weapon supply still projects its original 3/5 items after complete player validation; proven configured items do not silently change that old packet shape. Orphaned new items must be rejected, not filtered away.
6. New local save versions/markers reject incompatible old readers. V1 default wire/save comparisons use the verified batch-260 assembly. Do not claim that deleting every unique marker from an otherwise empty world can be detected as its former version.

## Verification status

Final combined Host, Networking, actual TCP, cold-read and full Godot-client results must be recorded separately against the final source hashes. Preserve interrupted/OOM and functional-failure logs. No GUI gameplay or full visual acceptance is implied by compilation, headless resource instantiation, or protocol tests.

## Integration defect caught by actual TCP

The first combined live cast durably accepted a cost-v2 action and committed an impact, then failed `blade_root_witness_domain` because the impact admission lookup recognized only legacy definition IDs. The fix uses the exact generated entry mapping for the seven version-2 IDs, including follow-up, cooldown and requirement queries; it does not accept arbitrary suffixes. The original failure is retained separately from the later fresh-run results. A cloned failed test world is checked independently: cold load cancels its pending cast without replaying its debit or historical impact. Re-created runtime NPCs may start at full health; that is not restoration of a wounded entity.

## Final cloud verification, 2026-10-22

- Combined Host and complete Godot Client: zero warnings and zero errors after the witness fix.
- Final Shared binary: 443 full witness checks; 162 legacy/source structure checks; 220 Store/runtime transaction checks; 233 handshake checks; 100 skill-client authentication checks.
- Combined client authentication: 32 checks, including real TCP/Pump failure cleanup and exact default v1 handshake bytes compared with the verified batch-260 binary.
- Root medicine: 71 actual TCP checks, with exact v1 byte comparisons and old-reader rejection of v2.
- NPC health: 55 source checks, actual v1 path 38 checks, and multipliers 1/2/3 with 45/57/65 checks. Counts can reflect deterministic fixture/RNG paths, not different amounts of feature support.
- Tasks: final public original-source path 78 checks and separately identified NEW fixture 91 checks. The task safety tests distinguish pure preflight from actual TCP/Pump failure cleanup; they do not claim a reflected handler invocation is a whole network lifecycle.
- Equipment: Host 42, decoder 21, client 36, and actual TCP 18 checks; three old-reader rejection variants preserve input bytes.
- The combined root flow passes 69 checks, including actual skill requests, exact debit before subsequent native recovery, medicine, equipment, historical replay, guarded new-cast rejection and independent-process cold read. A separate failed-snapshot TCP recovery preserves original failure bytes and does not repeat its debit or impact.

Passed counts are separate test results, not a summed completeness score. Earlier interrupted/OOM/compile-fixture/functional failures remain in the private verification record. Original fixture generation is an explicit external prerequisite for the root-profile test, not an unproven claim of an out-of-the-box portable fixture. No GUI gameplay acceptance is claimed.
