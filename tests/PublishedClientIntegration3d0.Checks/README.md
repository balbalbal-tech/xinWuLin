# Published Client integration: fixed 3d0

This package verifies **saved acceptance records**, not a runnable build recipe.

The observed compile used clean published commit
3d0b64e70b408e7a9dcf52c47544ed9ee8a8e3b9,
tree d1d6864c36193ffb68ae9f37e86f71f3c33aff9a.
There was no additional production candidate. The known subset has 1844 files:
1538 Client/component C# sources, 302 Shared sources and four project files.
The Client compile adds one pinned wrapper source and 167 references. Published
Capacity, SkillSync, Map and Journal Reset changes were compiled together, not
separate compile results relabeled as integration.

## Observed result

- One csc stage: exit 0, 38.679 seconds; whole runner duration 39.184 seconds.
- 12 existing CS9258 informational diagnostics, zero warnings/errors.
- 2480 generated files; eight prepared generator directories, seven nonempty
  roles and an empty ScriptRegistrar directory.
- Byte-only PE/PDB inspection accepted all 4019 embedded documents and 20
  selected method bodies across 18 method names. Both BuildWindow and
  BuildDetail overloads were checked.
- Eleven actual generated dispatch fragments and two ScriptPath fragments are
  included. ObserveCombatTestItems(CombatTestState) and
  HandleIndependentSkillPacket(Packet) have raw method bindings, not invented
  Godot Variant bridges.
- The output DLL was not loaded or executed.

Three reused library compiles succeeded in an earlier four-stage run. That
run's final Client stage OOMed; its overall status remains FAILED.

## Verify these records

From any working directory, invoke this script by its actual path:

    python3 -B tests/PublishedClientIntegration3d0.Checks/verify_saved.py --selftest

The reader uses files beside itself, not live production-source hashes. It
checks saved-record relationships and 15 negative mutations. It does not run
a compiler, load DLLs, re-read original PE/PDB, fetch dependencies, decode
assets or repeat UI behavior tests.

PUBLIC-FILES.json binds local package files. evidence/originals.json records
byte counts and SHA256 of complete preserved original evidence, including the
2508-file actual freeze. Public JSON files are selected-field projections.
Compiler stdout retains every diagnostic, replacing only the private source
root with @SOURCE@. Stderr is the byte-identical empty original. Fragment byte
offsets refer to original generated files whose full hashes are recorded.

## Reproduction limits

SDK, PE/PDB, all 1844 input files and all 2480 generated files are deliberately
not included. The command is an identity-bearing token projection, **not an
executable reproduction recipe**. This package alone cannot independently
rebuild Client or repeat the raw PE/PDB inspection.

This is known-Client API compilation plus disk metadata, not whole-repository
or complete-resource validation, loaded-memory identity, IL semantic proof,
native rendering/focus, Prefab/GetImage, Main, Host, network, authentication or
Store execution. No CI-green claim. The fixed label remains 3d0; subsequent
test-only commits do not turn it into another observed build.
