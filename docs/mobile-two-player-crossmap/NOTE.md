# NEW two-player cross-map profile

Exact profile: `new-mobile-two-player-crossmap-v1`. Total admission remains two distinct accounts; each map25/8 registry has two slots. Existing two-player map25 and single-player portal profiles retain their gates.

Each selection captures its map, navigation, registry and sampler. Its sender lease captures that same registry. Sample lookups use sampler identity plus source/receiver index, avoiding equal local indices in different maps. Movement, backing validation, retirement and task diagnostics use the captured registry.

Portal intents are collected once per peer and processed serially after all region visits. The existing durable whole-transition fence and failure/recovery boundary remain. Retirement removes the old known set and captures exact observer83 deliveries; those are authorized and sent only after whole publication completes, before any subsequent target Ready can introduce remote82. Departing recipient stamp revocation keeps the existing complete-frame FIFO rule: an already started frame finishes, an unstarted obsolete stamped frame drops. No wire epoch was added; arbitrary same-GUID delayed wire packets remain indistinguishable.

Server CLI uses the exact profile above, `--mobile-map 25|8`, east `--adventure-navigation`, and west `--mobile-navigation`. The fresh save marker is the profile plus `/portal25-8-radius2-v1`. Client uses `--mobile-two-player-crossmap-v1` with ordinary and repeated flags. The paired client constructor uses `enableTwoPlayerCrossMap:true`, not both older flags.

Validation: one actual Host TCP suite with two real accounts and the paired client facade. It checks initial visibility, departure83, split-map survival, reunion82 with new creation identities, roundtrip, and two portal transactions in the same accepted frame. Controlled clock calls the production Breathe path; movement uses real C2S47 and existing navigation. The test invokes CompleteMapLoad directly, so it proves the protocol transaction, not actual scene loading or a visual portal traversal. Normal Godot compilation checks the three paired client sources; no engine or full regression campaign.

First build succeeded but execution stopped before Host startup because the isolated projection JSON was absent. The missing existing resource was copied and the final run is separately recorded. Static review also found the unpublished-transition observer authority hazard, fixed before the final successful TCP run. No legacy source/default/prototype mapping claim is added.
