# Actual Host cold integrity checks

```
bash tests/WuyingThreeHostColdTamper/run.sh CHECKOUT MAPS_PAK HOST_SNAPSHOT MODERN_LUA_DIR DOTNET_EXECUTABLE POST_K_TCP_SAVE FRESH_OUTPUT
```

The source save must contain a real three-entry Wuying v2 journal and at least one real K gas supply. Use a completed private test account fixture, never a user's live save. Eleven independent private copies cover unchanged baseline, batch2 PolicyId/Hash/FirstSequence, journal ordinal/source/removed prefix/early second/early third, forbidden old RootImpact slot and forged damage. Each copy is opened by the actual `BusinessServer` constructor. Mutations must be rejected with the exact expected validation family and the rejected copy's bytes must stay unchanged. The original save/marker must also remain byte-for-byte unchanged.

A removed impact is rejected first by the exact GasSupply owner-revision history check, before the later journal shape validator. This is intentional fail-closed validation. No mutation enters the positive TCP flow. This is an actual cold constructor matrix, not a network test. Do not ship generated save copies, account fields, binaries or map resources with this source-only test.
