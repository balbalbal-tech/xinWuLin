# Wanted scalar bridge verification

This suite exercises `WantedLuaVm` and `native/wanted_lua.c`, the new bounded
scalar ABI backed by official Lua 5.5.1. It does not execute the original GS
binary, its VM, or the suspended reconstruction branches. It has no third-party
test-package dependency.

## Managed ABI suite

From the repository root, with .NET 8 and the freshly built official native
library directory:

```sh
dotnet build tests/WantedLuaBridge/WantedLuaBridge.Tests.csproj -m:1
LD_LIBRARY_PATH=/absolute/path/to/native \
  dotnet tests/WantedLuaBridge/bin/Debug/net8.0/Jianxia2.BusinessScripts.Tests.dll \
  --report /absolute/path/to/results/managed-report.json
```

`AssemblyName` deliberately matches the production project's existing friend
assembly. The suite references and builds the production implementation rather
than copying its codec or wrapping a mock VM.

- Byte-exact nil, signed 64-bit integer, finite double (including negative zero),
  boolean, empty byte string, raw GBK bytes, embedded zero, and trailing nil
- Little-endian integer layout, zero/16/17 scalar counts, 4096/4097-byte strings,
  exact 32768-byte frames and one byte beyond the cap
- Every truncation of a mixed scalar frame, malformed tags, trailing data,
  non-finite numbers, invalid booleans, null values, and overflowing string lengths
- Actual native callback arguments and results, including 16 arguments plus
  16 results requiring native stack expansion
- Invalid managed replies, throwing host callbacks, and an exception whose
  `Message` getter itself throws, followed by successful reuse of the same VM
- Reentrant run/load and active disposal rejected inside callbacks; disposed
  object guards; callback lifetime under GC; concurrent calls serialized
- All 14 allowed entries and all 39 host API names, rejected aliases and embedded
  NULs, unavailable standard libraries, non-scalar arguments, and player tampering
- Text-only bytecode rejection, one-shot loading, source limit, run/load
  instruction exhaustion, memory exhaustion, and recovery after protected errors

The wrapper's error text for a cleared `PlayerIndex` comes from the unavailable
global guard; other changed values reach the context guard. Both must reject
before calling the host.

## Native sanitizer suite

```sh
python3 tests/WantedLuaBridge/run_native.py \
  --archive /absolute/path/to/lua-5.5.1.tar.gz \
  --output /absolute/path/to/fresh-results/native
```

The runner requires a fresh output extraction directory, verifies the archive's
SHA-256 against
`1c4b4068d67061f2a2231ad2b5422e77acea1487ea9890f6320af614f4373dce`,
and compiles the actual bridges plus freshly extracted Lua sources with
AddressSanitizer and UndefinedBehaviorSanitizer. No original GS code is linked.

Native callbacks inject malformed replies that the managed encoder would never
produce: absent/overlong frames, too many results, truncated payloads for every
tag, invalid tags/booleans, NaN/infinity, huge string lengths, trailing data, and
explicit callback errors. Each rejection is followed by a successful call.
Bit-exact scalar and exact-cap reply round trips repeat 1000 times each; another
250 VM lifetimes alternate valid calls and protected failures. Native run/load
reentry guards, sandbox restrictions, instruction budgets, and memory budgets
are checked in the same instrumented process.

The report records both production bridge hashes, the harness hash, the exact
compile command, counters, and exit status. stdout and stderr are separate files.
LeakSanitizer is disabled because container ptrace restrictions can prevent it
from running; the result makes no claim about leak detection. ASan/UBSan do run.

## Regression discovered

The first managed run demonstrated that an embedded NUL in
`WantedTargetMain\0Unauthorized` was truncated by UTF-8 marshalling, allowing the
whitelisted prefix to execute. The owning production change now rejects NUL
before crossing P/Invoke; this suite requires rejection without a host callback.
This is a managed input boundary fix; it does not require a native ABI change.

This suite verifies the scalar bridge and sandbox boundary. It does not establish
quest gameplay correctness, persistence, combat, client behavior, or native GS
equivalence. `native/wanted_lua_close` is called only by the owning managed
SafeHandle after its active-call guard, or by the C harness after a call returns;
arbitrary native callers and concurrent raw-handle ownership are outside that
contract.
