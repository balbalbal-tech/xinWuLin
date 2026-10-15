# Tag2 global save-list consumer and completion audit

Static-only original GS ELF ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. No original executable or SDK was run. No Tag2 candidate or production code changed.

## Findings that determine integration

1. Local Tag2 completion means insertion into global+130a38, not storage success.
2. The actual global consumer removes the node BEFORE serializing/sending any save request.
3. The synchronous send function's return1 and “Save Player data ok” log do not establish send success, let alone durable persistence. Transport return is ignored by its caller.
4. A distinct goddess response opcode0x22 carries the save result. Signed byte+0A >0 is the explicit source success branch; <=0 is the error branch. Both clear the same pending state.
5. Ordinary Tag2 save does not release Player. The quit queue has a different consumer which sends unlock-save then continues removal without waiting for this response; a universal “only recycle after durable ACK” rule would not reproduce these original paths.

## Scheduling and pop order

Outer loop4536E0 calls incoming goddess processing48ED1E at453747, other network ingress including48645E, then shell67B442 at4538C8. If its output local[rbp-4c] is nonzero, this iteration returns before save processing. Otherwise45414A is called at453907. It is followed by quit processing4548A4 at453921 and other queues454428/454666. This establishes actual relative order; it does not authorize a new timer or claim every Host accepted frame runs this original outer loop.

45414A first requires a nonnull transport handle from45B776(global object1F66120). It calls67BAB8 once:
- First(global+130A38), read node DWORD+18 into a local index, Unlink(node), return index; empty returns0.
- The caller accepts1..1799 and invokes454210(this,index,bUnlock=0).
- It then drains the distinct fallback container global+1A2F28 through67BB04, bounded by the native local counter. This is the linked Tag2 producer fallback, not repeated popping of130A38. The direct source loop checks/pop order is preserved in the evidence; no new retry policy is inferred.

The actual node is Player+5FA0, whose index lives at Player+5FB8. Existing managed PlayerBacking writes actual index into+0C,+5F60,+5FB8 after construction, so the earlier Tag2 candidate does not leave this downstream index at constructor zero. The source global consumer uses node+18, unlike the local consumer's fresh Player+0C read.

## Save payload and outbound request

454210 validates index1..1799 and calls67B9EC. That shell resolves actual global PlayerPool+12A9E0 and calls4DDFEC. 4DDFEC requires positive Player+178 and successful51F644 on Player+47120, then returns the payload block. Full serializer51F644 remains a mandatory business dependency, not a completed component in this audit.

For a nonnull payload with nonzero leading DWORD size,454210 allocates a buffer, writes opcode0B, Player index at packet+5, bUnlock at+9, payload size at+1 and copies the actual payload to+0A. It calls48EDFE at454320. The latter wraps4956A8 send and can return0 on failure. 454210 does not branch on that result. It releases the temporary buffer, writes Player+358=2 through67C6BE, logs “data ok” and a message explicitly identifying the request sent to goddess, then returns1. Invalid/missing payload returns0 and logs failure. Neither return1 nor pending state2 is durable success.

The reader67C71A and writer67C6BE access Player+358 after actual Player pool resolution. No persistence event or generation meaning is assumed for this DWORD beyond observed writes/reads.

## Asynchronous result

48ED1E receives buffers and calls48EFD2. For opcode0x22:
- Player index is packet DWORD+5.
- Result is sign-extended packet BYTE+0A.
- Result>0 logs “Save Player Data finished”;67C6BE clears Player+358=0. It reads Player+2FC via67D66E. If the link is in range and connection table49BBCA state is1, it invokes48F2FA; if state2,48F496. Other states do not invoke these followups.
- Result<=0 logs “Save Player Data ERROR”; it also clears Player+358=0, without either successful followup.

Thus +358==0 means not pending in these branches, not success. The handler's observed result correlation is index-based; introducing a managed asynchronous operation must retain exact current data/lease identity as an explicit NEW safety policy rather than attributing a native generation check not found here. Upstream packet validation and full meanings of connection states1/2 were not newly recovered; do not publish this as a complete goddess protocol implementation.

48F2FA/48F496 construct/send followup connection/protocol messages and update connection state to3. Their full downstream network service is not a generic Player-release callback. No direct PlayerPool release is in the ordinary Tag2 path or the audited save-result branch.

## Separate quit and allocation release

67BA6C pops global+130A68 (quit list), again reading node+18 then unlinking before further work. 4548A4 loops this list:
- command boundary676A16(code0x16) at454947;
-454210(index,bUnlock=1) at454960, with no return-value check;
- several mandatory account/social/logging/message operations;
-676A16(code0x37),67CD82, then67BC62 at454E5C.

67BC62 calls4CA520. That function has its own validity/flag/NPC/region prerequisites and cleanup. On the qualified normal tail it calls4DB5DE(Player), then actual PlayerPool release4D5136 at4CA7CB, then NPC removal4CA324. It does not await the asynchronous0x22 response. Do not generalize this branch into unconditional safe cleanup or implement its omitted mandatory operations as success no-ops.

## Host integration prerequisites

Keep three distinct records: local queue admission/completion, outbound request lifecycle, actual persistent commit/result. Bind real Player-backed data serialization and the Host's real durable-save result before producing any save-success receipt. A normal-save request must not retire Player; disconnect/quit coordination is separate and must document any NEW fail-closed/durable-before-retire policy rather than claim the original waited for ACK. No Host cadence is established by this audit. Tag2 remains a queue-transfer-only candidate outside the production scope of this static audit.

Evidence files include actual list xrefs, pop caller, complete45414A/454210 dispatch, send wrapper, saving-state accessors, result branch, success followups, quit consumer and Player removal. Literal-offset/call-site scans are navigation evidence, not whole-program alias proofs.
