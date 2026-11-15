# Legacy movement read and Stop deadlines (NEW)

Base: 07d8ab548c63531ab24c3d7a688f1b9d6715e486. Two production files, no networking/keepalive changes.

- A same-owner/epoch/connection/authentication StateRequest still pending after 30 monotonic seconds retires only that exact read and its request registration. It does not establish movement authority. A retained marker blocks passive ActorObserved rereads. On the character page, explicitly clicking Enter for the same selected character requests one new read, not another character-selection command. Only successful request tracking clears the marker. Other character IDs do not trigger that read; owner retirement clears the marker. Late old replies fail existing pending/request identity checks. Outside the character page, the notice directs manual login rather than offering an unavailable retry.
- A matching legacy Stop timeout uses the existing captured-connection retirement mechanism. The notice says the stop result is unknown and asks for manual login. No Stop/Cancel resend, automatic login, or claim that the server has stopped is added. Existing Move behavior is retained; the frame ends after retirement.

Source review covered the real character-entry binding and read-only server State/Snapshot seam, plus callback retirement boundaries. This is not proof of all existing retirement callbacks.

## Actual type compilation
ReadStopClient-A: 2026-11-15T06:56:32.574354+00:00, 62.848 seconds. Complete Client: 1676 C# inputs / 1849 pinned inputs, based on the published Lifetime4 graph with only these two source overlays. No Grant draft included.

INPUTS SHA256: f6b47da3c5ed7ca42582c8e5fa1e22b33fdce8b4362e28582c6ee9feb384e782

Compiler exit 0; zero warnings/errors, 12 existing CS9258 informational diagnostics. Inputs unchanged; compiler process group empty. Output SHA256: 89b9c7a720d2a6ee19cdc50a3ff10c2aa548f0731ccf8ce9b00b8a7c99ea6db3. The output was not executed.

Not performed: native character-page interaction, actual lost State/Stop reply injection, live disconnect/reconnect, or server stop verification. These remain concentrated integration acceptance work; compilation does not establish those outcomes.
