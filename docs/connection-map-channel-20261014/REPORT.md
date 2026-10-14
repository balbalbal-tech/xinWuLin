# Connection/map receive dispatch boundary

## Scope and result

PASS for this bounded managed receive-dispatch change: final v3 completed 34 suite runs (17 suites × Debug/Release), all builds with zero warnings/errors; new receive suite 226 checks per configuration, existing HP admission 128 and server fixture 33 per configuration. All three targeted mutations compiled and were killed by their designated assertions. Author PDB verification matched 122 unique DLL/PDB pairs, 1040 identical copies and 766 retained physical source documents; final independent review/publication remain separate. This patch closes a narrow gap in the existing mobile decompressed profile: once transport closure becomes observable during a packet callback, the next queued packet is no longer dispatched in the old Pump. It also prevents that Pump from consuming a callback-created replacement connection. No new wire protocol, automatic reconnect, acknowledgement, replay filter or map authority is added.

Baseline is published main fa5de83e228d10a44b7104e17c1cb49b00724848. Of the prior sealed 1163 build inputs, 1161 remain byte-identical; only GameConnection.cs and MobileBootstrapClient.cs change. One new test project has two files. Prior official publication/readback and input identities are retained; this is a derived binding, not 1163 fresh network fetches.

## Source evidence

Original jian2Code Session.cs Update checks IsRunning on each loop condition. OnDisconnected immediately sets Disabled; Reset clears receive and fragment queues. KConnection.Close transitions active once and invokes OnDisconnected. RPCSession interrupts pending requests. GameSession disables MoveProver immediately and later dispatches main-thread reset/world cleanup. These are bounded source guarantees, not proof of an original wire epoch.

Original handler43 leaves the world and conditionally cleans hero movement/buffs. Handler44 loads another map or runs same-map scene preparation. Handler42 creates a fresh instance and associates the hero. The current single-map bounded profile remains intentionally narrower; this change does not implement arbitrary transfer or identify stale same-connection packets solely by matching GUIDs.

The GS local Player data-event queue is not the receive queue. Independently rechecked instruction bytes for 4e72c0 (923B) and 4cbb50 (262B) confirm the retained source identity; their typed save/removal routing and mandatory unresolved operations remain untouched. Socket closure is not represented as successful save, immediate native queue drain or business rollback.

## Failure and repair

Before the patch, facade Pump consumed notices only once at entry. Its loop only checked Phase != Failed. A background reader could observe EOF or malformed/truncated frame, cancel the connection and enqueue a closure notice while the first queued callback was running. The facade phase remained InMap, allowing a second already-queued 85 update to dispatch before next-frame cleanup.

GameConnection.TakeIncoming now checks socket ownership, cancellation and closure notice under the existing lifecycle gate, then dequeues one complete packet. It returns Empty, Packet or Closed. No callbacks, cancellation or UI operations run under this new critical section. The closed result is handled outside the gate using existing Disconnect cleanup. A previously admitted packet is allowed to finish its committed prefix; no callback rollback is claimed. Empty live queues retain their owners.

Pump captures the facade connection generation and checks it at each loop boundary. If a synchronous callback creates a replacement connection, that old invocation exits without draining the new queue or disconnecting the new owner. Facade calls remain confined to one logical main/owner thread; transport receipt/closure alone crosses worker threads.

The independent v2 review identified a second candidate defect: replacement followed by a caught callback exception could still run old Pump Fail against the new owner. V3 checks captured generation in the catch before Fail. Tests cover both InvalidOperationException and InvalidDataException, while same-owner throws still fail closed and keep AppliedMessages at zero. The prior v2 success reports are historical; final validation uses v3.

Existing direct Incoming consumers keep their API and behavior. Every current Notices producer denotes closure/failure; informational notices are not added. The new transport method does not change frame codec limits, framing, send ordering, cancellation semantics or keepalive deadlines.

## Validation limits

The explicit Host HP fixture provides the two real 85 packets used for the race tests. It is source-qualified test stimulus, not combat or a client-accessible property-write command. Current-packet prefix, next-packet rejection, retirement, same-facade replacement and unknown-packet rejection are independently asserted. Socket-only tests cover incomplete headers/payloads and subsequent FIFO frames.

The installed runtime is .NET 8.0.31. Test output retains actual TcpClient.Client/Connected and Socket.Connected getter IL plus runtime assembly location. Concurrent dispose/read trials and real EOF dispatch exercise the dispose-before-notice concern. Source comparisons are linked in PLAN; a comparison tag is not claimed to be the installed assembly identity.

No new Godot render or Windows execution claim is made by these headless tests. Existing map/creation geometry completion guards and actual HP scene/HUD validation from the published base are not replaced with synthetic visuals.

Reproduction from a full repository checkout: build tests/MobileReceiveBoundary/MobileReceiveBoundary.csproj with .NET 8, configuration Debug or Release, one MSBuild node, node reuse disabled and shared compilation disabled. Run the resulting Jianxia2.BusinessHost.Tests.dll with three arguments: repository root, maps_s.pak path and a fresh output directory. The test creates only its local isolated save fixture. The candidate validation driver also builds/runs the sixteen existing regression suites in both configurations; its logs record each command's build and run output.

The new suite's 226 checks include 128 repeated runtime getter/dispose trials and 98 other checks; this is an assertion count, not 226 distinct gameplay scenarios. Headless Host/TCP tests exercise real frame parsing and dispatch. No screenshot, full map transfer support, combat authority, Windows run or pixel-level acceptance is inferred.


## Frozen evidence

Final source snapshot is review-input-v3, manifest SHA256 2e1bb3411e764494338792f88592082d85b99a2cb378b88d31b684bae305ff31. The facade source is 2b6215af9b99bd1704c0f8b3ec1a59877681bd0302ebdbe8cb74a01dc0599c02; the regression Program.cs is a924e3aa720eeba421febb80056af3b1fd31c8e9f78ae27bc4e2348478d24994. All four final source inputs remain identical to the reviewed v3 snapshot. BUILD_INPUTS records 1165 inputs. PREIMAGE_OFFICIAL_TREE_PROOF independently recomputes the five relevant official tree objects and root links, binds both production preimages, and confirms the new test directory was absent. The 34 final logs and three mutation input snapshots are retained.

SDK work for this candidate has finished. Per coordinator instructions, no global build-server shutdown was invoked because another isolated SDK slot was active. Only this candidate's serial processes were allowed to finish. TMPDIR and CLI home are candidate-owned workspace directories. No Git or Library publication was performed.
