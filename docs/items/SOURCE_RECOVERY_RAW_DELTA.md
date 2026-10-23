# Source recovery pre-attribute raw deltas

This isolated arithmetic module is **not an active consumable profile**. No production consumer, periodic timer, item grant, inventory debit, or effect installation calls it. Existing immediate consumables are unchanged.

## Input and output boundary

The input is an already-aggregated NPC attribute snapshot, not a source-table drug row: attributes 1/14 are the life/neili maximum terms; 11/12 are the accumulated absolute recovery terms; 141/142 are the accumulated ratio terms. The output is only the two raw signed 32-bit arguments passed to the original attribute mutation boundary. There are no current-resource inputs and no final-resource outputs.

Do not feed a source row's value directly into this module as if its installation, conditions, stacking, or duration were verified. The four named effect handlers are not symmetric. The life-ratio handler rejects nonpositive values, skips attribute 155 == 6, and floors a negative removal result at zero; the neili-ratio handler does not have the same guards. Those installation/removal rules are outside this module.

## Source arithmetic boundary

Read-only evidence: original statically unpacked GS binary SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. The binary has not been executed or loaded. Native evidence snippets remain local, not included in this batch.

The life calculation at 0x5b044b–0x5b05c5 and neili calculation at 0x5b05ca–0x5b06a1 establish:

- Signed life maximum > 200000: truncate maximum / 10000, then multiply by ratio with 32-bit wrap.
- Otherwise: multiply maximum by ratio with 32-bit wrap, then signed truncate / 10000.
- Neili always uses the multiply-before-division path, even for a large maximum.
- Add the absolute term with 32-bit wrap.
- Only when ratio > 0 and the wrapped total equals zero, replace zero with one. Negative totals are not clamped to one.

Every multiplication and addition in the C# core has an explicit unchecked boundary. Signed division truncates toward zero. Neither wide-integer multiplication before division nor checked overflow exceptions preserve the original sequence. The test project enables overflow checking globally to make accidental reliance on the build default visible.

The instruction model implements signed EDX:EAX multiplication by 0x68db8bad, high-word arithmetic shift by 12, and subtraction of the original sign word. Products/additions elsewhere explicitly wrap to signed 32 bits. The fixed vectors include the 200000/200001 branch, discarded remainder, negative division, multiplication/addition overflow, signed extrema, zero promotion, and cancellation.

## Deliberately excluded

The downstream mutation at 0x60abe0 first performs same-sign saturating addition; life mutation also has survival/state/event side effects. This batch does not replace it with `Clamp(current + delta, 0, maximum)` and does not claim that final-resource clamping or its transitive side effects are understood.

The periodic gate is a remainder-9 test on a logical counter. Its scheduler has a default rate 18, a mutable rate/reset path, gettimeofday-based elapsed calculations, and a clock fallback. This does not establish a fixed wall-clock 500 ms interval. No timer is added here.

Still unclosed: drug-row to aggregate-state installation, duration/expiry ordering, PK alternate effects, replacement/stack groups, quantity debit/transaction ordering, special status changes, final resource limits and events. No per8f consumable is activated or marked supported by this module.

## Checks and execution status

Run `python tests/SourceRecoveryRawDelta/instruction_model.py` to regenerate the expected bytes in memory and compare the checked-in vectors, plus 100000 seeded full-int32 sampled model comparisons. `--write-new PATH` only creates a new file and refuses an existing target. These samples are not a proof over the entire input domain and are not original-native execution.

The C# console project directly compiles the actual shared core and reads the same 303 expected vectors; no stub, reflection injection, Host, Lua, or original binary is involved. It can be run with `dotnet run --project tests/SourceRecoveryRawDelta/SourceRecoveryRawDelta.csproj` in a suitable environment.

For this batch, only the Python model and static project/path checks were run. The C# tests were not built or executed; no game validation was performed.
