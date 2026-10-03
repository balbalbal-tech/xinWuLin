# GS network, session and protocol architecture: bounded static reconstruction

## Result and scope

The unpacked old native GS implements a layered link/session router and a 71-entry gameplay dispatch registry, plus secondary notification switches and a separate small new-protocol registry. Queued actor commands and immediate actor commands follow different paths. Login attaches an existing, gateway-preloaded player object before ordinary gameplay is admitted.

This reconstruction used only ELF bytes, `readelf`, `objdump`, and Python parsing. Neither original nor unpacked server was executed. No loaders, emulators, software installation, GUI, active-project changes, runtime network access, or security bypasses were used. The original input was not modified. Source examined: `gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf`; SHA-256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.

**This describes the old native GS, not the current Unity client. These opcode numbers, native object offsets and packet sizes are evidence, not a claim of present-client wire compatibility.** The reconstruction is not recovered source code and is not an exhaustive TCP/encryption/wire specification.

### Evidence grades

- **A, instruction/data-proven:** exact code addresses, branches, memory accesses, table contents, direct calls, and ELF relocation bindings.
- **B, name-supported interpretation:** original dynamic symbols or diagnostic string references attached to grade-A code. A method name alone does not prove all its behavior.
- **C, design inference:** suggested clean implementation boundary or incomplete semantic interpretation. It must not be substituted for a verified packet contract.

Annotated files are `evidence/network-func-<address>.asm`. Their comments use relocation-resolved globals and original dynamic symbols when available; an unnamed function remains unnamed even when a plausible role is described below.

## 1. End-to-end receiving path

Grade A direct-call chain, with semantic labels graded separately:

1. Outer message loop `0x4536e0` calls network pump `0x48645e` at `0x45379b`. The lifecycle report separately documents that outer loop.
2. `0x48645e` handles new-connection records via `0x49c282` at `0x48650d`, receives buffer pointers/lengths through virtual methods, records bytes by packet byte 0 at `0x4867bc..0x4867de`, and invokes `0x486894` at `0x48680c`.
3. `0x486894` is name-supported as **PlayerMessageProcess** by its diagnostic string reference at `0x487392` and role-login logs. It retrieves link state using `0x49bb9c` and attached player index using `0x45b788`.
4. It first calls the extension/relay pre-handler `0x4874d6` at `0x48691b`. If that returns nonzero, it returns without the ordinary frame validator or gameplay switch.
5. Otherwise it calls length/opcode validator `0x67b834` at `0x486950`. Invalid frames take logging/disconnection paths. Valid frames select a five-state table at `0x135b098`.
6. Active-state ordinary packets call core wrapper `0x674fc0` at `0x486b97`, which obtains a player object, then invokes entity gate `0x64863a` at `0x67506d`.
7. Entity gate `0x64863a` invokes table dispatcher `0x663a7a` at `0x64870f`; the latter calls the registered member-function handler at `0x663bc8`.

There is also an alternate call into `0x674fc0` from `0x4709de` at `0x471171`, with alternate-object selection enabled. Its other branch loads the set at `g_GlobalVariable+0x1307a8` using getter `0x4d53e0`, then calls the same entity gate. The alternate object's precise class name is not asserted here.

### Entity state gate, not just opcode dispatch

At `0x64863a`, a virtual type check selects object handling. The ordinary-player branch requires field `+0x2fc` to be nonnegative, helper `0x4b9eca` to be nonzero, and flag probes `0x4d49b8(...,0x10)` / `(...,0x8000)` to be false before forwarding. The alternate branch requires field `+0x150` nonnegative and admits only opcode `0x26`; it negates an ID returned by `0x4d4a20` before dispatch.

These are exact predicates (A). Naming the individual flag meanings would require additional entity semantics; do not guess that they mean dead, frozen, transfer, or offline solely from this gate.

## 2. Framing table and gameplay registry

### Frame validator (`0x67b834..0x67b923`)

