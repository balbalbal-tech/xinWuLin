# Original GS buffered-send decisions

This independent source module is not connected to Host, TCP or the current
writer. It restores decisions from the statically inspected original ELF. No
original server is executed. Exact function and instruction hashes are in
SOURCE_PINS.json. First compilation on2026-10-17 passed with0 warnings/0 errors. The49-check
focused fixture exited naturally with0. No code or fixture corrections were
needed; no Host/TCP/Godot validation is claimed for this unconnected module.

## Proven producer route

64935A builds PC command-notification byte0x26 and calls64844A at6494A0.
The latter visits current/neighbor regions;6D1478 invokes the per-recipient
callback at global+130B20. Initialization452E88 supplies485DF4 through the
shell's case1 and67B1C8, which stores that callback at67B1F8. The callback
reaches49B88E and its recipient buffer append4A6906. This is one closed route,
not a claim that all original messages share one frequency or payload.

The rebuilt command2/1 path already maps to mobile215/217; packet layouts remain
from jian2Code. PC0x26 is not a mobile opcode to copy. Existing current-region
sampling and successful source-command production are separate mechanisms.

## Buffer decisions and external boundary

4A6906 appends when cursor+length<=end, including exact fill. Insufficient room
first drains existing bytes. Only after a successful drain is the incoming
payload either appended or, if larger than total capacity, sent in a separate
temporary buffer. The latter is released on both success and failure.

4A6C74 requires resize!=0, socket-send==1, then reset!=0. A failed send retains
buffered bytes. A failed reset after an accepted send also retains the cursor;
this module reports that ambiguity and invents no retry/idempotence guarantee.
New base buffers are released by the append-failure cleanup, while pre-existing
owners are preserved. 49B88E rejects invalid recipient indexes. 49B95E instead
uses any out-of-range index to visit all sockets, skips absent sockets, ignores
individual false drain results, and returns true after the all loop. Exceptions
are not converted into a successful result.

The NEW immutable representation accepts known valid contiguous buffers with
32-bit capacities and bounded offsets; corrupt/overflowing native pointers and
COM lifetime are not emulated. Actual allocation capacity, QueryInterface
HRESULT, resize/reset and socket results are inputs. Unknown results remain
unknown and cannot authorize later actions. The module does not copy bytes,
allocate native objects, clear real buffers or execute socket callbacks. The
socket vtable+0x28 resolves4AA6CC, whose encryption/framing/OS delivery is outside
this batch. A return1 is source acceptance, not proof of remote delivery.

## Two independent ordinary opportunities

MainLoop453E2B drains all after accepted Core/tail work when its stored frame is
odd. Outer Breathe453264 separately drains when static byte1F5CAA8 is nonzero,
then XORs that byte with1; a zero MainLoop return bypasses both this opportunity
and the toggle. Its initial BSS byte is0. With ordinary initial frame0 and one
increment per accepted Core, frames1,2,3,4 therefore get main,outer,main,outer:
one opportunity per normal accepted round, not a universal odd-frame throttle.
The APIs preserve the two observed inputs independently, including zero or two
opportunities for mismatched history and no invented toggle on an early exit.

Capacity-triggered and oversized sends can occur inside a producer. Explicit
per-link drains also exist around control paths, for example4544D8/454716.
Thus neither timing test can be imposed on all packets.

## Current rebuilt boundary

BusinessServer.Peer currently has a bounded64-frame/1MiB outbound channel and
its asynchronous WriteLoop writes admitted frames individually. It has no
original append buffer or these dual drain opportunities. This is a documented
difference only. Neither writer limits, packet layouts nor stable menu defaults
change in this batch. A later adapter would need real ordered payload ownership,
known results and failure handling before it could consume this source module.
