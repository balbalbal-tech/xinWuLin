# NPC read timeout notice: CPU regression

NEW feedback distinguishes an unanswered initial menu read, a page read pending with an accepted menu, and expiry of an idle accepted menu. It captures pending/menu state before the unchanged Expire clears them. The strict greater-than30s deadline, Close, permissions, sequence, tokens and protocol are unchanged. This does not claim original-game wording equivalence.

Actual CPU result:18 CHECK/PASS18. Count includes2 selector-only checks and1 count check, not18 distinct gameplay scenes. Real State/clock covers exact30000ms versus30001ms; accepted menu cases load the fixed catalog, create its actual source page, serialize/deserialize using the real contract JSON options, then call actual State.Accept and Read. Controlled position/token/roster are not server authentication. No Main, network or Store was executed.

## Portable recipe (prepared, not executed)
From repository root with .NET8 and restored Shared dependencies:

```
dotnet run --project tests/NpcReadTimeoutNotice/NpcReadTimeoutNotice.csproj -- /absolute/path/to/config/new-configured-world/npc-readonly-source.v1.json.gz
```

The catalog is not copied into this package. Use the exact SHA in catalog-source.json; a recovered archive entry is documented. Tests compile source snapshots; compare source-contract.json to the production State/helper before running. The project uses normal MSBuild rather than the historical direct-csc invocation, so a new build must record its own identity; no historical MVID reuse.

Historical direct compilation emitted1 CS2023 warning because /noconfig was inside its response file and ignored. Original compile.log is unchanged. Read-only inspection found no csc.rsp beside the compiler, at the dotnet root, or in the fresh working directory; the protected tool inventory contained none. Exact4 PDB documents/embedded bytes and used AssemblyRefs matched. This is file-inventory/artifact evidence, not an OS file-open trace or proof of unused compiler options. Future direct-csc recipes should put /noconfig on the command line; the accepted run was not rebuilt to hide the warning.

## Integration gate
Full Client integration: actual offline restore/build and independent raw verification passed. This build had0warnings/errors; the earlier standalone CLI still has1CS2023 warning.1865 inputs,1532 Client source documents plus2480 generated documents, all4 project PE/PDB closures and388 actual script registrations were checked. Main._Process and both helper methods have concrete PDB source bindings; six existing Stop methods remain verified. Main/helper are not ScriptPath entrypoints. Actual Csc task-reported arguments and copied analyzerconfig bytes are checked, not claimed captured OS temporary response-file contents. Main wiring was compiled, not run in the UI. See evidence/fullclient.json and projected build logs. No catalog mutation, account flow, 1267 bridge activation or gameplay reward changes.

## Portal 历史切片兼容

PortalCancelChecks 的历史 validate.py 锁定整个 Main 的 SHA 与字符偏移。本次 NPC 调用点替换使该默认验证对新 Main 的整文件身份检查预期失败；这不是 Portal 业务回归。历史 validator、SOURCE-BINDINGS、实际日志均不改写。两个真实切片（TickPortalTravel 与取消分支 body）及 Escape 条件逐字不变，两个切片偏移均增加 51 个字符，详见 portal-current-slices.json。

在包含本次修改和已发布 PortalCancelChecks 的仓库根运行：
```sh
python3 -B tests/NpcReadTimeoutNotice/validate_portal_compatibility.py
```
此检查严格绑定本次 Main、历史 bindings/fixture，并比较精确切片与 Escape 条件；未来 Main 再变化时须重新审查，不能忽略身份失败。本包 evidence/portal-current-slices-result.json 是对本次发布字节与历史 Portal 快照实际执行的只读 Python 结果。它不等于重跑 6 CPU 检查，也不证明 Main、键盘或 ACK 的运行行为。若需要原历史整链校验，应对历史基线 checkout 使用原 validator。
