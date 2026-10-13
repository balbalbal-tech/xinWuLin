# Frozen independent slot1 caller oracle

This oracle was completed before reading any new slot1 production C# or candidate test output. Inputs were the original matching ELF, its static disassembly and prior helper contracts. The implementation worker supplied proposed port signatures only so that the test fixture can be consumed without adding diagnostic callbacks to production.

source_scenarios.json contains185 cases:
-177 normal-domain source-control-flow cases with explicitly injected raw source values
-8 separately labelled cache-alias order probes. These establish load timing under a test callback injection; they do not claim native concurrency support.

There are1,596 expected real source/pool/owner port entries. The expected source_internal_trace is explicitly non-observable source analysis. No actual trace may be manufactured by replaying those expected internal labels. Real port callbacks and reconstructed ACTUAL cache/pair/count state plus final448 B bytes are the dynamic test boundary.

The independent generator is oracle_model.py. The read-only verify_oracle.py checks deterministic fixture reconstruction, complete static source validation, literal pair/reload witnesses, signed-width examples, the7×6 capacity matrix, all snapshots, consumed-call counts and test-only probe labels. It does not execute or emulate GS, import production code or run an SDK.

The first freeze validated7 source ranges,2308 B,84 source instruction anchors,185 cases and38 independent numeric goldens. The caller's undefined residual return register is not exposed as a recovered result.

Original helper control-flow/write-order expectations are source-derived. Since source reads cannot observe every internal helper store, those internal operations must additionally be reviewed statically; passing the callback fixture alone does not prove machine-granular write visibility.

ORACLE_MANIFEST.json records exact fixture/generator identities and upstream source-evidence hashes. Preserve this freeze during subsequent implementation review. Fix an oracle only for independently established source evidence, never simply to fit the implementation.
