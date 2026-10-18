# Remote Player life compatibility refresh

Status: first local Host/Networking build passed with zero warnings/errors; all three finite actual TCP scenarios passed461 checks in total and naturally exited0. No production or fixture repair was needed during validation.

## Observed gap

A supported two-player configuration could enable lethal practice/Revive while leaving RemoteLife off. The actual committed death/revive producer called `PublishMobileRemotePlayerLife`, whose global RemoteLife early-return suppressed both negotiated171/172 and the existing legacy83/82 fallback. The next source-qualified85 sample could update HP without changing the remote Unit.IsDead flag. A dead remote player could therefore remain visibly alive until another full creation refresh.

## Narrow change

Run this existing producer whenever the actual Revive domain is enabled. Authentication still accepts RemoteLife only when its independent server flag and peer request are both enabled. Only accepted recipients receive85 then171/172. Every other currently known same-instance recipient follows the existing83 removal; its next ordinary source sample/readiness creates82 using the current actual death/health snapshot. No new lifecycle inference from HP, no direct second82 producer, and no change to root/slot/lease ownership.

The existing capacity-one remote scope, exact selection/lease/known-creation checks, FIFO writer,64-slot/1MiB limits and recovery behavior are unchanged. All payloads remain original mobile layouts. The83/82 compatibility projection and post-durable Player-life audience are explicit NEW adapters, not recovered GS death/AOI broadcasts.

## Source boundary

Fixed jian2Code GameSessionHandler:964–978 dispatches82 to SpawnGameObject and83 to DeleteGameObject. Lines1090–1159 parse171, mark the existing Unit dead and stop its path; unknown controllers are ignored. Lines1161–1181 parse172 and clear the existing Unit death flag. Only the local Hero branch of171 explicitly sets its own HP0; remote life flags are not derived from85 HP. Existing82 reconstructs current `Unit.IsDead`, while the original GS-derived source HP percentage sampler remains separately qualified. This patch changes no GS source arithmetic or send opportunity.

## Finite actual validation

The actual test entry used three fresh two-client scenarios: serverRemoteLife=false/old observer, true/old observer, and true/negotiated observer. It reused the existing real navigation,261/growth, learned35, original-formula natural retaliation death,159 Default2 revival and transparent wire capture. No injected HP, modified RNG, frozen NPC or fabricated life packet. Legacy branches require actual83 before new dead/alive82 and no171/172. Negotiated recipients retain the same creation and require85 before171/172. Own-Hero HP remains independent. This is protocol/state validation; no GUI claim.


First-build time was1:56.50. The global-off/old-peer case passed156 checks after14 natural roots; server-on/old-peer passed156 after14 roots; negotiated passed149 after13 roots. Each reached actual HP0 through original-formula retaliation and revived by original159 Default2. All old-peer83-before82 and no-171/172 assertions passed; negotiated85-before171/172 and same-creation assertions passed. All1082 locked source/dependency/resource inputs were identical after the run. The runner captured actual build and TCP process status0 in separate exit files. No Godot rebuild was required for this Host-only production change; no rendered visual acceptance is claimed.
