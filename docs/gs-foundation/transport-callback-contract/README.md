# Initial GS receive callback contract: static evidence only

## Result and blocker

The supplied ELF proves the parameter order, marker comparison/state recurrence, and receive-side callback ordering. It also exposes an important limit: **the pinned `KSG_DecodeBuf` body contains five NOPs after preparing argument registers, then returns without touching the payload or updating the pointed state**. No decoding algorithm is present in that body. The same bounded bytes occur in the original `KSG_EncodeBuf` wrapper. The origin and intended meaning of this sample's NOPs are unknown.

This finding is not permission to replace a decoder with success, enable dispatch, remove identify checks, guess a missing call, or assert that another client/server version uses plaintext. This slice provides a report and static verifier only. The maintained raw envelope parser remains unverified and unbound. Handshake/state synchronization, transformation compatibility, identity authentication, dynamic-password processing and arbiter decisions remain **Unsupported**.

No GS executable or original library was executed/loaded. No port was opened. No real key, password, token, runtime state, handshake payload or producer-state value was collected. Numeric coefficients below occur directly in arithmetic instructions; they are not session state or embedded credentials. No suspected key-bearing data or adjacent data dump is included.

## Original symbol and input provenance

Approved local input: `SO2GameSvrD.decoder-verified.elf`, SHA-256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.

| Original symbol | Demangled parameters | Address / size |
|---|---|---|
| `_Z22KSG_VerifyIdentifyCodePhPj` | `KSG_VerifyIdentifyCode(unsigned char*, unsigned int*)` | `0x4ad3a6`, 165 bytes |
| `_Z13KSG_DecodeBufmPhPj` | `KSG_DecodeBuf(unsigned long, unsigned char*, unsigned int*)` | `0x4ad130`, 54 bytes |
| `_Z13KSG_EncodeBufmPhPj` | `KSG_EncodeBuf(unsigned long, unsigned char*, unsigned int*)` | `0x4ad166`, 54 bytes |

These parameter names are explanatory; the mangled symbols do not recover source parameter names or return types. Register/memory operations establish observed widths and caller conventions on this x86-64 image. Other helpers below have no claimed original method name and are identified only by address.

The [previous transport audit](../transport/README.md) proves that initial client mode selects transform selector 0 and receive-identify selector 2. Relocations at `0x1e8e3f8` and `0x1e8c8d8` bind the two receive callbacks above. This report rechecks both bindings and the callback bodies against the pinned image.

The local `static-derived.elf` and `decoder-verified.elf` files have the same whole-image fingerprint. Preserved [static-unpack provenance](../../gs-static-recovery/provenance/static-unpack-original.json) and its [data-only decoder](../../gs-static-recovery/tools/static_unpack_sample.py) describe block decompression/hash verification into that fingerprint, without a callback-patching step. This task did not rerun the unpacker or alter either input. The NOPs predate this task, but that does not identify their historical origin or prove another version's intended code.

## 1. `KSG_VerifyIdentifyCode`

### Parameters and side effects

1. First argument: pointer to **one marker byte**. No explicit length argument exists
2. Second argument: pointer to a mutable **uint32 state**
3. Either pointer null: observed result `1`, no state write
4. Nonmatching marker: observed result `2`, no state write
5. Matching marker: update the uint32 state, observed result `0`

The function reads the first pointer and never writes through it. It writes through the second pointer only on the match branch at `0x4ad439..0x4ad43d`. The native caller supplies distinct receive-buffer and stream-state storage; arbitrary aliasing by an invented caller is not covered by this observation. No payload bytes, payload length, account, player index, password or identity are inspected. A passing one-byte state marker is therefore **not identity authentication or payload integrity validation**. Do not rename it an authenticated checksum.

### Recoverable arithmetic, not an implementation in this slice

Let `s` be the caller-supplied uint32 state. All arithmetic is modulo the indicated width:

- `t = low8(53 * s + 5)`
- `expected = low8(t XOR (-3 * t - 99))`
- Compare exactly the marker byte with `expected`
- Only on equality: `s' = low32(s * 0x0098920d + 0x08088405)`

The first coefficients are visible at `0x4ad3ea..0x4ad40f`; the state multiplier/addend are immediate operands of `imul` / `lea` at `0x4ad42d` / `0x4ad433`. The low-byte truncations and final DWORD store are explicit. They are common code coefficients applied to supplied state, not a state initializer or a recovered secret value. No actual initial/session state is provided here, and no managed callback or generated passing marker is implemented/tested.

## 2. `KSG_DecodeBuf` in this exact image

The original parameters and current caller registers are:

| Order | Register | Observed input |
|---:|---|---|
| 1 | RDI | `unsigned long` byte count; caller zero-extends the buffer's uint32 length |
| 2 | RSI | pointer to the **copied payload**, excluding the complete transport header |
| 3 | RDX | address of stream uint32 field `+0x7c` |

The entire 54-byte body does the following:

1. Save three arguments to stack locals
2. Dereference the third pointer as a DWORD, copy it to a local and prepare that local's address
3. Prepare the saved payload pointer and saved byte count as registers for a prospective nested operation
4. Execute five literal NOPs at `[0x4ad15f, 0x4ad164)`
5. `leave; ret`

There is **no nested call, payload load/store, or pointed-state write**. There is no null guard before reading the third pointer. No extra length guard is present. Those omissions are static facts, not behavior to invoke with invalid pointers.

