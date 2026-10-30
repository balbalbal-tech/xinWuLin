# Ordinary Player Life Store smoke

Developer-only persistence test; not a new game launcher or runtime switch. Normal gameplay remains `server.bat` / `client.bat`.

From repository root, build/run this project with two arguments: absolute repository root, and a **new empty private output directory**. The test creates fresh schema-11 characters, intentionally faulty publication generations, and explicitly named adversarial copies. Do not point it at a player save.

```text
dotnet run --project tests/OrdinaryPlayerLifeStoreSmoke/OrdinaryPlayerLifeStoreSmoke.csproj -c Release -- <absolute-repository-root> <new-private-output-directory>
```

Expected: the 50 ordered `PASS` lines in `ordered-checks.json`, then `ORDINARY_LIFE_CHECKS=50`. This test uses actual Store APIs, the repository source registry and source level table. Its controlled geometry is not native navigation. No Host, sockets, client engine, original GS executable, or production damage RPC is involved.

The schema11 version supplies the now-required expected pose revision in its stale-alive attack case. All original life/death/revive/recovery assertions remain. The historical schema10 report at `docs/qa/ORDINARY_PLAYER_LIFE_STORE_20261029.md` is not evidence for this version; run this repository-relative project against the current sources.
