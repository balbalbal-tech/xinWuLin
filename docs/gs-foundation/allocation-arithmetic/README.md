# Complete source buffer-element count helper

This independent module implements the entire 41-byte function at `0x591bf9`. There is no exact original function name at that address, so the API uses an address-qualified recovered name.

`Jianxia2.Server.GS.Actors.Recovered_BufferElementCount.Recovered_ComputeAt591bf9(ulong elementWidth)` returns:

- `1` when the unsigned 64-bit input is greater than `0x1ff` (511)
- Otherwise the unsigned integer quotient `0x200 / elementWidth`

The original instruction is `JA`, not a signed comparison. The argument is saved and divided at QWORD width. `EAX=512` zero-extends the numerator and `EDX=0` clears the high half before unsigned `DIV`.

## Zero is a source fault, not a valid size

Input zero follows the original small-input branch and executes division by zero, reaching x86 `#DE`. The original function has no zero guard or fallback result.

The managed implementation explicitly throws `DivideByZeroException`. This is a NEW managed representation of the invalid arithmetic input; it does not reproduce a native signal, process termination, exception-unwind ABI or caller recovery behavior. It never converts zero into a fabricated element count.

For the currently audited NPC child variants, width 12 produces 42 and width 20 produces 25. This function only computes a count. It does not allocate a node, initialize a map, run a hook, complete a temporary/copy/destructor, or grant NPC/pool readiness.

## Scope and validation

The complete body has no object writes, global access or native calls. The verifier pins the approved ELF SHA256, checks every byte in both branches, independently re-decodes all instructions with GNU objdump and verifies the unsigned comparison/division operands. No original executable or native allocator is run.

Debug and Release each pass **7/7 scenarios and 166,266 assertions**. Coverage includes zero, every small-branch divisor, the 511/512 edge, width-12/20 fixtures, every 64-bit power-of-two boundary, dense larger inputs and 100,000 deterministic random unsigned inputs. Static tests pass **6/6**, including wrong-ELF, byte and operand-evidence mutation rejection.

From the integrated repository root:

```sh
export GS_ELF=/path/to/approved/SO2GameSvrD.decoder-verified.elf
export DOTNET_GCHeapHardLimit=0x20000000
export DOTNET_PROCESSOR_COUNT=2
python3 tools/gs_allocation_arithmetic/verify_elf.py --elf "$GS_ELF"
python3 tests/GsFoundation.AllocationArithmetic/test_elf_verifier.py
dotnet build tests/GsFoundation.AllocationArithmetic/GsFoundation.AllocationArithmetic.Tests.csproj -c Release -p:UseSharedCompilation=false -m:1 --verbosity quiet
dotnet runtime/gs-foundation/allocation-arithmetic/bin/tests/Release/net8.0/GsFoundation.AllocationArithmetic.Tests.dll
```

Isolated staging can point `GS_NETWORK_VERIFIER` at the published read-only ELF reader. Build/test outputs stay under `runtime`; the standalone library contains no top-level Main or dependency on existing game runtime state. Exact files and hashes are recorded in the source manifest and external frozen whitelist.
