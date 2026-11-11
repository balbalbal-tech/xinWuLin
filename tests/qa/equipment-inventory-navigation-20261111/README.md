# Default14 inventory/equipment navigation component tests

This directory contains the exact ten C# test files, portable Bootstrap, recipe generator and source-lock used in the accepted portable run. Six production sources are read from the repository paths in source-lock.json; none are copied into this test directory. The unchanged Golden14-v2 corpus is included.

The real inventory/equipment reducers and real Shared codecs run with exact Main/UI callback excerpts and explicit transport, owner-admission and UI doubles. These are not a complete Main, Godot scene, live transport, Host, Store or gameplay test. Nullable schema22 APIs exist in the real sources, but these scenarios use default14 agreement=null. Cross-request inventory/equipment roots are not assumed atomic.

## Prerequisites and portable entry

- Python 3.12, .NET SDK 8.0.428, runtime/reference pack 8.0.34.
- A separately built real Jianxia2.Shared DLL/PDB and source/resource identity JSON. The accepted dependency has 271 documents and 11 resources. prepare.py requires its original source/resource files to be readable and checks their hashes, DLL/PDB hashes and runtime version. It does not build Shared or fabricate a proof.
- A fresh empty output directory outside both repository source and this test directory. Set SDK_ROOT, SHARED_PROOF and OUT explicitly for your environment. No machine-specific path is embedded in the entry.

From the repository root:

```sh
REPO="$PWD"
TESTS="$REPO/tests/qa/equipment-inventory-navigation-20261111"
python3 -B "$TESTS/check_sources.py" --repo-root "$REPO"
python3 -B "$TESTS/prepare.py" prepare \
  --repo-root "$REPO" --tests-root "$TESTS" \
  --sdk-root "$SDK_ROOT" --shared-proof "$SHARED_PROOF" \
  --golden "$TESTS/base14-golden.json" --output "$OUT"
```

Execute the generated plan.json compile_argv as an argument vector in your separately bounded test runner. After compiler exit0:

```sh
python3 -B "$TESTS/prepare.py" finalize --plan "$OUT/plan.json"
```

Then execute plan.json run_argv in that same bounded runner. Neither Python helper launches .NET. This directory is a portable recipe and test suite, not a process/memory supervisor or a whole-repository build. The reference run used 20s compile/10s fixture within 90s; GC256MiB; sampled512MiB single/640MiB group RSS; sampled3MiB output stop/4MiB final;16KiB logs. Sampled limits are not kernel hard quotas. Do not treat the recipe as an automatic retry or permission to ignore an execution restriction.

Expected completion requires compiler exit0, fixture exit0 and both lines:

```text
PASS inventory navigation: 20 cases, 113 assertions; real reducers/codecs and exact callbacks, explicit doubles; no full Main/Host/Store/game proof.
PASS default14 Golden v2: 397 real wire assertions; current main03107259 reducers, default14 agreement null.
```

The historical baseline in the second line is intentional. The compiled sources were pinned at03107259. A later54f09c3d comparison verified these six production and five excerpt source files are unchanged; it did not run the newly integrated full Main/skill flow.

## Preventing source drift

Run check_sources.py before prepare. This new read-only Python gate checks all six production sources, ten test sources, five full Main/UI origin files, thirteen exact spans, the unchanged recipe/config and Golden data. Paths in both lock files are repository-relative. Absolute paths, traversal and escaping symlinks are rejected. Main/UI changes fail the gate even when the six pure components have not changed. The checker was separately tested in Python; this does not extend the C# proof to a different wrapper, source revision or full client.

When a lock fails, do not merely update hashes to make it pass. Review the changed production behavior, regenerate the appropriate excerpt and repeat compilation/tests. Preserve Unknown, owner/reader/map/life gates and genuine cross-request root mismatches.

## Verified scope

Twenty scenarios cover bag-to-equipment, replacement of background reads, fresh return-to-bag reads, committed equipment then return, pending/prompt/Unknown locks, stale callbacks, death and owner changes, revision/page/reader gates, matching read-only roots, non-atomic root mismatch, detail callbacks, and synthetic AwaitingWorld ordering. Actual return callbacks and reducers are used. The AwaitingWorld schedule is synthetic and is not proof of actual Host stream ordering.

The accepted portable run compiled these exact test/entry bytes and verified16 PDB documents/embedded sources plus Shared271/11. It retained nine fixture warnings: eight CS0649 and one CS0414; there were no errors or info diagnostics. See the linked [QA record](../../../docs/qa/equipment-inventory-navigation-20261111.md) for source and artifact identities.
