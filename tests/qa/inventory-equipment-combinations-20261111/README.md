# Inventory → equipment → readonly inventory checks

Two separately scoped suites retain the exact C# bytes previously compiled, executed and independently reviewed. There are no production changes. This repository layout and new Python recipe have only Python source/recipe checks, not a new compiler or fixture run. Relocating source paths changes PDB paths and may change PE/PDB identity; the historical binary hashes in tested-bytes.json are evidence, not expected outputs of a rebuild.

| Suite | Exact input documents | Historical result | Transport boundary |
| --- | ---: | --- | --- |
| flow | 19 | 13 cases,202 assertions and397 Golden | Controlled write/reply TCS GameConnection substitute |
| stream | 25 | 14 cases,147 assertions and397 Golden | Real GameConnection3partial over a controlled memory Stream |

Both historical compilers had eight CS0649 and one CS0414 fixture-field warnings, zero errors and zero information diagnostics. Their compiler, fixture and outer process exits were all0. Neither result certifies a complete Main build, Godot, Host, persisted Store or real TCP endpoint. The unresolved45 Content inputs are unchanged.

## Reuse and exact source provenance

source-lock.json identifies every source by repository-relative path, byte count and SHA256. Production files additionally retain Git blob identity. It checks the actual Main/UI source spans and the close callback before preparing a recipe. All compilation sources retain the byte hashes of their original executed inputs. MainFlowExcerpts and Pump are stored once for both suites. The unchanged inventory ViewExcerpts is referenced from the already published equipment-inventory-navigation suite.

The published navigation Bootstrap, Golden14, TestSupport, GlobalUsings and assembly-info inputs are reused. The flow suite also reuses its RuntimeIdentity. The stream suite retains its already tested scope-specific RuntimeIdentity bytes; the PE/PDB verification logic is otherwise identical. That file is intentionally not silently replaced by the common file, whose receipt scope differs. The existing equipment-async-send Python helper loads the existing navigation path/hash/dependency helpers. No Golden file, production source or supervisor is duplicated in this directory.

The shared dependency remains external and must be an independently verified real Shared assembly/PDB plus its source/resource manifest. The supplied manifest must contain exactly the original271 source hashes and11 logical-resource hashes. The helper checks those byte fingerprints, all163 framework references and the pinned dotnet/compiler/corelib bytes. It does not rebuild Shared or pretend that a provided manifest alone proves runtime loading. The fixture's actual RuntimeIdentity checks the loaded PE/PDB, every embedded source and resource when separately executed.

## Scoped results

flow combines the real reducers and exact Main inventory-refresh, equipment-send, receive, close and return methods. It covers lifecycle/identity boundaries, unknown-result locks, death correlation, close/reopen, pagination and independent read/mutation deadlines. Its transport observer and reply scheduling remain substitutes.

stream additionally executes the real write admission/semaphore, FrameCodec, ReadLoop, queue timestamps and receive-generation checks. Its14 cases cover the full return flow, queued writes, partial frames and inventory pages, actual write/read IO failures, replacement reader/facade, old owner continuations, death and late commit. Case success follows the fixture's finally cleanup of held gates, actual ReadEnded tasks and Main callback scopes. Owned-stream graceful shutdown returns Unsupported; no genuine TCP Closing/FIN/clean-peer-EOF evidence is fabricated. Inventory page assembly is not the generic multipart claim dispatcher.

UI/world/authentication admission, scripted server replies and owner scheduling remain doubles. No new equipment authentication is manufactured after a reader replacement. Matching readonly snapshot roots do not form an atomic cross-request transaction. A commit delivered after30 seconds means the scripted server committed within its capability lifetime and the client received it late, not that the Host accepted an expired capability. Unknown remains locked. No new production defect was found.

## Portable recipe, not a runtime supervisor

From a full checkout, run:

    python3 -B tests/qa/inventory-equipment-combinations-20261111/prepare.py check --repo-root . --suite flow
    python3 -B tests/qa/inventory-equipment-combinations-20261111/prepare.py check --repo-root . --suite stream

For either suite, provide an installed official SDK8.0.428, a verified Shared manifest, and a fresh empty output directory outside the checkout:

    python3 -B tests/qa/inventory-equipment-combinations-20261111/prepare.py prepare --repo-root . --suite flow --sdk-root "$SDK_ROOT" --shared-proof "$SHARED_PROOF" --output "$OUTPUT"

This writes plan.json and driver.rsp without starting .NET. An independently authorized runner must execute compile_argv from that plan with its resource, cleanup and preservation controls. After successful compilation:

    python3 -B tests/qa/inventory-equipment-combinations-20261111/prepare.py finalize --plan "$OUTPUT/plan.json"

Then the runner can execute the plan's run_argv. The entry neither launches those commands nor schedules them. Both commands force runtime8.0.34 with roll-forward Disable. The finalizer rechecks all input facts, exact response text and output paths before creating a manifest.

A future accepted run must have compiler/fixture exits0, fresh PE/PDB/embed identities for19 or25 sources, the exact ordered13 or14 CASE lines, one precise suite PASS with its actual positive assertion count, and the397 Golden PASS. For stream the loaded receipt must have mainHostGodotStoreOrTcpExercised=false and realGameConnectionOwnedStreamInScope=true. Warnings and cleanup/outer evidence must be retained. Nothing in this directory is runtime authorization.

The new recipe's validation uses mapped repository bytes and pure response/manifest construction against the historical evidence. It has not executed this relocated checkout's complete prepare→compile→finalize→run path. No previous PASS is relabeled as such a run.

## Follow-up: full published CLI run completed

A subsequent run executed this entry's actual prepare→compile→finalize→run sequence for flow and then stream. All eight stages and the outer process exited 0: flow 13 cases/202 assertions+397 Golden, stream 14 cases/147 assertions+397 Golden. Each compiler retained 8 CS0649 and 1 CS0414 fixture warnings, with 0 errors and 0 information diagnostics. The fresh 19/25-document PDB/embed and Shared 271/11 identities matched.

The Python-only statements above describe the initial publication checkpoint and are intentionally retained. They no longer describe the latest verification of this wrapper. The historical tested-bytes.json remains unchanged; relocated PE/PDB hashes belong to the later run. See the [follow-up QA record](../../../docs/qa/inventory-equipment-combinations-20261111.md#follow-up-published-entry-completed-end-to-end) for fresh identities, exact log endings, ordered case names, scope and separate runtime/external-evidence accounting.

This closes the component wrapper-run gap only. It does not establish complete Main/Godot/Host/Store/TCP behavior or real UI signal wiring, and it does not expand either suite's transport boundary.
