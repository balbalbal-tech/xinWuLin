# Actual execution evidence

Workspace: /workspace/scratch/82170c2f696a/player-lifetime-candidate.
SDK: /tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet.
Executed commands: `python3 negative.py && bash run.sh` from this candidate (the scripts themselves select the exact working directory). Scripts record complete build flags, projects, configs and DLL run commands. No external packages or original GS executable are used.

Final source restored after both mutations: Debug PASS 38; Release PASS 38. Both builds zero warnings/errors. The actual pre-run DLL hashes are logs/dll-Debug.sha256 and logs/dll-Release.sha256. BUILD_INPUTS.json pins every source/project/config input in the isolated dependency tree; dependencies are copied unmodified, not added to the overlay. Source copies match overlay files byte-for-byte.

Negative controls modify only the new composition, not original recovered modules: change strict frame `>` into `>=`, and change link exactly `-1` into all negative. Each fails the expected behavioral assertion (exit134); logs/negatives.json records modified source hashes and expected messages. The scripts restore source in finally. Final two-config tests run after restoration.

Initial build preparation missed two linked Compile source inputs (CacheReset and Slot7RelationCaller); this was a local dependency-copy issue, corrected without changing those modules. No initial compile failure is claimed as a behavioral red test. Source prefix name was corrected before final validation to 4dc257, before index load, rather than the later call4dc274.

build-server shutdown completed after the final runs. This package proves only the isolated typed NEW lifecycle and explicitly bounded gates with fixture-provided opaque segment behavior. It does not prove real Host qualification, all slot getters, HP output, source callbacks or production use.

All 28 existing dependency files were independently compared with GitHub fixed ref 6f61c43b1740207e63e00a19f938916abeff7d65: the remote whole-file blob SHA equals the locally computed Git blob hash for each (FIXED_MAIN_DEPENDENCIES.json). No dependency differed. PDB_CLOSURE.json verifies 26 final DLL/PDB pairs through PE CodeView identity and embedded SHA256 checksum, with all 97 unique retained document checksums matching source bytes, including generated SDK files. The pre-run test DLL hashes also match these final assemblies. audit_pdb.py preserves the exact read-only closure inspection; this is not an additional build or original-GS run.
