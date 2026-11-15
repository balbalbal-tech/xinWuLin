# NEW ordinary same-map text chat

The ordinary adventure HUD has an explicit **同图聊天 NEW** entry. Enter or Send submits one plain-text message. This is an ephemeral NEW feature for ready ordinary characters on GS 100/204, not restored original chat, world/private/party chat, or durable history. It does not require learning 35 and does not change combat, money, items, saves, or movement.

The server derives sender identity and routes only to eligible authenticated selected characters on the same authoritative GS map. Each line carries the recipient's own character generation, movement session and travel epoch. Ordinary position/HP/inventory revisions do not change chat scope. Loading, retired scopes and global cold-recovery faults cannot send into an old audience. New chat protocol 2470–2472 requires updating both Client and Server; old 1300/1301 are untouched.

Messages allow 1–160 Unicode scalars, strict UTF-8 up to 640 bytes, and encoded requests/lines up to 4096 bytes. Controls, multiline text, invalid surrogates and bidi override/isolate characters are rejected; text is never silently normalized. Names are server-derived. A previously valid stored name unsafe for this single-line display becomes `角色#ID` only in chat; the stored name is unchanged. The UI is plain text, with at most 100 lines/64 KiB held locally.

A same-session accepted-sequence high-water prevents an older sequence from rebroadcasting even after ordinary reply-cache eviction. Only the last exact accepted submission can repeat its ACK. Closing the panel does not reset sequence/dedup state. Per-connection and per-character buckets allow a burst of 3 and replenish 1 every 2 seconds; a Host bucket permits 8 burst/4 per second, with 4096 character-bucket hard cap and conservative eviction. Existing 16-peer admission and normal outbound queue/owner/session/recovery limits remain.

“服务器已接纳” means admission, not that every recipient displayed the message. No optimistic successful history is shown. Failed/unknown sends are not automatically resent; another explicit submit is a new message. Reconnect/server restart do not promise durable exactly-once delivery. No chat history is written to gameplay storage.

## Launch scope

The default [server.bat](../../server.bat) / [client.bat](../../client.bat) route is Configured, not this ordinary chat. Their explicit `ordinary` branch selects [Run-BusinessServer.ps1](../../scripts/Run-BusinessServer.ps1) / [Run-BusinessClient.ps1](../../scripts/Run-BusinessClient.ps1) and the Business client scene. It retains the existing required Maps, NativeLibrary and separate absolute SaveDirectory on the server, and Godot path on the client; do not reuse or relabel the Configured save domain. GS 204 still requires the existing Shaolin-travel option and gameplay admission. Keep Quest 294/295 disabled; they are not needed for this chat. Chat adds no launch flag. These entry points were source-reviewed, not launched or accepted through a real two-client/native test.

## Verification
Shared, Online and Client type compilation succeeded using the actual production candidates. A small direct-csc program ran 8 groups against the real Shared DTO/boundary and WireJson: Unicode/control/length, required fields, scope and worst escaped emoji framing. It is not a Host rate-limit, broadcast, persistence or two-client network test. Client compilation succeeded; source reviews covered the final authentication-error and UI-retirement fixes.

`tests/OrdinaryMapChatBoundaryChecks` contains the exact check program and a small project referencing the real Shared project. The project-form restore/build/run has not been exercised; the observed execution used a bounded direct-csc graph. No Client, Host, Store, socket or native UI was run. Source reviews do not prove actual IME/focus, two-player delivery, or travel/network timing.

### Recorded checks

- Shared csc: exit 0, 2026-11-15T13:58:31.456149+00:00, 8.647s, 460 stable pins and empty compiler process group. INPUTS `fe396a25dba36e2f73643dd4bee66978dec82c9aa377ef747c042a0cca9c2dab`; DLL `1386fa55e84a18922bc787e984d4c26c389094bb35fc91d2928287cc74d6a2b8` (not executed).
- Online csc: exit 0, 2026-11-15T14:02:57.716203+00:00, 34.088s, 1246 stable pins and empty compiler process group. INPUTS `1e6dca012c1e42c504b49ad57efd6bdccb393f26594b6a3dfd3076549688bc97`; DLL `0b4904285026f5e569fef85e5c36f0c7e062d95ebcdd877d864124ce9728dada` (not executed).
- Client csc: exit 0, 2026-11-15T14:07:37.977606+00:00, 63.271s, 1866 stable pins and empty compiler process group. INPUTS `0597a05254b43e888f4f8a5f02805f3cc7ece8217d6e6d34185cfaa0e6c68480`; DLL `cd26e5d4e15292d39567560ec3b2f1dbdd27871640495e1b35908271afde0ecb` (not executed).
- Pure boundary check: compile/check exit 0, 2026-11-15T14:01:37.005812+00:00, 1.033s, 172 stable pins, both process groups empty; INPUTS `452290f6b864d41297b5ae2d908e4fb71c596dc581e1eb7569572ab134e96162`; check DLL `98475e52a2773d9dd520b31c8eb8f8494432efd92291f290fe046b316b3bf4c4`. Only this small program ran.

The eight-group direct-csc pure check used the exact included Program and the compiled Shared assembly. Its actual RESULT and input pins were verified during publication review; it did not load any application assembly.
