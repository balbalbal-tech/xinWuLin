# Local mobile login refusal feedback

## Confirmed gap
The mobile UI already consumes correlated `AuthResult`/`ActionResult` failures in `BusinessMain.MobileBootstrap` and displays `SetStatus`; character-selection notices use the existing source notice control. It is not a console-only failure. A second confirmed issue is that the automatic creation-catalog reply rebuilds the selector: `OpenSourceCharacterPage` hides the just-shown source notice, so fast local replies can erase it before the user can read it. However, `MobileSelectionSupported` collapsed the distinct-account and player-capacity guards into `mobile_bootstrap_character_unsupported`, and `BoundedMobileReason` displayed raw codes.

Exact same-account/same-character selection is an existing permitted takeover, not a refused second login. The displaced connection receives `session_replaced`, which the client turns into `mobile_session_replaced`, retires, and shows on the login page. `NewMobileReconnectState.Recoverable` excludes that reason.

## Changes
- Preserve all preceding eligibility checks, live-runtime peer filtering, exact-owner takeover check, per-peer iteration order, and capacity-one/two decisions. A pure diagnostic reducer returns the specific current-account-occupied or test-capacity reason from those existing comparisons. A conflicting exact-owner check still uses the generic unsupported code.
- `MobileSelectionSupported` returns the reason at the same rejection point; `Select` publishes the ordinary correlated failure before any `Unselect` or lease installation. Earlier/later unsupported profile guards retain their existing generic error.
- The existing bounded presentation helper translates only the three confirmed selection reasons and replaced-session reason. Unknown strings retain the previous control-character filtering and 160-character bound.
- Bind the failed selection display text to its existing catalog request ID, then restore it once after that exact confirmed catalog rebuild. Only the same facade, connection generation, authentication generation, and current highlighted character can display it; changing the highlight causes that matching reply to discard the notice. Unknown/old request IDs cannot consume the current notice. Connection retirement, a new selection request, cancellation, and catalog errors clear it; a new selection request also hides the previous visible notice; ordinary catalog requests cannot revive old text. The existing notice node is reused and no new request or automatic retry is introduced.
- Messages contain no other account names, role IDs, counts, maps, tokens, or paths. They do not claim authentication is rejected when only character selection was refused.

No permissions, capacities, save data, transport, reconnect policy, or takeover behavior are expanded. No original GS analysis or new wire fields are involved. Existing clients remain compatible with ordinary error strings.

## Validation
The first finite chain completed with ten focused production admission/display/correlated-notice checks (exit0), Host build0 warnings/0 errors (1:56.09), and Godot client build0 warnings/0 errors (1:29.26). The pure build also completed0/0. All five captured command exit files, including the actual input-lock step, are0. The1829 evaluated source/project/resource inputs across68 projects and actual ten payload leaves were rechecked after the preview interruption with no drift. No source or fixture was repaired during execution; no SDK rerun was needed to establish these existing terminal results. These checks do not establish actual Windows two-client rendering, UI pointer behavior, session takeover or fresh end-to-end TCP acceptance.

## Delivery
Independent candidate against the locally sealed `integration/mobile-dotnet-preflight`. Await the original writer sequence; this task does not publish externally.
