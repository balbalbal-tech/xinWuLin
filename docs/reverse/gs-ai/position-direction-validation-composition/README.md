# Position + direction + region/skill Validation — bounded coordinate composition

11 scenarios /80 checks PASS;19 exact frozen source files reused, no new native
function claimed here. Three prior manifests /66 files unchanged. Normal and
poisoned-ancestor copied builds:0 warnings/errors and identical result JSON.

ValidationCore now runs original SkillQuery/Find → Phase26 RegionUid → NPC pool
→ canonical target → explicit REQUIRED template fixture → original PositionCore
→ newly recovered direction-table lookup → original validation offset arithmetic
→ REQUIRED Navigate5EA968 boundary. The original navigation effect itself is NOT
implemented. Every supplied navigation callback explicitly returns0, preserving
rejection. Omitting it throws; there is no default-success or claimed skill cast.

UidStorage's world table/world/region table/region cached objects implement BOTH
UID and Position interfaces. Tests assert ReferenceEquals across both views, not
only numeric address equality. The same BYTE backing supplies actor fields,
region origin/count, all world roots and direction-table pointers/entries.
No original game roots, population/lifecycle locks or live storage are supplied.

## Proven coordinate behavior

- Test target source fields yield world point(1065,2095); explicit table values
  yield requested navigation point(969,2191), actor receiver identical to caller,
  member offset118 and argument1. These are fixture data, not claimed GS map data.
- Negative signed direction byte or64 returns−1 from both table lookups, producing
  coordinate adjustment according to original signed shift rules rather than
  silently disabling offsets. Pointer roots are still read before rejection.
- Second direction-byte read and Y table-pointer read are fresh; mutations after
  first direction read affect only the later observation.
- INT_MAX/INT_MIN table values demonstrate original32-bit multiplication/shift
  wrap, not double-precision trigonometry or unchecked infinite-integer arithmetic.
- Negative target region and capacity equality write both position outputs0;
  they do not skip the later direction/required-navigation sequence.
- Origin Y uses a freshly read region base after X-origin capture. Mutations are
  visible through the same underlying memory and same object views.

Template lookup is an explicit fixture supplying byte44=0 for these tests and is
still REQUIRED. Arbitrary direction-table entries are fixture-only; original table
initialization/values are not provided. Navigate5EA968 remains required, as do all
actual producer/skill side effects and runtime storage/identity bridges. This is
not successful type14 execution, original AI deployment or full client recovery.

Reproduce with tests/PositionDirectionCheck.csproj and verify_inputs.py. Original
static source evidence remains in pinned source packages. Author validation is not
independent root review. No original GS/Lua execution or emulation, no Store/Host
modification or Git write. Previous frozen sources/packages are not edited.
