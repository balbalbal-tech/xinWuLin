# Actual execution and source closure

Workspace: /workspace/scratch/82170c2f696a/player-callback-binding-candidate.
SDK: /tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet (8.0.425).
Exact command sequence: `python3 negative.py && bash run.sh`, then `python3 audit_pdb.py`, from the candidate root. Scripts retain environment, offline config, full build flags and actual DLL run paths. Isolated source/obj/bin; no shared candidate or old published package was changed.

Final Debug PASS38 and Release PASS38, both zero warnings/errors. Pre-run DLL hashes in logs/dll-Debug.sha256 and logs/dll-Release.sha256 match the final executed test assemblies. Three compiled mutations each failed with exit134 and the expected named behavioral error. Source restored in finally, then final green two-config builds/runs. build-server shutdown succeeded.

BUILD_INPUTS.json pins all13 source/project/offline-config files. Eight existing dependency files match locally computed Git blob identities against fixed official main260ac26e1c9de649b2320e49d664c5902c2663c8 (FIXED_MAIN_DEPENDENCIES.json), including the published callback32 and lifetime28 production dependencies. None is included as a changed overlay file.

PDB_CLOSURE.json verifies all12 final DLL/PDB pairs through PE CodeView identity and embedded PDB SHA256, and all42 unique recorded document checksums against retained source, including SDK-generated files. The pre-run test DLL identity is checked independently in the closure script. This is retained compile-document closure, not an independent compiler reproduction or source-GS execution.

Fixture memory and pool outputs are strict explicitly supplied test state. Integrated tests run unchanged callback wrappers and IntrusiveLists on the new stable mapping, and unchanged PlayerLifetime with unavailable prefix provider. They do not run original GS, a database consumer, Host, rendered client or a live Player tick.
