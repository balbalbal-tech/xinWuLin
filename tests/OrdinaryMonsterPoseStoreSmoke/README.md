# Ordinary schema11 pose/core/store smoke

Developer-only test; normal gameplay still uses `server.bat` / `client.bat`.

```sh
dotnet run --project tests/OrdinaryMonsterPoseStoreSmoke/OrdinaryMonsterPoseStoreSmoke.csproj -c Release -- <absolute-repository-root> <new-empty-private-output-directory>
```

The fixture loads the exact source registry and quest policy under `config/new-configured-world`, uses the actual Store/Core/dependency projects, writes fresh disposable characters, and intentionally tests publication faults and adversarial rehashed copies. Never point the output directory at a real player save. No old-save migration or imported player fixture exists.

On success the output includes named PASS lines and `result.json`. Geometry here is an explicit deterministic test double: this test does not establish native navigation, TCP/Host or client animation acceptance. Production must supply both attack geometry and the independent ordinary-step geometry interface.

See `server-business/All31ManualLevelAggregate/store/ORDINARY-POSE-SCHEMA11.md` for the NEW temporary rules, scope, storage design and reconnect/reset semantics.
