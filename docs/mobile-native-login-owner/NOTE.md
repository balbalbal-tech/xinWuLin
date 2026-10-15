# Optional native login and current character-list ownership

Fixed jian2Code: GameSessionHandler447–479/510–540, GC_CharacterItem39–43, RoleSelectorForm169–184, GameSession385–392. Successful23 stores the reconnect token first, then remembered UID→33 or no remembered UID→31.32 replaces the character list with decoded InstPlayerPreviewInfo records. UI selection sends the UID of the selected Type11 GUID (or first listed item).

The same optional New_NativeLoginOwner now completes31→32→selected33→34. It copies every decoded preview field into immutable options, preserving source IDs and presentation data; no fabricated server records. Empty32 is valid and cannot select a role. Remembered direct33 stays unchanged.

NEW isolation: the caller supplies the exact latest list and one of its exact option references. Stale lists, a different owner's options, forged same-ID records, zero/duplicate IDs, wrong generation and wrong phase are rejected. Full packet decode/validation precedes publication; malformed32 preserves the previous view. A current replacement32 invalidates older choices. Retirement clears the list. Original UI mutation is replaced with atomic snapshots, not claimed as the original object lifecycle.

The owner remains disabled in current profiles and returns commands without socket access. Inputs must be externally authorized native account ID/token/account-session data; presence checks do not authenticate them. Host must still verify role ownership.34 optional template-driven FormatArgs remain outside this finite API. No new authentication, map packet, or replay epoch was introduced.

Validation: Debug zero warnings/errors;36 actual codec/state checks passed, retaining the previous login branches and adding list replacement, stale/forged/cross-owner choices, full-field/Type11 identity, malformed packet atomicity, empty list, zero/duplicate identity rejection and retirement. No live socket/account server test is claimed.

## Original connection hello

GameSession.OnMPEventHandler OnConnected starts WaitMmorpgLogin and sends1 with I32 version1. WaitMmorpgLogin sets IsLoadDBFinished=false and waits for actual DB completion; there is no wait for successful2. GameSessionHandler335–347 reads2's I32 error: zero does nothing, nonzero displays unsupported protocol and shuts down.

The same owner now returns one hello1 command and consumes2 once. BeginAfterBootstrap requires hello already issued, but not2 success. The caller remains responsible for actual DB/bootstrap completion; this optional API does not implement that missing bootstrap, accept a fake boolean proof, or enable the existing profile. Late nonzero2 returns ProtocolUnsupportedClose, invalidates pending list/selected identity/token and blocks further login/selection output. The future transport must close and discard already-returned pending commands; the state owner cannot recall bytes already sent. Duplicate-result and generation guards remain explicit NEW isolation.

Hello follow-up validation:49 checks passed, Debug zero warnings/errors. Added hello bytes/one-shot guard, malformed2 atomicity,22 before2 success, early/late protocol rejection, invalidation of an already received32 list and stale selection rejection. Isolated small console only; no transport bootstrap completion is claimed.
