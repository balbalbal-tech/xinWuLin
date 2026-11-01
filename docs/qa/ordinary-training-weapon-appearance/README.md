# NEW training weapon 1009: confirmed cosmetic display

This Client-only increment follows `7f346cbd011ab3154771a4acb1fca54d213a55f5`. It adds cosmetic display of the original-source 水火棍 after authenticated server confirmation of the existing training weapon slot. It does **not** implement original GS equipment rules or alter damage, attributes, animation/locomotion class, item ownership, claims, Host, Shared source, or Store rules. Eight Client sources and three assets are included. The existing 1,531-entry model manifest and shared model-loader behavior are unchanged.

## Source and display boundaries

Original item 1009 maps to source model 4226 / `wea_stick_4`. `conversion-source-pins.json` lists the nine actual conversion inputs with upstream repository, immutable revision, path, Git blob, byte count and SHA-256. Converted geometry preserves 58 vertices / 46 triangles; positions and normals reflect Z, triangle order reverses, UV V is reversed, and the source prefab hierarchy/local transform is retained. The 128 × 128 PNG is byte-identical to the source, not newly drawn. These are newly converted outputs, not claimed byte-identical to an unavailable historical exporter.

The source shader has `Cull Off`, unlit texture sampling and `clip(alpha - 0.5)`; the source material has white effective tint (its serialized gray `_Color` is unused). The PNG is fully opaque. The intermediate glTF MASK material alone is **not** proof of the original Transparent queue/blending/sorting behavior. Actual Actor integration uses the existing source-material/render-order registration; headless CPU observations do not establish rendered pixel equivalence.

The new, bounded importer reads and SHA-verifies the three exact asset payloads once and imports those same bytes through data URIs. It does not treat the old loader's path-only verification helpers as hash proof or modify the other model contracts. The weapon attaches under the current hero model's exact `$youshou` socket, without overriding its bone pose or calling gameplay equipment/locomotion setters.

The appearance is a last-confirmed cosmetic projection, not permission to mutate equipment. Original tracked-flight, owner, capability and inventory-conservation checks remain. Same-entry movement may preserve that projection; older Store revisions cannot replace newer state, and equal-revision conflicting facts lock it. Normal Prepare may checkpoint position but cannot change equipment, so it retains the prior confirmed display. Confirm pending hides it. Unknown outcomes and lifecycle retirement remove it; no mutation is automatically replayed. Background confirmation is bounded, does not open a UI, and is read-only.

## Evidence, deliberately separated

- Conversion: 75 structural/data checks; independently repeated. These are not engine or visual checks.
- Isolated Godot import: 19 checks on standard imported resources and a synthetic attachment to the actual hero skeleton. This is not the production Actor acceptance test.
- Final state/codec pure tests: 280 checks. Synthetic ownership/lifecycle cases are not actual death, character switching or gameplay windows.
- Full Client compilation: 111.27 seconds, zero warnings/errors. The original post-build assertion that Shared DLL bytes remained identical **failed and is retained**.
- Actual Main, equipped-to-unequipped: 82 checks / 9.176 seconds; strict joint gate 21 checks. It starts from the complete previously committed B root 7, selects the legitimate role, obtains a background Read, observes the production exact-pin importer and current right-hand attachment, moves via normal input while preserving the same attachment, then explicitly Unequips.
- Independent reconnect from that complete terminal: 32 checks / 9.044 seconds; strict joint gate 21 checks. One background confirmation finds owned quantity 1 with an empty slot and no attachment; it does not Claim or Unequip again.
- Store audit: exact chain prefixes 7 → 11 → 13; only four Resume events, one normal Move at revision 10, and the single Unequip at revision 11. Twelve root markers were checked. Original claim count 1, owned quantity 1, HP 100, XP 0 and existing targets remain unchanged. Background Reads/attachment operations do not write roots.

The 114 Main checks and 42 joint checks establish CPU scene-node/bone/material/decoded-texture observations and this limited normal-input flow. Actual production texture decoded RGBA bytes match the pinned original PNG. They are **not** GPU/screenshots/pixel approval, full animation acceptance, all-map regression, or actual death/character-switch coverage. Earlier all-31 matrices refer to their own older binary combinations and are not upgraded here.

## Different Shared binaries: compatibility evidence, not byte identity

Actual Client SHA-256: `842dfef1e6a186f09bd4aa14bafd3e2d6c23357b3b1cc707f1075f2069278365`.
Its Shared: `d126562d3b8f61ee12b205b89db17388c38d081bccf9f4ebe4bbe73b351c9466`.
Fixed Host: `fa99405bd25d5930e903db983336e92531a1a590166eeb0500fadc35f0012c6e`.
Host Shared: `227ea481296cc703cef38072092996c9385430097e36e70aad1db8102e09b22f`.

262 Shared source/project/resource inputs and 87 project/props/targets files were byte-compared unchanged. Independent managed comparison normalizes only the exact Module MVID and matches metadata, 21,312 method bodies/IL/exception regions, all 16 initialized FieldRVA data values and embedded resources. This is not DLL byte equality or a universal cross-version compatibility claim. Both actual Main windows use the stated new Client/Shared with the fixed Host/Shared; the passive production codec observer uses the exact new Client Shared. The initial Shared-equality gate failure and comparison helper's initial unsupported-primitive QA failure remain recorded, not converted into successes.

## Reproduction and publication hygiene

The two conversion scripts, final pure Program/project and PE comparison Program/project are included as original executed bytes. Conversion inputs are **not** bundled: obtain and verify the nine upstream files in `conversion-source-pins.json`, using the original `next-equipment-followup-audit/source` layout. The validation script also expects its original adjacent `assets/characters` layout. Pure-test project references retain their actual QA workspace-relative paths and Shared binary dependency. These projects are not advertised as runnable from a clean checkout without restoring those dependencies. Do not silently rewrite paths and call the adapted project the executed witness.

The actual Main probe and raw logs contain test-role/private save details and are not published. Safe evidence pins the executed probe and describes its behavior; no unexecuted sanitized probe substitutes for it. Raw saves, authentication/capability values, token-bearing URLs and unrelated original source files are excluded. Test-only synthetic identities/tickets are not live credentials. CI with zero runs is not a passing CI result.
