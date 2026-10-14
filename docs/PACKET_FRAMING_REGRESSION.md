# TCP receive framing regression

This change adds tests only. Static inspection did not identify a reproducible receive-framing defect, so it does not claim a production fix.

`tests/PacketFraming` compiles the real `GameConnection` and references the production shared library. It uses loopback TCP sockets, never starts GS, and does not infer new business admission or recovery rules.

Coverage:

- Every incomplete prefix of a 23-byte frame, including inside both length/opcode fields and the body. A transparent observing stream confirms the prefix was actually read before the remainder is sent; separate writes alone are not evidence of TCP fragmentation.
- Three frames in a single write, exact opcode/body order, and clean EOF at the next frame boundary.
- Inclusive ordinary frame limits: zero and 65531-byte payloads, 65535-byte encoded size, oversize encode rejection, and incoming declared lengths 0–3 rejection.
- EOF at every incomplete offset of a representative frame. Only EOF before the first byte yields null; other EOF positions throw EndOfStreamException.
- Real GameConnection replacement after partial length, partial opcode, or partial body, both before and after remote EOF. Old queued complete packets are cleared, incomplete prefixes cannot become new-connection bytes, and new frames survive old read-loop shutdown.
- Coalesced receive pressure closes at the existing 512-packet bound without reordering accepted frames.

Scope: this tests ordinary transport framing, not application fragmentation/reassembly. Opcode 65535 is used only to check the transport's unrestricted ushort field; the test does not claim it is an ordinary application opcode. Existing `OriginalFragmentReceiver` remains a separate explicitly admitted receive core. The 65531 ordinary body ceiling agrees with `jian2Code` Session.cs:188's fragment-body boundary; no original timeout, retry, packet resynchronization, or gameplay rule is introduced here.

Run from the repository root with .NET 8:

    dotnet run --project tests/PacketFraming/PacketFraming.csproj -c Release

For an isolated overlay, pass an absolute `-p:SourceRoot=<source-tree>` and an external `--artifacts-path <output-root>`. SourceRoot must contain the intended shared library and final GameConnection version, or pass `-p:GameConnectionSource=<final-file>` to test a frozen connection overlay. Debug and Release each passed 649 assertions, including 512 per-packet FIFO checks; Release also passed ten consecutive extra runs. See `packet-framing-20261014/TEST_EVIDENCE.json` and accompanying logs. Test evidence records the exact inputs; a later production change should rerun the test.

Final validation uses GameConnection SHA256 `62b8e7d0e2c608065de94b292644926c5ed22cbfc70e7250ceeaf3777748cc71`, including the close-before-writer-release fix for JSON, binary and path sends. The earlier f5106a7a candidate was rejected by independent review and is not the final validation dependency. Debug/Release and the ten additional Release runs were rerun against this final input. The evidence contains the actual commands, direct source paths and output DLL hashes.
