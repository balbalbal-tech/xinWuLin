# Explicit current-map portal walking (NEW)

The map guide now offers “步行至本图门户” for the existing negotiated 25 ↔ 8 portal pair. Opening, refreshing, or closing the guide does not start movement. The button submits one `RequestRepeatedPath` to the exact shared `MobileWalkPortal` source coordinates. It requires the negotiated multi-corner capability, a current living owner, ready geometry, and a usable navigation state. Invalid or unreachable routes are rejected; no direct-line fallback, position assignment, transfer packet, timer, or arrival callback is added.

The existing `MobilePathOperation` owns the walk. New valid manual movement replaces it, Space stops it, and existing death/scope retirement fences cancel it. No intent survives to trigger travel in the destination map. Reaching a portal uses the existing server-side radius/transition gate unchanged. A failed request keeps the guide open and shows a retry label.

This is a NEW convenience action, not a recovered original UI or original automatic travel implementation. The original portal identities, coordinates, navigation assets, movement protocol, and server transition policy are unchanged.

Focused validation: `tests/MobilePortalWalk` compiles the production networking sources and exercises both real navigation assets with a synthetic current facade and loopback transport. Checks cover negotiated capability, dead hero, transition phase, stale guide scope, exact portal route, unreachable-route rejection, manual replacement, death cancellation, exact natural endpoint, no chained operation, and retired ownership. These are not live server transition, rendered Godot UI, or end-to-end gameplay evidence. Full client build and visual/UI interaction validation remain integration checks.
