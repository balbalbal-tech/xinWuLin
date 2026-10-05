# Player+91158: bounded source constructor and empty cleanup

This is a static-only contract for the one initial member at `4d93a6 → b8b8ac / Player+91158`. It contains no managed implementation or build. The original ELF is read as data only. Fixed46, prior frozen artifacts and the target checkout are unchanged. This contract reduces the independent unresolved count by zero: fixed46/+910d0 acceptance recorded15, while separate acceptance of the +91130 owned member reduces that to14. The prior +910d0 original cleanup remains Unknown.

## Full original functions and receiver

The complete constructor FDE is `[b8b8ac,b8b8d8)`,44 bytes, SHA-256 `f0e96b20ffb3f4f65f8b09c33426f285d42ccc603099f2d12fd7e26e84918779`. Its13 instructions perform these three actual stores, in order:

| Source site | Member-relative offset | Width | Value |
| --- | --- | --- | --- |
| b8b8c0 | +0 | 8 | Actual second argument, the same enclosing Player |
| b8b8c7 | +c | 1 | 0 |
| b8b8cf | +8 | 4 | 0 |

The26-byte parent caller `[4d9391,4d93ab)` proves both arguments: rdi is Player+91158; rsi is the same Player loaded from the caller's saved root. There are no constructor object reads, descendant calls or branches. Argument spills/loads on the function's own stack are counted separately from object effects. The eight owner bytes have typed identity knowledge, not a manufactured numeric native pointer. Five scalar bytes are known zero.

The complete cleanup FDE is `[b8b8d8,b8b8e2)`,10 bytes, SHA-256 `101b438b70c7389090b67c13030bc857d51ed21d89b263c20d1d48d5b931287e`. All five instructions are prologue, incoming-rdi stack spill, epilogue and return. It has no object read, object write, call, conditional branch, allocation or allocation release. This is a complete empty callee, not a missing callback assigned success.

The existing complete normal parent cleanup is replayed from its actual entry4da29c through return4dacd5:264 visited instructions,42 unconditional jumps and52 direct calls with actual receivers. Its unique call for this member is `4da4fb → b8b8d8 / Player+91158`. The full714-instruction parent FDE and accepted normal pool role `4bba96 → 4bd930 → 4da29c` are pinned through five complete prior function spans. The prior helper's full normal-path decoder is reused byte-exactly; this conclusion is not based on text search or a nearby unwind call.

Neither member entry has an exact exported symbol or a containing symbol with nonzero size. No vptr/RTTI identity is established by these functions. A disassembler's nearby KPetCfg label does not name this member. Class name, method name and native sizeof remain Unknown.

## Placement and next boundary

The next observed placement is Player+91168,16 bytes after this one. These three stores cover relative[0,13). Relative[13,16) remains Unknown; the placement distance is not a proved native sizeof. The next caller is pinned only as a boundary: `[4d93ab,4d93c5)` calls `4d93c0 → b9789c / Player+91168`, with the same Player second argument. That member's body is not followed.

The complete empty cleanup applies to this directly proved callee. It does not recover native exception handling, other parent callees' transitive effects, later constructor-body operations, whole Player construction or pool readiness. In particular, the later +91130 body operation in the historical90-call inventory is outside both this leaf and the proposed prefix.

## Minimum future managed representation

A separate recovered-address alias can hold one typed reference to the actual root, one DWORD at+8 and one BYTE at+c, with per-store knownness/history. Construction must assign the root first, then clear the byte, then clear the DWORD. The root must remain the actual same instance, not an identity number or replacement wrapper. It is borrowed: source construction and cleanup never dereference, dispose or free that root.

The existing owner-observation concept can be reused; the existing full5e9e48 owner subobject constructor cannot be reused directly because it writes six DWORDs beyond this member's proved stores. No shared production change is required by the minimal independent proposal. A future managed implementation may explicitly drop its own root reference and invalidate views as NEW lifetime policy, but must not label that drop an original destructor operation. Any instrumentation/rollback policy and test-only state poisoning are likewise NEW, not native EH. No C# implementation is part of this artifact.

A separate read-only plan, `evidence/managed-prefix48-plan.json`, lists the minimum changes needed to compose the accepted +910d0/+91130 objects under a clearly NEW fixed48 managed factory. It proposes no edit in this candidate. Original fixed46, all older entries, their stage values, defaults and actual +268 self identity remain unchanged. The combined path must retain +910d0 SourceCleanupEntry=null and SourceCleanupBehavior=Unknown; invoking its managed Dispose cannot turn that into proved native cleanup or reduce the unresolved count.

## Reproduce

From these Git source/evidence files and the original approved ELF:

```sh
python3 -B tools/gs_player_91158_contract/verify_elf.py --elf /path/to/SO2GameSvrD.unpacked.elf
python3 -B tools/gs_player_91158_contract/check_whitelist.py --standalone
```

The verifier checks the whole ELF hash,2 complete member FDEs/54 bytes,5 exact prior FDEs, both caller argument identities, the next boundary, exact symbol absence, all three stores, the entire empty cleanup and the complete normal-parent route. Its169 negative cases include every member byte pin, semantic owner/value/offset faults that bypass whole-span hashes, introduced cleanup writes/calls, missing FDEs, invented names,52 changed parent calls and contract tampering. An unused local-stack displacement is not falsely claimed to alter object behavior. Three exact source/proof dependencies are retained; no local recovery index is required.

The accepted parent decoder is reused only through its finite read-only helper functions. Its historical +91130 implementation flags describe that previous static artifact, not this candidate's or a later owned component's publication state. No original GS/native/Lua execution, worlddb, paused column16/parser continuation, .NET build or next-member implementation occurs here.
