# Dead-owner monster-respawn compound regression

This isolated Store/Core regression has 26 checks. It uses a controlled monotonic clock and permissive test geometry. It is not TCP, native navigation, an original client scene, or recovered original gameplay behavior.

From the repository root, build `tests/OrdinaryDeadOwnerRespawnSmoke/OrdinaryDeadOwnerRespawnSmoke.csproj` with .NET 8. Run the resulting DLL with two absolute arguments: repository root (containing `config/new-configured-world`) and a nonexistent isolated aggregate directory. Example PowerShell:

```powershell
dotnet build .\tests\OrdinaryDeadOwnerRespawnSmoke\OrdinaryDeadOwnerRespawnSmoke.csproj
$root = (Get-Location).Path
$fresh = Join-Path $env:TEMP ("jx2-dead-respawn-" + [guid]::NewGuid())
dotnet .\tests\OrdinaryDeadOwnerRespawnSmoke\bin\Debug\net8.0\OrdinaryDeadOwnerRespawnSmoke.dll $root $fresh
```

The test checks a killed monster at its moved pose, player death, no premature respawn at 29,999 ms, respawn at 30,000 ms while the player stays dead, unchanged player life/world/kill credit, stale generation and stale alive rejection without writes, cold reopen, required dead entry before explicit revive, valid new-generation attack and another cold reopen. Existing production ownership and lifecycle guards are unchanged.

The optional `RepositoryRoot` MSBuild property supports isolated source verification; default is the repository root two levels above this test. Arguments must be absolute. Do not point the fresh-directory argument at an existing save. No old-save migration is performed.
