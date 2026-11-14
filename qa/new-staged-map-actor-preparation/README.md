# NEW detached actor preparation for staged maps

This extends the already opt-in staged native-map path. Defaults and launch restrictions are unchanged. Ordinary `NewConfiguredWorldPresentation.Mount` remains byte-for-byte unchanged; ordinary callers do not request detached actor preparation.

After staged map resources are complete, the entry controller prepares one hero, NPC/entity, or grouped portal carrier per pump. The world remains detached, hidden and processing-disabled. Actor material conversion and source-closure checks occur during preparation; render-order registration and animation playback wait for attachment. Every pump rechecks the existing ticket, connection/receive generation, owner/life, map position and timeout before and after work. There is no new packet, permission or automatic retry.

Final attachment still requires the original live scene-tree body-binding checks. Those checks are not weakened to accept detached nodes. Map render registration precedes hero registration, then entity/guide registration. A body that fails final source binding uses the existing canonical fallback path; it does not acquire source-motion ownership from incomplete preparation.

Cancellation or failure disposes the preparation iterator and explicitly releases its actor-owned material overrides and newly created display rings before the staged root is freed. Borrowed model-cache/ResourceLoader meshes, textures and fonts are not manually disposed. The existing prepared map owns its documents and global preparation permit until disposal or successful transfer.

This is an item-count split, not a frame-time budget. A single model, source validation, animated entity or portal group can still take significant time. Final `AddChild`, `_Ready`, live body binding, fallback construction and admission remain concentrated. There is no native measurement, speedup claim, guarantee of eliminating stutter or guarantee of meeting the server ACK deadline.

Validation is limited to source checks, independent review and the separately recorded compile-only full Client graph. Godot/native UI, real map resources, cancellation during callbacks, server admission and performance still require final acceptance. The earlier uncommitted actor-staging files were lost; this is a new reconstruction with new evidence, not a claim that the prior candidate survived.
