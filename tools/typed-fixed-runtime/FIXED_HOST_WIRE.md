# Negotiated fixed Host delivery

Depends on SourceFixedRosterV1, optional Auth fields, corrected B, canonical C, Dv2 membership, E public contract, and the separately reviewed client runtime plus fixed catalog subset.

Auth and Resume both compare the complete requested fixed identity to Startup.FixedPublicContract.Identity. Null retains the old dynamic-only behavior. Only an accepted fixed request includes fixed entries in that peer selection. Request acceptance is explicit in AuthResult.SourceFixedAccepted. Neither optional declarations nor a local visual catalog alone authorizes entries.

The existing SourceRosterDelivery queue stages legacy 2970/71/72 first, then independent 2980/81/82 fixed roster controls. Both commits, including empty commits, are in this bounded sequence before any initial object82. SourceScopeCurrent checks active selection, epoch, instance, ticket authority and both accepted identities. Exact-frame enqueue authorization permits new control opcodes only during this producer with fixed acceptance; no global opcode bypass is added. Queue refusal keeps the cursor and no create is sent until the complete prefix is admitted.

Fixed roster fields come from committed fixed receipts, original region/record origin and original name (including empty), not dynamic AttemptIdentity. Cross-roster runtime UIDs and combined 1800-instance ceiling are checked. Each fixed payload uses Encode bounds; actual encoded begin+chunks+commit bytes are accumulated and passed to ValidateCommit. The old dynamic payload budget remains independently checked.

Create82 uses a separate fixed-owner entry point after exact fixed receipt lookup and accepted identity. The shared core preserves original lifetime watermark and full static field layout: level/HP are explicit NEW engine initialization values, never nullable source facts. Fixed clients hide combat values. Generic TryBuildCreate still refuses fixed owners. Snapshot root lifetime and membership lookup dispatch by origin kind; queued counts remain separate. No live server/network/native/game execution is claimed.

Validation is source assertions plus a Python sequence model of mixed and empty roster barriers, not executable C# or network acceptance.
