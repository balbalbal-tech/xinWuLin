# Full runtime dependency closure: verified blockers and next steps

Based on `c2d0fcca01b34a7e57770554e9757abc6d3e84e2`. No activation or merge.

## Findings

The formal Host's catalog lives in `Jianxia2.BusinessHost`, not Shared. A test overlay defining the same namespace/type in `Jianxia2.BusinessHost.Tests` is a different CLR type. The verified old Host cannot consume the overlay catalog just because the class names match. The metadata probe reads PE tables only: it does not load or execute either assembly, patch fields, generate a token or create a save.

The old formal Host catalog lacks `CompileWithSourceContracts`, `LoadWithSourceContracts` and `MapSourceContractIdentity`. The verified Client launch-options type lacks `SourceContracts`. These are useful dependency binaries for focused tests, not completed binaries of the new startup path. Exact hashes, assembly names, MVIDs and available members are recorded in metadata evidence.

29 current server source files directly mention the catalog. The machine-readable source manifest lists every matching line and file hash. These include Host, travel, native/quest/combat/guide/All31/manual stores, several combat and AI sessions, ordinary character directory and generic quest host sessions. This is a direct lexical inventory, NOT a claim that the transitive dependency closure contains exactly 29 files. Compiling just Host+Catalog against old session binaries would cross that type boundary.

## Required authentic closure

1. Keep the new catalog, Host and catalog-consuming sessions in one consistent rebuilt Host assembly. Either build the actual Host project with its unchanged references/analyzers under the existing resource guard, or first prove a smaller source closure through compiler binding. Do not turn off unrelated Host branches to make an allegedly complete Host build pass.
2. Rebuild the Shared identity/contract additions and the actual client options, inputs and Main together with the client dependencies. The previous verified MapLoader assembly is an asset-loader proof, not proof that Main's new optional mode was compiled.
3. Before any run, verify the binary API/MVID/source correspondence. A probe must fail rather than silently substitute the old artifacts when new APIs are absent.
4. Use a fresh isolated native profile and unchanged availability. Test legacy-vs-explicit mismatch rejection before any save mutation, same-contract authenticated join on an existing ready map, and refusal to enter518. Use actual Host-generated temporary credentials only inside the matching local test, never log or publish them.
5. Mount the server-admitted existing map through actual Main, check captured navigation identity and clean teardown. The 518 resource loader can remain a separate explicitly isolated fixture until admission is approved. Headless success is not visual acceptance; the display permission blocker remains.

The current default launch and availability must stay unchanged throughout. No existing save is upgraded into the new identity domain. The UI/character-directory combination profile work overlaps Main, Host and startup options; integrate those changes deliberately in a dedicated authorized branch rather than mixing unmerged worktrees or overwriting another route's files.

## Validation and limits

The small metadata executable references only .NET runtime libraries and checks the known artifacts without loading them. The source audit reads committed Git blobs, avoiding sparse-worktree omissions. It pins the known count of direct references so future integration changes force review rather than stale reuse.

No full Host or Client build, authenticated Host session, engine mount or display attempt is performed by this audit. It adds repeatable evidence and a concrete acceptance sequence; the complete runtime dependency closure remains unproved.

Result: 13 PE metadata checks and the 29-file committed-source inventory passed. Build 0 warnings / 0 errors; unchanged guard 5.02 seconds, group 298804 KiB / single 149664 KiB, no trigger.
