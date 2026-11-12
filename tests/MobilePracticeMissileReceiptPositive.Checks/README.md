# Controlled real missile-lesson receipt validation

Validated on 2026-11-12: new direct csc compile exit0, actual fixture exit0, all 16 exact CHECK labels and PASS, and independent outer verification exit0. See `docs/qa/mobile-practice-missile-receipt-positive-20261112/README.md`.

The fixture uses the production Host record constructors and the actual `MobilePracticeSkillPolicy.Validate`, `ReadValidatedAvailability39`, `PracticeHash` and `OwnsRoot` methods. It links the unchanged published `MobilePracticeReceiptPositive.Checks/ReceiptPositiveRecipe.cs` for the controlled level-2 owner and valid 35 prefix. No production implementation is copied into this test and no success sentinel exists.

Scope: 16 checks, including valid 35→38 and 35→38→41 graphs, the real 41 prerequisite on 38, recursive cross-lesson retention, production JSON round-trip, and real Read39=false before adding 39 / true after 35→38→41→39. Every positive calls the validator without a catch. Seven negative cases accept only their specific `InvalidDataException` message; unexpected exceptions and absent rejection fail.

Inputs are a controlled schema fixture, not authenticated, earned, saved, or accepted gameplay. Constructing receipts is not testing the lesson writer. Empty casts/supplies mean this does not test missile dispatch, collision, damage, contact acquisition, equipment, cooldown execution, Store construction/save/reload, Host Main, Capture/Verified registration, TCP, Lua or native runtime. The in-memory JSON round-trip is not a cold Store reload.

The executable takes one fresh output filename for a managed-assembly snapshot after all checks. It records observed location, SHA256, size and MVID, requiring a stable observed set after hashing/JSON initialization. This identifies managed assemblies loaded at that checkpoint, not every referenced assembly, every native mapping, or every method executed. The independent outer verifier must bind the new test DLL and observed production DLLs to current bytes and runtime inputs; old r3 production hashes alone cannot prove which methods ran.

Historical 36/46 Host fixtures and 35→39→46→36 coexistence already have recorded positive results. Existing `MobilePracticeWeituo` and `MobilePracticeDaxumi` are full Host/TCP fixture sources, not proof that this new narrow fixture has run. The reviewed 101/104-check Weituo/Daxumi-root documents concern another BladeRoot domain and cannot validate these Practice receipts.

The canonical project references the complete real Host project. The completed narrow cloud check compiled these same three C# inputs against the unchanged, hash-bound production assemblies built during the previous full 86-project Host build. It does not recompile partial production classes, reference the old fixture DLL, or count any old test result as a new pass. The one-time allocated run has finished. The canonical project itself was not rebuilt in this narrow run; the reused production graph was previously built in full.

For a separate canonical project run, pass one fresh output filename after `--` for the managed-assembly snapshot. Existing output is deliberately refused. This is an execution instruction, not a claim that an additional run happened.
