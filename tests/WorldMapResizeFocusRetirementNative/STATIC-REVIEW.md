# Static lifecycle review, awaiting fixed01 runtime

The first attempt did not reach Godot: Probe line35 passed the long notification constant to an int method. The original source/pins/scripts/logs are preserved under first-01-snapshot. The only Probe correction is checked conversion; no production correction has been applied.

The hypothesized stale hold is specifically resize bookkeeping, not point walking or map panning. ConfiguredWorldMapView.PointWalk.cs already handles ApplicationFocusOut and WMWindowFocusOut by incrementing the shared location generation; MapPan observes this generation and cancels old drags. This is existing protection and is not a new defect.

In ConfiguredWorldMapView.cs, Enter/KpEnter/Space/Tab presses add keys to _resizeKeys. Only a matching release removes one key, or ClearWindow clears all. A mouse release or motion refreshes the mouse mask but cannot retire a stale key/touch hold. QueuePendingResize checks all three hold collections after focus/popup checks. Thus a pending passive resize cannot finish while an unmatched recorded key remains. The same code intentionally protects an ongoing held-key/button/touch interaction; any eventual repair must retain normal in-focus hold protection, generation fencing, and focus/popup deferral.

Close, owner change, catalog rebuild and explicit new selection clear the old window/hold state, so this is not asserted to persist across reopened windows. Neither focus-in nor unrelated notifications currently changes resize state. A potential minimal repair would retire the hold bookkeeping on either deactivation notification and invoke the existing deferred pending-resize gate, not bypass its focus or popup checks. This remains a proposal until actual baseline results.

Installed Godot4.6.3 Release GodotSharp.xml states ApplicationFocusOut is application deactivation on desktop/mobile; WMWindowFocusOut is ancestor-window deactivation including switching windows in the same engine. The XML does NOT guarantee whether key releases are delivered after deactivation. The fixture deliberately supplies the no-release condition and injects Node.Notification; it cannot establish OS input delivery behavior.

If baseline confirms, further distinct regression cases should retain held-key protection without focus loss; normal key-up completion; both notification variants; unrelated and repeated notifications; close/reopen retirement; query preservation; and zero movement/NPC/portal requests. No full Main, server, OS focus switching or rendered-pixel acceptance is implied.
