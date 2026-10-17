# Fuhu 46 mobile stage consumer

## Contract and scope

`CombatFuhuTiming` / `CombatFuhuTimingAccepted` is a NEW, default-false negotiated capability, requiring Practice and Fuhu. Client constructor `enableCombatFuhuTiming`, both launchers and strict `--mobile-combat-fuhu-timing true|false` are connected. Existing fixed 15/16/17/18-cap presets remain unchanged. Local enable alone does not admit stages. Old Fuhu peers retain their existing 195-only presentation; the other five skills retain their existing flows.

Only root46/display11046 is admitted. Original188's int is Error, not duration. Actual nonzero188 identity precedes193; exact ordered193(633ms),194(0ms),195(433ms) share caster, serial, instance, target creation and scope. Duplicate/out-of-order/wrong-duration stages are rejected before creating events. Positive176 remains the sole damage/hit-audio trigger. Original11046 has empty `soundGo` and `animIdGo`:194 plays no sound and195 does not restart the animation. The separate original missile sound `fhqgA` is not moved to194. Existing176 `bwqC` stays unchanged.

193 starts the original123-track Fuhu animation and a633ms castbar. `CombatFuhuCastbar` estimates visual progress from the received duration and the receipt's monotonic time. Elapsed time only hides the bar; it cannot release pending cast, synthesize194/195, authorize a new cast or damage. An authoritative Saved Changed state with empty PendingCastId before195 stops the chant/bar once. This is a NEW cancellation-notification adapter; it is not an implementation of original197. Normal Host completion sends194,195,176 before terminal Changed. Scope retirement/caster death clears presentation; same-creation target death does not incorrectly suppress an already-confirmed193 in the same pump. Replacement creation cannot inherit an old stage.

## Original castbar resources

`LegacyCastbar.json` preserves all seven GameObjects and original serialized components from pinned `Castbar.prefab`, including original bottom/parent placement, widgets436x48/396x26, horizontal filled foreground and text30. `SOURCE_PINS.json` closes prefab, atlas, material, texture and font GUIDs. UI_BG_1 PNG was actually retrieved and its209472 bytes/SHA verified. It is already the same asset path/hash used by the client; no new raster or placeholder is introduced. The prefab's UTM CAFETA_116.ttf and existing UTM CAFETA_77 resource are the exact same Git blob, so the adapter reuses that byte-identical alias. Existing source-font fallback behavior is unchanged.

The current SourcePrefabView adapter renders these source nodes. This is source/consumer integration, not a claim of pixel-perfect NGUI rendering. No screenshot or audio playback was validated here.

## Boundaries and validation

The existing NEW633ms server settlement adapter and existing full-key-endpoint animation clock remain. This batch does not reconstruct all original GS scheduler timings, original197 interruption,208 missile visuals or unresolved shape19 hit FX. Source stage timings do not prove GS Burst19/Wait18 is a633ms scheduler.

Prepared focused executable links actual production Networking and stage/admission code. Its admitted-world setup and incoming protocol samples are synthetic; outgoing187 uses real TCP framing. It covers capability/legacy JSON, exact parser prefix isolation,188 identity,193/194/195 order and duplicates, monotonic bar display without gameplay authorization, same-creation death, replacement, terminal cancellation and old195 flow. This is distinct from the Host author's real battle TCP fixture and from Godot rendering.

Actual integrated validation (2026-10-17):
- Production Networking consumer build: first run0 warnings/0 errors, natural exit0. Actual focused receiver/admission executable42 checks, natural exit0. Synthetic inbound samples and admitted-world fixture; actual loopback187 framing. No consumer changes were needed during this validation.
- Both actual merged production PowerShell launch functions:26 checks, natural exit0. The tested Start-MobileRepeatedLocal also includes the preceding WeaponSupply catalog/preset changes; timing flags retain independent exact parsing.
- Godot C# production build: first run0 warnings/0 errors, natural exit0, elapsed1:33.71. This compiles actual UI/source-prefab consumers; no rendered or audio-playback acceptance is claimed.
- Separate Host author's real TCP fixture83 checks, natural exit0: actual193 immediately,632ms still pending,633ms194→195→176,MP100→92,HP144 death, actual47 movement cancellation, cold old-cap195-only. Its first run exposed a Host outbound predicate silently dropping193/194; the two already-included Host leaves were minimally fixed. The second run exposed a test that checked cold target ownership before its82 arrived; the test wait was corrected, then the third fresh run passed. Those Host/test corrections are distinct from the unchanged client20 inputs.

The integrated tree preserves Catalog's four overlapping client/launcher changes. Final per-leaf SHA and four client logs are recorded in the delivery receipt; the source candidate remains unchanged.
