# Ordinary female entry and source story

The final candidate passes the ordinary female account→creator→selector→泉州
path, retaining the original UI, appearance10212, original four-part female model,
idle/run animations and NPC1442/24878 (`npc_10073`). Cosmetic choice does not grant
a sect, route, equipment, levels or GS Body. Existing male1011 creation remains.

Final checks on2026-10-07:

- Client build `client-build-review-r1.log`: zero warnings/errors
- Production pure client wire: female49, unchanged starter/city213,
  movement42 and combat-skill86 checks
- Actual Godot controller `controller-r1`:34 checks, including coherent opposite
  branch replies for both owned genders at weapons, yesou and inventory. Each
  negative envelope passes the strict standalone schema; the controller rejects
  it before retiring pending ownership or publishing state. Matching branches
  and common261–263 remain accepted. This test uses an explicit scripted peer,
  separately from the real host acceptance below
- Retained UI `ui-r5`:61 checks and3 inspected PNGs, covering repeated gender
  changes, exact model identity, original rotation, selected create arguments,
  in-flight disabling, Back, stale catalog, reset, saved selection and logout
- Real rendered production TCP `live-r3`:1891 checks,118 actual ground clicks,
  695 observed saved position updates,21 accepted source Story mutations and31
  individually inspected PNGs
- Real cold restart and normal relogin preserved female10212, level1,310EXP,
  200cash, ten completions261–263/265/267/268–272 and all four original reward
  instances. The original0/0/10015 bracer remains in equipment slot2; package,
  jade and20 medicine remain unused in the bag
- All8 directional keys were physically held without movement requests or
  changed position. Actual click navigation remains authoritative. Logout during
  a delayed world load retires the candidate and its ownership

Evidence is under `tests/FemaleClientWire/results/` from the candidate root.
`live-r3/runner-report.json` binds source and DLL hashes before/after the run,
records both distinct host PIDs and durable readback, and reports all processes
exited0. Temporary local credentials/save were removed by the runner.
`live-r3/reviewed-images.json` identifies all inspected engine PNGs.
The server's compatibility-r2 regression also proves that the default male
catalog retains the original three-field choice accepted by the byte-exact old
reader, while mixed catalogs carry the female six-field choice. See
`tests/FemaleCreationStory/compatibility-results-r2` for that separate evidence.
Pre-review UI61/live1897 reports, index and manifest remain under `ui-r4`,
`live-r2`, `final-source-index.json` and `final-manifest.json`; current revision
is indexed separately by `final-source-index-r2.json` and `final-manifest-r2.json`.

The original station manifest and all8 pinned station files are unchanged.
The new female model is admitted through a separate1995-byte manifest with
SHA256 `e7e7c0ad6bf6f1ea14da4082e03b2dbe17db1357ab229dbd9baf36ed2812bb0d`.
The generic loader verifies that exact manifest and permits only its one female
model. Preview/world code also proves the bytes used by the loaded instance.
See `client/FemaleSource/README.md` and `verify_and_rebuild.py` for original
source hashes and byte-identical conversion verification.

Earlier failed evidence is retained: UI r1 used the wrong synthetic pointer
coordinate for the original rotated right arrow; the probe now transforms its
local center. Visual review also corrected the retained gender atlas selection
states. Live r1 exposed an incorrect appended legacy manifest; the fixed-hash
female extension preserves the station contract, and the entire live route was
rerun successfully afterward.

This is a finite NEW host presentation/creation contract using source gameplay
data. It does not claim original Unity creation callback equivalence, source
birth defaults, original GS execution, package/jade/medicine use, Body, level-up,
273/274 or complete sect skills. Source item icon mappings remain unproved.
The male city-guard animation caveat from the accepted city slice remains.