- Reads opcode from `packet[0]` and admits `0x20..0x73` locally.
- Resolves `g_nProtocolSize` at `0x1e98620` through GOT `0x1e8df10`.
- Uses `g_nProtocolSize[opcode - 0x1f]`, a 32-bit signed size table. Index 0 is a sentinel outside the accepted range.
- For a nonnegative entry, that value is the exact frame length.
- For `-1`, expected length is formed from the little-endian 16-bit field at `packet+1`, plus one, and stored as a 16-bit value before comparison.
- Compares computed length with the passed received length; success is exactly `1`.

This is the application-frame validator, not a complete reconstruction of underlying socket packetization. The length field's interpretation is proven; the meaning of all variable payloads is not.

### Gameplay table (`g_ProtocolProcess`, `0x2669340`, size `0x740`)

Initializer `0x663124` zeroes `0x740` bytes and installs **71** handlers. Each slot is 16 bytes: a member-function pointer word and adjustment word. All recovered constructor adjustment words are zero. The 16-byte layout is corroborated by dispatch instructions, including the ABI virtual-member test and `this` adjustment.

Dispatcher `0x663a7a` checks a nonnull buffer and opcode range, looks up `this + opcode*16`, skips empty entries, invokes gate `0x10c8250`, then calls the member with `(this, playerIndex, packet, length)`. The gate's wrapper references the original symbol `_cgoexp_6e3363a203b0_Arbiter_Detect`; its higher-level semantics are not inferred and no bypass is proposed.

The exact opcode mapping below is grade A: constructor stores plus `R_X86_64_GLOB_DAT` relocations connect each slot to its original named handler. “variable” means the table rule above.

