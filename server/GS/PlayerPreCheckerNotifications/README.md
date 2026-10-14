# PlayerPreCheckerNotifications

Two complete native-PC notification bodies plus a thin same-memory composition
with the frozen PlayerPreCheckerSegments runner. Reuses the existing callback
memory and TaskNativeSender interfaces. Actual transport stays mandatory; no
mobile opcode mapping or Host binding is included.

Use the two finite methods directly for isolated calls, or construct
New_PlayerPreCheckerNotificationComposition with one New_PlayerSegmentMemory,
the remaining three business callbacks, the original three-call date provider,
and the existing mandatory task/queue/lifecycle providers. Use its Memory and
Segments with the unchanged PlayerLifetime and real checker binding.

See docs/player-prechecker-notifications-20261014/RECOVERY.md for source identities,
first-zero versus second-zero behavior, exact scope and retained validation.
