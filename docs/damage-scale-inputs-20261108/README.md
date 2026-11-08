# Recovered terminal scale input callees

Two actual calculation bodies now feed DamageTerminalScale in a standalone test, replacing two arbitrary callee-result constants. The NPC attributes and configuration used by the test are still explicitly synthetic, and the incoming processed amount is not derived from the 695 Lua factor.

## 5cf9be

The original first initializes three independent local-static configuration values from setting IDs 3,4,5 (even before null NPC checks). This component accepts an explicit snapshot AFTER those initializers succeeded. It does not implement C++ guard acquisition/exception cleanup, refresh settings per hit, or assume default values. With both NPCs, it computes cached3 + source[1CF] + (source[1CD] - target[1CE]), preserving int32 wrapping after each operation. It then takes signed max with cached4 followed by signed min with cached5. If either NPC is null it returns cached3 without any attribute read or clamp.

## 5cfc74

Either NPC null returns1000 without reading flags, settings or attributes. Otherwise the first flags138 is read; only if bit200 is set is the second flags138 read. Both flagged selects settings1E then1F; otherwise1C then1D. These settings are read each call, not from the first function's cache. Next it reads source[1DB] then target[1DC], computing wrapped1000 + source - target. Signed max(lower) then min(upper) follows. Inverted bounds are preserved: result becomes upper, not an exception or reordered limits.

The IDamageScaleNpc interface is a NEW synchronous adapter boundary. Implementations must provide the corresponding real reads; the included test implementation is synthetic. No live NPC memory access or globally empty/default settings claim is made. The original receiver/this argument is unused by these bodies. The previous DamageTerminalScale owner is called in the actual sequence: first calculation, first amount write, second calculation, second amount write. It still stops before attr9B/94 and absorption, not at HP mutation.

## Source and validation

The three original byte ranges total862 bytes, extracted from the independently SHA256-verified derived ELF. 4b9eee confirms raw flags138 &200 rather than kind/class inference. Original GS is not executed. Tests exercise signed overflow, inverted bounds, null paths, conditional second flags read, exact attribute/config call ordering, all flag combinations and the composed amount1501→750 example. Real configuration loading, NPC activation and the upstream factor-to-processed-amount chain remain unresolved. No frozen runtime files or Host entry were edited.

Validation: 9657 checks passed, original120s/1024MiB/768MiB guard, 3.26s, no guard trigger. No full Host/Client build.
