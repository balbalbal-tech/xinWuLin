# Original Unity skill window: actual verification

The tested source candidate restores the retained original SkillForm, rather
than the temporary six-row skill filter. It uses the original five tabs
(基本、进阶、秘籍、副秘籍、生活), 22 career trees, 290 authored tree positions,
395 original study rows, original skill/career atlas slices, and original
runtime 30px yellow learned-level labels.

The server remains authoritative for learned skills and levels. Normal characters
use their exact faction/route career. All-faction test characters have a separate,
explicit career browser. Unsupported manual/submanual/life backend functions keep
the original page structure and state their actual unavailable status.

## Actual results on 2026-10-12

All four combined stages passed naturally:

1. New Client compiled; the actual R11 GS24 production baseline was retained.
2. The already-built pure test assembly passed all 68 checks again. Its four
   linked production files, test source, compiler evidence and PE/PDB were
   byte-matched to this candidate. This assembly was reused, not freshly built.
3. The new Client passed all 102 Godot retained-widget/viewport-pointer checks,
   including original tabs/trees, Wudang switching, level style, slot binding and
   page/owner/stale-callback lifecycle. This scene uses a synthetic Saved model.
4. One continuous normal Main client and a genuine Host passed 205 real TCP/UI
   checks. Real registration, character creation, test-NPC actions and all 1245
   learned-skill records preceded normal pointer interaction with:
   original skills open → 进阶 → Study104 → level 1 → shortcut 8.
   Each of these controls received exactly one physical mouse down, in order.
   One ground movement and one GS24 cast then produced Saved damage 144 under the
   current test rules. Returning, logout, natural Host stop and cold-save
   validation completed. No synthetic Saved reply, direct adapter call or manual
   animation clock was used by this real-wire scene.

The independent consumer requires the original-page pointer sequence and rejects
use of the retired filter/next-page/temporary learned-row controls. The previous
old-UI real run was checked as a negative: it cannot satisfy the new UI contract.

The final identity checks covered 69 physical PE/PDB pairs, 15 projects and five
identical Shared copies: two newly built Client copies and 67 unchanged reused
copies. The same new Client ran both the 102-node scene and the real-wire scene.

Result/release SHA-256: `5327b0a576cb0a30915c9ec8631238343344e773955f9a978a494829050a063d`.
Machine-readable counts, source identities and original evidence hashes are in
`original-skill-ui-actual.json`. Private account/save data and execution paths are
not included here.

These tests do not certify rendered screenshot pixels, speaker output, complete
original backend features, or the original damage formula. The authoritative
source/index provenance is documented in `original-skill-ui-sources.md` and
`original-skill-ui-mapping.json`; their preparation-time wording is historical.

## Delivery status and dependency

This UI package is a tested recovery candidate, not a claim that Git main has
been updated. It depends on the 47-file GS24 R11 candidate preserved in the V79
recovery backup; that Git publication was still pending approval when this UI
package was sealed. Apply the GS24 baseline first and verify every exact preimage.
The independent actual review SHA-256 is
`3b250c58a723739933b3bbb27415be96cbcf1ea8eb241b4a8f5130860011774a`.
