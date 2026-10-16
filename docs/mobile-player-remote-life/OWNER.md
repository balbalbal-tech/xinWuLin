# NEW same-instance remote Player life publication

Verified driver56819: natural exit0, Debug0 warnings/errors, two actual dual-peer TCP scenarios154+151=305checks. All992 build inputs unchanged. New-cap same-creation85→171/172 and older observer83→dead82 /83→alive82 passed; observer ownHP100 and connection remained live. Depends on the actual typed Player death/revive batch; does not alter its current inputs. Source/read-only analysis and exact input pins are in `mobile-player-remote-life-study`.

The source mobile171/172 handlers target generic UnitController, including remote Player, and stop its path/install or clear dead state. Current actual remote projection and ActorView already consume Dead. A dedicated negotiated `CombatRemoteLifeAccepted` identifies the new receiver and requires the own-revive capability; earlier own-revive clients are not assumed to support remote life.

After Store durable transition and exact core Apply, Host calls:
- death: `PublishMobileRemotePlayerLife(peer,true,killer,"无赖")` after its existing own-life publication;
- revive: `PublishMobileRemotePlayerLife(peer,false)` after own HP85/172.

When EnableCombatRemoteLife is false, the leaf returns before any publication and retains the previous own-only behavior. When enabled, the leaf validates source lease, actual typed marker/HP/max100, actual idle position owner and persistent HP. It uses the existing ReadyRemoteRecipient/same Instance/exact KnownPlayers mapping. New observers receive Player ratio85 (0/100 or50/100), followed by171/172 through their current scope-bound writer. No new periodic sender or distance/AOI rule is introduced. Any validation or enqueue exception after entry into this already-committed publication triggers the existing global recovery boundary before rethrow, so outer request catches cannot misreport it as an ordinary unexecuted refusal. A normal closing recipient still follows existing SendMobile behavior. Original packets have no target creation epoch; no stronger wire guarantee is claimed.

All older observers, including own-revive-only clients, instead receive83 and have only this source's KnownPlayers entry removed. The next actual existing region sample/readiness producer sends fresh82 from current source state. This retires and recreates the observer's display object only. The server Player root, lease, slot and selection do not change; this is not server respawn. Other known Players and the source's own observed set are untouched. If the source leaves before another sample, the already-retired display remains absent correctly.

Existing periodic source ratio85 remains authoritative and unchanged. Initial/reentry82 already carries actual IsDead and current ratio. Tests must separately prove new-cap same-creation171/172 and old-cap83→new82, with source root identity unchanged in both cases.