After preparing the arguments, RAX still holds the incoming byte count; the receive caller saves/tests its low32 EAX as the callback result. Thus, for the caller's valid positive uint32 payload length, this image's wrapper produces a nonzero result while leaving bytes unchanged. This is not an independent decode-success guarantee, and this task does not reproduce that behavior as a fake decoder. Generic unsigned-long callers outside the audited receive path are not inferred from this one call site.

The wrapper's exact hash and that of `KSG_EncodeBuf` are both `1d4d3d0c49f26bd15afc4d11e1b842295e9ab244dcd8d7a59ca33dc114d07373`. Static evidence alone does not establish whether the sample intentionally disabled a transform, was patched before preservation, or represents another build choice. No explanation is selected without evidence, and no hypothetical original call is reconstructed.

## 3. Receive ordering and state transaction

The fields below are **observed object offsets**, not recovered source field names. Use `I` for `stream+0x1c` and `D` for `stream+0x7c` only as report notation.

1. `Recv` at `0x4aab84` snapshots `D` and `I` into separate stack locals (`0x4aac30..0x4aac40`)
2. It establishes the complete raw envelope, copies payload into a new `KG_Buffer`, and advances consumed cursor by header plus payload, as recorded in the [envelope audit](../envelope/README.md)
3. If identify callback `+0x10` is installed, pass `(frameStart + prefixWidth, &I)` at `0x4ab077..0x4ab07d`. Here, **zero means success**
4. A nonzero identify result skips decoding, assigns receive result `-3`, then enters failure cleanup
5. If decode callback `+0x88` is installed, helper `0x4abcb2(stream, 0)` tests whether the receive-identify callback exists; it does not verify anything
6. When identify exists, `D` is replaced with the **pre-call snapshot of I**, not the advanced I value. Without identify, D remains its current value (`0x4ab10f..0x4ab129`)
7. Pass `(payloadLength, copiedPayloadPointer, &D)` at `0x4ab18e..0x4ab199`. Here, **nonzero low32 means success**, the opposite of identify's convention
8. Generic success records receive result `1`. Generic failure releases any output buffer, clears its outward pointer and restores both I and D snapshots (`0x4ab20b..0x4ab21b`)

The failure path does **not** rewind the receive consumed cursor. Releasing a failed output also does not re-present its already-consumed raw envelope. The immutable code witnesses and previous cursor proof prohibit describing the whole native call as a simple retryable atomic transaction.

For the initial selected identify callback, a mismatch does not itself change I; the generic rollback still restores both snapshots. If identify passes but a later generic callback fails, rollback restores the already-advanced I as well as D. This describes the generic caller contract; it is not a claim that the pinned NOP decode wrapper implements a meaningful failure detector. No always-true substitute or native failure emulator is added.

## 4. Required setup state and unresolved handshake boundary

Before constructing the async stream, accept path `0x4ab4e6` calls `0x4a77fe` with addresses of two uint32 caller locals, then later reads those locals as initialization inputs. That helper forwards them, along with an opaque buffer-output address, to `0x4a75cb`:

- The first caller local passed by address to setup is passed via R9D into initializer `0x4aa2ca`, then stored at outgoing transform state `+0x78` and outgoing identify state `+0x18`
- The second caller local passed by address to setup is passed as the first stack argument, then stored at receive transform state `+0x7c` and receive identify state `+0x1c`
- Helper `0x4abc0a` performs the identify-state copy; it does not derive credentials or authenticate a peer
- The setup helper may prefix its opaque output buffer with a two-byte total before passing it to the subsequent transport helper. Buffer contents and state-producer logic are outside this slice

This proves the address/copy route through setup and initialization, not the producer's generation algorithm or that every mode writes both outputs. It is not safe to choose zero, reuse another connection's state, derive it from a character ID, copy a stale snapshot, or obtain it from worlddb. Complete producer semantics, peer agreement on state, mode/phase synchronization, trust/ownership, retries/reconnects and version compatibility remain unestablished. Their runtime status is **Unsupported**. A managed wire layer cannot promote raw envelopes to verified/application-ready solely from these parameter contracts.

The producer body at `0x4a75cb`, constructor state-literal values, actual setup output values, packet contents, any possible embedded key storage and native log-format payloads were not exported. The only coefficients exported are those proved to be fixed arithmetic operands inside the bounded marker routine. No dynamic-password or arbiter logic is replaced or bypassed.

## 5. Deliverables and reproducible verification

This stage has **no C# source and no runtime hook**. It contains this contract, machine-readable evidence, a static verifier, verifier tests and a source manifest. Exact new files are listed in the external merge whitelist.

From repository root:

```sh
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
# Only for isolated staging without the already merged ELF reader:
# export GS_NETWORK_VERIFIER=/path/to/repository/tools/gs_network/verify_elf.py
python tools/gs_transport_callbacks/verify_elf.py
python tests/GsFoundation.TransportCallbackEvidence/test_elf_verifier.py
```

The verifier reuses the pinned ELF data reader, checks three original symbols/code fingerprints, 26 reviewed instruction witnesses, six direct call targets and two relocation bindings. Only the requested, previously inspected code instructions are exported; no runtime process or loader is used. Verification is read-only by default; `--write` explicitly regenerates only this slice's JSON evidence.

Tests validate deterministic reproduction, wrong-input rejection, the exact NOP range, null/mismatch guards, recurrence operand bytes, pre-call state selection, rollback stores, initializer copies, original symbol extent/hash, decoder binding and the permanently unsupported security boundary. They do not execute or emulate the callbacks with real state and do not certify a valid packet. See [validation.txt](evidence/validation.txt) for the run result.
