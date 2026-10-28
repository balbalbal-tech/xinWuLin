# GS43 — frozen Probe + complete local Validation same-backing composition

11 scenarios /54 checks PASS;21 exact frozen source files reused. No new native
function is recovered in this composition. Two prior manifests /54 files unchanged.
Normal and poisoned-ancestor copied builds:0 warnings/errors, identical JSON.

## What is connected

Frozen ValidationCore's Navigate5EA968 boundary now calls the frozen Probe5EA968
algorithm at the **actual caller actor address+118 member address**. It does NOT
return a preselected navigation integer. The member contains an owner pointer read
freshly by Probe; its PositionActor view is the same canonical Actor instance
(ReferenceEquals asserted), backed by the same BYTE dictionary as every previous
skill/template tree, NPC pool, region, Position and direction-table view.

The algorithmic test path therefore runs SkillQuery/Find → RegionUid → target
pool → unsigned TemplateLookup → target Position/Direction offsets → Probe owner
Position → required Angle → probe direction/world coordinates → required WorldFlag
→ wrap32 proximity/100-round predicate → Validation's original caller branch.

## Two original native functions remain REQUIRED

Angle516D81 and WorldFlag6D9C9E have no implementation/default here. Tests explicitly
bind an angle and byte flag to exercise this caller. Both absent-callback cases
throw, and no real region flag or original trigonometry table data is inferred.
Artificial tree/region/coordinate/table data remain fixtures, not original runtime
storage or a GS↔Unity identity join. No production adapter is supplied.

## Cases and exact interpretation

- With explicit angle1/flag0 fixtures, probe point(969,2191) matches target and
  Probe returns1; Validation takes its existing nonzero branch, performs the next
  skill query, and returns1. This proves **caller control under explicit boundary
  fixtures**, NOT original movement/navigation/cast success.
- Equal rejected flag returns0 before proximity; Validation stops without final
  classification query. Explicit away-angle fixture exhausts100 checks and rejects.
- Owner pointer rebinding between first and second member reads selects canonical
  actorC for probe Position, not callerA. Dead/unmapped owner fails rather than
  cloning an actor or defaulting Position. Caller and owner are not hard-joined.
- Changed world index after Angle is reread for WorldFlag; negative signed index
  is preserved in raw address projection, not repaired to current map.
- Template14 rejects before any member/probe access. Missing Angle or WorldFlag
  does not become a positive branch. Positive-region Position uses the same actual
  test world/region objects, not the earlier probe-only zero-output position case.

No walking request, actor movement, skill launch, production Store update or live
scheduler is supplied or claimed. The frozen ActiveAttack2 required interfaces and
real manager/region/NPC/table storage, identity and lifetime boundaries remain.

Run tests/NavigationValidationCheck.csproj and verify_inputs.py. Original static
FDE/bytes/control evidence remains in the exact reused frozen packages. Author
validation is pending independent root review. No original GS/Lua execution or
emulation, no production edit or Git write. Each stage remains below2MiB locally.
