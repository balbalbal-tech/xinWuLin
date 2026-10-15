# Mobile transport-close reason preservation

The earlier connection-close-reason batch updated only ordinary BusinessMain. In the mobile path, GameConnection recorded the actual local transport reason, but Pump's notice/closed-queue branches called Disconnect without populating Failure. The existing mobile login message therefore displayed only the generic connection-interrupted text.

Both transport-fault branches now capture the current connection's fixed reason before the existing retirement. The same nine-code allowlist used by ordinary BusinessMain is retained: peer_closed, receive_queue_full, invalid_frame, receive_io_error, send_io_error, binary_send_io_error, path_send_io_error, connect_timeout, connect_failed. Any other state uses mobile_transport_closed. No remote text, packet content or credentials are displayed. Existing explicit local Disconnect does not manufacture a transport failure; ConnectAsync already clears Failure for a new connection.

No protocol, server close message or reconnect policy is added. TCP peer_closed does not reveal why the server closed; this improves a local diagnostic, and does not establish the reported outdoor disconnect's cause. Existing failed-packet and deadline reasons remain unchanged.

Validation:41213 naturally exited0 at2026-10-15T17:07:06Z; Debug0 warnings/errors. Eight checks use actual loopback TCP EOF for both notice and closed-queue branches, reconnect clears previous Failure, and explicit local disconnect stays reason-free. No server-business close reason or visual test is claimed.
