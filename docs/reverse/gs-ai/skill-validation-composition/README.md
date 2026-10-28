# Original skill query + original find + Related32 + ValidationCore composition

12 scenarios /38 explicit checks PASS; all traces in tests/result.json.
16 exact frozen source files are composed without editing those packages.
Normal and poisoned-ancestor copied builds:0 warnings/errors, identical JSON.
Input verifier confirms3 frozen manifests /79 previous files unchanged.

## Actual composed path

ValidationCore → captured skill-manager view → SkillTypeQuery → SkillMapFind →
same byte backing tree/node/slot/type. There is **no scripted classification result
and no unknown classification callback** in these tests. Type14/20/50 decisions
come from the original recovered query and pointer-tree functions reading memory.
The Related32 raw pointer resolver and typed actor views share this same BYTE
backing and canonical identity registry as in the earlier composition.

The test root projection reads GOT1E8D920 each requested manager root and captures
that pointer for its following query. It remains a **test storage projection**, not
an assertion that the NEW Host has an original GS global or original manager.
A test-only OnQuery hook mutates state at query entry to demonstrate independent
reads; it is not added native functionality. Actor/address/lifetime projections
remain required and are only exercised via the explicit canonical test registry.

## Proven branch interactions

- Actual skill type14 can gate selected type20 rejection. Attribute gate can
  trigger selected type20 rejection without querying the actual skill.
- Actual signed-short−1 does not silently index the array: original tree lookup
  misses and yields−1. Missing selected tree key likewise does not inherit a
  classification from a coincidentally populated record.
- Selected type14 reaches an explicitly supplied **required region lookup fixture**;
  region-index0 rejects before target/template/direction/navigation processing.
  Those downstream original functions are not recovered by this composition.
- Selected type50 traverses the actual Related32 pipeline and invokes the same
  canonical related object. Mutation through +2FC is observed and sent afterward.
- Same selected ID is queried afresh:50→0 allows later decisions to change;
 0→50 triggers the final type50 branch. Fresh slot-to-record reads see mutations.
- Manager root changes between queries affect the next query, but a pointer
  captured before a test mutation still governs its current query.

Region lookup, notification, invocation and send are explicit test fixtures, NOT
recovered or default-success production effects. Unused navigation/template/
position/direction callbacks throw. No assertion covers full successful type14
navigation, real skills execution, original registry initialization, lifecycle
concurrency or real GS↔Unity identity. No gameplay defaults are enabled.

## Reproduce

`recovery-20261024/sdk/dotnet run --project gs-ai-skill-validation-composition-20261028/tests/SkillValidationCheck.csproj -c Release`

`python3 gs-ai-skill-validation-composition-20261028/verify_inputs.py`

Static ELF evidence remains in exact reused source packages; no new original
function is claimed here. This is author validation, not independent root review.
No original GS execution/emulation, production/Store edits or Git writes.
