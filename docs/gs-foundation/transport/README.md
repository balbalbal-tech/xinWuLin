# GS transport boundary: static ingress and framing audit

## Result

The native client-ingress transport is **present inside the supplied GS ELF**, rather than remaining an unresolvable virtual interface. The event pump creates `KG_AsyncSocketStream`; its verified virtual receive slot reaches a function that accumulates TCP bytes, reads a2- or4-byte total-length field, removes the transport header and returns one payload buffer. The initial inspected client path selects4-byte length plus1-byte identify field and a named payload decoder. That is distinct from both the recovered application-opcode validator and the current Godot JSON protocol.

This stage is **evidence only**. No socket, original binary/library, decoder, authentication or framing implementation was run. No keys, passwords or tokens were extracted. No security/arbiter bypass was attempted. No maintained runtime or previous module was changed. No complete original login or Unity compatibility is claimed.

Source: approved `SO2GameSvrD.decoder-verified.elf`, SHA-256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. All addresses below are native virtual addresses. Exact bytes, tables, relocation bindings, bounded-code hashes and DT_NEEDED are in `evidence/transport-evidence.json`.

## 1. Pump to concrete implementation

| Boundary | Direct evidence | Consequence |
|---|---|---|
| Ingress pump0x48645e | Call0x48649b→0x4abb42 with event storage at object+0xf8, capacity at+0x100 and count output | This is event polling, not the application-frame format |
| Event acquisition0x4abb42 | Calls0x4ab78a to accept, then0x4ab9ce to poll existing streams | New and readable connections share a16-byte event structure |
| Accept path |0x4ab84c→0x4ab4e6; latter calls `accept@plt` at0x4ab5ac, constructs via0x4aa182 at0x4ab63a, initializes via0x4aa2ca at0x4ab6d8 | The concrete stream creation path is inside the ELF |
| Concrete class | Dynamic symbol `_ZTV20KG_AsyncSocketStream` at0x1c20780; constructor0x4aa182 writes vtable+0x10 through relocation GOT0x1e89a58 | Original class name is proven, not guessed from offsets |
| Pump receive | Virtual slot+0x38 at0x486646; actual Async vtable slot is0x4aab84 | The receive algorithm is directly reachable from this ingress |
| Payload buffer | Receive constructs a `KG_Buffer` through0x4a2e48; its original vtable is0x1c20540. Slots+0x18/+0x20 resolve to0x4a39fe/0x4a3a10 | Buffer data pointer and length passed onward are separately proven |
| Application handoff | Pump calls those buffer slots at0x486765/0x486780, then0x48680c→0x486894 | One returned payload is handed to `PlayerMessageProcess`; ordinary application validation is a later layer |

The pump handles new-event flag0x800000 with OnConnected and readable flag1 with receive. Slot+0x58 retrieves the value previously stored by slot+0x50; the recovered implementation reads/writes stream+0x50. This explains the earlier link-ID association, without inventing an exact original method name.

Other original vtable symbols are also present: `IKG_SocketStream`, `KG_SocketStream`, `KG_SecuritySocketStream`, `KG_SocketAcceptor` and `KG_Buffer`. They must not be conflated. The async factory path above is not the separate synchronous acceptor/wrapper flow. At the source boundary, **Recv** is supported by a diagnostic function-name string at0x135d4d4 and the original class vtable. The function0x4aab84 has no exact dynamic method symbol; a future maintained function should retain `Recovered_` qualification where that distinction matters.

## 2. Exact receive-buffer rule at0x4aab84

The inspected code has receive storage pointer+0x68, capacity+0x60, consumed position+0x70 and received position+0x74. These are observed offsets, not claimed recovered field declarations.

1. Length-field width comes from stream+0x90. Width4 uses a native32-bit load at0x4aaceb; width2 uses a native16-bit load at0x4aad1e. On x86-64 these are **little-endian**; there is no byte swap in those reads
2. If receive identify callback at+0x10 is nonnull, total header size is width+1. Otherwise it is width. The code explicitly selects5/3 when the callback is present. Other length widths fail this inspected branch
3. Only after enough bytes for that header are buffered does the code read the length. The length is the **total transport frame size, including the entire header**
4. It requires total length strictly greater than header size (`uPackSize > ... PackHeaderLen`) and at most the actual receive-buffer capacity (`uPackSize <= m_uRecvBufferSize`). Those exact diagnostic assertions are retained as evidence
5. If the frame is incomplete, it may compact unconsumed bytes with `memmove@plt` at0x4aae51, then calls `recv@plt` at0x4aaece for remaining capacity. It advances the received position and repeats the availability check
6. When a complete frame is buffered, it subtracts header size from total length at0x4aaf8a, advances consumed position by the header, allocates a buffer of the remaining payload length and copies precisely those bytes at0x4ab017
7. It advances consumed position by the payload length. Any following frame remains buffered for the next receive invocation; a partial next frame is retained rather than treated as a complete packet
8. It invokes the identify callback when installed, then the payload transform callback when installed, before returning success. Failed checks do not create an accepted gameplay packet

Thus an envelope-only parser could eventually recover the total-length boundary. It must not present encrypted/unchecked payload as an accepted original application frame or omit the identify byte. This slice deliberately does not implement that parser while the complete transport contract remains separated from security/session work.

### Return and ownership observations

The receive routine's outcomes include1(success), -2(no complete result after the nonblocking path), -1(error/closed/other failure) and -3(identify verification failure). The pump distinguishes -2, -1 and -3; the latter two take explicit close/error paths. A returned `KG_Buffer` is released through virtual+0x10 before the next receive and again on loop exit when still held. Buffer data lifetime must not be inferred to outlive that release.

