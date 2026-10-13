# OriginalPlainFrame

Package-free .NET 8 console boundary tests for the existing shared/FrameCodec.cs.
Only tests and documentation are added. No production source is changed.

The project links seven complete real source files to satisfy compilation. It does
not build the entire Shared assembly or test application JSON or business semantics.
There is no WireJson shim. See ../../docs/ORIGINAL_PLAIN_FRAME_SOURCE_MAP.md for exact
source mapping, platform limits, engineering differences and reproducible commands.

source-golden.json contains 13 independently source-derived finite byte/hash vectors.
verify_source_golden.py --check checks their arithmetic without an SDK. Supply
--original-source-dir to additionally check the pinned original source fingerprints
and 27 decisive source lines. It never executes the original client.

The suite runs F01–F20 using in-memory/controlled asynchronous Streams only. F15
illustrates that a consumer must dispose an interrupted session; it does not run
GameConnection. F16–19 compose unread MemoryStream slices for source-equivalent bytes;
they do not run SendDoubleBuffer. F20 explicitly does not reassemble opcode65535.
