# Source review before compilation

- Schema widths, masks, padding, unsigned16 single indices, GUID/SID width and raw-bit signed views match the frozen source.
- Explicit nullable ReadOnlyMemory null branches are used in the DTO and prefix decoder, avoiding null-to-empty-memory conversion ambiguity for86/87.
- Fixtures now include zero GUID and ignored padding bits together with selected values.
- Property notification IDs are part of the schema contract. Original84 additionally resets icons and refreshes PK mode after a successful existing-object load, including an empty mask. These Unity actions are outside the codec.
- The test console exports actual output and validates local guards; only the separate Python comparator may report the source-fixture comparison passing.
- C# compilation/execution has not occurred at this source-review stage. A finalized sibling MobileWorldProtocol dependency is still required.
