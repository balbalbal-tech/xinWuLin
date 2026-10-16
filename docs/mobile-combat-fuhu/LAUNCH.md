# Fuhu launcher

MobileCombatFuhu is an explicit switch and strict JSON boolean, default false. Both endpoints receive `--mobile-combat-fuhu true`. It requires MobileCombatPractice and inherits that capability's real manual-growth/Starter261/equipment-cross-map prerequisites; it does not require Second, Field, Revive or RemoteLife. Existing capabilities remain unchanged. Start-BusinessLocal preserves the JSON setting but never activates this mobile path. Explicit PowerShell false/true overrides saved JSON.

Use the existing configured practice invocation with `-MobileCombatFuhu` on both Server and Client. The setting negotiates the actual GS46 practice consumer; it does not grant learning or resources.

## Exact dependency

Official main was read as415bd48de7316603442350bdd584f23e3fe54d10. Both official PS blobs were fetched at that pin and independently Git-blob verified: Start-BusinessLocal c45ae64331133fde8c5c031a628220582fb2a431; Start-MobileRepeatedLocal1adf62de732af0f1c1eebff3b740491353b4d4af. RemoteLife is not present at that checked official pin. This batch deliberately depends on the exact frozen mobile-player-remote-life-launch-next afterimages (before hashes in its manifest), not on a claimed already-published RemoteLife commit. Publish serially after that batch.

## Validation

Focused PowerShell check naturally exited0 with192 checks: inherited168 plus24 Fuhu checks, actual production function extraction, both endpoint pairs, strict type rejection, explicit overrides, independent Practice dependency, preservation of all prior capabilities and disabled equivalence. No SDK, native GS, server, client or scene launched. First attempt exited134 before tests because XDG_CACHE_HOME was absent and PowerShell tried a read-only default cache; rerun used isolated cache/config/home/tmp and passed. Logs remain local.
