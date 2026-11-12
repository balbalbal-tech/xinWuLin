# Availability adapter gate slice (32 checks passed)

This suite compiles the **complete unchanged production** availability adapter and display helper, with exact source-bound lease, sender validation and RequireOwner excerpts. It invokes the actual private Capture/Append methods through a fixture partial of BusinessServer. It does not replace Capture with a test algorithm.

## What 32 planned checks cover

- Actual Monitor gate requirement; unsaved/unpublished state; missing/unready scope, session, same-reference scope and token.
- Actual sender-lease comparisons: registration slot, host, peer, epoch, selection, runtime, registry, character, backing lifetime/address/generation and closing.
- Actual adapter owner lookup/generation and supported-profile branches; real RequireOwner rejects invalid potential before deeper growth validation.
- Actual unavailable/unsupported evidence remains unknown, not falsely unlearned; append preserves legacy and selected owner identities/revisions.
- Unhandled errors propagate. Unimplemented growth/receipt/admission validation cannot synthesize success.

Exact labels and terminal line are in EXPECTED-STDOUT.json. A future run must match all lines in order, not only exit 0. Current status: **fresh direct-csc compile and run both exited 0; all 32 ordered CHECK labels and final PASS matched**. See [actual evidence and limits](../../docs/qa/mobile-practice-availability-adapter-gate-20261112/README.md).

## Explicit boundaries

Store, OnlineState records, Peer/selection, saved-state aggregate and outer MobileAuthority are doubles. The registry gives controlled backing observations; it does not perform real registration or authentication. The clock is fixed and unreachable in these cases. Only production sender comparison code, not actual registry behavior, is covered.

The whole real ReadValidatedAvailability39 is compiled, and its RequireOwner call is entered in the invalid-potential case. MobileMetricGrowthPolicy.Eligible, ValidateSkill and MobilePracticeAdmission are fail-closed sentinels that throw FixtureBoundaryException, never true/null/success. The final planned check deliberately reaches the first sentinel. Therefore this suite **does not cover Verified, learned/unlearned receipt conclusions, negotiated/cooldown/pending session results, full receipt validation, or the success return of ReadValidatedAvailability39**. It does not claim a completed server adapter acceptance.

No Host construction/start, real Store, disk save/reopen, transport/TCP, Main, Godot, learning or casting occurs. Historical 199 projection/codec checks are not rerun or expanded by this fixture.

## Source binding / preparation

Run check_sources.py with --source-root pointing at the pinned production checkout. SOURCE-IDENTITY.json binds two whole files and three exact excerpts to 82081b526648396cb9c1e1cb85fdefbc2cf20620. No production source changes are proposed.

prepare_portable.py takes --source-root, --sdk and a fresh --output. It only writes a direct csc response file, runtimeconfig and two command descriptions. The closure is eight C# files plus the .NET 8 BCL reference pack. No project/package references or restore. The csproj can use -p:ProductionRoot=<checkout> when sources are separately materialized.

Run commands only in a separately allocated bounded window. The recorded run used a single allocated bounded window. A later rerun requires a fresh output directory and allocation; do not reuse prior output as current proof.
