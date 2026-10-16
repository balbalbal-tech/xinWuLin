# Release retired NPC completion waits at acknowledged lifecycle boundaries

Base: d8e06cabd95c6472fe80ec336e231a74357b8551, including the existing603 client demultiplexer. Two production files only; no protocol, server, native, or timeout changes.

## Actual fault

A pending NPC241 can have its response41 queued behind the real Host writer barrier. Logout or CharacterLeave revokes the selected actor authority. The writer correctly drops the old41, but the client retains `_retiredDialogueAwaitingCompletion` forever. Reauthenticating and selecting again on the same connection did not release it, so every new241 returned false.

The first proposed direct InMap AuthResume scenario was rejected by the actual presentation client admission rule. That path is not claimed reproduced. The corrected actual sequence is pending241 -> Logout ACK -> AuthLogin ACK -> select/Ready; CharacterLeave ACK -> select/Ready is independently covered.

## Minimal change

After a correlated, profile/capability-validated successful AuthResult has retired the old scope, release only the retired NPC completion wait. Do the same after a correlated successful CharacterLeave ACK. Keep retired sequence and obsolete-menu window, and leave dialogue contents/owner retired. Do not release on a request being sent, generation changes, ordinary timeout, failed authentication, or generic RetireScope. Successful Logout alone does not release it; the following successful authentication does.

Both ACKs are real FIFO boundaries. Host Unselect revokes selection authority before enqueueing the corresponding ACK; successful authentication additionally retires session replies. The single writer awaits each frame. Old actor frames either finish before the ACK or fail the captured selection/session/ticket checks before write start. Thus no old unsequenced menu tail can cross the ACK. This does not establish a new arbitrary-menu sequence protocol.

## Actual verification

- Driver25615: production Debug0/0; first fixture failed at the real InMap Resume admission gate. Retained as a corrected test assumption, not as the target reproduction.
- Driver32282: unchanged official two-file before image, Debug0/0, natural134. Actual Logout, failed/successful AuthLogin, select and Ready completed; assertion that a fresh241 could start failed exactly because the old completion fence remained.
- Driver16944: patched two files, Debug0 warnings/0 errors, natural0, FINALPASS27. Actual TCP/Host writer barrier, Logout/AuthLogin and CharacterLeave, new selection/45/Ready, and new241/41 all exercised. Timeout and request initiation still refuse new241. Failed authentication was actually returned as failure; its lack of a clearing call is additionally statically verified. Fresh241 intentionally returns the real out-of-range admission response, sufficient to prove the restored request/completion route without inventing NPC proximity or gameplay.

No native rebuild was required. The test tree copies the measured603 dependency tree, and uses the existing82195 native libraries. BUILD_INPUTS_FIXED.json and ACTUAL_OUTPUTS.json are local exact input/output evidence. The two production files and three fixture files in this overlay exactly match16944 inputs. No Godot build is claimed.

Ordinary map-transition fence release is outside this patch. Timeout-only stale unsequenced-menu protection remains intact.
