# NEW local waypoint order draft

The current-map coordinate form can record up to eight points, display their numbered order, remove the last point, and clear the list. Selecting a numbered point only fills the existing X/Z fields and disarms their previous activation. Movement still requires the existing explicit Go-to-coordinate action and its unchanged validation and dispatch path. No automatic sequence, navigation request, or transfer is added.

Points use the existing finite-number and current-map bounds checks. These checks do not establish navigation reachability; the server remains authoritative. The list belongs only to the current window construction and is cleared on rebuild, closing, map/catalog/owner change. Callbacks require the current generation, catalog identity, owner/map and live controls; field updates recheck state after synchronous callbacks.

Scope: one new LocalWaypoints partial and one hook in CoordinateWalk. No pending loading-notice, note-rename, Huogong budget or held-resource changes are included. There is no Shift-click capture, automatic execution, persistence or cross-map planning.

Verification: independent source review passed. Combined actual Client type compilation passed on 2026-11-15 at 02:03:01 UTC in 60.944 seconds: exit 0, no warnings or errors, and 12 existing CS9258 informational diagnostics. The graph combined the published integration baseline, the independent two-source journal-history selection change, and these two waypoint sources: 1,648 C# inputs and 1,819 pinned inputs. Both waypoint source hashes were checked against the actual response file and input manifest. Inputs remained unchanged and no compiler process remained. This is combined type evidence, not an isolated gameplay test.

Input manifest SHA-256: d4c6da53940ee232e78f9848cb4eb6a5e0f285b022fbce3704f5dd1bf2aae381. Output DLL SHA-256: 48bcbfb7a9ca166d9194528ef685eace08456525315c3579403d92fd61c5502d. No generated artifact was executed. Native layout, keyboard reachability and real walking have not been exercised; a successful type compile alone would not establish those behaviors.
