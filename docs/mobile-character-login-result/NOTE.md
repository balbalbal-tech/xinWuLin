# Character login result34 without format arguments

Fixed jian2Code GameSessionHandler.cs526–540 reads a signed I32 result. Zero initializes GameState; nonzero calls GameSession.ShowErrorCode. GameSession.cs1433–1445 tests whether any payload remains before calling FormatArgs.NetPacket_Format, so a nonzero result with no trailing arguments is a real supported wire form.

Existing MobileWorldCodec already implements1/2,22/23,31/32,33 and success-only34. This patch adds only Encode/DecodeCharacterLoginResultWithoutArguments: opcode34, exactly four bytes, signed I32. Existing success-only APIs remain unchanged and continue rejecting failure values. Optional FormatArgs payloads remain outside this finite API and are rejected, not discarded.

Purpose: provide the missing failure result contract for a later authenticated native character-selection path. No current Host profile is switched from JSON authentication/selection, and this codec grants no account/character authority. No error-code meanings or retry policy are invented.

Validation: Debug build zero warnings/errors; 15 checks passed for zero/positive/negative/extreme signed values, byte equality with legacy success encoder, legacy failure rejection, wrong opcode, truncation and trailing bytes. Initial SDK invocation failed before compilation because its default CLI home was read-only; an explicit writable temporary CLI home resolved that environment issue without changing production code.
