# Related32 + frozen ValidationCore — actual same-backing local composition

22 scenarios /69 explicit checks PASS; exact JSON traces are in tests/result.json.
This is **local C# composition only**, not a production/native memory bridge.

## What is actually composed

13 exact frozen source files from command-validation and related-object companions
are copied under reused/. Their source hashes and paths are pinned. The unchanged
ValidationCore calls fixture IValidationNative.Resolve5FFB94, which invokes the
new RelatedValidationAdapter, the recovered RelatedObjectCore and the same sparse
BYTE backing that every Actor.ReadI32/ReadI16/ReadI8/WriteI32 view uses. It is not
separate scripted values that happen to agree. Actor pointers bind back to the
canonical Actor object, and mutation through that object is read through raw
memory, and vice versa. No default missing memory value exists.

Only the Resolve algorithm is replaced. Unknown skill classification, notification,
dispatch invocation and sending remain explicit **test fixtures**, never recovered
source or success defaults. Unused unknown direction/navigation/region/template/
world callbacks throw. The native NPC pool method +12A9E8 throws if accidentally
used: the composed resolver reads the real source-local +12A9E0 offset instead.

## Required bridge boundary (not implemented in production)

IRelatedActorIdentity.RequireLiveAddress and RequireLiveActor are mandatory.
Their implementer must establish true storage provenance, canonical identity and
lifecycle. In tests an explicit registry rejects dead/unmapped/noncanonical views
and a different backing at the same numeric address. No temporary clone or inferred
Unity/GS identity is substituted. These fixture lifecycle guards are **NEW safety
contract**, not original GS behavior. They are not a concurrent lifetime-lock
implementation: real adapter must keep relevant object/storage valid for the
entire call. Original invalid-memory fault behavior is outside supported domain.

## Three actual call sites

1. Masked-byte notification branch: exact related canonical object receives the
   message; message root is read after pointer binding; rejection remains0 even
   if callback writes shared backing. Outer flag clear skips Resolve; flag clear
   between outer and callee reads causes no root/index reads or notification.
2. Common related-mask branch: actual related DWORD **+8720C**, not a guessed
   compact actor flag, controls mask1000 rejection. Mutating it after slot read
   is visible to the view. Negative index still reads caller root/pool first;
   null slot does not synthesize an actor.
3. Type50 branch: resolver is called even when earlier common flags were zero.
   Fresh flags, root and slot/index changes between the two calls are visible.
   Invoke receives the same related canonical object; writes to +2FC are seen by
   the post-Invoke fresh read, including a negative value sent without a new
   sign rejection. Initial negative +2FC suppresses invocation/sending.

Tests additionally mutate root after index read to prove read ordering, reject
stale identities, and show a dead related object after pointer read cannot become
silently-null or a new Actor. Full ordered traces are recorded, with explicit
order/identity assertions on relevant edges, not claimed exhaustive native runs.

## Reproduce

- `recovery-20261024/sdk/dotnet run --project gs-ai-related-validation-composition-20261028/tests/CompositionCheck.csproj -c Release`
- `python3 gs-ai-related-validation-composition-20261028/verify_inputs.py`

Author normal and poisoned-ancestor copied builds:0 warnings/errors, identical
result JSON. verify_inputs verifies both prior frozen manifests /54 prior files,
13 exact reused sources and both result files. Related32's original static
verification remains at ../gs-ai-related-object-companion-20261028/verify_source.py;
ValidationCore original static verification remains in its frozen source package.
No new original function is claimed in this composition stage.

No original GS/Lua execution or emulation, production/Store modification, Git
write, hard identity join, default-on perception or complete AI claim.