| Opcode | Frame bytes | Handler VA | Original handler name |
|---|---:|---|---|
| 0x23 | variable | `0x663bd4` | C2S_NpcCommandSync |
| 0x24 | 18 | `0x663d08` | C2S_NpcImmedCommandSync |
| 0x25 | 7 | `0x663dce` | C2S_PlayerMoveItem |
| 0x26 | 6 | `0x6648f8` | C2S_Notify |
| 0x27 | 7 | `0x668140` | C2S_PlayerBuyCmd |
| 0x28 | 11 | `0x6681d8` | C2S_PlayerAddProperty |
| 0x29 | 9 | `0x6682d0` | C2S_SetQuickBar |
| 0x2a | 10 | `0x668b88` | C2S_Team |
| 0x2b | variable | `0x668a2a` | C2S_PK |
| 0x2c | 17 | `0x668da4` | C2S_ItemBeset |
| 0x2d | 5 | `0x669582` | C2S_IdentifyItem |
| 0x2e | 5 | `0x669114` | C2S_ItemCompose |
| 0x30 | 2 | `0x6691a4` | C2S_ItemEnhance2 |
| 0x31 | 4 | `0x66923a` | C2S_CleanEnhance2Room |
| 0x32 | 13 | `0x6694ca` | C2S_StoneEpurate |
| 0x33 | 4 | `0x669520` | C2S_StuffEpurate |
| 0x34 | 5 | `0x6696be` | C2S_TradeApplyStart |
| 0x35 | 6 | `0x669716` | C2S_TradeReplyStart |
| 0x36 | 6 | `0x66976e` | C2S_TradePutItem |
| 0x37 | 3 | `0x6697c6` | C2S_TradeGetItem |
| 0x38 | 5 | `0x66981e` | C2S_TradeMonySync |
| 0x39 | 2 | `0x669876` | C2S_TradeStateChange |
| 0x3a | 5 | `0x669ca4` | C2S_ViewEquip |
| 0x3b | 7 | `0x6698ce` | C2S_ExchangeMoney |
| 0x3c | 130 | `0x66999e` | C2S_BoxOperation |
| 0x3d | 6 | `0x669e22` | C2S_InteractiveApply |
| 0x3e | 6 | `0x669e90` | C2S_InteractiveReply |
| 0x3f | 1 | `0x669efe` | C2S_InteractiveClean |
| 0x40 | 6 | `0x669f4e` | C2S_SepxxxxxxItem |
| 0x41 | 33 | `0x669fde` | C2S_StallSetSellAdv |
| 0x42 | variable | `0x66a014` | C2S_StallMarkPrice |
| 0x43 | 5 | `0x66a0b0` | C2S_StallSetSellState |
| 0x44 | 5 | `0x66a0f2` | C2S_StallViewStall |
| 0x45 | 13 | `0x66a12c` | C2S_StallBuy |
| 0x46 | variable | `0x66a186` | C2S_SetMoodPhrase |
| 0x47 | 6 | `0x66a1ea` | C2S_SyncCompList |
| 0x48 | variable | `0x66a230` | C2S_NewTongHanlder |
| 0x49 | variable | `0x66a298` | C2S_GamePlugAnti |
| 0x4a | 9 | `0x66a3c6` | C2S_RandomTaskCallBack |
| 0x4b | variable | `0x66a434` | C2S_DynChannelMsg |
| 0x4c | variable | `0x66a4b0` | C2S_CommonInputString |
| 0x4d | 9 | `0x66a552` | C2S_CommonInputNumber |
| 0x50 | 41 | `0x66a328` | C2S_LingShiCompose |
| 0x51 | 9 | `0x6695de` | C2S_CatchLifeSkill |
| 0x52 | 10 | `0x66a5f4` | C2S_RollAItem |
| 0x53 | 6 | `0x66a6ee` | C2S_CountDownChoice |
| 0x54 | 130 | `0x66aaa6` | C2S_ItemLockOp |
| 0x55 | 10 | `0x663e8e` | C2S_NotifyBig |
| 0x57 | variable | `0x66b164` | C2S_MasterPrentice |
| 0x58 | 66 | `0x66b57a` | C2S_BaGuaSuit |
| 0x59 | 1 | `0x66b712` | C2S_UpgradeSwordCollectorEquipmentUpgrade |
| 0x5a | 1 | `0x66b778` | C2S_UpgradeSwordCollectorEquipmentClean |
| 0x5b | 6 | `0x66ad3c` | C2S_GestConventionOperation |
| 0x5c | 10 | `0x66b0bc` | C2S_GestConventionRankOp |
| 0x5f | 33 | `0x66b948` | C2S_QueryPlayerPos |
| 0x60 | 5 | `0x66b8aa` | C2S_GetNewbieGift |
| 0x61 | 1 | `0x66b7de` | C2S_ComposeSilingMountBegin |
| 0x62 | 1 | `0x66b844` | C2S_ComposeSilingMountCancel |
| 0x63 | 38 | `0x66c018` | C2S_OnNotifyString |
| 0x64 | 40 | `0x6692ce` | C2S_CollectionOper |
| 0x65 | variable | `0x66bd94` | C2S_PlayerSelectResult |
| 0x66 | variable | `0x66be72` | C2S_Sync_Require |
| 0x67 | variable | `0x66bf76` | C2S_Agent_Require |
| 0x68 | variable | `0x66c09c` | C2S_FightTeamNotify |
| 0x69 | variable | `0x66b9d2` | C2S_Mail_Operation |
| 0x6a | variable | `0x66a264` | C2S_WantedBossHandler |
| 0x6b | 5 | `0x66c106` | C2S_IdentifyLeftPearl |
| 0x6c | 5 | `0x66c28c` | C2S_QuenchLeftPearl |
| 0x6d | variable | `0x66c426` | C2S_DisassembleLeftPearl |
| 0x6e | 5 | `0x66c5be` | C2S_ActCDKGetAward |
| 0x6f | 33 | `0x66c6c4` | C2S_ActiveCode |

Slots with no gameplay constructor binding: `0x20 0x21 0x22 0x2f 0x4e 0x4f 0x56 0x5d 0x5e 0x70 0x71 0x72 0x73`. This does not mean all are unsupported: login/session handling and extension routing sit above the table.

Machine-readable full range (84 opcodes, including empty gameplay slots): `network-opcodes-framing.json`. Constructor-store/GOT provenance: `network-dispatch-table.json` and `.tsv`.

### Extension interception is a distinct layer

