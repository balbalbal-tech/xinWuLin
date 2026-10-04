# Fixed shared scope and overlay

Seven existing production files and three new production files form the complete overlay. Paths are repository-relative. No other production delta is authorized. Exact hashes and the full project graph are in `production-overlay.json`.

- `server/GS/AsyncStream/KG_AsyncSocketStream.cs` (shared)
  - before: 110097d8a42604cf6ab651358b09359ab5de7d35593b7afe86af1e966185d22a
  - after: b5e893a0f015564abced43684b31d5d227bdd3d33b8407598e8823a51f962ee9
- `server/GS/AsyncStream/New_UnpublishedAsyncArena.cs` (shared)
  - before: aa83269aa23f961b6773bb19311eabac69ac5df4871ea18a4750ef9970fec930
  - after: cc19b6e62c156e1f616dd3d4597c155629855888a8bca5a9f5ed5f93565f7fc3
- `server/GS/AsyncStream/GsFoundation.AsyncStream.csproj` (shared)
  - before: 2515bbb9d338ef0698a744d5019b2a60d0bead37f35dae33b8f8f42a9b3e1bc3
  - after: 1f81c575cbfe1972c0c61876e7c6be0b44076c387ead1b7f84db37642ffb4ee8
- `server/GS/SetupSendLinuxX64/NewLinuxAcceptCandidate.cs` (shared)
  - before: 99d43562543788514494d2a4dc92090198cddfdfc38072168c9ba3c4fc18606d
  - after: 1bfef59c43aa009d7505641a38cb3febad83cef97da4a8500da0ac402c105dbc
- `server/GS/SetupSendLinuxX64/NewPinnedSystemLibc.cs` (shared)
  - before: fa4d0b69cf228514e856e3c2b587384f6ab269f3eac7f75a4d3c2a58d853c98d
  - after: c67ffd75164446293238600dd692bac7614ce70d81bc4c4d304914d03bfe53a9
- `server/GS/SetupSendLinuxX64/GsFoundation.SetupSend.LinuxX64.csproj` (shared)
  - before: 34d845ecd9f044d1013379554137e17328ae2b1657cec05ac7d10af0d9584c59
  - after: 7a98a2b240420378327686cd0a1284f7cbda658ee3e4dc50d178c9a4b3a77edc
- `server/Jianxia2.Server.csproj` (shared)
  - before: ddf00941017c1f88d2443cdfca74c06321a43c5cd91d5a49d867ceb4c0f0e752
  - after: e51491af1c660757cee895566c523cd0e9bb1315b89d9fbedf28199e64f29714
- `server/GS/AsyncStream/New_AsyncResourceSession.cs` (new)
  - before: None
  - after: 6b11ea612c463b04f68a1a7470224030da6039e1576a110c3de0db195149e7b0
- `server/GS/SetupSendLinuxX64/New_AsyncCandidateAccess.cs` (new)
  - before: None
  - after: fdce5cee0012e97289907672c9c7712eb4113364abc08e123f71f866cdee4b8e
- `server/GS/SetupSendLinuxX64/New_LinuxAsyncResourceCore.cs` (new)
  - before: None
  - after: 9311c2d44f34194c8644a0acf2280d09cce6ccaf27da40369f893738ed6216ff

The one approved test-file change is `tests/GsFoundation.AsyncStream/test_evidence.py`, before SHA-256 `e722095314cfeeb2c141de9022d93e1127f31b67f28928634bc2c5fd06b9a959`. Only its final scope assertion changes. The original before file and other six function bodies are preserved; the reversible replacement is recorded in `evidence/test-scope-migration.json`.

Main Compile exclusions grow from four directories to five, adding AsyncStream. The expected foundation DLLs are TransportBuffer, SetupPayload, SocketStartup, AsyncStream and SetupSend.LinuxX64. The existing Jianxia2.Shared reference is separate. Main unsafe remains disabled.

No production implementation calls a test getter. The internal real-owner factories and paired resource operations are separate from the fixture observations. No changes are made to Buffer/DataAlias or SendOnce method bodies. No original binary, binary package, bin/obj tree or cache belongs to the payload.
