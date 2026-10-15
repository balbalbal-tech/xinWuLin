# Optional native login and current character-list ownership

Fixed jian2Code: GameSessionHandler447–479/510–540, GC_CharacterItem39–43, RoleSelectorForm169–184, GameSession385–392. Successful23 stores the reconnect token first, then remembered UID→33 or no remembered UID→31.32 replaces the character list with decoded InstPlayerPreviewInfo records. UI selection sends the UID of the selected Type11 GUID (or first listed item).

The same optional New_NativeLoginOwner now completes31→32→selected33→34. It copies every decoded preview field into immutable options, preserving source IDs and presentation data; no fabricated server records. Empty32 is valid and cannot select a role. Remembered direct33 stays unchanged.

NEW isolation: the caller supplies the exact latest list and one of its exact option references. Stale lists, a different owner's options, forged same-ID records, zero/duplicate IDs, wrong generation and wrong phase are rejected. Full packet decode/validation precedes publication; malformed32 preserves the previous view. A current replacement32 invalidates older choices. Retirement clears the list. Original UI mutation is replaced with atomic snapshots, not claimed as the original object lifecycle.

The owner remains disabled in current profiles and returns commands without socket access. Inputs must be externally authorized native account ID/token/account-session data; presence checks do not authenticate them. Host must still verify role ownership.34 optional template-driven FormatArgs remain outside this finite API. No new authentication, map packet, or replay epoch was introduced.

Validation: Debug zero warnings/errors;36 actual codec/state checks passed, retaining the previous login branches and adding list replacement, stale/forged/cross-owner choices, full-field/Type11 identity, malformed packet atomicity, empty list, zero/duplicate identity rejection and retirement. No live socket/account server test is claimed.
