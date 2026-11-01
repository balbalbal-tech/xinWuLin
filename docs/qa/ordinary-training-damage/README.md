# NEW training damage: unarmed 25 / equipped 27

This increment follows `e247251dfbb2730e71cd185e668e5bcc9a195675`. It creates a **new schema-14 training profile**, `NEW-all31-ordinary-training-damage-fresh-v1`, in the independent `ordinary-training-damage-v1` character-directory namespace. Old schema-13 characters are not selected, imported, migrated, deleted or reset. Old schema-13 equipment wire messages are rejected by the new explicit mode; historical schema-12/13 read-only recovery tests are not mixed-directory compatibility support.

## Rule and authority

This is a deliberately NEW deterministic training rule, **not the original GS damage formula**. Source item 1009 / 水火棍 records physical damage metadata 18–36. While its single weapon slot is equipped, the new base is the midpoint **27 for the whole hit**, not an additional 27. Unarmed base remains 25. Actual damage is `min(base, target remaining HP)`, so four equipped hits from HP 100 are 27 / 27 / 27 / 19. SourceRegistry and per-map subset identities, maximum HP 100, 750 ms attack cooldown, collision/range/pose admission and enemy retaliation damage 25 remain unchanged. No random roll or additional combat formula is introduced.

Damage policy SHA-256: `ee696328dac2844b31d3726bff5d14db4ab79755cdac35f27ed3d049ae8e9b13`. It is independent of the unchanged source registry policy. The canonical policy was independently reconstructed and hashed, not accepted merely because two constants matched.

The trusted owned combat journal captures the current immutable root revision/hash and Equipment hash/base before proposing Damage. Commit rechecks the exact same root and equipment facts. Equipment changes, movement or other root changes invalidate stale proof; the system does not silently recalculate or replay that mutation. Publication uncertainty remains locked. Recovery validates each adjacent historical root, exact clipped target delta, life/death/cooldown/respawn rules, current map/epoch, exact death/quest ledger changes and no-map ledger preservation. A latest-receipt-only check is insufficient. Old profiles retain their fixed-25 recovery rules; the added nullable DamageBinding is explicitly omitted when null to preserve old receipt hashing.

The equipment and character panels distinguish original 18–36 metadata from the server's last-confirmed NEW base. Unknown/unconfirmed state is not guessed to be 25. No client-supplied damage amount or new attack opcode was added. Cosmetic display remains server-confirmed and uses the previously published original-source attachment.

## Actual evidence: separate windows, including failures

The Main chain is **not** a single all-passing four-hit window:

| Window | Outcome and boundary |
|---|---|
| A01 | **FAIL**, 107 checks / 20.304 s: normal fresh Creator, Claim at root 4, Equip at 5 and guide Travel to map 3 at 7 were committed, but the final synchronous manual-ledger assertion ran before valid consumer state was observed. The failure is retained; arrival of a wire reply alone is not retroactive consumer acceptance. |
| R01 | **PASS**, 35 checks / 12.092 s: independent normal selection from complete A root 7; valid level 1 / earned 0 / spent 0 / available 0 and confirmed base 27, read-only character display. Two Resume commits lead to root 9. |
| B01 | **FAIL**: separate branch from R root 9; missing QA registry-copy path, before damage. Not part of the main continuation prefix. |
| B02 | **FAIL**: first real 27-damage attack was committed, leaving target 13714 generation 1 / revision 2 / HP 73 at root 13; then an old QA idle assertion conflicted with legitimate source-skill animation ownership. The committed hit and the failed whole window are both retained. |
| B03 | **PASS**, 65 checks / 15.676 s: normal selection from complete B02 root 13, requiring that exact remaining life. It performs only the remaining 27 / 27 / 19 hits, explicitly Unequips, then hits a different real source target once for 25. Terminal root 21. It does not replay the first hit. |
| C01 | **PASS**, 34 checks / 11.900 s: independent normal selection from complete B03 root 21; confirmed owned quantity 1, empty slot, base 25 and unchanged level/XP. Only two Resume commits, terminal root 23. |

B03's QA idle check follows the actual Actor's animation ownership: locomotion idle is required only after training/source-skill/action control relinquishes the actor. Non-finite action time fails closed. No product animation rule or attack gate was relaxed. Original A/B01/B02 evidence remains unchanged. Root markers, wire gates and independent complete Store histories distinguish default Resume commits from subsequent read-only intervals.

A **separate** real trusted-factory/authenticated TCP branch passed 45 checks / 18.56 s: on one source life, unarmed 25 followed by real Equip and 27 / 27 / 21, with a final Read barrier. Its full root chain 0..12 contains Claim 4, Equip 9 and Damage 8/10/11/12; source target generation 1 and all other 163 targets are preserved. This uses real Host/Store and TCP, but is not Main input or Creator UI, and its target-page observation is not a replacement for complete Main health-page admission.

## Pure/API/compile evidence is not gameplay

- Final Store/Core API: 149 checks, including mixed/clipped hits, same-root CAS, replay, publication-fault recovery and rehashed historical corruption/inactive-map rejection. Contact/geometry/time are synthetic trusted test inputs.
- Read-only old schema 12: 6 checks on complete original root 155; all 322 files unchanged. Old schema 13: 6 checks on complete root 7; all 19 files unchanged. New Core and Store assemblies are used; no Bind/Resume/migration is performed.
- New schema-14 carry API: 21 checks across unrelated root operations. This is not actual long quest gameplay.
- Client state/codec/read-only presentation: 327 synthetic checks. Shared new-mode/old-mode/policy codec: 93 synthetic checks; final production-codec parsing: 12 checks.
- Exact Main JSON/frame/full-health-page/original Client state/motion bridge: 498 synthetic checks, including 100→73→46→19→0 and mixed sequences, and rejection of wrong life/hash/world/HP increases. The earlier default `Packet.Json` bridge was also executed and remains a distinct historical result, not substituted for the strict Main parser.
- Full Host compilation: 152.02 s; full Client: 102.72 s; both zero warnings/errors. Exact binary pins are recorded in the safe evidence. Compile success alone is not gameplay acceptance. The new actual combination has its own pins; older appearance and all-31 binary matrices are not upgraded to it.

Actual portable Linux PowerShell language/argument construction passed 108 cases / 672 assertions, plus four namespace cases / 25 assertions. This is not Windows/BAT or full launcher execution.

## Reproduction and limits

The included test Programs/projects retain exact executed bytes and their original relative QA dependencies or explicit assembly properties. Restore those source/DLL/catalog inputs and supply appropriate isolated fixture directories before running; this publication is not claimed to run unchanged from a clean checkout. Fixed names in test source are synthetic fixture labels, not private role identities. Tests that take original history paths require independently authorized copies; private histories are not bundled.

Actual Main probes/raw logs contain role identities and are excluded. Safe provenance pins the executed originals; no edited, unexecuted probe is presented as the witness. No raw save, live token/capability, credential or token-bearing download URL is published. The actual scope is the specific headless normal-input windows and independent TCP branch above: not GPU/screenshots, Windows launch, original GS equivalence, all-map regression, or a new long quest/XP run. CI with zero runs is not passing CI.