This is not proof that every possible peer/stream subclass uses the same framing or that every error should be retried. The native callback state is partially restored on failure, while cursor handling follows the original routine; those details require their own test contract before a managed equivalent.

## 3. Current initializer and selectable modes

The async constructor sets stream+0x90 to4 at0x4aa2a0. The inspected new-client accept/init chain does not change that width before entering this receive path. The outer client initialization call0x4860b0 supplies a receive-buffer request of0x2000 and two separate mode arguments0 and2. They flow through0x4ab2f8/0x4ab4e6/0x4aa2ca to different selector helpers:

- Transform selector0 reaches0x4a73f6. It binds original `KSG_EncodeBuf` / `KSG_DecodeBuf` function symbols via relocations. Receive uses the decode-side pointer at stream+0x88
- Identify selector2 reaches0x4a74fb through0x4abbdc. It leaves outbound identify generation null and binds original `KSG_VerifyIdentifyCode` for receive. This makes the initial receive header **4+1=5bytes** in the inspected path
- The requested receive capacity0x2000 is passed through the buffer allocator. The buffer constructor stores its requested size, and the virtual size getter returns that stored value; the generic parser still validates against the instance's actual capacity field

Do not treat this as a universal4-byte-only protocol. Virtual slot+0x68 writes the width and+0x60 reads it. Separate setup/handshake paths at0x4a79ef/0x4a79f7 and0x4aa009/0x4aa011 explicitly select width2 and later restore a saved width. Their existence prevents collapsing all phases and stream types into a single guessed prefix format.

The client application validator at0x67b834 instead reads opcode0x20..0x73 and, for a variable application opcode, computes `u16le(payload+1)+1` with16-bit wrapping. That field lives **inside the already returned application payload**. It is not the transport prefix above. The modern Godot length-prefixed JSON protocol supplies neither rule nor evidence for either native layer.

## 4. Named transforms and security boundaries

Selector0x4a73f6 has a verified five-entry signed-relative branch table at0x135cfb4:

| Selector | Original binding names | Evidence boundary |
|---:|---|---|
|-1|null pointers|No payload transform in that selected branch|
|0|`KSG_EncodeBuf` / `KSG_DecodeBuf`|Original symbols and addresses present in this ELF|
|1|`Encrypt` / `Decrypt`|Original symbols present; no algorithm compatibility inferred just from these names|
|2|`KSG_EncodeBufSimple` / `KSG_DecodeBufSimple`|Original symbols and addresses present|
|3|`KSG_EncodeDynamic` / `KSG_DecodeDynamic`|Original symbols and addresses present|

Identify selector0x4a74fb separately supports none, generation, verification, or both; original symbols are `KSG_GenIdentifyCode` and `KSG_VerifyIdentifyCode`. Receive verification operates on the extra header byte and mutable per-stream state; the decode callback operates on the copied payload and opaque state.

Only the binding/dispatch metadata is recorded. **No key material, seeds, password values, token values or cryptographic algorithm bodies were extracted or executed.** No callback was replaced with a successful dummy. The callback presence cannot be ignored to claim a working transport. Complete handshake/secret management and authentication remain outside this audit.

No compression call was identified in the bounded async receive body or its verified dispatch selectors. The ELF contains LZO-related symbols, but that fact alone does not establish compression in this path. This is not a claim that the entire game/service protocol never compresses data; separate call-chain evidence is required.

## 5. Included implementation versus external boundaries

**Inside the ELF:** concrete async stream constructor/init/receive, accept and epoll helpers, buffer allocator and original class vtables, named transform/identify callback targets. These are not missing merely because the upper pump uses virtual calls.

**Operating-system/libc boundaries:** `accept`, `recv`, `epoll_wait`, buffer-copy functions and related socket operations are imported system functions. DT_NEEDED lists `libdl.so.2`, `libpthread.so.0`, `librt.so.1`, `libstdc++.so.6`, `libm.so.6`, `libgcc_s.so.1`, `libc.so.6` and `ld-linux-x86-64.so.2`. That is a dependency inventory, not permission to run the old program or load those components into it.

**Separate optional authentication component:** the client initialization code references `/libDynamicPwdLogin.so` and factory literal `CreateDynamicPwdLogin`. Those literals are verified, but the component's implementation is outside this ELF and its enablement depends on configuration. No unpacked file with that name was found in the inspected local `analysis-inputs` / `inputs` trees; contents of unrelated archives were not exhaustively searched. Its absence is not evidence that the in-ELF async TCP framing implementation is absent. Nothing here replaces dynamic-password processing or treats it as optional for a successful authenticated session.

The unknowns are complete handshake selection/state, secret management, payload validation beyond framing, native role attach/gateway trust, authenticated session transitions and cross-version client compatibility. They remain blockers to announcing a working original login.

## 6. Reproduction and verification

This stage has no server C# source, network entrypoint, protocol integration or runtime mutation. It consists of evidence, a static verifier and verifier tests.

From the repository root, using an existing Python3 installation and the previously merged GS network ELF reader:

```sh
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
# Only in isolated staging without the merged reader:
# export GS_NETWORK_VERIFIER=/path/to/repo/tools/gs_network/verify_elf.py
python tools/gs_transport/verify_elf.py
python tests/GsFoundation.TransportEvidence/test_elf_verifier.py
```

Default verification is read-only. `--write` explicitly regenerates only `docs/gs-foundation/transport/evidence/transport-evidence.json` after the source hash and byte/table checks pass. Tests cover deterministic reproduction and rejection of a wrong ELF, receive-vtable target, width instruction, recv call target, decoder relocation and DT_NEEDED inventory. The original server and libraries are never loaded or executed. See `evidence/validation.txt` for the current results.

The next implementation decision can use these proven envelope rules, but must remain independently gated from native security, sessions and gameplay. This report ends before that decision and does not silently advance into a fake network implementation.
