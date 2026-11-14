# NEW session-only click-attack skill choice

The confirmed learned-skill directory can now choose which existing single-impact skill/level is used on the next repeated click of an already selected target, or restore automatic selection. This is not an OS double-click timing contract and does not execute a skill when selected. Automatic behavior remains the prior first-compatible-slot, then first-compatible-learned-skill fallback.

An explicit preference that is incompatible with the equipped weapon fails with a reason instead of silently selecting another skill. The actual request still goes through the unchanged movement/target/resource/CanCast/server validation chain. Passive, unsupported, area-pulse and unlearned selections are not admitted as preferences. No HUD slot, cost, learning, network, persistent save or cast permission changes.

Preference stores exact book snapshot/epoch and a context key including authentication, view, map/combat epoch, character generation and movement session. Context or book changes clear it. The directory callbacks retain the existing render token and exact learned object reference. Changing preferences does not rewrite an already captured click-attack choice or sent cast; existing modal cancellation behavior is unchanged.

Pure checks execute actual Book/Directory/DefaultAttack/Preference classes with real Shared contracts. They cover original automatic selection, explicit choice, weapon mismatch without fallback, context/epoch/learned identity retirement and no pending/slot mutation. Actual Client source compilation covers both BusinessMain hooks and UI controls; no compiled application output is run. Native UI layout, focus and real input acceptance remain untested.

No dependency on held Fuhu, slot-transfer, staged map or NPC candidates. Type-check base is published04fe plus these six production sources only; later unrelated publications are not implicitly claimed covered.
