# Player checker-tail independent review

Result: **PASS within the accepted program-point fragment scope.** No production blocker found.

Reviewed production: `server/GS/PlayerCheckerTail/Recovered_PlayerCheckerTail.cs`, SHA256 `6ac7390d3f1426678e2eb66cab27ff5a401d4e4600c62c3675382c925e37a17f`.

## What was independently verified

- Source-first oracle froze at 2026-10-14 00:56:53 UTC, before new production was read or written. Freeze SHA256: `af48b1a76374c8f11a13e4e46fe0a8a4c94fc89f6e1b787a9864f4f7b9b9280a`. Original frozen files and the candidate copies remain byte-identical.
- The production implements the 20 published instructions/88 bytes at `0x4dc7a0..0x4dc7f8`: signed first gate; fresh second and third reads; immediate wrapping DWORD decrement; zero-only link=-1 store and skip; exact `P+0x5cf0` mandatory checker call. NEW argument/address guards are explicitly separate from native invalid-pointer semantics.
- Both harnesses directly call the production. Read-only PE/IL inspection confirms the real call tokens and the composition adapter's actual `Recovered_CheckerComposition.RunOnce` call. The same live dictionary and borrowed Memory448 are used; no copied link/checker shadow is present in the healthy adapter. Seven key types retain one assembly owner each.
- Final standalone actual: 93 cases/98 visits, including 67 normal boundary cases and separately classified read tapes, exception prefixes, callback effects and explicit-entry probes. The entire parsed output equals the independent frozen expected object.
- Final real composition actual: six cases/nine visits. Includes skip preserving pending state, negative-link and missing-NPC early exits, slot8 pending3 drain, nonempty slot0, and a persistent shared-link sequence. Every tail event, checker event, full checker/arena/relation state and result matches independently frozen expected.
- Thirteen compiled production mutants and one compiled shadow-link adapter mutant were rechecked by source/PE/actual hash, successful harness exit, and designated behavioral mismatch. Infrastructure failures were not counted as kills. The reviewer did not rebuild or execute them.
- The prior checker regression's 73 normal plus 29 instrumentation actual rows were independently compared in full with their prior expected rows, both for final and portable results.
- Source-only regeneration was independently rerun with the same-repository 599-file prerequisite closure. A disclosed one-line historical-root relocation in a copied generator leaves the original generator untouched; all four regenerated input/expected files are byte-identical to the freeze.
- Final fail-closed receipts cover five fixture fault kinds and six comparator mutation kinds (17 rejections), followed by exact frozen-manifest restoration. The reviewer independently reran the six comparator mutations. Twenty-four output-safety rejection receipts and the output-guard code were checked.
- Fresh portable standard builds/runs completed for the two new suites and the old checker suite. Portable new actual files are byte-identical to final actual. Portable source/PE/actual and type ownership were independently rechecked.

## Audit corrections and scope details

The originally frozen comparator matches cases by ID and therefore does not reject top-level case reordering. It was preserved. A separately reviewed/pinned `compare_exact.py` adds exact case-ID sequence checking, and real reorder-negative checks pass. Independent final checks also use full-object equality, so array order is material.

The primary candidate preserves all 106 existing restored `.cs`/`.csproj` files unchanged. The portable repository is intentionally a minimal dependency closure: 77 existing source/project files are present and unchanged; 29 unrelated baseline files (including unused AOI work) are absent and explicitly enumerated in `PORTABLE_REVIEW.json`. All 599 required dependency files exist and match hashes. This does not claim a complete repository recovery.

The initial portable review applied the primary candidate's full-106-file requirement and stopped on an absent unrelated AOI project. After verifying that this file is outside the declared dependency closure, the portable review was explicitly scoped to the closure, while retaining the unchanged full-candidate check. No production or expected output was changed to resolve that audit-scope mismatch.

## Evidence

- `FINAL_CODE_REVIEW.json`: source pins, complete baseline identities, final PE methods/call sites, type owners and full-output equality.
- `PORTABLE_REVIEW.json` and `PORTABLE_COMPLETION_REVIEW.json`: minimal-closure identities, portable actual/old-regression equality and source regeneration.
- `NEGATIVE_AND_REGRESSION_REVIEW.json`: 13+1 mutant artifact rechecks and old 102-row regression equality.
- `FIXTURE_SAFETY_REVIEW.json`: final 599-dependency fail-closed restoration and independent comparator negatives.
- `source-regeneration/RESULT.json`: independently rerun Python-only source regeneration.
- `review_candidate.py`: read-only source/PE/output verifier; it does not call SDK/CLR/GS.

Final standalone actual SHA256: `2c6bbd946ac6aecf0b5f5bbfeb6b1960dcd9ff0e3663462d632eec887cc11edc`.
Final composition actual SHA256: `cf35b619f4f8cc58c1b164bd96eb4f3be183909d0e1bcc69593abf002eeedfd3`.

## Explicit limits

This review did not use the SDK, execute a PE, or execute/emulate original GS. Managed build/run evidence is from the implementation's preserved receipts and actual artifacts, then independently checked here. Published fixed-commit ASM and recovered backup ASM agree; there was **no fresh comparison against the unpacked original ELF**.

The entry assumes source control already reached `0x4dc7a0`. This is not a complete Player loop, scheduler, network timeout/disconnect policy, dynamic Region lifecycle, socket/client integration, GS↔jian2Code bridge, or Host/NEW32/36 activation. Reached checker invocation is distinct from checker advancement or packet delivery. Read tapes/fault prefixes remain explicit managed instrumentation probes.
