# Own-player MP snapshot integration

Baseline: `f674731181f417b128fe89a692880ddbb4f532c1`. The Client main file retains the published 603 routing and both successful NPC Auth/Leave ACK fences. Its only new change passes the existing metric-profile capability to `ProjectHero`.

The actual own-player 82 producer reads the live metric registry resources and writes signed I64 slots 5/6. The client projects these slots only in the explicit NEW metric domain: maximum 1..1,000,000 and current 0..maximum. Outside this finite domain the presentation remains unknown. This is not a general claim that the original protocol treats zero maximum as unknown.

The original GS getters read signed Attributes F/E without scaling; the cross-version GS-resource-to-mobile-slot mapping is NEW. Fresh metric resources 100/100 are an existing NEW creation policy, not an asserted original default. Remote-player packets, resource consumption and live regeneration notifications are not extended by this change.

Validation: driver 35032, natural exit 0; Debug build 0 warnings / 0 errors; 36 actual TCP checks. Initial entry, successful leave/reselection and a new TCP connection followed by actual resume/reselection all compare the real registry resource, actual persisted record, decoded 82 slots and held client presentation. Loading and retired roles remain unknown. No fixture writes resource fields or edits saves.

The build closure includes the already published 79258 BitTaskMemory failure-recovery dependency and the f674 ACK-fence dependencies. They are not republished in this batch.

Godot 4.6.3 production Debug compilation: driver 15484, natural exit 0, 0 warnings / 0 errors. Earlier concurrent attempt 37182 ended with csc process code 137 and no C# source diagnostic; its log is retained locally. The identical input succeeded in the exclusive retry. UI appearance is left for local user acceptance; no missing-resource scene test is claimed as passing.
