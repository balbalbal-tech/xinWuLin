# Client consumer fixes — 2026-10-26

Three narrow fixes, four production source files, and recorded verification evidence. This is a source/evidence publication, **not a distribution binary or a new test run**.

| Fix | Bounded behavior | Recorded checks |
|---|---|---|
| [Default click skill selection](click/REPORT.md) | Uses the existing admitted independent skill dictionary only while Saved, current movement session, independent readiness and current owner agree; legacy complete-page selection is preserved. This is the explicit Legacy business-world path, not mobile bootstrap. | 26 source-slice checks |
| [Mobile task-menu lifetime](../../task-configuration/mobile-menu-lifetime/README.md) | Idle finite-menu TTL applies across profiles; inventory TTL stays SourceWorld-only. Pending requests retain correlated replies. Owner/Close/120-second deadline rules remain unchanged; the second-Tick snapshot guard preserves initial StateRequest → Open. | 50 pure lifetime checks |
| [Equipment source-sprite aliases](equipment/README.md) | Adds exact tuples `0/5/10003`, `0/14/10002`, `0/5/40`, reusing existing source sprites; existing model fallback and runtime resource validation are unchanged. | 148 patched helper assertions |

## Combined evidence

The [recorded final combination](final-combination/README.md) compiled **1,113 explicit client sources with 0 warnings / 0 errors and NuGetAudit enabled**. Its [physical PDB proof](final-combination/pdb-physical-documents.json) covers **1,116 physical documents with 0 mismatches**. The 2,105 virtual Godot-generated documents were counted separately; their bytes were not independently rehashed. [RESULT.json](final-combination/RESULT.json) and the [exact recorded manifest](final-combination/manifest.recorded.json) retain the original result and identities.

Actual Host `4454662de4971a03082bbce6bf3b9c0df6a953aaa569daad6521680ff9402150` and Shared `a20377f24af6425b9001384339c4531e4fc1aafe223ff06c84d89d88b9ac6ae8` were unchanged in that run. The read-only audit launcher was excluded from client references/output. Verification-only friend metadata remains present, so that client DLL is **not a distribution artifact**. No binary is included here.

## Boundaries

- Component checks and full-client compilation are separate recorded evidence; packaging did not rerun either. There is no full UI/engine, gameplay-network, Host/Lua/GS, save or deployment acceptance claim.
- Two atlas byte streams were checked locally. `UI_Item_1_48766e6738.png` was checked only through repository blob/size and descriptor metadata: no local PNG, raw SHA256 measurement or rendering. Missing icons and unknown model mappings remain explicit.
- Archived component reports predate the final combined compilation. Their references to a pending combined build are historical; the later result above supplies that compilation evidence, not additional UI acceptance.
- Scripts and source inventories preserve **cloud recorded reproduction paths**. They depend on the original isolated workspace, SDK/cache, baseline sources, reference assemblies and resources; they are **not generic portable commands** after relocation. See [evidence scope and omissions](EVIDENCE_INDEX.md).
- Publication contains no server/shared change, asset copy, wire/authority change or new gameplay default.
