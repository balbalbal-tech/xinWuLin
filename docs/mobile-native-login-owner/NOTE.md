# Optional native-login state owner

Fixed jian2Code sources: GameSession.cs SendMmorpgLogin/SendLoginCharacter; GameSessionHandler447–479 and526–540; ReconnectManager68–85. Existing protocol codecs supply22/23/31/33 and34's no-FormatArgs result.

The new owner returns pending commands; it is not enabled in a current profile, does not touch sockets, authenticate credentials, establish map ownership, or invoke UI. Its caller must supply an externally authorized original account ID/token/account-session tuple and complete actual DB/bootstrap prerequisites before BeginAfterBootstrap. The presence checks cannot prove authenticity; the future Host adapter must preserve account/ticket and character ownership checks.

Original behavior retained:23 installs reconnect token before error branching. Zero selects a remembered role with33, otherwise requests31. Error16777319 requests account-login retry; other failures request error display.34 zero reports character accepted; nonzero reports failure. Optional template-directed FormatArgs remain unsupported by this finite method.

NEW isolation: serialized per-connection owner, explicit generation/phase checks, defensive token copies, duplicate result rejection, retirement revokes state. Retry requires a new owner; no background reconnect or invented timer. An authorized reconnect handoff must snapshot remembered data before retirement. Character ID is a request only, never proof of account ownership. No map-ready epoch is invented.

Validation: isolated Debug build zero warnings/errors, 24 actual state/codec checks passed: copied input/output tokens, list vs remembered role, retry/general failure with token retained before branching,34 success/failure, wrong generation, duplicate results, malformed payload atomicity, retirement and missing required native credentials. This is not a live account-authentication or socket test. Dependency: published34 result codec (50a8ff37).
