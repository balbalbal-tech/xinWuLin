# GS actor initialization: complete Character reset fragment

## Executable result and exact limit

The standalone .NET8 module holds a finite, owned state fragment and implements the **entire direct write set of `0x5ffada`**, the Character reset helper called by the recovered KCharacter constructor-like code and NPC reset. It has no opaque calls except the verified imported `memset` whose byte writes are implemented directly.

This is a useful state mutation, not just a catalogue. It is still **not an initialized KNpc, a completed NPC reset or constructor, a Player, a template executor or a world-registration result**. Those original paths contain unresolved subobject, attribute, script and other operations. The API has no `Ready`, fake callback completion token, successful-login flag or heartbeat/network binding.

Original names `KCoreObject`, `KCharacter`, `KNpc` and `KPlayer` are supported by the previously checked type/vtable evidence. The selected function addresses have no exact recovered dynamic method symbols. New APIs use `Recovered_*` and offset-based raw field names.

The new facts that matter for later integration are:

- Character reset sets index `+0xc` and related-player index `+0x13c` to zero; it does not write identity `+8`
- It zeroes **60 bytes at `+0x70..+0xab` inclusive**, then overwrites **one byte at `+0x94` with `0x20`**. The final location block is not all zero
- At this exact stage `+0x74` and `+0x7c` contain zero. Their later world/region values are explicit outer creation inputs, which can be `-1`; do not turn the intermediate zero into a final world-state label
- NPC kind `+0x15c`, heartbeat stamp `+0x18e8`, and command queue `+0x144c` are outside this helper's write set and must remain unchanged or unknown
- Complete NPC reset begins with unresolved `0x606ee2`. Its later direct writes include queue-cursor clear, kind/identity zero, and heartbeat stamp zero, but the pure Character fragment does not jump over that dependency

## Exact reset write set

In native instruction order (`0x5ffada..0x5ffb93`):

| Offset | Width | Operation |
|---|---:|---|
| `+0xac` | 1 byte | zero |
| `+0xcc` | 4 bytes | zero |
| `+0xd6` | 2 bytes | zero |
| `+0x0c` | 4 bytes | zero |
| `+0x138` | 4 bytes | zero |
| `+0x70` | 60 bytes | zero-fill, last byte `+0xab` |
| `+0x94` | 1 byte | overwrite with `0x20` after zero-fill |
| `+0x13c` | 4 bytes | zero |
| `+0xe8`, `+0xec` | 4 bytes each | zero, in this order |
| `+0xd8`, `+0xe0` | 8 bytes each | zero, in this order |

The byte at `+0xac` is cleared by its own store, not by the 60-byte fill. The `+0x94` store leaves the following three bytes zero, so a little-endian DWORD read at `+0x94` yields `0x20`. Raw field names do not assert a business meaning for the other values or turn QWORD observations into callable native pointers.

The verifier checks the complete function hash, exact width/range instructions and actual `memset` PLT relocation. This is not a guessed bulk constructor clear.

## Managed state and knownness

Namespace: `Jianxia2.Server.GS.Actors`; project: `server/GS/ActorInitialization/GsFoundation.ActorInitialization.csproj`.

- `Recovered_CharacterScalarObservations` contains the ten scalar fields in the write set, with their exact widths. Nullable values mean **unknown observations**, not original zero/default memory
- `Recovered_UntouchedActorObservations` keeps identity, NPC kind and heartbeat stamp separate. Reset never changes them, including their known/unknown status
- `Recovered_CommandQueueObservation` is an immutable, owned observation of 30 raw slot words and two signed cursor bytes from the already proved FIFO layout. Slots or cursors may be unknown. It is not a queue instance, executable command list or initializer. Invalid cursor bit patterns are preserved as inert observations
- `Recovered_CharacterResetFragment` requires explicit scalar, location, untouched and queue observations. A null location/queue means unknown. Known location data must be exactly 60 bytes and is copied
- `Recovered_ApplyResetAt5ffada()` mutates only the stated fragment. It creates the correct known location bytes and zero scalar values, preserving untouched fields and the entire immutable queue observation
- Location read methods are restricted to this block. Byte reads stop at `+0xab`; aligned DWORD reads stop at `+0xa8`. Returned snapshots are owned copies

NEW managed choices: nullable knownness, input/output ownership, exact-length/read guards, allocate the replacement location block before commit, and single-owner operation. The implementation exposes only before/after state, not intermediate instruction-level visibility across the native scalar stores. It preserves the important internal zero-fill/byte-overwrite order. It is not thread-safe and does not infer source threading behavior.

There is no constructor that silently marks missing native fields as zero, no raw-memory import of a full C++ object, and no function declaring a full NPC/Player ready. The scalar and limited 60-byte block representations are intentionally smaller than the native object. The tests' synthetic byte-store oracle is only a reference for this write set; it is never a production native-object substitute.

## Initialization prerequisites and later overwrites

[ORDERING.md](ORDERING.md) gives bounded program-point facts for the requested constructor, reset, template and Player entries. They must not be merged into one flat bag of constructor defaults:

- The pure helper can be invoked in isolation in the maintained implementation
- A future full constructor/reset must first implement its prior unknown operations. Applying this fragment alone does not establish those operations completed
- Later opaque calls could mutate fields. A directly witnessed write is a fact at its program point, not proof that the same value survives every later callback
- Template/outer-world assignment happens later and can overwrite intermediate reset state. No gameplay values are imported from worlddb or derived data

The only table-field mapping recorded here is the already proved original `npcs.txt` kind column: column 2, numeric getter default 0, narrowed to the low byte at template `+0x44`, then conditionally zero-extended into NPC `+0x15c`. No new table is consumed by this module and no template business is executed.

## Verification and reproduction

From repository root with existing .NET8 and Python3:

```sh
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
# Standalone staging, if the previously merged reader is elsewhere:
# export GS_NETWORK_VERIFIER=/path/to/repository/tools/gs_network/verify_elf.py
python tools/gs_actor_initialization/verify_elf.py
python tests/GsFoundation.ActorInitialization/test_elf_verifier.py
DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2 \
  dotnet run --project tests/GsFoundation.ActorInitialization/GsFoundation.ActorInitialization.Tests.csproj \
  -p:UseSharedCompilation=false -m:1
# Repeat with -c Release
```

Static verification is read-only by default. `--write` regenerates only the compact contract JSON; the bounded call inventory has its own fingerprint. Outputs go to root `runtime/gs-foundation/actor-initialization`; no test Main or generated obj files are under server. Python disables bytecode cache writes before loading the shared reader.

Actual results are in [evidence/validation.txt](evidence/validation.txt). The static contract checks 10 full function fingerprints, 26 instruction spans, 21 selected direct calls, `memset`'s import, and 248 first-layer call instructions in the same 10 bounded functions. Call inventory order is lexical, including conditional/exception paths, not a claim all calls execute. There is no recursive expansion into full combat/AI.

No original GS executable, native library, Lua, real credentials, session values or Player save is run/read. No worlddb or derived client data is used. Previously frozen modules and target source remain unmodified by this slice.
