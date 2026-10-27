# Windows exact-byte delivery audit (read-only main + isolated overlay)

## Result

- Audited `balbalbal-tech/xinWuLin@85b5d54668c61e138f4a3763d653b63a1d63bcc7` root `.gitattributes` through the GitHub read-only connector. Exact original Git blob: `c3886b925f296ecf765683728403c969ee0aadc8` (75,820 bytes).
- All 1,800 final-delivery-manifest source files match their listed byte count and SHA-256. Only 5 paths are already `text: unset`; 1,795 have unspecified text under the root attributes. Of these, 1,682 contain LF-only text that Git autocrlf=true converts. This is a checkout hazard, **not proof the user's Windows checkout contains CRLF** and not the established cause of the earlier road error.
- `overlay/.gitattributes` preserves the original bytes as an exact prefix and appends 1,795 exact rooted paths with `-text`, covering only this pinned delivery manifest. No global wildcard/config/security changes, no compression, no `-diff`/binary macro, no source/pin changes. `gitattributes.patch` is the append-only diff. The 113 currently unaffected new paths are included because they too have exact delivery byte pins; this avoids extension/heuristic exceptions and future LF sensitivity. Existing 5 rules are not duplicated.
- This does not change or reintroduce the road artifact SHA gate. No repository writes were performed through GitHub, no root `.git` modifications, no Host/engine/build, no custom/save data changes.

## Runtime vs evidence

Already protected (all exact paths):

- `config/new-configured-world/quest1201-host-activation.v1.json`
- `config/new-configured-world/quest1201-new-policy.v1.json`
- `config/new-configured-world/monster1087-registry.v1.json`
- `config/new-configured-world/all31-monster-registry.v1.json`
- `server-business/Online/Jianxia2.BusinessHost.csproj`

All explicit JSON EmbeddedResource includes in the verified Host project are already `-text` (including existing equipment, skill, policy and item manifest JSON). Shared/new aggregate project inspection did not find a new unprotected JSON embedding from this batch. Do not claim this batch necessarily causes current server/client startup failure. The older embedded `server/GS/PlayerBaseAttributes/Resources/original/settings/player/faction_bounce.txt` has no root text attribute, but its bytes/pin are outside this manifest audit; it was not modified or added to the overlay.

Unprotected duplicated registry/policy JSON exist, e.g. `server-business/NewWorldCombatCore/config/monster1087-registry.v1.json`, `server-business/All31MonsterRegistry/config/registry.v1.json`, and aggregate `config/quest1202-source-and-new-policy.json` / `quest1203.json`. Their independent tests/evidence hashes can fail; they are not established production startup input paths. Runtime source constants/semantic validation remain unchanged.

Confirmed evidence hazards:

- `docs/uncompressed-delivery-20261027/conversion-manifest.json`: actual reader rejects CRLF bytes with `bridge_sha256` before following mappings.
- All six `docs/new-world-*/evidence-inventory.json` paths in `audit.json`; historical evidence inventories must remain intact, not be repinned to Windows-specific bytes.
- Five `tools/new-world-*/evidence_io.py` readers (quest1203, combat, source-motion, all31-normal-input, all31-source-motion), plus their pinned companion programs.
- Both `tools/new-world-{source-motion,all31-source-motion}-runtime-qa-20261026/motion-source/raw/` directories: `act_k1_m1.anim`, `die_267.anim`, `hit_181.anim` are LF text and convert. Their `curves.json` files currently contain **no LF**, so do not convert today; still protect the exact path, not only `.json` extension rules.
- All 16 `.json.part001` etc paths listed in `audit.json` convert despite their numeric extension. Reader verifies per-part bytes/SHA and joined byte identity; no JSON semantic equivalence exception is valid. Representative fresh part001 is 7,340,032 bytes, becomes 7,596,159 with CRLF, and returns to original SHA with protected extraction.

## Verification

`crossplatform-cases.json`: seven actual delivered samples × Git `core.autocrlf=false,input,true`, command-scoped only inside newly initialized `probe/`. False and input preserve these repository LF blobs; true changes five unprotected LF samples; already-protected runtime policy and newline-free curves remain exact. After overlay and explicit removal/re-extraction of **only disposable probe copies**, all 21 SHA checks pass. Adding attributes alone leaves existing working files unchanged in all cases. No user files are removed by this test.

`reader-proof.json`: actual evidence reader rejects modified bridge as `bridge_sha256`; original bridge succeeds. `audit.json` lists every exact path, expected hash, LF/CRLF count, root attribute and eligibility. All 1,800 paths report `text: unset` under the resulting overlay in the isolated Git check.

Limits: Git's checkout conversion was simulated with command-scoped Git settings on Linux, not on the user's Windows machine. Only root repository attributes were obtained; higher-precedence local/info attributes, user global attributes, custom filters, or nested attributes in an existing checkout require local `git check-attr` validation. No runtime launch is inferred from these tests.

## Safe existing-checkout guidance (design, not executed)

1. Publish only the reviewed attribute append against a base that still contains all original rules. If main moved, regenerate append against fresh main; do not replace unrelated new attributes with this snapshot.
2. A pull of `.gitattributes` alone is **not repair**: existing tracked files may remain CRLF and already-built assemblies may embed those old bytes. `git add --renormalize` is not a checkout repair and can stage unrelated changes; do not recommend it, `reset --hard`, global config changes, or broad forced checkout.
3. Simplest non-destructive route: a **new, nonexistent sibling checkout** of the fixed commit, with no reuse/overwrite of the existing folder or custom saves. Validate the pinned delivery files and build there. Keep the old folder intact. This is guidance only; this audit does not perform a clone or large copy.
4. For bounded in-place repair, use only the explicit manifest allowlist. Before writing anything: verify the fixed commit/attributes; each Git blob's SHA/size must equal the published manifest; inspect local `git check-attr` (`text`, `filter`, `working-tree-encoding`); refuse symlinks/reparse points, missing/untracked/conflicted files, staged edits, filters/encoding transforms, unexpected nested overrides, or any changed file other than **exactly** canonical LF bytes or their LF→CRLF expansion. Do not rely on `git status` alone: autocrlf may hide the conversion.
5. Preflight the whole requested allowlist before replacing any path. Refuse and list custom/different paths; do not overwrite them. For the exact CRLF-only matches, retain a small explicit backup and write the verified `git cat-file blob <fixed-commit>:<path>` binary stdout bytes through a binary API to those paths only, then re-hash. Do not use PowerShell text redirection, JSON reserialization, guessed newline normalization of source data, or touch any save/config outside this reviewed tracked allowlist.
6. Rebuild affected output after verified input repair; old DLL embedded resource bytes do not change when source files are fixed. Keep semantic and evidence pins fail-closed. Launcher strategy should diagnose exact pin mismatch with this bounded repair guidance rather than silently repin or normalize arbitrary files.

The 1,795-rule overlay is narrowly manifest-scoped coverage, not a project-wide LF policy. Parent owns any publication/repair authorization and final Windows verification.
