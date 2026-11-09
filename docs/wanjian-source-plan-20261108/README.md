# Isolated 695 source-plan component

`components/wanjian-source-plan/source_plan.py` binds the exact retained skill and missile table bytes into immutable typed stage/missile objects. It is an offline Python resource component, **not a C# runtime integration, original coordinate resolver or missile lifecycle executor**. Its public `bind` rejects any change to either pinned source input; helper parsing rejects missing/duplicate rows, duplicate requested headers and noncanonical/out-of-int32 numeric fields. Blanks remain `None`, not assumed native defaults.

This slice makes the resource boundary executable and testable without editing the frozen native selection, chase, 701 cache or NPC construction paths. No old denied operation or candidate is replayed. Both original source files remain unchanged.

## Concrete lifecycle constraints

Original skill rows657–660 bind695→696→697→698 to missile rows206–209, IDs241–244. All four TargetType declarations are1. That enum value alone does not recover coordinate conversion, targeting validity or command encoding.

- Root241: LifeTime60, Speed0, Height180, MoveKind0; ZSpeed blank.
- Children242/243/244: LifeTime3/5/10, Speed100, Height180, ZSpeed−60/−36/−18, MoveKind1.
- Declared stage counts1/30/30/20, forms1/2/2/2, generation orders2/3/3/3. These are **not** proof81 objects spawn or81 impacts occur.
- NextSkillWaitTime is1 on the first three rows and blank on the last. MissleWaitTime is1 on all four. No absolute schedule is constructed: source callback order, clock units, script overrides and interruption semantics remain unproven.
- ZAcceleration and DamageNumLimit remain blank, not zero, unlimited, or inherited values.

The existing NEW StationaryMissileLifecycle only decides activation/probe/retirement on its accepted-Core clock. It cannot be reused as the native moving child lifecycle merely because a table lifetime is known. In particular, the three children have nonzero speed and vertical speed; trajectories, coordinate distribution, collision ownership and teardown must be recovered separately.

## Verification and use

```sh
python3 -m unittest discover -s tests/wanjian-source-plan -v
```

Seven tests pass using the actual retained tables, including identity rejection, immutable nested objects, exact source lines/chain/counts/lifetime/movement, malformed rows/cells and blank preservation. `plan.json` is the serialization of the actual bound component, with both input hashes. No Host/Client build, original binary, Lua, actor mutation, missile allocation or gameplay test ran.

Next safe recovery work: establish original coordinate argument interpretation and the moving-missile update/collision call order from executable evidence, then write a separately validated execution component. Do not replace blank native defaults with guesses or promote this resource plan into a casting capability. Runtime admission remains false.
