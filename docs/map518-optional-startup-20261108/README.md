# Optional explicit-source startup path

Stacked on `702ff3b468fcf2aad2787c70c8ca3418c434554a`. No main merge or map activation.

Both existing launch parsers accept `--configured-world-source-contract <absolute selection path>`. Omission retains legacy behavior. Selection is restricted to the native, non-quest, non-combat startup profile: additional NPC/quest/combat/All31/field/inventory/lobby flags and experimental road mode are rejected, rather than reusing their save or population assumptions. Normal launcher files are unchanged.

The server's actual `RunAsync` selects the explicit catalog file loader when the parsed option exists. The client's actual `NewConfiguredWorldClientInputs.Load` loads the same contract, hashes actual ready-map navigation snapshots, and uses the shared catalog identity recipe. The client scene mount also requires the captured navigation identity in this explicit mode, matching its existing All31 resource-pin behavior. The existing join request/result `CatalogSha256` field and its existing equality checks carry that identity without a new wire version. Existing save compatibility already compares the catalog identity, so a legacy save cannot silently enter the selected identity domain.

This does not promote an availability row. The test keeps 518 disabled and installs no 518 navigation. The original entry759 contract remains bound but does not grant travel eligibility. Full assets, scene admission, authoritative entry and visual acceptance remain separate requirements.

## Focused verification scope

The test compiles the actual client option and input files, the actual server catalog, and the complete server `Parse` source body plus launch record/constants extracted mechanically from the production file. It verifies the production RunAsync explicit-loader branch is present; the entire RunAsync/Host is not rebuilt or executed. Existing pinned Client/Shared DLLs and the 86-hash verified formal Host dependency set supply unchanged dependencies; CS0436 is suppressed only for intentional source-over-assembly types. GodotSharp is referenced for the unexecuted resource-reader branch, while the test supplies real navigation bytes through the production callback. No engine is started.

A fresh owned fixture verifies legacy and explicit client/server identity agreement, the existing serialized join field, disabled518 rejection, no save creation, and duplicate/relative/mixed-scope option rejection. It does not authenticate or exchange a real TCP join, and serialization is not represented as end-to-end handshake acceptance. The token path is deliberately nonexistent and never read.

Potential integration conflicts: both launch parsers and ClientInputs are shared surfaces; preserve other branches' flags and default behaviors when integrating. Include the complete map source-contract chain, not this commit alone. Default map availability and normal launcher scripts are unchanged; 518 is not open.

First focused build failed with 13 missing-reference errors (Host-only parser constants/types), not a guard stop. The fixture was corrected by referencing the existing verified Host dependencies, without substituting constant stubs or recompiling Host.

A second focused build identified the pre-existing All31Registry type embedded in the Client DLL colliding with the separate Host registry DLL. The fixture excludes that duplicate reference and retains the actual Client implementation; no production code or assertion was weakened.

Final startup component: 17 checks passed, 0 warnings / 0 errors, 4.51 seconds; original guard peak group 392448 KiB / single 292068 KiB, no trigger. Full Client/Host builds, engine mount and real TCP handshake are NOT_RUN. The Main mount branch is statically checked, not recompiled in this fixture.

Prior regressions also pass: 80 contract/identity checks plus 11 production boundaries, both builds 0 warnings / 0 errors, 7.02 seconds without guard trigger.
