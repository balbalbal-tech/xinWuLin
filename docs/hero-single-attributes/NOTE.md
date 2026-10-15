# Hero single-property86/87 consumers

Original fixed jian2Code28a9d045635b830e32b03ef55364de13c1c4f6d8 GameSessionHandler998–1008 routes86/87 to ObjectProperty.LoadUpdateOneValue32/64FromPacket. ObjectProperty188–197 reads a UInt16 index and writes exactly one raw32/raw64 union. Unlike masked84/85 at168–185, the single methods do not call BoardCastAttrDataChanged. Handler registration4443–4444 confirms the opcode mapping.

The existing shared AttributeCodec already handles these exact wire forms (14/18 body bytes), but MobileBootstrapClient did not admit them. This change connects an actual consumer rather than adding another unused codec. It does not convert a single update into a masked packet, and does not emit PropertyChanged.

## Bounded implemented domain

- Existing two-player Hero attribute scope:86 slots9/10 (finite nonnegative speed/turn rawF32),87 slots3/4 (current finite health domain0..Int32.MaxValue).
- Existing owner-HP-only profile:87 slot3 only. No32 storage is synthesized and slot4 is not newly admitted in this profile.
-32-bit raw bits are written unchanged, including accepted IEEE negative zero;64-bit values retain their full raw representation within the existing supported health range. Unsupported slots, widths, ranges and nonfinite speeds reject before writes; they are not coerced to0.
- Remote Player/NPC single updates remain outside this batch. No Host, actor registry,47 movement, physics, UI or combat behavior is added.

## Ownership and ordering

Decode the complete packet with the Hero schema before effects. Require selected-world owner/full Hero GUID. In the existing two-player transition domain, valid old86/87 received while AwaitingLoad or Loading are decoded and ignored, as with existing self84/85. A malformed old packet still rejects. AwaitingEnter or missing new Hero82 is not buffered or turned into default data.

An active write requires InMap, current facade/connection/map epoch, the exact Hero projection reference and an admitted HeroCreateBody. New82 creates the next authoritative state; retired old references cannot write. Local Leaving ignores86/87 under the enabled consumer profiles along with the existing supported late-world packets. This does not identify the age of a same-connection untagged packet arriving after a new82; no wire epoch is invented.

The immutable presentation is refreshed from the new raw state after a valid write, enabling existing polling consumers to observe it without a synthetic source notification. Existing84/85 behavior is unchanged.

## Validation

Driver28766 naturally exited0 at2026-10-15T18:59:58Z. Godot-free .NET8 Debug built with0warnings/0errors and27 consumer checks passed. Tests exercise exact single-body widths; raw negative-zero32 preservation; no single-property notifications alongside a notifying85 control; strict unsupported/truncated/trailing rejection before writes; current projection refresh;43 retirement and decoded/no-apply old packets;44 fresh scope;42/82 admission; retired-state/replaced-connection rejection; and the narrower owner-HP domain.

This is an isolated production-facade consumer test using reflected setup for an admitted initial scope, followed by actual43/44/42/82/86/87 handlers. No live socket, Godot/Windows visual run, new server producer or new combat implementation is claimed. Existing official current registry/heading dependencies were used unchanged.
