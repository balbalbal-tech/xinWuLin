# Escape request → existing producer / validation / queue, one backing

Actual recovery-environment run: **14 scenarios / 78 checks PASS**, build
**0 warnings / 0 errors**, exit `0`. This is new managed controlled-test evidence,
not a fresh original-executable verification.

This increment adds a **test-only image/identity adapter**, not a new Escape
algorithm or production AI. `EscapeDisengageControl`, `PositionCore`,
`CommandProducerCore`, `ValidationCore`, and `CommandQueueCore` are linked from
published packages without changing their bytes. The actual actor's canonical
identity and byte store are shared by Position, validation actor views, the
related-object pool, queue slots, and frame stamps. Address views do not snapshot
or repair missing storage. Existing registry / constructor domains are unchanged.

## Narrow result and important limits

- Escape's `return 1` reports that its request call returned. It is **not proof of
  enqueue, movement, navigation, home arrival, healing, or a completed AI tick**.
- Producer flag `0x100000` and validation actions `5` / `6` reject the request
  without queue or timestamp writes while Escape still returns `1`.
- Ordinary command `2` reaches its actual signed skill ID and skill-manager root,
  then **requires `Query5D7250`**. There is no fabricated skill result.
- Stable action `23` still requires `Action23Effect5BB940`; it is not replaced
  with a no-op. An explicitly scripted, mutable-backing test observes action `23`
  at validation's fresh read and changes it to `0` before the producer's fresh
  observations. That **controlled boundary witness**, not a claim of ordinary
  reachable native runtime state, can exercise existing queue append and two
  separately observed frame stamps without inventing either unknown callee.
- The same witness checks full-queue non-append and preserves append side effects
  when a later required frame read fails. No rollback or clamping is added.
- Original GS execution, new original-ELF verification, full Escape-current tick,
  unknown skills, FP/navigation, allocator/initialization/lifetime, and command
  consumption remain outside this increment. No Host, client, APK, Lua, or live
  gameplay rule is changed.

## Evidence provenance

All reused sources and historical evidence were restored using the GitHub
connector from `balbalbal-tech/xinWuLin` at
`ff8e5df0cc2e0532917d6a4703a1d9063bb6ff54`; exact Git blob SHA hashes were checked.
The original GS binary is absent in the restored environment. Published assembly
and original-byte receipts are **restored historical evidence**, not a fresh
comparison against the original executable.

Separate recovery reruns of the unchanged Position→Switch package passed
**15 scenarios / 63 checks** and Ownership/Registry package passed **23 / 68**.
Those receipts are separate from this new adapter's verification.

## Reproduce

Use an isolated copy with existing relative package layout, .NET 8, and empty
NuGet sources. The project disables inherited Directory.Build/Packages imports.

```sh
dotnet build docs/reverse/gs-ai/escape-request-queue-same-backing-20261029/tests/EscapeRequestQueueCheck.csproj -c Release --configfile docs/reverse/gs-ai/scheduler-retention-ownership-20261029/NuGet.Config -p:UseSharedCompilation=false -nodeReuse:false
dotnet docs/reverse/gs-ai/escape-request-queue-same-backing-20261029/tests/bin/Release/net8.0/EscapeRequestQueueCheck.dll
```

`evidence/verification.json` records the actual new-test outcome and source input
hashes; `evidence/result.json` contains controlled operation traces. Neither
historical test counts nor a copied verification receipt substitute for a run.