At `0x4874d6`, packets with byte 0 `<=0x6f` return 0 for ordinary processing. Higher opcodes are consumed by this pre-handler. When an attached player exists and length is greater than 5, the explicit switch handles `0x71` / `0x72`: selects a forwarding function, copies the packet, substitutes a relay message byte, appends two 32-bit routing fields, and forwards. Other higher opcodes are consumed without entering the ordinary branch in this inspected path.

Consequently the validator's broader `0x73` upper bound is **not** proof that `0x70..0x73` reach gameplay. There is an opcode-`0x73` case textually present in the active-state branch, but the unconditional earlier interception makes it unreachable through this ordinary call chain as recovered. No compatibility claim should rely on that branch without another proven entry path.

## 3. Link/session records and login

### Record layout and ownership

`0x49c282` is name-supported as **OnConnected** by the diagnostic literal referenced at `0x49c2df`. It allocates an index, converts it to a zero-based link ID, and initializes a record addressed as `base + linkId*0x88`.

Grade A partial record:

| Offset | Observation | Access evidence |
|---|---|---|
| `+0x00` | Connection/socket-like interface pointer | Store `0x49c4e8` |
| `+0x48` | Deadline-like field set to helper time + `0x5a` | `0x49c3eb..0x49c3f8`; units not established here |
| `+0x5c` | Attached player index, initially 0 | Getter `0x45b788`, setter `0x49bbf8`, init `0x49c373` |
| `+0x60` | Session state, initially 0 | Getter `0x49bb9c`, setter `0x49bc2c`, init `0x49c34b` |

### State table at `0x135b098`

| State | Branch | Proven behavior | Interpretation |
|---:|---|---|---|
| 0 | `0x486fb2` | Calls `0x4880e0`, which requires opcode `0x21`; resolves/prepares attached player; then loading/challenge/sync branches | Initial attach/login (A+B) |
| 1 | `0x486ba1` | Calls `0x488522`: handles opcode `0x5d` and `0x5e` through a separately loaded interface; successful completion sends final sync then sets state 2 | Dynamic-password challenge (B, supported by timeout log) |
| 2 | `0x486c18` | Helper `0x4880b4` accepts only opcode `0x22`; then state is set to 3 at `0x486c81`, related initialization/notifications follow | Wait for client sync acknowledgment (A; descriptive label C) |
| 3 | `0x486a9a` | Requires attached player; handles special cases and forwards ordinary packets via `0x674fc0` | Active gameplay (A+B) |
| 4 | `0x4874a8` | No packet action in this switch | Precise enum name not recovered |

Selected exact flow:

- The ordinary initial login frame `0x21` is 97 bytes according to the frame table; acknowledgment `0x22` is 1 byte. `0x5d` / `0x5e` are 1 / 33 bytes in that table.
- `0x4880e0` calls `0x67b924`, which calls `0x6487b8` at `0x67b967`. That helper scans **existing player objects**, requires their connection field `+0x2fc == -1`, compares a nonzero 16-byte identity block at player `+0x188` with the supplied block, then writes the link ID to `+0x2fc` and another supplied routing value to `+0x304`. Calling this an identity/ticket match is a bounded interpretation; the exact original type name is not recovered.
- Thus this path attaches a connection to a preexisting player; it does not directly create a new character from the client packet.
- `0x4889ec` performs phased load/synchronization through `0x674478`, using a step variable and terminal step `0xb`; the loop supplies a final-step boolean, sets state 2 after success and flushes. Diagnostic literals explicitly label failure as `DbLoading` and `SendFlush` (B).
- `0x488bee` sends a one-byte server packet `0x21` through `0x485df4` and flushes through `0x48643c`. The same numeric opcode in opposite directions is not evidence of the same message structure.
- Outer MainLoop `0x453868` checks link deadlines and logs state-0 `Login timeout before AttachPlayer`, state-1 `Login timeout before Input Dynamic Password`, and other timeout categories. This corroborates explicit staged sessions and cleanup outside gameplay dispatch.

### Gateway role preloading

