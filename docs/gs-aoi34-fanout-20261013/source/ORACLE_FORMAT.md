# Independent AOI34 fixture interface

Only INPUTS.json and this file go to the implementation author before freeze. Expected traces are separate. The preparer has not read candidate production.

Each case has:

- id
- entry: ignoredThis (hex uint64), sourceNpc (hex uint64), packetHex (nullable hex string), length (int), budget (int), declaredGlobalFunctionIdentity (hex uint64)
- memory: read8/read32/read64 maps of exact opaque address to unsigned value, both hex strings. They represent width-specific test loads, not native pointers to dereference. Missing keys must fail the fixture.
- readSequences: optional entries {width,address,values}; consume in order on matching reads, then use the memory map. Used only for controlled source-read-order/domain rejection cases.

The harness must append one event for every successful source read:

{kind:"Read64", address:"0x1e8c9e8", value:"0x20000000"}

Use Read8, Read32, Read64, lowercase hex without padding. Read32 signed conversion happens after recording unsigned bits. The packet opcode read is internal to the span, so it is NOT a raw-memory event. The same packet should be passed to sender as a synchronous borrowed ReadOnlySpan, preserving backing identity. Record sender events:

{kind:"Send", sender:"0xb0000001", link:11, packetIdentity:"packet0", length:13, packetHex:"340c000000785634121e00feff"}

sender token is the actual value read at +130b20 for that call. PacketHex is the sent prefix of the caller-provided length; packetIdentity is independently checked by the harness against the original byte[] backing address during synchronous invocation (do not merely hardcode a pass). Original buffer bytes are also compared after completion.

Return classification: Return / UnsupportedModifier / InvalidObjectKind / InvalidGlobalFunctionIdentity. Exception type/message may differ; the harness can map the candidate's explicit domain-guard exception to this classification. Do not infer a rejection from unrelated harness/missing-memory exceptions.

Sender return values should not alter traversal; fixtures may set senderReturn to 0 or -1. The interface may be void as long as tests demonstrate that no return-status routing is introduced.

Budget is not an externally written memory field; do not inject synthetic Budget/Head/Next events into the production trace. Its effects are verified through exact raw reads and Send ordering. Expected logical plans are separate oracle metadata, not events the candidate should emit.

Null source returns before source or packet validation reads. nullable byte[] packet null returns without raw reads after source-null check. Empty nonnull packet is outside the original native null identity, so it requires a separate explicit NEW validation rather than being conflated with null. Valid fixtures contain exactly 13B unless explicitly labeled otherwise in later additions.
