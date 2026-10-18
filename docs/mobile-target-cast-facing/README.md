# Targeted35/36/46 cast direction

## Confirmed source and defect

Fixed `balbalbal-tech/jian2Code` commit `28a9d045635b830e32b03ef55364de13c1c4f6d8`:

- `HeroController.CastSpell` lines349–389 computes target `PositionReal` minus self, checks `Has2DAngle`, and assigns `DirectionReal` before `SendSpellCast`.
- `LocatableController.DirectionReal` lines146–173 stores the vector, clears Y and applies its look rotation.
- `GameSession.SendSpellCast` lines574–588 flushes existing movement proof and writes original187 with current position and direction. It does not send51 in this targeted-skill call chain.
- Original193/194/195 carry their own direction. Current owner and remote renderers already consume that received direction with the existing single coordinate reflection. Their actor heading ownership prevents a stationary old movement snapshot from replacing an active skill heading.

The missing part was the sender: a stationary player facing +Z with the selected monster behind at -Z sent +Z in187. Host required that vector to match the last metric movement facing, then echoed +Z in the accepted stages. Changing the renderer alone would have hidden the wrong accepted direction.

## Minimal paired change

Only current roots35/36/46 compute target-self XZ direction when constructing187. Coincident XZ retains the old legal direction; no valid direction means no submission. Serial increment and pending mutation happen only after this calculation succeeds. The existing target, owner, capability, cooldown, MP and single-pending gates remain in place.

Original187/193/194/195 vectors are three float32 values, not discrete angles. The new shared helper has no Godot or Host dependency. The bounded adapter normalizes the current planar direction; its finite, near-horizontal unit-vector check uses the existing0.01 direction tolerance. Zero, NaN, infinity, vertical or invalid-magnitude vectors are rejected.

Host keeps actual target creation/scope, fresh range, speed epoch, reported self-position and reported target-position checks. It no longer requires these three casts to face the old movement metric. It validates the received direction itself rather than recomputing an exact angle from its differently predicted positions: the existing position tolerances therefore do not introduce a new angle-equality rejection.

**NEW cast-local compatibility:** the accepted vector is carried only by this cast's presentation and its193/194/195 packets. No source evidence was found for a corresponding original GS persistent-facing write, so this patch does not change authoritative metric facing, movement paths, velocity, proof serials or speed. It adds no51. Existing197 Hero/remote pose differences are unchanged. Other skill roots retain their previous sender and Host direction gate.

## Finite validation scope

Actual first-pass results: production Networking/helper consumer build0 warnings/errors and44 checks, Host build0 warnings/errors, and Godot C# build0 warnings/errors. All four processes ended naturally with exit0. No production or fixture edits were needed during execution. The7 candidate leaves and70-project/1850-file compile closure matched before and after. This is compile/consumer evidence, not visual acceptance.

The consumer uses production Networking and codecs, real loopback187 framing, and synthetic admitted state/193/194/195 samples. It checks cardinal/diagonal/coincident/invalid directions, all three actual187 senders, unchanged movement, single pending and retired-target rejection, and direction retention through each production stage receiver. It is not a Host battle, visual rendering or an expanded combat matrix.