`0x47f5b0` has name-supported **GatewayLargePackProcess** logs. It validates a gateway large-packet envelope, calls the role/core functions `0x67d6b6` and `0x673f24`, and emits `G2B_ROLE_LOGIN_PERMIT` / `AddCharacterFailed` / connection-capacity / `RoleCRCFailed` diagnostics. Exact service initialization and connection topology are documented by the lifecycle report. The bounded architectural conclusion is that gateway-delivered role data and permission processing precede player connection attachment; the complete gateway schema and cryptographic ticket semantics are not recovered here.

## 4. Actor commands and subsystem boundaries

### Queued actor command: opcode `0x23`, handler `0x663bd4`

Grade A:

- Gets player by index through `0x4d4f3c` using `g_GlobalVariable+0x12a9e0`.
- Reads player's NPC index at `+0x178`, then obtains NPC through `0x4bb42e` from `g_GlobalVariable+0x12a9e8`.
- Reads command kind at packet `+5`, rejects kind `0x1a`, reads operands at `+6`, `+0xa`, `+0xe`; kind 3 additionally reads `+0x12` and `+0x16`; kind 2 masks the `+0xe` operand to 16 bits.
- Calls `0x5aca52` at `0x663cf8`.
- `0x5aca52` performs state checks and calls admission helper `0x5acce2`; gets a command slot from an NPC-owned object at `NPC+0x144c` through `0x5daa0c`; writes six 32-bit command/operand fields at slot offsets `0..0x14`; performs follow-up bookkeeping, including a time/tick-like value at NPC `+0x18e4`.

Calling this a **queued command path** is strongly supported by slot acquisition and storage (A+B). The exact command enum meanings, queue capacity, scheduling policy and every operand's units are not all recovered.

### Immediate actor command: opcode `0x24`, handler `0x663d08`

Also resolves player to NPC, reads command byte `+5` and three signed 32-bit values at `+6`, `+0xa`, `+0xe`, but directly invokes `0x5ab1b0` at `0x663dc2`. The original symbol explicitly names it `NpcImmedCommandSync`; the frame is fixed at 18 bytes. The structural distinction from the queued path is proven, while internal command meanings remain separately recoverable.

### Player and NPC registry shape

Both `0x4d4f3c` and `0x4bb42e` check `0 <= index < count` where count is at registry `+8`, then return an element from a pointer array at registry `+0`. These are pointer registries, not evidence that all player/NPC object storage is a contiguous fixed-stride array.

### Examples of subsystem delegation

- Trade handlers `0x34..0x39` resolve a player and call the embedded component at `player+0x5148`. Example: `TradeApplyStart@0x6696be` calls `0x5426ea` at `0x66970f`. The component offset and call are A; trade meaning is original handler-name evidence B.
- Guild handler `0x48` calls `0x82f906` on relocation-resolved global `g_clsTongProcess@0x2cb2180`, carrying player index, buffer and length (`0x66a252..0x66a25c`). This is an explicit feature-router boundary.
- Fight-team handler `0x68` resolves player, obtains a service via `0x4ba3d4`, then calls `0xc9ec4e` (`0x66c0cb..0x66c0f5`). The service's complete ownership model is not established by this wrapper.
- Item, stall, team, PK, mail, crafting and task handlers have separate named entry points. Exact direct callees for all 71 handlers are supplied in `network-handler-direct-calls.json/.tsv`; indirect targets are not invented.

## 5. Secondary switches and new-protocol registry

`C2S_Notify` (`0x26`, six-byte frame) dispatches on packet byte `+1`, range `0..0x6e`, through 111 signed-relative entries at `0x13ab0c0`. `C2S_NotifyBig` (`0x55`, ten-byte frame) similarly uses range `0..9`, ten entries at `0x13aa9d4`. Exact selector→branch addresses are in `network-secondary-switches.json`. A selector landing on a branch does not by itself name its gameplay operation; aliases and default targets are retained.

A second global exists: `g_NewProtocolProcess@0x2648aa0`, size `0x68` (original symbol). Constructor `0x65a498` initializes a map-like container at `+0x30`, then registers 16-bit keys:

