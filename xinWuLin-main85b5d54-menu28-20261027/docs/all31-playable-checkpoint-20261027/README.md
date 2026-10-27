# 31-map playable checkpoint, 2026-10-27

This checkpoint integrates the previously tested quest1201, combat1202, guide1203, source-motion, all31-combat and all31-source-motion code overlays. It is not a claim that every original scene, NPC quest, or monster AI is restored.

## Start on Windows

1. Stop the existing client and server, then update the existing checkout with `git pull --ff-only origin main`.
2. Use the existing configured-world server and client BAT launchers. Choose menu **27** in both, which enables `-All31Combat -All31SourceMotion`.
3. This mode uses its separate All31 save/token. Do not import older incompatible profiles. Existing menu entries 1–26 remain distinct.
4. Wait for the server listening message before opening the client. See `scripts/Start-ConfiguredWorld.ps1` and its matching client menu for the actual launch arguments.

## Verified cloud scope

- 31 admitted maps: 29 native scenes and two explicitly NEW point-road maps (168,170).
- Source populations: 748 NPCs, 6097 monster placements; 6088 eligible combat candidates, 9 protected/read-only entries.
- Full 31-map travel was tested through the NEW four-seas guide, not through all 78 original portals. Separate bounded original-portal travel evidence exists for 22:272 → 36:307 → 22 only.
- Quest1201, combat quest1202 and NEW landmark-confirmation quest1203 award 70+200+650 = 920 experience once. This does not enable all 844 source quest definitions.
- NEW combat balancing remains HP100, damage25, range1.5, cooldown750ms and source-gated respawn; original AI/player-damage semantics are not claimed.
- Source attack/hurt/death animation channels, receipt target-facing and actual AnimationFinished ordering were checked.
- Final accepted all31-motion run: `20261026T234636Z`, 21,584 checks across fresh and actual Host restart; 31 maps, 920 earned XP, and fourth target HP75 preserved.
- Production runtime manifest: `0373a83ea90d020e351a8ac63d76b1b372c88a8224334aa1b6b5ff5eb0649368`.
- Client assembly SHA256: `f3753bdcfb835724cbb8e97c04ad3c91b881e605ac4225c946c40cfe4e5dfbd5`.
- Windows execution and GPU pixel acceptance have NOT been performed in this checkpoint.

## Plaintext delivery

At the owner's request, newly delivered configuration and test evidence are plain UTF-8 JSON/JSONL, not `.gz`. Historical records retain their original hash statements. A separately pinned conversion bridge documents exact decompression and reader adaptations. Existing gzip dependencies already in the baseline repository are not silently renamed.

Large historical test records may follow the initial playable-code commit. Their absence from an intermediate commit is not an engine result or an assertion that the whole evidence publication is finished.

## Not included

The separately tested schema5 manual-level feature and its new combined motion candidate are not enabled by this checkpoint. Additional generic quests1267–1269 are still separate candidates, not production admissions. Original-map resource gaps and source portal effect identity gaps remain unresolved.
