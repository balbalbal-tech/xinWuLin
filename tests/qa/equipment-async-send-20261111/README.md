# Equipment async send and UI component checks

This is a small extension of `../equipment-inventory-navigation-20261111`, not a second test framework. It adds six unchanged C# fixture files and a repository-relative Python entry. It does not change production code.

## Inputs and scope

`suite-lock.json` pins four full production components and five production files containing eight exact excerpts. The 15 compiler inputs are four real components, six local fixture files, and five shared test helpers from the published navigation directory. Production sources are read directly from `client/`; no production snapshot is shipped here.

The common directory also supplies the complete Golden JSON, Golden v2 decoder checks, pinned runtime configuration, and Python identity/path/dependency helpers. The entry checks both Python helpers before importing them. The common package was published at `231521b615b16bf145907d49f342d2f4af717d76`. The nine production/origin files have the same bytes there as at the historical test reference in the lock. Changes elsewhere in Main do not become covered by this statement. A future changed input fails the source gate; review and revalidate it rather than silently updating the lock.

The C# cases exercise exact `SendTrainingEquipment` async-void, close/refresh and graceful-exit excerpts, real equipment/appearance reducers, rejection guidance, send-failure formatting and wire codecs. UI excerpts cover rebuilding/presenting/retiring controls and exit notifications. The fixture uses explicit engine controls, controllable TCS transport, owner/contact/return behavior and a synchronization-context pump as doubles. These are not a real Godot dispatcher, socket, Host, Store or complete Main.

All gameplay cases use default schema 14. They cover five write outcomes, reader/connection/local-owner changes, stale completion after close/reopen, reply before send completion, mutation deadlines and sticky Unknown, recoverable/unrecoverable task faults, graceful/exceptional disposal and retired controls. A real write failure may retire the reader before the send continuation; the same-reader failure case is a separate injected ordering. The tests do not prove that every injected fault/order is produced by the real transport.

## Python-only source check and recipe

From a checkout containing both test directories:

```sh
python3 tests/qa/equipment-async-send-20261111/prepare.py check --repo-root "$REPO"
python3 tests/qa/equipment-async-send-20261111/prepare.py prepare \
  --repo-root "$REPO" --sdk-root "$SDK" --shared-proof "$SHARED_PROOF" --output "$OUT"
```

`REPO`, `SDK`, `SHARED_PROOF`, and `OUT` are caller-supplied paths. `OUT` must already exist, be empty and lie outside all source directories. No machine-specific path is embedded in this package. Separate source layouts can use `--tests-root` and `--common-tests-root`.

Preparation only reads inputs and writes `driver.rsp` and `plan.json`; it never launches .NET or a shell. It requires SDK 8.0.428, 163 net8 reference assemblies and runtime 8.0.34 with roll-forward disabled. Supply a real Shared DLL/PDB proof with role `shared`, 271 source hashes, 11 resource hashes and runtime version 8.0.34. Its schema is the common entry's `checked_dependency` contract. This is an external built dependency, not an automatic Shared build or a dependency bundled here.

The plan supplies `compile_argv` and `run_argv` as arrays, not shell commands. A separately authorized supervisor must pin the entire plan and inputs, enforce process/resource limits, run compilation, then call:

```sh
python3 tests/qa/equipment-async-send-20261111/prepare.py finalize --plan "$OUT/plan.json"
```

Finalize rechecks sources/dependencies and binds fresh DLL/PDB hashes into `runtime-manifest.json`. It hashes files, but does not itself certify a valid PE/PDB. Execute the exact run argv under the supervisor only after a successful compile. The unchanged Bootstrap/RuntimeIdentity then independently inspect loaded PE/PDB documents, embedded sources, resources and loaded Shared/corelib before running the cases. Require whole-process exit 0 and both PASS lines, retain all diagnostics and identity receipts. Neither a generated plan nor successful finalize is a C# pass.

## Evidence boundary

The historical isolated 15-source run passed 24 cases / 305 assertions plus 397 Golden assertions with zero diagnostics. Its C# bytes are unchanged here. Its DLL SHA-256 was `1d6ea3f34a0c476f225a3dfea68a126d0aa7d16b34e3a9bdd03a1bd3a46c7729` and PDB SHA-256 was `d722bb2971a0ea29ba1a1ce257640289941c156a87d0b4ec185e701ddc9ce576`.

This new shared-directory Python recipe is separately source-checked and Python-self-tested; it has **not** compiled or run the C# suite. Its source paths and recipe changed, so the old PASS is not a PASS for this entry. A new supervised compile/run and independent artifact review remain necessary before claiming that result.

This suite does not establish schema 22 UI behavior, end-to-end inventory navigation plus sending, real Godot scheduling, complete client compilation, or actual Host/Store persistence. The previously reported 45 missing Content entries remain outside its scope.
