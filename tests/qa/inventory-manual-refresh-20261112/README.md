# Manual refresh scheduling after equipment settlement

8 cases /27 assertions completed with console exit0 after independent static artifact validation. Zero production changes. This closes the scheduling-sink boundary left by the separate equipment receipt and Dispatcher suites; it does not repeat their behavior or turn their evidence into a full client run.

Ten exact current component methods are embedded in ExactMethods.cs: RequestRefresh, TryRead, Receive, Send, Invalidate, CloseVisual, AuthenticateTrainingEquipment, Confirm, Cancel and Reason. The real full Manual state and repository UI DTO/viewmodel source are dependencies. The viewmodel itself is not instantiated by this fixture. Method byte offsets, line spans and hashes are in dependencies.json.

Official full sources were checked at5fb1c470e2ecc84268ced879b729c42c7be54f76. The component matched its earlier accepted version. The actual state includes receive-time Confirm expiry/unknown-result handling, and the actual UI model has the corrected training-damage schema. Older local state/UI copies were rejected as source authority; the actual compiled versions match the official blobs.

## What ran

- Multiple refresh flags coalesce into one real-state Read.
- Refresh during an outstanding read preserves one follow-up.
- Focus and issue permission gates defer without losing refresh.
- Visible panel prevents background read until closed.
- Real foreground Open prevents a Read until its rejection settles.
- Queued refresh uses current entry coordinates when issued.
- Null context defers the request.
- Reauthentication retires old request/flag and accepts the new owner's correlated read.

Per-case counts5/3/3/2/4/3/2/5 sum to27. RequestRefresh itself only sets a flag. The recorded sender receives real request objects but is a synchronous completed-task double; its calls are not actual network packets.

## Limits

Schema14 training-equipment ledger only. Sender, panel, metadata/text surfaces, focus and current context are doubles. The test does not invoke actual Godot Control/HUD, _Process, OS focus notifications, GameConnection/Host/Store, full Main or schema22. The metadata check is a dictionary projection, not visible rendered HUD evidence. Replies are synthetic typed ledger data validated by the real state, not proof of server persistence. No production bug was presumed or fixed for this QA.

## Reproduction inputs

Compile the four included sources plus the two current production dependencies in dependencies.json. Do not include the full Manual Control class beside ExactMethods. Actual direct Roslyn build used SDK8.0.428/runtime8.0.34,164 references (163framework plus Jianxia2.Shared), target exe/C#12/nullable/deterministic/portable PDB/embedded SHA256 source/TRACE/optimize disabled and explicit nostdlib/noconfig. Its new private ManualRefresh.InputIdentity binds source/reference/argv bytes. Both six PDB documents and six embedded sources matched; the dedicated console-reference identity gate checked192 tiny throw-null methods. One fixture CS0414 warning for suppress is retained.

Run an independently built/validated artifact with dotnet exec --fx-version 8.0.34 --roll-forward Disable. This is a dependency recipe, not a bundled portable build or a claim ordinary project MSBuild/fullClient ran. No internal guards, binaries, private workspace paths or large resources are included. result.json and case-output.txt retain exact narrow actual evidence. Earlier failed compile windows elsewhere remain unchanged.
