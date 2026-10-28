# 5AF3CC command consumer — bounded control, not a skill executor

Standalone .NET 8 recovery of the complete original `5AF3CC..5AFB19` consumer
control flow, plus Peek/Pop/Advance queue wrappers. The producer is separately
frozen. These packages do **not** make the production AI original, bind GS to
Unity, run an original program, prove a cast/damage, or implement network delivery.

The consumer's gate, dispatch, native skill/virtual operations and sender remain
**mandatory injected boundaries**, not `true`, success or empty defaults. Managed
`ConsumeOne5AF3CC` is a void observation/side-effect projection: the original C++
return signature is unknown. It is not a boolean acceptance API.

## Original source

`balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`, original
`SO2GameSvrD` blob `dc8bf07d56e203fba4999f2c08d2f87ad8c903cc`.
Derived ELF SHA256:
`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.
ELF64 little-endian x86-64; no DWARF type/layout recovery. ELF not distributed.

| Exact native span | Bytes | Projection |
|---|---:|---|
| `5AF3CC..5AFB19` | 1,869 | Consume one candidate record |
| `5DAA8E..5DAACC` | 62 | Peek with signed count/head |
| `5DAACC..5DAB2A` | 94 | Clear command DWORD, advance, decrement |
| `5DAB44..5DAB92` | 78 | Byte increment/write, reread, signed remainder/write |
| `4B9EEE..4B9F07` | 25 | Exact reused flags+138 mask200 |
| `4B9ECA..4B9EDB` | 17 | Exact reused DWORD+8 getter |
| `4D483A..4D4854` | 26 | Exact reused indexed attribute read |

Four newly compiled wrappers cover 2,103 source bytes. Including three reused
leaves: **7 FDEs / 2,171 bytes, 28 conditional jumps, 25 calls, 146 critical
instructions**. Eight still-unexpanded direct callees are hash-pinned only,
7,823 bytes total; virtual targets are not bound. The 17-byte caller slice at
`5AAA5E..5AAA6F` proves one conditional native path calls AI holder `58B392`
then this consumer, not that every actor always does so.

`source-map.json` contains byte hashes, FDE bounds, instruction/call/branch lists,
read/write anchors, two global-root relocations and the four-byte constant pin.
Bounded asm removes misleading nearest-symbol labels. `reused-sources.json`
records eight exact frozen library-source copies; the manifest also identifies
unchanged test/config sources. Copied source files include unused prior methods;
this package's coverage is only the spans above, not every method in those files.

## Order and negative paths

1. Read queue address actor+144C and peek. Null stops before gate. Required
   `5AE9EE(actor, capturedSlot)` returning zero stops before copies/pop.
2. Interleave **three QWORD slot reads and actor stores** into +12F0/+12F8/+1300.
   This is not a preloaded or atomic 24-byte snapshot.
3. Read the queue address again and pop. Only then interleave three fresh actor
   reads/stores into the raw snapshot +1308/+1310/+1318.
4. Call required `5AE43E(actor)`. Zero stops **after pop**, with no rollback.
   Nonzero proceeds to three fresh actor copies into +1320/+1328/+1330.
5. Fresh command==3, or a second command read==25, enters normalization below.
6. Fresh flags+138 mask200==0 and fresh short-circuit command reads matching
   2,18,24 rewrite +12FC from attribute99 shifted left16 with int32 wrap.
7. Read flags again. If mask200, call required `5FFB94`; null stops. Otherwise
   read related+5B20 **before** actor+8; equality stops before packet boundary.
8. Read p5,p4,p3,p2,p1,command in that reverse order; truncate command to byte;
   **then** read packet-sender root GOT1E8C9E8/+2950 and call required64935A.
   Both native send arms have this same observation order and are folded only
   on that basis. Calling the boundary is not evidence of delivery.

Tests retain gate rejection, dispatch rejection after pop, changed command after
dispatch, changed metadata after gate, refreshed packet fields, null/equal related
objects, and negative nonzero injected results. These scripted observations test
caller control: they do not establish which results/states the unknown native
callees can actually produce. No null-dereference, raw alias/fault, concurrency,
process memory, or C++ exception equivalence is claimed.

## Normalization source region, not a newly named native function

The private helper projects inline `5AF4FA..5AF96C`; its name does not establish
that a skill is executed, that values are cooldowns, or that IDs match Unity.

- Read signed WORD+1388, signed BYTE+138A, raw BYTE+13C0; reuse the exact frozen
  `EncodeActualSkill` arithmetic and write +12FC.
- Test signed WORD+1394. In either lookup branch, read signed level+138A
  **before** freshly reading the selected ID; then read the skill-manager root.
  Lookup6C0140(id,level,0,-1) is required, including null semantics.
- Nonnull selected skill: fresh vtable/slot+10, selector4 must return20. A second
  fresh slot+10 selector18 must return positive. Only then capture a fresh level
  **before** a third fresh slot+10 selector18 and another manager lookup.
  There are three resolutions/calls with selectors **4,18,18**, not three18s.
  The third ID is not reused from the second result or rechecked positive.
- For nonnull replacement: resolve virtual+20 **before** fresh level, invoke
  selector16 with actor; then fresh virtual+18 before fresh level, selector17.
  Each required6AA83C call reads level before actor index+C; mode0 then mode1,
  final arg-1. Both calls finish before any ratio FP operations.
- For each positive denominator, exactly CVTSI2SS(numerator), CVTSI2SS(denominator),
  DIVSS, explicit constant read, MULSS, CVTTSS2SI. Nonpositive denominator produces
  zero without FP/constant reads. Both ratios finish before raw bytes1440/1441.
- Replacement-null uses those bytes plus `0A0A0000`. Nonspecial uses those bytes
  followed by fresh int32 reads1398 then139C. Pack fields use signed division10:
  `b0 + (b1<<8) + (((a/10)&255)<<16) + ((b/10)<<24)` with int32 wrap.
- Write +1304=0; positive freshly read signed WORD1394 triggers another WORD1394
  read (now unsigned), raw BYTE1396, and +40000000 packing. Then required5D75D0.
  Fresh flags and command25 can trigger required5CE15A(actor,0).

### Signed division10 proof

Original IMUL magic is m=1717986919 (`66666667`), signed high32, SAR2, then subtract
sign31. Thus q=floor(x*m/2^34)-(x>>31). Since
m/2^34=1/10+6/(10*2^34), for |x|<=2^31 the excess magnitude is <=0.075<0.1.
For positive x this cannot cross the next tenth boundary. For negative x the
subtracted sign adds1 after floor, yielding truncation toward zero, including
negative multiples of10 and INT_MIN. x=0 is exact. Therefore the readable signed
`/10` replacement holds for all int32 inputs. This local proof is not whole-AI
equivalence; tests additionally check 275 bounded values.

## Queue read/write contract

Five records of six DWORDs; count BYTE+78 and head BYTE+79 (hex offsets) are
**signed** for these operations. Peek reads count once; <=0 does not read head.
Positive count reads head once and resolves head*24. Pop freshly reads count;
if positive, reads head and clears **only that slot's command DWORD**, invokes
Advance, then freshly reads count and writes byte-wrapped count-1. No slot erase.

Advance reads head, byte-wraps head+1 and writes, **rereads head**, then writes
signed head%5. It is not the old single-snapshot scalar except under stable storage.
Tests preserve head127→write-128→read-128→write-3, fresh count0→write-1, and a second
head read changed independently. Negative/corrupt metadata tests are address/
observation projections, not assertions that native raw memory is valid there.

## FP and constant domain

Original VA13939A8 has bytes `0000C842` / binary32 bits42C80000 / value100 in
ALLOC, non-WRITE `.rodata`. Both MOVSS references are pinned. This proves static
ELF contents, not original process-memory contents, units, damage100 or current
Unity mapping. The library requires `IConsumerConstantImage.Read13939A8` explicitly;
it does not silently supply100 or reorder its read ahead of DIVSS.

Four FP instruction interfaces are required. Optional `SseConsumerFloat32` reuses
exact frozen conversion/division source and adds explicit Sse.MultiplyScalar.
An actual-current-thread MXCSR reader is required for this optional adapter.
Supported: RN-even, SSE exceptions masked, DAZ/FTZ off, reserved control bits0;
control is checked, never set. Sticky flags, traps, NaN payloads, upper SIMD bits,
legacy-SSE versus VEX whole-machine state and the original FP environment are
outside the value/control projection. There is no Math fallback.

The test-only integer/rational oracle uses exact frozen binary32 convert/divide/
truncate and a new exact significand-times25/exponent+2 multiplication-by100.
For int32 numerator and positive int32 denominator, ratio is zero or finite normal;
product remains finite. This oracle does not promise arbitrary NaN/subnormal or
arbitrary-constant inputs. Tests cover 1/3, negative ratios, 16777217 rounding
**before** multiplication, signed zero, and masked out-of-range CVTT→INT_MIN.

Own new-code JIT selected `vmulss`; no original executable ran. Installed SDK XML
has an inconsistent `MULPS` text for MultiplyScalar/_mm_mul_ss. That discrepancy is
preserved in `own-toolchain-evidence.json`, not misquoted as MULSS documentation.
The optional C helper only reads the current test thread's MXCSR; no setters,
process inspection, services or original native libraries are used.

## Still required — no executable game integration

`required-boundaries.json` enumerates **34 signatures** and exact observation PCs:
18 storage/root/address, 11 native (including 3 virtual invocations), 4 FP, 1 constant.
The 11 native signatures include gate5AE9EE, dispatch5AE43E, lookup6C0140,
6AA83C,5D75D0,5CE15A,5FFB94,64935A and virtual+10/+18/+20. Names like Timing,
Dispatch and sender are explanatory labels, not recovered type signatures/units.
No runtime implementation, loaded skill type, pool identity or original graph is
invented. Test fakes throw on every unexpected or missing operation and are excluded
from the library Compile whitelist.

## Reproduce without original game execution

Copy only manifest-listed files plus manifest.json into a temporary directory.
Do not build in any frozen evidence directory. An installed .NET8 SDK is needed;
`global.json` allows .NET8 feature-band roll-forward. Empty NuGet sources are local.
No repository root, materialization chain, fixed local path or network restore is
needed. Projects disable ancestor Directory.Build.props/targets/Packages.props
**before** SDK imports and explicitly whitelist source files.

```sh
dotnet build tests/ConsumerCheck.csproj -c Release --configfile NuGet.Config
dotnet run --project tests/ConsumerCheck.csproj -c Release --no-build
```

Default pure result: **37 consumer + 4 queue scenarios, 987 checks, 2,311 named
strict boundary operations**. Arithmetic counts (275 magic-div,512 stable-advance,
147 stable-peek) are included in987, not extra independent scenarios. Test LCG is
self-written bounded sample generation, not GS randomness. Full pure traces are
stored in `tests/pure-result.json`.

Optional x86/x64 Linux actual-SSE test, using only the included new C source:

```sh
cc -O2 -fPIC -shared -msse2 tests/mxcsr_probe.c -o own-mxcsr.so
dotnet run --project tests/ConsumerCheck.csproj -c Release --no-build -- \
  --mxcsr-probe "$PWD/own-mxcsr.so"
