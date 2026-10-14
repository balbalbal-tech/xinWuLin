# Actual execution and source closure

Workspace: /workspace/scratch/82170c2f696a/player-callbacks-candidate.
SDK: /tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet (8.0.425).
Exact command sequence: `python3 negative.py && bash run.sh`, then `python3 audit_pdb.py`, from the candidate root. Complete scripts retain working directory, environment, offline config, build flags and exact executable paths. Fresh isolated source/obj/bin; no shared build output was mutated.

Final actual Debug PASS40, Release PASS40. Both builds zero warnings/errors. Pre-run test DLL SHA256 values in logs/dll-Debug.sha256 and logs/dll-Release.sha256 match the final executed assemblies. Three intentionally compiled source mutations each exit134 with the expected behavioral error; logs/negatives.json records mutated hashes. The negative script restores original source in finally, and final green builds/runs execute after restoration. SDK build-server shutdown succeeded.

BUILD_INPUTS.json pins all seven source/project/offline-config inputs. Existing IntrusiveLists source and project are byte-identical by locally computed Git blob identity versus GitHub fixed-main6f61c43b whole-file blob SHA (FIXED_MAIN_DEPENDENCIES.json). They are reused without edits and absent from the overlay.

PDB_CLOSURE.json verifies all six Debug/Release output DLL/PDB pairs, including actual dependencies, through PE CodeView identity and embedded PDB SHA256 checksum. All21 unique recorded source documents match retained bytes, including generated SDK files. This establishes retained compile-document identity; it is not a separate compiler reproduction, original-GS execution or proof of live host binding.

The strict fixture owns all memory values and actual recovered list objects; callbacks are synchronous explicit test providers, not production defaults. Source excerpts and source-report hashes are retained. No original binary, graphics client, database consumer or remote service ran. No Host or HP85 support is claimed.
