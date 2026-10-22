# Actual Program and Godot entry verification

Linux, .NET 8, official Godot 4.6.3 Mono, existing native Lua library, complete client resources, and already built production outputs are required. This script builds only the independent observer, not production. It runs headless, not GUI mouse interaction or an exported executable.

First finish the RootCurrent A run using the cross test instructions. Its stopped, freshly registered/created world is the only valid fixture input. No old-save migration is used. Keep its credentials and admission private. The runner clones the save directory and changes only admission.SaveDirectory, not allowed accounts, roles, source sets or limits.

Set FINAL_SOURCE_ROOT, DOTNET, GODOT, MAPS, NATIVE_LUA_DIR, and ENTRY_WORK (a fresh absolute path outside the checkout). Optional NUGET_PACKAGES should contain the official Godot.NET.Sdk dependency or normal NuGet restore must be available. Then run:

```sh
python3 tests/Configuration262/NormalEntry/verify_entry.py \
  --host-sha "$HOST_SHA256" --client-sha "$CLIENT_SHA256" --shared-sha "$SHARED_SHA256" \
  --fixture-deployment "$CROSS_WORK/equipment262-deployment-root-a" \
  --fixture-run "$CROSS_WORK/runs/root-a"
```

Supply SHA256 values computed from the already built production files. The recorded acceptance run used the hashes in docs/releases/262/evidence/production-build.json. For a different build, retain its own identity and results rather than reusing the recorded results. Evidence is written to ENTRY_WORK/evidence; the script checks seven early server refusals, the actual Business scene, fourteen Godot configuration boundaries and four real Program-to-Godot authentication sessions. Failure must stop the run, not relax a production guard. The default remains off; client opt-in cannot replace server admission.

Do not publish ENTRY_WORK, CROSS_WORK, credentials, tokens, admission files, source fixtures, real runtime saves, DLL/PDB files or build caches. The committed results retain only allowlisted capability fields and source/binary identity hashes. The portable runner was syntax checked and the unchanged observer project compiled with 0 warnings / 0 errors. This was not a new execution of the historical acceptance run.