```

Other platforms may provide an equivalently reviewed current-thread reader; no
prebuilt native library or hard-coded Windows path is supplied. Pure tests need
no compiler/helper. Hardware result here: **988 checks / same2,311 operations**,
actual control1F80,67 control reads. All41 per-case trace hashes match pure; every
step/result was checked before hashing, and hardware JSON avoids duplicating full
traces. Tiered/non-tiered own-code runs produced identical JSON. These are new-code
checks, not original execution or proof unknown callees/gameplay are correct.

Optional read-only static verification against your separately held authorized ELF:

```sh
python3 verify_source.py --elf /path/to/derived.data
```

The verifier validates whole-file hash, PT_LOAD mappings, complete FDEs, decoded
source bytes (including objdump continuation bytes), all calls/Jcc/critical PCs,
root relocations, constant section/read sites, unknown-callee pins and reused-source
hashes. It does not execute or emulate the ELF. `--output` is optional and writes
only the named destination; do not target a frozen file. Disassembler formatting is
pinned, so a different objdump version may require reviewing textual differences.

`evidence/isolated-build.json` records a copied build with deliberately poisoned
ancestor imports; `prior-freeze-integrity.json` confirms all18 earlier packages /
1,270 listed file references remained unchanged. Manifest excludes ELF, original
full tables, raw local logs, binaries, caches, build output and temporary copies.
