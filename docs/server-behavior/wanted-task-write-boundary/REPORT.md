# Wanted turn-in SetTask(nil, 0): finite native storage boundary

## Result

With the supplied `taskid_status.txt` loaded and a valid current player, the previously established nil-to-number-zero conversion reaches an actual signed 32-bit write of zero to saved task **0**. The task is permitted: source line 3 explicitly gives task 0 `AccessCode=0`, which matches the omitted third Lua argument's native default of zero. This is not a nil no-op, and it is not evidence that the complete reward transaction succeeds.

An implementation that preserves this native path needs the real pre-write task-0 value. Do not silently invent zero for missing task-0 state. The old value is passed to mission notifications and determines whether the named task-value-change event runs. Even an old value of zero does not suppress the storage instruction, mission notification loop, or eligible client sync.

Scope: read-only source retrieval and finite static disassembly. No original executable was executed; no production files, builds, publications, NPC configuration, column-16 parsing, old Lua diagnostics, or VM internals were changed or analyzed. The parent supplied the already established nil conversion as an explicit premise; this review did not reopen it.

## Exact inputs

- Source: `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`, `settings/player/taskid_status.txt`
- Verified Git blob: `c9d93bd498498e5870c5fec3647bc56a99939987`
- Verified original bytes: 139423 bytes, SHA256 `703bb89236cf50c6eca0d72a5ed34180d9c9630925aed6c1c1244820ea66cbcd`
- Connector base64 was a UTF-8 representation, not original byte encoding. Decode UTF-8 and re-encode GBK while preserving CRLF; the resulting Git blob matches exactly. GB18030 produces identical bytes for this file.
- Static ELF: `SO2GameSvrD.unpacked`, 26589960 bytes, SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`
- Source URL: https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/player/taskid_status.txt
- `evidence-manifest.json` records individual reviewed byte ranges, file offsets, lengths and hashes. Addresses below are ELF virtual addresses, with half-open ranges where two endpoints are provided.

## Source row and native configuration

`taskid_status.txt` line 1 contains `TaskId`, `RecycleVersion`, `AccessCode`, `ClientModify`, `ClearFlag`, `_belong_system`, `_remark`. Line 2 is the blank tab-delimited metadata row. Line 3 is:

```text
0\t0\t0\t0\t\told system\t记录任务值
```

The complete file has 5902 lines. The task-0 row is unique, so no later row in this file overwrites its AccessCode. Its explicit AccessCode is zero; no invented absent-row default is needed.

1. The singleton accessor `0x7e6cd4–0x7e6d76` constructs the object at `0x2aed0e0` by calling `0x7e6d76`. That constructor fills `0x80000` bytes with zero (`0x7e6d82–0x7e6d98`). Thus construction alone has zeroed access fields.
2. Loading at `0x7e6da4` immediately calls reset at `0x7e70b4`. Reset fills the same `0x80000` bytes with **0xff** (`0x7e70c0–0x7e70d6`), so an unpopulated access field after reset is signed `-1`, not zero. The source pathname is the exact string at `0x1401e18`: `\settings\player\taskid_status.txt`.
3. `0x7e6dd2–0x7e6e08` obtains an `ITabFile` pointer through `0xf5a0d4`; the absent-pointer branch skips the row loop. `0x7e6e15–0x7e6e33` obtains the table height and starts at row **3**, matching the supplied file's task-0 row. `0x7e6ff2–0x7e7003` iterates through the reported height inclusively.
4. `0x7e6e38–0x7e6e9c` reads the named `TaskId`, permits `0..65535`, and computes `config + id*8`. Zero is explicitly admitted by the signed-negative and upper-bound checks.
5. `0x7e6ea0–0x7e6efd` reads `RecycleVersion` and writes the low 27 bits of the second word. `0x7e6f00–0x7e6f3e` reads the named **AccessCode** (string `0x1401e51`) and stores the returned 32-bit value at `config + id*8`. The column read is supplied a zero scalar and an output-cell pointer; no broader malformed-file parser semantics are claimed here. The valid source cell is the explicit decimal `0`.
6. `0x7ed06c–0x7ed086` returns the word at `config + id*8` used by SetTask's access check. The checked sibling `0x7ed03c–0x7ed06c` returns `-1` for out-of-range IDs, but SetSaveVal uses the unchecked accessor after its own range check.
7. The direct load caller at `0x4b0d3b–0x4b0d48` obtains this same singleton and invokes `0x7e6da4`. The next instruction starts another initialization call; the loader's return value is not checked there. Another direct call at `0x4b122e–0x4b123b` resets the singleton. This establishes callable loading/reset paths, not a live deployment's file availability or lifecycle timing.

Consequently, with this file loaded the task-0 AccessCode is 0. After reset or a failed file open that never populates it, the access field is -1 and default access 0 does not match. A host cannot treat unknown configuration state as permission 0. This static audit does not assert that a particular production process loaded this file.

## SetTask path through the write

The registered native entry supplied by the parent is `0xe3b60b`; its full entry body is retained in `lua-settask-entry.asm.txt`. This review inspected argument routing and storage, not numeric-getter internals.

- `0xe3b663–0xe3b693` fetches Lua arguments 1 and 2 through the already reviewed numeric getter and converts each to an integer. The established nil path supplies integer 0 for the task ID; literal argument 2 is zero.
- `0xe3b693–0xe3b6b8` initializes access code to 0 and only fetches argument 3 when present. The wanted source has two arguments.
- `0xe3b654–0xe3b660` obtains the current player index for this two-argument call; `0xe3b6b8–0xe3b6f8` rejects a nonpositive player index or missing player object without a task write. An implementation still needs authenticated, host-owned player context.
- `0xe3b6f8–0xe3b717` calls the player wrapper with `(id=0, value=0, needSync=1, access=0)`. Wrapper `0x4e76e0–0x4e7732` routes the request to the player's task object at player `+0x68f8`, calling `0x7e6212` at `0x4e7720`.
- `0x7e6245–0x7e6262` admits IDs 0 through 65535. `0x7e6262–0x7e6278` reads the existing signed 32-bit saved task value before any write.
- `0x7e6278–0x7e629e` loads the configured access code and compares it to supplied access 0. A mismatch follows the diagnostic/no-write branch `0x7e629e–0x7e6329`; it is not an automatic successful write. Diagnostic call internals are outside scope.
- A match reaches `0x7e6329–0x7e6342`: at **0x7e633f**, `mov DWORD PTR [task + id*4], ecx` stores the requested 32-bit value. For this call, that is saved task 0 = 0. There is no old-value-equality early return before this instruction.

## Observable suffix and why old state is explicit

The immediate zero store is proven. Its later consequences are not replaced with a synthesized success result.

- `0x7e6342–0x7e640e`: when the task object's player pointer is present, inspect mission slots 0 through 35. For each eligible positive mission ID and resolved mission object, call `0xd85c6a` with event number `0x20001`, task ID, the then-current saved task value, and the original old value. This loop does **not** require old value != requested value. The then-current value is re-read per callback, so nested effects must not be assumed absent.
- `0x7e640e–0x7e646e`: if `needSync` is nonzero and old value differs from the requested value, dispatch the named event `event_player_taskvalue_change` via `0xd6d774`; the `sddd` payload includes task ID, old value, requested value. Here `needSync=1`, so old task0=0 skips this named event, while old task0!=0 enables it.
- `0x7e646e–0x7e64ea`: with a player pointer, nonnegative client index, and `needSync!=0`, send a 9-byte packet through the native send callback: byte `0x50`, 32-bit task ID, 32-bit requested value. This check does **not** compare old and new values.
- `0x7e64ea–0x7e64fe`: only after those calls return normally does SetSaveVal return integer 1. The player wrapper returns that native result. At `0xe3b71a–0xe3b724`, a nonzero native result jumps to `0xe3b82f`; the Lua entry returns 0 Lua values at `0xe3b82f–0xe3b83b`.

Therefore, the finite source/native contract is: retain the nil API call, apply its established native ID conversion, use configured access 0 and real task-0 old state, preserve the actual store and ordered notification boundary, and only continue the source if that host call returns normally. Native mission/event dispatch errors, callbacks that mutate task state again, client delivery, persistence/crash behavior, and later Lua continuation remain separate evidence requirements. No claim is made that task0 remains zero after arbitrary callbacks or that the complete reward is committed.

## Bounded review outcome

The previous uncertainty "does the nil call reach a permitted saved-task write?" is closed for the supplied loaded configuration: **yes, task0=0**. It is safe to replace that narrow unknown in evidence/contract prose with the conditional behavior above. A whole turn-in success claim remains unsupported until the real host handles this call and its observable suffix; skipping nil, assuming the old task0 value, suppressing unchanged-value callbacks/sync, or auto-succeeding an unsupported host call would each discard proven behavior.

Validation: source Git blob and SHA256 matched; original ELF SHA256 matched; all finite byte ranges are recorded and checked by `verify_evidence.py`. No runtime GS test was attempted.
