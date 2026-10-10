# World contract acceptance, 2026-10-10

Fresh .NET build: **0 warnings, 0 errors**. Console execution: **91 assertions passed** (58 helper checks and 33 synthetic wire checks through the complete actual production decoder).

Both resulting assemblies were checked against their portable PDBs, including PE CodeView and deterministic PDB checksum linkage. All 51 handwritten source documents matched compiler-embedded checksums; six generated build documents also matched.

The ordinary legacy World/original 野叟 NPC positive case passes. A test NPC without the same World's exact combat-test policy is rejected. Malformed policy, identity, null shapes, internal owner/generation mismatch, movement shape, revisions, sequence, HP and map bindings are covered. These are unit fixtures, not recorded live server Worlds. Asset I/O methods compile but are not executed.

This release contains only the pure contract, World decoder and NPC validator plus its portable console test. Existing NPC-validator callers remain source-compatible through the optional third argument, which defaults to false. AdventureView, Godot/native readiness, live NPC actions, travel and name pixels remain outside this result. No old test result was inherited after reconstruction.

See [test instructions](../../tests/CombatTestWorldContract/README.md) and [machine-readable result](WORLD_CONTRACT_ACCEPTANCE_20261010.json).
