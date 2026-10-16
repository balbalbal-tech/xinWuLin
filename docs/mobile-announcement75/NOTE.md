# Mobile75 server announcement subset

Original jian2Code `GameSessionHandler.HandleDesignMessage` (832–879; handler75 assignment at4433) reads signed byte channel, UInt32 flags, then String16 text. `NetBuffer`255–265 supplies UInt16 byte length and UTF-8 decoding. `ChatDef.ChannelType.tServer` is1. Channel1 adds a server chat cache entry; flags0 requests none of the scrolling, modal, bubble, dialogue or format-twice behaviors.

This batch exposes `MobileWorldCodec.EncodeSystemAnnouncement(string)` and `DecodeSystemAnnouncement(Packet)`. Only nonempty, NUL-free plain text with channel1/flags0 is admitted. Other channel/flag combinations can be valid in the original client but remain unsupported by this finite receiver. Formatting arguments and trailing payload are not silently discarded. UTF-8 is decoded strictly; byte limits, String16 length and complete-payload consumption are checked. These safety checks are explicit reconstruction boundaries, not claims that every original malformed input was rejected identically.

The production facade handles75 in the existing connection FIFO before world/map-specific dispatch. `SystemAnnouncements` returns an immutable snapshot. The NEW bounded retention keeps the latest64 entries in order, belongs to the current connection generation, and is inaccessible after failure/disconnect; a new connection starts empty. Map and authentication phases do not create a separate copy or persist announcements. No UI is added, and no PC3D packet, NPC RPC sequence or Player identity is repurposed.

The source channel1/flags0 behavior supports the finite server announcement sender. GS CP936 bytes must first be decoded by that sender; this mobile codec transports UTF-8 text and does not reinterpret arbitrary original bytes.

## Focused verification

The standalone fixture builds shared protocol projects and the actual networking facade without Host, native Lua or Godot. It checks exact Chinese UTF-8 wire bytes, signed-channel/flag boundaries, malformed UTF-8, embedded NUL, empty bounded-domain text, truncation, trailing format arguments, configured byte limits and String16 overflow. A real loopback TCP listener delivers75 to the actual facade and checks FIFO cache order, capacity, disconnect/new-socket retirement and refusal of an unsupported channel. No fake receive queue or reflected owner is used.

Driver32307 ended naturally with exit0. Debug build: zero warnings and errors. All26 focused checks passed. All three production files and both fixture files match the exact tested source bytes.
