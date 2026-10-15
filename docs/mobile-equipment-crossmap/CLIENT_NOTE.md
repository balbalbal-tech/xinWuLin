# Equipment preview cross-map capability

NEW exact profile `new-mobile-two-player-equipment-crossmap-v1`; CLI `--mobile-equipment-crossmap-v1` with the existing ordinary/repeated flags. The new flag is exclusive with prior equipment-preview, two-player, cross-map, NPC-walk and owner-HP opt-ins. Old fixed-map equipment preview remains unchanged.

Only this mode combines the existing two-player 25/8 map contract and equipment capability. No packet layout, inventory persistence schema, or asset mapping changes. Original 43/44/45 flow is retained. The server must retire recipient eligibility and enforce existing FIFO/stamp publication ordering before 43.

43 immediately retires the old equipment state; 40/connection retirement already retire the whole map scope. Existing UI closes outside InMap and callbacks require the exact active state. Requests 98/100 are rejected until the new InMap Hero82 creates a fresh inventory/confirmed appearance snapshot from the same stored items. 44 keeps its existing complete scope retirement. Equipment packets 99/101/102/106/417 encountered during AwaitingLoad/Loading/AwaitingEnter are fully decoded and discarded in this new mode, never applied to an old or pending scope. This is a NEW finite transition admission policy, not a recovered private wire epoch. A same-GUID late packet after a new map becomes active cannot be distinguished on wire; server FIFO/lease fencing remains required.

Validation is the paired real Host/two-account TCP check and one Godot Debug compile. No rendered cross-map equipment or actual mouse interaction is claimed.

The six isolated checks invoke the actual private production packet handler with a deliberately prepared world-owner context: new capability composition, conflicting old flag rejection, three transition phases discarding an otherwise valid clearing417, and malformed417 still rejected. This is a consumer boundary check, not a fabricated server epoch or an actual TCP test. Paired Host tests separately establish real travel/lease/persistence sequencing.
