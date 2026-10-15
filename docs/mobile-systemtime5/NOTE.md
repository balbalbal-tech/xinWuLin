# Original S2C5 connection metadata consumer

Fixed jian2Code28a9d045635b830e32b03ef55364de13c1c4f6d8 GameSessionHandler357–363/4390: opcode5 reads signedI32 timezone, then signedI64 server-start time. AppTime63–82 interprets timezone in seconds, display offset as negated timezone, start time in Unix seconds; it derives StartServerDayTime = st - (st - tz) % 86400. This is C# signed remainder, not mathematical floor. Original negation of timezone occurs in I32 before conversion to long ticks; the consumer preserves unchecked arithmetic, including extreme signed values. It does not invent a valid DateTimeOffset outside the runtime display range.

Shared MobileClockCodec already implements this exact12-byte payload with complete/end validation, so no duplicate codec was added. The existing EnableNativeClock capability now receives5 and stores raw metadata and derived original day/offset values in the existing connection clock. Decode completes before any write. Replacement5 overwrites the metadata. The packet does not acknowledge3, update4's measured latency/Unix-millisecond offset, or initialize6's independent MoveProver system-millisecond anchor. GS native0x60 is not mapped to5.

Original AppTime is an application singleton; connection-generation ownership and clearing on disconnect/rebind are explicit NEW isolation policy. Existing43/44/map retirement does not clear this connection state. No UI clock/date feature, server sender or sending schedule is added; original server producer timing is not yet connected.

Validation is one small console build with actual facade handler/state calls and strict codec golden bytes. These checks do not claim an actual server5 transmission or rendered date UI.

Driver29928 naturally exited0: console Debug0 warnings/errors and12 checks passed. No Godot or server5 runtime was required or claimed.
