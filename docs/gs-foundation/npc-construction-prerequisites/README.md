# NPC child +0x1058: complete constructor and reuse resets

This slice completely implements the three-function pure write closure of `0x5f0830`, the constructor called for NPC child `+0x1058`. It does not wait for or claim completion of the other eight child constructors. Their bounded dependency inventory is in [PREREQUISITES.md](PREREQUISITES.md).

The original child type/method names are not established by exact symbols. The implementation is `Recovered_NpcChild1058` in namespace `Jianxia2.Server.GS.Actors`, project `server/GS/NpcConstructionPrerequisites/GsFoundation.NpcConstructionPrerequisites.csproj`.

## Actual source operations

All offsets below are relative to this child.

Constructor `0x5f0830`:

1. BYTE `+0 = 0`
2. DWORD `+0xa0 = 0`
3. Call `0x5f0a9a`: DWORD `+0xb8 = 0`, then BYTE `+0xbc = 0`
4. Call `0x5f086c`, in exact source order:
   - BYTE `+0 = 0`, BYTE `+0x50 = 0`
   - DWORD `+0xa0 = 0`, `+0xa4 = 0`, **`+0xb4 = 0`**, `+0xa8 = 0`, `+0xac = 0`, `+0xb0 = 0`

These functions have no other calls, native allocation, owner lookup, table read, script callback or business dispatch. The duplicate first-byte / `+0xa0` writes and the unusual `+0xb4` ordering are preserved.

NPC construction invokes the constructor at `0x5a8ffa` with `this+0x1058`. Later full NPC reset invokes **only `0x5f086c`**, at `0x5a9f18`, on that same child. This helper does not write `+0xb8` or `+0xbc`: their observed contents, including unknown status, must survive that helper. This is not a claim that every other operation in full NPC reset preserves them.

The separate `0x5f0a9a` helper does not clear the two first bytes or the other six DWORDs. Replacing either reset with the full constructor would change source behavior.

## Buffer tails and knownness

The constructor's union of writes is exactly **31 bytes**. Within the represented prefix, bytes `+1..+0x4f` and `+0x51..+0x9f` (79 bytes each) are untouched. Only the first byte at each of the two byte-region starts is cleared. No string encoding, business name or hidden full-buffer clear is inferred.

The managed class stores an owned nullable-byte observation prefix of length **`0xbd` = 189**, the minimum range through the last witnessed write at `+0xbc`. This is **not** a recovered native `sizeof`, nor the distance to the next NPC child. Fields beyond the represented prefix remain outside the API.

- `Recovered_ConstructAt5f0830(priorByteObservations = null)` creates fresh local state and performs the complete constructor operation
- Missing observations stay unknown except where the source writes zero
- Supplied observations are copied, preserving every untouched byte
- `Recovered_ResetAt5f086c()` and `Recovered_ResetAt5f0a9a()` implement their independent, exact reuse semantics
- `Recovered_FromByteObservations()` is an explicit NEW observation adapter, not native construction, identity validation or proof the surrounding actor exists
- `Recovered_CopyByteObservations()` returns an owned snapshot
- Byte reads are bounded to the represented prefix; raw DWORD reads expose only the seven source scalar offsets and require all four bytes to be known

NEW boundaries: exact input extent, null/bounds guards, per-byte nullable knownness, owned buffers, little-endian raw observation assembly and single-owner usage. No thread-safety or native instruction-level atomicity is promised. No native pointer, vtable or whole-actor memory image is imported.

## Composition boundary

The previously completed Core/Character constructor module is retained rather than duplicated. This child can be held separately and later composed with it only after the remaining NPC prerequisites are closed. This slice neither constructs a fake parent nor skips the preceding attribute / other child operations.

No `KNpc complete`, attribute-complete, pool-materialized, identity-granted or heartbeat-ready API exists. The original command FIFO remains its own previously verified component.

## Verification

From repository root with the existing .NET8 SDK and Python3:

```sh
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
# Only in standalone staging if the shared reader is in another checkout:
# export GS_NETWORK_VERIFIER=/path/to/repository/tools/gs_network/verify_elf.py
python tools/gs_npc_construction_prerequisites/verify_elf.py
python tests/GsFoundation.NpcConstructionPrerequisites/test_elf_verifier.py
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
for configuration in Debug Release; do
  dotnet build tests/GsFoundation.NpcConstructionPrerequisites/GsFoundation.NpcConstructionPrerequisites.Tests.csproj \
    -c "$configuration" -p:UseSharedCompilation=false -m:1 --verbosity quiet
  dotnet "runtime/gs-foundation/npc-construction-prerequisites/bin/tests/$configuration/net8.0/GsFoundation.NpcConstructionPrerequisites.Tests.dll"
done
```

Outputs remain under root runtime; tests are outside server, and the module contains no Main. Default static verification is read-only; `--write` regenerates only compact evidence JSON. Python bytecode writes are disabled.

Static verification checks nine full function fingerprints, one explicitly bounded attribute-constructor normal prefix, twelve instruction spans, 33 call instructions and all nine NPC child offsets/calls. Only the selected child1058 three-function closure is claimed complete in this slice. Tests cover mixed unknown bytes, preserved tail/state values, constructor versus reuse, exact DWORD assembly, bounds, ownership, repetition and 2,000 seeded byte-level oracle cases.

Actual results: [validation.txt](evidence/validation.txt); source/integration provenance: [source-manifest.json](evidence/source-manifest.json).

No original GS/native library/Lua is run. No worlddb/derived client data, real credentials, player saves, socket or deployment is used. Target source and previous frozen slices remain unchanged.
