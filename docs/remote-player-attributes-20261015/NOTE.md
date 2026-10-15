# Remote Player84/85 bounded consumer

Base: main4d6796fe, following the two-player receiver. Only the exact `new-mobile-two-player-repeated-v1` remote scope receives these updates. The owner Hero is explicitly rejected by this remote path; its existing owner-specific mechanisms are unchanged. Creature routing and widths remain separate.

Fixed jian2Code ObjectProperty.InitBuffer72–76: Player/Hero38 I32 +80 I64; Handler978–995 looks up the full GUID.84 has GUID8 +5 mask bytes +ascending I32 raw values;85 has GUID8 +10 mask bytes +ascending I64 raw values. Unit880–892 reinterprets slots9/10 as F32 speed/turn speed, while Unit49/51 reads I64 HP/MaxHP slots3/4. The codec already implements the exact widths and slot ordering.

NEW limited admission: only84 slots9/10 and85 slots3/4. Unsupported mask bits, including padding, reject the whole packet. F32 must be finite/nonnegative; HP/MaxHP must be nonnegative and fit int32. Complete decoding and all mask/value validation precede a single registry apply. Unknown GUID is a complete-decode noop, stricter than the source's lookup-first early return. No object is created by an attribute update. Empty masks remain no-op updates.

Raw speed bits are preserved. Active PlayerNav movement reads the new slot9 on its next advance; current47/48 correction timing is unchanged, and an existing49 smooth stop retains its captured speed. Slot10 is stored, but this explicit profile's NEW instant-turn policy still bypasses rate interpolation; no original CharPrototype binding is claimed. Remote82 now accepts finite nonnegative current9/10 values rather than assuming initial4/0 forever. Both first discovery and same-entry refresh can carry actual runtime values; refresh clears overlays. Servers must encode the actual current snapshot, not reset to an initializer.

HP changes do not infer Dead. No health bar, damage, combat, Unity property broadcasts, ResetIcon or REFRESH_PK_MODE effects are implemented. ExistingEntry/CreationIdentity remain unchanged;83 and scope retirement clear the objects,82 refresh replaces property state.43 retains the old scope,44/EOF/leave retire it. No wirecreation field exists to distinguish a delayed same-GUID packet after recreation.

This is an independently useful receiver only. A server producer for these remote absolute HP values has not been connected or claimed. GS observer HP-ratio evidence must not be relabeled as this absolute85 source.

Validation: single Debug console build0 warnings/errors;19 targeted component checks PASS; session15271 natural exit0,2026-10-15T10:30:45Z. Includes exact widths, active speed change, invalid second value/no partial apply, unsupported/padding masks, malformed tails, Hero rejection, unknown GUID, refresh current values and deletion/recreation. No new Godot/visual campaign; no server end-to-end attribute claim.
