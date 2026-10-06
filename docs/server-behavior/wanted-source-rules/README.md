# Wanted-killer source catalog and reward rules

This stage supplies a source-locked wanted-killer population catalog and a pure
projection of the guarded death-reward suffix. These are reusable rules for the
next business integration. They do not enable formal monster combat, dispatch
deaths, award a player, create world entities, or replace the existing training.

The original source is `balbalbal-tech/gs` commit
`5988037fa7f800370581c30c23d3b12a37655a9c`. The thirteen originals in
`source-manifest.json` retain their exact byte identities. They are data for
inspection; this stage executes only the new managed parser and rule projection.

## Implemented behavior

- The catalog verifies its four source files before loading 36 template rows,
  329 positions and 44 map-trigger mappings. It preserves source ordering,
  physical row numbers, both coordinate pairs and the raw CreateNpc arguments.
  At task level 70 the templates are IDs 1036–1039; positions include all lower
  eligible levels. Explicit IDs are required for a resolved selection.
- The reward projection preserves the task1100/task1105 guard, experience
  `level*level*12`, source messages, timer removal, companion branch and spirit
  stone task-counter operation. It models pre/post-experience levels separately.
  The nested `random(1,100)<=100` makes the token alternative unreachable.
- The projection's supplied random draws describe only that suffix. They are
  eagerly evaluated in a side-effect-free reference calculation. A real host
  must invoke APIs and obtain later state/random draws at the original call
  sites, preserving successful earlier effects if a later call fails.

Detailed contracts are in
`server-business/Online/MonsterConfiguration/README.md` and
`server-business/Online/Rewards/SOURCE_BOUNDARIES.md`.

## Verification

From the repository root:

```sh
python3 docs/server-behavior/wanted-source-rules/verify_sources.py
dotnet build tests/WantedSourceRules/WantedSourceRules.Tests.csproj -m:1
dotnet tests/WantedSourceRules/bin/Debug/net8.0/WantedSourceRules.Tests.dll .
```

The standalone test project compiles the same production source files and the
same focused checks. It needs no original binary, native runtime, account,
credential, live server, or game save. The recorded run has 39 catalog assertions
and 559 reward-projection assertions. This is not an original-GS execution or a
full client/server acceptance test.

The tests cover source tampering, duplicates and malformed tables, immutable
catalog results, selection limits, exact coordinates, task mismatch, all 100
legal inner companion draws, stone chance/level boundaries, level 30→31 after
experience, missing task state, overflow and invalid random values.

## Integration gates

Effective monster HP/attack/defense, special states, attack admission and native
death attribution remain unproved. A template name cannot supply those values.
The catalog therefore rejects combat actor construction explicitly. Companion
creation, experience level-up and persistence also need real host implementations.

The original turn-in chain has ordered Money20000 and reputation10 calls followed
by a weighted item call. Its source can call SetTask with a nil task ID; native
outcomes and other item effects are not certified by this stage. This is retained
as a specific integration requirement, not silently mapped to success or rollback.
The separate `TURN_IN_PREFIX_CONTRACT.md` records the inspected call path.

No default client entry, UI assets, authentication behavior, station feature,
existing save schema, or training protocol is changed by this stage. The original
GS has not been executed; the two previously suspended analysis branches are
outside this work.
