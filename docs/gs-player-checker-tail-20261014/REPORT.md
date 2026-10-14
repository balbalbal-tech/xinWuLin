# Player checker-entry fragment: verified isolated candidate

## Result

PASS. The new standalone `Recovered_PlayerCheckerTail.RunAt4dc7a0` implements only the source-derived 20-instruction, 88-byte fragment at `0x4dc7a0..0x4dc7f8` (end exclusive). It takes mandatory raw DWORD read/write and checker-call boundaries and returns a NEW continuation discriminator.

Production source SHA256: `6ac7390d3f1426678e2eb66cab27ff5a401d4e4600c62c3675382c925e37a17f`. This source remained unchanged throughout actual validation. The existing shared read-only checker interface, all original production projects and original tests remain byte-identical. No Host, socket, NEW32/36, client/UI or battle source was changed. No Git or Library publication was performed.

## Recovered behavior and limits

The first DWORD read is compared as signed32. A positive value triggers a fresh second read, an unchecked low32 decrement and immediate write, followed by a fresh third read. A zero third read stores exactly `0xffffffff` at `P+0x2fc` and skips the checker, continuing at `0x4dcea0`. Every other path invokes the mandatory checker boundary exactly once at `P+0x5cf0`, then continues at `0x4dc7f8` after normal return.

The entry presupposes an already-reached source program point. It does not manufacture earlier Player eligibility or replace earlier callbacks. There is no frame/time input, deduplication, timeout/disconnect policy, retry, rollback, checker reset or packet-delivery claim. The counter's producer, reset policy, time unit and business meaning remain unknown. See CONTRACT.md for the stable normal domain and separately identified NEW managed boundaries.

## Source-first and executable separation

The independent oracle was frozen before this production source was written. FREEZE SHA256: `af48b1a76374c8f11a13e4e46fe0a8a4c94fc89f6e1b787a9864f4f7b9b9280a`. Expected results come from the exact published instructions and the previously frozen source-only checker model, not the new implementation.

Actual executables consume inputs only. Expected streams are read afterward by the independent comparator. Each attempted tail read/write/call records exact address/order, values where applicable, committed-prefix outcome and all 448 checker bytes. Real composition also records the complete existing checker raw-read/route trace, all checker/arena bytes and shared relation state.

The frozen comparator matches outer rows by ID and does not itself reject case reordering. The new `compare_exact.py` preserves that frozen file and adds exact case-ID order before invoking it. Reordering is covered by an actual rejection test; expected data was never modified.

## Actual validation

All standard builds were real offline .NET project restore/build/run, with empty NuGet sources, no third-party packages, warning-as-error/checked builds, serialized SDK ownership and actual assembly/type-ownership checks.

- 93 standalone cases / 98 explicitly supplied visits: 67 normal boundary cases; 11 read-tape probes; 12 managed exception-prefix probes; two callback-effect probes; one explicit post-skip reentry sequence.
- Five separate NEW guard probes: mandatory memory, mandatory checker boundary, checked address overflow, unmapped provider read and no invented native null-Player guard.
- Six genuine existing-composition cases / nine visits: count1 skip preserves all checker/arena/relation state; negative-link and missing-NPC early exits; slot8 advancement with pending3 drained through real routing/encoder; real nonempty slot0; persistent 3→2→1→0→0 entries whose final checker observes the same link=-1 written by the third visit.
- Real composition produced 130 checker raw-read events, two direct-sender boundary events and one whole-AOI boundary event. These are observations of managed boundaries, not network delivery.
- 13 separately compiled production mutants all completed the actual 93-case harness successfully and failed their designated behavior assertion. Covered unsigned first test, collapsed reads, positive blanket skip, decrement of nonpositive values, omitted/reordered link store, checker-on-zero, wrong checker address, duplicate call, skip-path pending clear, hidden deduplication and rollback after callback failure.
- One additional compiled test-adapter shadow-link mutant completed the real six-case harness and was killed by the persistent sequence: live link was -1, but stale checker reads incorrectly returned Completed instead of NegativeLink.
- Five genuine copied-fixture fault kinds plus six comparator-mutation kinds: 17 required rejections. Every original fixture hash was restored and the healthy harness/comparator rerun passed.
- 24 actual output-overlap negative probes rejected unsafe paths before task writes. No source or input hash changed.
- Unchanged old checker composition regression: 102 cases (73 stable, 29 existing probes), standard offline rebuild and full original comparator, with original actual stream hashes reproduced.

The complete healthy new/old standard runs passed at both the initial formal repository and a fresh source-only relocated same-repository view containing all 599 pinned prerequisites. The two new actual JSON files were byte-identical across these different roots:

- standalone: `2c6bbd946ac6aecf0b5f5bbfeb6b1960dcd9ff0e3663462d632eec887cc11edc`
- composition: `cf35b619f4f8cc58c1b164bd96eb4f3be183909d0e1bcc69593abf002eeedfd3`

Source-only regeneration at both roots reproduced all four frozen input/expected files byte-for-byte. The historical generator's absolute source-root locator was changed only in a separate generated copy, with both hashes recorded; frozen source files remained untouched. This is source arithmetic projection, not original-program execution or emulation.

## Evidence boundary

Fixed prerequisite commit: `4d4a1a3875102093d4f13109905bfe28da091342`. The unchanged published ASM Git blob and fragment byte identity were freshly checked. The original GS ELF was not available for a new full-binary comparison; its identity is declared by the published evidence. Original GS was never executed or emulated.

These results close this narrow program-point fragment and its isolated checker adapter. They do not establish whole Player-update reachability, a live server/client chain, a wire-protocol bridge, original business callbacks, or production activation. Reproduction and safety details are in REPRODUCTION.md; machine-readable results and independent review accompany the candidate evidence bundle.
