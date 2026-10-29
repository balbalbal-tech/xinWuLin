# Ordinary Player Life Store smoke

Developer-only persistence test; not a new game launcher or runtime switch. Normal gameplay remains `server.bat` / `client.bat`.

From repository root, build/run this project with two arguments: absolute repository root, and a **new empty private output directory**. The test creates fresh schema-10 characters, intentionally faulty publication generations, and explicitly named adversarial copies. Do not point it at a player save.

```text
dotnet run --project tests/OrdinaryPlayerLifeStoreSmoke/OrdinaryPlayerLifeStoreSmoke.csproj -c Release -- <absolute-repository-root> <new-private-output-directory>
```

Expected: the 50 ordered `PASS` lines in `ordered-checks.json`, then `ORDINARY_LIFE_CHECKS=50`. This test uses actual Store APIs, the repository source registry and source level table. Its controlled geometry is not native navigation. No Host, sockets, client engine, original GS executable, or production damage RPC is involved.

The two C# files are byte-identical to the executed 50-check fixture. This repo-relative ProjectReference wrapper has not separately been built; the executed fixture used the same product source and eight actual dependency DLLs. See `docs/qa/ORDINARY_PLAYER_LIFE_STORE_20261029.md` for exact scope and the preserved initial fixture failure.
