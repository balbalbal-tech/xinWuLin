# Original ordinary starter phase reserve binding

Only CompileOrdinaryMobileProfile is changed. After the unchanged task261–263 and exact original `3;50` gate, zero-based cells9/10 are split and parsed with invariant culture into that definition's AcceptReserve/FinishReserve. Existing original authentication remains the owner: GS5988037, pinned contract, ten original files and exact-row checks. Source authority and physical216/217/218 hashes are in static-source-proof.json.

This replaces reliance on identical fallback values with explicit consumption of the already-verified original phase cells. It does NOT introduce configurable reserves or new task admission. StarterStoryDefinition defaults, GsTaskSourceCatalog's broader NEW parser, other mode catalogs, guards/errors, service consumers, actions/conditions and source profile paths are unchanged. No optional sidecar or NEW task override supplies these ordinary phase cells.

Thin component build: zero warnings/errors against stable Host d11daf2ef018010f5c92d2fe38be01cad22b0952b4288607ae433b35ff06a76b. The check compares definition properties (including internal reserve fields), action/condition data, admission261/262/263 and all six original phase-cell reserves against the old catalog. Exact insertion-inversion audit reproduces the previous entire catalog. Original file and raw-row pins pass. No actual accept/finish, service, grant, gameplay, Lua or original GS execution occurred.

The component deliberately compiles the new catalog against old Host dependencies. Actual integrated Host compile and identity/preflight bookkeeping remain parent integration work; older frozen packets are untouched.

Build tools/starter-reserve-binding-integrity/StarterReserveBindingIntegrity.csproj with `-p:StarterReserveHostDirectory=/absolute/stable/host/output`; run its Jianxia2.BusinessHost.Tests.dll with the repository source root as sole argument.
