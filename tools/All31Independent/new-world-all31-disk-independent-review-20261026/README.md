# Independent all31 real-disk narrow review

Five independently written scenarios, 30 assertions PASS. Actual production store on actual local filesystem, not a fake journal. No listener, engine, native geometry, full 920 task chain, 31-map travel or crash-process claim in this packet.

Tests clean Genesis, byte-identical preexisting content-addressed payload reuse, corrupted same-hash-name orphan rejection without world/map publication after reopen, changed entry pose rejection, changed connection generation rejection. Reopen must reject reused connection generation; preparing a valid new generation entry alone must not publish state. Genesis and reopen produce zero XP.

The previously reported production orphan bypass was reproduced and fixed by the author. This independent packet verifies the final fix, not the old production version. Geometry adapter is deliberately permissive and no attack is tested.

An initial fixture incorrectly set RuntimeMapId=1 rather than source map runtime 1000001; valid cases correctly rejected. Saved fixture-wrong-runtime-map.json is a fixture failure, not a production defect. Corrected final results.json is authoritative. First CLI also used a relative registry path which the loader correctly rejected; subsequent run uses absolute path.

Run using cumulative-compile-20261025/env.sh, build tests/Tests.csproj with the existing aggregate NuGet.Config and shared build lock; execute Tests.dll policy-json absolute-registry-json fresh-output-directory. Source pins record the exact reviewed candidate. Production files were not edited.