- `3` → `KNewProtocolProcess::P_ProcessGMExecute@0x65a684`, store `0x65a507`, GOT `0x1e8a650`
- `4` → `KNewProtocolProcess::P_ProcessChatChannel@0x65b584`, store `0x65a52e`, GOT `0x1e8c108`

Wrapper `0x675074` calls dispatcher `0x65a81e`, which looks up the packet-leading key via `0x66174c` and invokes the nonnull callback with the provided callback/routing/player/buffer/length arguments. The map lookup compares 16-bit keys through helper `0x4fab06`; constructor key widths are explicit. This is a distinct namespace and calling convention from the old 8-bit gameplay table. Its presence does not establish a modern wire protocol or authorization rules for the named operations.

## 6. Safe architecture transfer into a maintained server (C)

The recovered structure supports the following modular boundaries, independently of old numeric opcodes:

1. Transport adapter yields immutable packet bytes and connection identity.
2. Protocol-version adapter performs minimum-header/bounds/length checks before payload decoding.
3. Session manager owns connection→player association and explicit attach/challenge/sync/active/disconnect phases.
4. Entity gate validates authoritative player/NPC ownership and gameplay state.
5. Feature registry routes typed commands to inventory/trade/guild/team/mail/combat services.
6. Actor command ingress distinguishes queued commands from narrowly defined immediate commands; simulation owns execution order and authoritative effects.
7. Outbound codecs/flush scheduling remain separate from domain state mutation.

These are architectural recommendations, not recovered source. Preserve the current client's codec and working behavior behind an adapter. Do not transplant raw native object offsets, speculative flag names, obsolete authentication shortcuts, or assumed enum values. Compatibility needs current client message captures/schema plus fixture-based codec tests and domain-level behavior tests.

## 7. Limits and reproducibility

- 71 constructor-installed gameplay handlers and 84 frame-size entries are recovered; this is not all packets in all services.
- Direct calls are complete within the extracted handler spans; callbacks, virtual methods, tail calls and dynamically populated registries can add edges.
- Exact secondary-switch branch targets are recovered, not exhaustive case semantics.
- Detailed socket encryption/compression, all outbound layouts, role payload schemas and every transfer/disconnect transition remain out of scope.
- Logging strings support labels; they do not make every textual log claim a verified condition on all paths.
- `network-extract.py` derives the table from original constructor instructions and `readelf -rWC` relocations; `network-opcodes-framing.json` includes native little-endian table bytes; `network-secondary-switches.json` records relative-jump resolution.
- A separate shared `architecture.sqlite` indexes functions/calls/refs/strings; `network-direct-calls.json` is the direct-call subset parsed from existing disassembly, and does not claim dynamic execution coverage.

Primary raw evidence: `network-relocations.txt`, `network-init-dispatch.asm`, `network-func-48645e.asm`, `network-func-486894.asm`, `network-func-4874d6.asm`, `network-func-67b834.asm`, `network-func-663124.asm`, `network-func-663a7a.asm`, the 71 handler extracts, session helpers and command admission extracts. See `network-evidence-manifest.json` for hashes.

## 8. Independent static regression checks

`python gs-architecture-static-20261003/tools/test_network_catalog.py -v` passed **12/12 tests**. The test uses only Python standard-library byte parsing of ELF64 program/section headers, `.dynsym`, `.dynstr` and `.rela.dyn`; it never executes or maps the server.

Checks include source SHA-256; all 71 real dynamic function entries; every constructor store, preceding RIP-relative GOT load, zero adjustment word and corresponding raw relocation; all 84 framing entries; fixed/variable representative lengths; unknown opcode boundary bytes and model; absence of a gameplay handler distinguished from invalid opcode; both secondary jump tables; the five-state session table; and every one of 695 handler direct-call rel32 instruction sites.

These are reproducibility and evidence-integrity checks, not an execution test of the original binary, not a full parser-safety proof, and not a current-client compatibility test. Full output: `evidence/network-test-results.txt`.
