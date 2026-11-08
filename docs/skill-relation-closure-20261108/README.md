# Declared skill resource relation closure

New standalone read-only CLI for choosing the resources required before recovering a skill. No production source, original scripts, actor state, caches or frozen candidates are changed or executed. This is not the previous NPC slot width/level audit.

The authenticated raw catalog columns FollowingSkillID, NextSkillID, SubSkill1ID and SubSkill2ID define **declared** forward edges. FormerSkillID is excluded unless `--include-former` is explicitly requested: a prerequisite is not a child execution. MissleID is deliberately not treated as a skill ID. No Lua-created or effective-level edges are inferred. Cycles are witnesses, not bugs or predictions of an infinite runtime loop.

For each requested root the tool returns present resource rows, source line numbers, shortest declaration paths, missing destinations, uninterpreted cells and DFS cycle witnesses. Strict ASCII positive int32 parsing is diagnostic, not native atoi. Blank and literal zero are empty. Duplicate IDs/columns are rejected. Missing roots remain missing. Iterative traversal terminates for cyclic and deep graphs without recursive stack overflow.

## Results

Nine synthetic tests pass (cycle, self-loop, diamond, missing target/root, prerequisite opt-in, unknown cells, duplicates, empty cells and 1,599-node chain). Independent fixed-point reachability agrees for **5,790** cases: all 2,895 catalog roots in both modes.

Strict positive declared IDs in four NPC source slots yield **496 distinct roots**, of which **92** have additional forward resource dependencies. `corpus.json` includes their exact paths and source rows. This inventory does not select skills, narrow native integers, validate levels or establish runtime reachability. Missing root IDs are retained rather than repaired. `result.json` illustrates standalone roots701/1366 and the larger skill32/1920 chains, each containing20 present resources.

The useful next step for a selected monster skill is to inspect its reported dependency rows and their scripts before extending execution. An empty graph does not mean a skill is implemented or has no dynamic dependencies. Existing freezes still apply to any later integration.

## Reproduce from repository root

```sh
python3 -m unittest discover -s tools/skill-relation-closure -v
python3 tools/skill-relation-closure/verify_corpus.py
python3 tools/skill-relation-closure/audit.py config/skill-configuration/all-source-skills.v1.json.gz --root 701 --root 1366 --root 32 --root 1920
```

Only Python standard library is required. Evidence pins the compressed catalog and NPC input SHA256. No Host/Client build or gameplay validation was attempted; this tool is not hooked into gameplay. All additions are under new tools/skill-relation-closure and docs/skill-relation-closure-20261108 paths.
