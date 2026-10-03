# GS actor subobjects: owner association and complete index setup

## Executable result

This standalone .NET8 module completely implements three bounded source operations:

1. `0x5e9e48`: assign the supplied owner reference, then zero six int32 fields of the child at KCharacter `+0x118`
2. `0x5e9e28`: call that helper with a null owner
3. `0x5ae3ee`: write NPC indices at `+0xc` and `+0x108`, call the child helper with the same parent as owner, then write `+0x14d8`

The formerly unresolved sole call within index setup is now closed by actual state mutation. There is no callback-completion token or injected always-success result. None of these operations allocates a pool slot, proves membership, sets identity, validates a player, initializes the rest of an NPC or binds heartbeat/network processing.

The methods have no exact recovered dynamic symbols. They use `Recovered_*` and source addresses. The child type at `+0x118` is not named by guessing from nearby symbols or surrounding movement code. Existing KCharacter/KNpc type names are context, not a claim that these finite managed fragments reproduce the complete native classes.

## Exact write sets

All offsets in the first list are relative to the child:

- `+0x00`: one QWORD supplied owner reference
- `+0x08`, `+0x0c`, `+0x10`, `+0x14`, `+0x18`, `+0x1c`: six DWORD zero stores, in that order
- Last written child byte is `+0x1f`, corresponding to parent byte `+0x137`
- The helper has no calls, reads no prior child values and never dereferences the owner
- Null owner is accepted; there is no retain/release, pool lookup or authentication check in this function

`0x5e9e28` makes exactly one call at `0x5e9e40`, passing zero as owner. It does not additionally clear any parent fields.

Full index setup takes one int32 index. At `0x5ae404` it writes `+0xc`, at `0x5ae40e` it writes `+0x108`, at `0x5ae429` it calls the helper on `this+0x118` with owner=`this`, and only then at `0x5ae435` writes `+0x14d8`. All int32 patterns, including negative, zero and out-of-pool values, are copied here. Any future pool admission must occur separately; this helper does not establish it.

## Managed contract

Namespace: `Jianxia2.Server.GS.Actors`

Project: `server/GS/ActorSubobjects/GsFoundation.ActorSubobjects.csproj`

- `Recovered_OwnerObservation<T>` distinguishes unknown from explicitly observed null or a specific managed object reference
- `Recovered_OwnerSubobjectObservations<T>` is an immutable value snapshot of that owner and six nullable int32 observations
- `Recovered_OwnerSubobject<T>` implements both `Recovered_InitializeAt5e9e48(owner)` and `Recovered_InitializeNullOwnerAt5e9e28()`
- `Recovered_NpcIndexSetupFragment` implements `Recovered_SetupIndexAt5ae3ee(index)` in the source order and associates its child with **that same managed fragment instance**
- Explicit initial observations are required. Unknown fields stay unknown until the corresponding source operation writes them
- The fragment preserves supplied identity/kind/heartbeat observations in `Recovered_NpcIndexUnwrittenObservations`. Other native fields, including queue storage, are outside the representation and are not given invented defaults

NEW representation choices: managed references instead of native pointer bit patterns; nullable observations; immutable scalar snapshots; private child state; single-owner operation. References deliberately retain object identity rather than cloning the referenced object. Neither input nor output snapshots expose mutable child storage, and these operations never mutate or destroy the owner object. The native pointer-lifetime/refcount model is not being reproduced. No threading or intermediate-store atomicity equivalence is asserted.

The self reference identifies only a local index-state fragment. It is not a `KNpc` type check, native pointer, source identity, generation or registration token. Raw identity and pool/generation mechanisms remain separate modules.

## Remaining attribute prerequisite

[ATTRIBUTE_CONTRACT.md](ATTRIBUTE_CONTRACT.md) records the bounded audit of `0x606ee2` and `0x606d74`. Their full behavior remains unavailable:

- Attribute cleanup includes conditional effects, intrusive unlinking, virtual node cleanup, container destruction/clearing and event-value factory operations before/among/after numeric writes
- Preparation has nontrivial tree clears and conditional event-owner attachment. It can replace one owner field while preserving the other, because the attachment return is ignored
- No partial attribute reset/prepare API is exposed, and no empty-container assumption skips these prerequisites

Consequently the earlier actor-initialization report's `0x5e9e48` blocker is resolved for the three operations above, but its attribute `0x606ee2` and `0x606d74` blockers remain. Historical evidence is not rewritten. The Character reset module is separate and remains independently testable.

## Reproduction

From repository root using the existing .NET8 SDK and Python3:

```sh
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
# Only for standalone staging with the shared reader in another checkout:
# export GS_NETWORK_VERIFIER=/path/to/repository/tools/gs_network/verify_elf.py
python tools/gs_actor_subobjects/verify_elf.py
python tests/GsFoundation.ActorSubobjects/test_elf_verifier.py
DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2 \
  dotnet run --project tests/GsFoundation.ActorSubobjects/GsFoundation.ActorSubobjects.Tests.csproj \
  -p:UseSharedCompilation=false -m:1
# Repeat dotnet command with -c Release
```

The verifier is read-only unless passed `--write`, which regenerates only its compact evidence JSON. Python bytecode writes are disabled. SDK bin/obj and test temporary files stay under root `runtime/gs-foundation/actor-subobjects`, outside the existing server recursive source glob. Tests are outside `server`; the module contains no Main.

Static checks cover 16 whole-function fingerprints, 21 instruction spans, 80 call instructions, the memset import and relevant type/global relocations. The lexical call inventory contains conditional paths, not an unconditional execution sequence. Managed tests include unknown/null distinction, exact int32 stores, reference identity, isolated snapshots, all index boundaries, repeated use and 10,000 synthetic field/byte-store oracle cases. The byte oracle is test data, never a fake native object or pointer.

See [validation.txt](evidence/validation.txt) and [source-manifest.json](evidence/source-manifest.json). The original GS/native libraries/Lua are never executed. No worlddb or derived client data, real credentials, session values or player saves are used. This module has no socket, runtime binding or deployment operation.
