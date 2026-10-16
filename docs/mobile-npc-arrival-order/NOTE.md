# NPC arrival / asynchronous movement writer contract

Driver57132 ended naturally with exit0, Debug0warnings/0errors,35checks. This is a pure client loopback TCP fixture with a synthetic protocol peer, not a production Host or Lua/GS execution. It consumes the mobile-npc-approach candidate ReachedOperation and MovementWritesCompleted/Failed interfaces and the production client networking snapshot from mobile-npc-selection-visual-next/source.

The test acquires the actual GameConnection writer semaphore, queues a genuine47 through RequestRepeatedPath, then advances the production predictor naturally to its endpoint.49 is appended behind the incomplete movement tail. The test-side public consumer-contract probe requires the exact live path/reached token and completed writer tail before calling the real TryRequestNpcMain. It does not assign a fake task/completion/token or inject client incoming packets. After releasing the real semaphore, the TCP peer observes exactly47,49,241.

Other scenarios:
- A new click clears the old reached token, while already queued old49 remains before the replacement47. Completing the writer cannot resurrect the obsolete arrival.
- An actual43 packet retires the map/movement scope. Pending movement writes cancel; a subsequent native3 FIFO marker proves no old47/49/241 preceded it.
- Real TCP EOF retires the client. The same facade reconnects to a new socket; old reached state cannot emit241, and the new socket's first marker has no old queued movement/RPC prefix.

GameConnection intentionally catches IO/cancellation and may complete the movement Task successfully after closing transport. Therefore MovementWritesFailed is not claimed to identify every IO/cancel failure. Exact live path, Connection.Connected and scope retirement gates provide the relevant protection; the fixture checks these using real43/EOF. No arbitrary throwing Task was substituted to claim a real writer error.

The test-side SendForReached probe exercises the public consumer contract. BusinessMain.MobileNpcApproach's private automatic selection/death/distance input path is statically reviewed separately and is not executed by this fixture. The Godot candidate tests belong to the approach author. No original arrival ACK or artificial waiting timer was introduced.
