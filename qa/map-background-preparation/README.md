# NEW opt-in native-map CPU preparation

This client-only feature splits captured native-map parsing/decompression from main-thread installation. It is NEW implementation policy, not recovered original behavior. It is off by default.

## Entry and scope

Use `client.bat -BackgroundNativeMap` with the existing ordinary character-directory/manual/all31 path. PowerShell rejects this switch on the server. Only client presentation arguments receive `--new-background-native-map`; it has no value and duplicate flags are rejected. Unsupported client modes are rejected by the launch gate. There is no Inspector bypass. Modes without ordinary-life negotiation retain synchronous loading; experimental-road maps also retain their existing synchronous path. The schema24 NEW25 mode and background preparation are explicitly mutually exclusive; including both source features in a type graph does not enable their combined runtime.

## Real consumer and lifetime

Main validates the final roster page before capture. Godot FileAccess, budget checks, snapshot copying/hashing, and all Godot installation remain on the main thread. Four privately owned byte copies feed only pure parsing, decompression, bundle identity, native navigation and ground preparation in one worker. Caller JsonDocuments are never lent to the task. The result owns its documents until main-thread installation completes.

A nonqueueing process-wide permit is acquired before snapshot reads. At most one captured/in-flight/completed-unclaimed job exists, even across replacement Main instances. Retirement requests cancellation but retains the permit until the worker actually ends. Completion has one claimant or one retirement disposer. Errors are not converted into success or fallback assets.

The ticket binds transport and receive generation, local generation, catalog/population identities and object references, snapshot and navigation identities, character, nullable prior ordinary-life state, position/map epoch and final roster. It deliberately does not require WorldAdmitted before installation. Clear/exit/disconnection/changed identity retire stale work. Receives continue while gameplay ticks are gated. Only successful main-thread installation and a repeated ticket check reach the original roster ACK writer. No new requests, protocol fields, retries, travel permissions or commit semantics are introduced.

The local 100-second preparation budget starts before capture. It does not extend the server's existing 120-second roster-page ACK timeout. Synchronous capture or Godot installation can overrun the deadline: this is not a hard ACK deadline guarantee.

## Validation boundaries

See verification.json for actual compile/run outcomes, including the first pure compile failure and its correction. Pure ownership tests use constructed compressed sidecars, not source map assets. The complete recovered Client type graph includes actual Main and MapLoader, all existing QA and the official Godot source generator/API, with no private-member facades. Output is compiled only, never executed. The graph does not establish absence of C# under missing asset trees, embedded-resource completeness, or a runnable Godot build.

No Godot, Host, Main, Auth or Store runtime was run. Native rendering, real map entry, disconnect/timeout behavior against a live server, and performance remain unverified. No performance improvement is claimed. This switch remains opt-in pending that acceptance. Held resources were not fetched. The approved rebase preserves NEW25 source changes separately and does not allow the NEW25/background combined mode.

## Approved rebase
The three shared files (Main, launch options, configured launcher) are narrowly merged over NEW25, retaining its existing fields and behavior. The background flag adds explicit mutual exclusion in parser/runtime and launcher so the previously unsupported mode combination stays disabled. No mesh-cache changes are included. Final remote baseline and combined type-check are recorded separately in verification.json.
