# Player+0x268 bounded owner-association constructor

## Result

The entire normal operation `[0xadd244,0xadd278)` consists of **15 instructions, one verified memset call, and two writes**:

1. `0xadd265`: zero exactly two bytes at relative `[0,2)`
2. `0xadd272`: store the saved second argument unchanged in the QWORD at relative +8

There are **no object-field reads, owner dereferences, branches or allocation calls**. The six bytes `[2,8)` are untouched. The observed extent is 16 bytes, not a claim of the original class sizeof. All offsets outside that extent remain unknown to this slice.

`Recovered_PlayerChild268<TOwner>` holds two actual scalar bytes and reuses the unchanged `Recovered_OwnerObservation<TOwner>` representation for the owner reference. There is no shared-file edit, new factory in a shared class, fake Player, ready/authentication token, or subsequent Player-root initialization.

## Callsite and original-name limits

Static authority is the pinned GS ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.

The real Player constructor forms the arguments at `[0x4d9071,0x4d908b)`:

- RDI = Player this + `0x268`
- RSI = that same Player this identity
- `0x4d9086 -> 0xadd244`

On a valid native construction path this is the same non-null Player this, not an independently invented role or owner. The isolated callee itself does not check or dereference its second parameter, so it can also copy null. **These are different evidence layers:** the factory faithfully accepts a typed reference or explicit null; that fact is not a claim that the real Player callsite supplies null.

No exact original method/type symbol exists at `0xadd244`. Its nearest objdump annotation involving `KObjSet<KWeaponEffect>` does not establish this component's name. Maintained names remain address-qualified `Recovered_*`.

## Owned state and knowledge

- Relative bytes 0 and 1 are known zero, established by the exact two-byte memset
- Relative bytes 2 through 7 remain unknown, with no padding-wide zero fill
- Relative bytes 8 through 15 are classified `OwnerReference`; no native address or pointer-byte encoding is fabricated
- `OwnerAt08.IsKnown` is true after constructing from the concrete supplied reference, including explicit null. A known null remains distinct from the existing `Recovered_OwnerObservation.Unknown` state
- This API does not accept an unknown input observation. It never substitutes null for an unknown parameter
- `TOwner` is only the compile-time reference type. The stored identity is not proof that the referenced object is a reconstructed Player, initialized, live, authenticated or authorized
- The owner is never dereferenced, validated, compared through virtual equality, formatted, mutated or disposed. Holding a managed reference does not restore original lifetime management
- Each component owns its own scalar state and observation snapshots; different components may intentionally retain the same owner reference
- Negative-offset exceptions and defensive copies are NEW managed guards

Only this leaf is restored. Later code that reads the owner, calls Player behavior, or writes Player+0x278/+0x27c/+0x280/+0x284 is not implemented by this component. No callback reports such work as successful.

## Byte and source proof

[Contract JSON](evidence/player-child-268-contract.json) checks the complete decoded instruction/operand sequence, not only a selected call. It proves RSI is saved before memset clobbers caller registers and subsequently reloaded from its stack slot before the +8 store. No load goes through the owner parameter or existing component fields.

The verifier binds the sole import through PLT `0x44b268` and its `R_X86_64_JUMP_SLOT` relocation to `memset`. It also checks the full real callsite's two argument identities and all direct-call displacements. Both complete bounded ranges are hashed. The original executable is only read as bytes.

## Verification and unchanged dependencies

Passed in .NET 8 Release with explicitly accepted serial `-m:1`, default project references, and no dependency-root override:

- New component: **90 assertions**, covering exact values/write order, six unknown bytes, typed same-owner identity, known-null versus unknown, forbidden owner access methods, instance independence, copy mutation isolation, and guards
- Unchanged ActorSubobjects tests: **180,842 assertions**
- Complete static verifier
- **9 negative static cases**, rejecting changed memset length/value, saved owner, owner load/store, source placement/identity/call, and import binding

The manifest pins seven unchanged source/test/evidence inputs and three shared old/new hashes. The new module uses the existing owner-observation type without modifying it. [Normalized validation log](evidence/validation.txt)

The earlier unexplained parallel Restore limitation remains separate: this slice is verified using serial default-reference builds; it does not claim that ordinary parallel builds have been repaired.

## Reproduction

```sh
source "$GAME_DEV_ENV"  # trusted official-SDK environment script supplied by the task
$DOTNET build tests/GsFoundation.PlayerChild268/GsFoundation.PlayerChild268.Tests.csproj -c Release -m:1
$DOTNET run --project tests/GsFoundation.PlayerChild268/GsFoundation.PlayerChild268.Tests.csproj -c Release --no-build
python3 -B tools/gs_player_child_268/verify_elf.py --elf "$GS_ELF"
python3 -B tools/gs_player_child_268/test_static_contract.py --elf "$GS_ELF"
python3 -B tools/gs_player_child_268/check_whitelist.py --published-root "$PUBLISHED_ROOT"
```

The static scripts default to the pinned local `tools/gs_network/verify_elf.py` reader and support an explicit `--reader`. For fresh isolated validation, `prepare_isolated_validation.py --published-root "$PUBLISHED_ROOT" --output "$ISOLATED_OUTPUT"` validates every input before copying into a new/empty output under this slice's runtime directory.

Only exact whitelist files and the whitelist itself belong to delivery. Copied dependencies and runtime outputs are excluded. No target edits, shared-file edits, Git actions, original GS/native/Lua execution, worlddb/derived data, credentials, real saves, sockets or deployment were used.
