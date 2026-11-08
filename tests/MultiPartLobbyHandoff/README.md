# Explicit schema15 lobby handoff

The actual `NewNamedLobbyWireClient` can now consume its same-transport selected
handoff for the independent equipment Join instead of the normal world Join.
The expected session identity is supplied explicitly by the opting-in caller.
Invalid identity shape is checked before consumption. The one-shot selection
cannot fall back to the other Join family. Strict response decoding binds the
same character and expected identity; rejection, unknown outcome and malformed
responses retire the transport without falsely settling selection recovery.

`EnteredMultiPart` is distinct from `EnteredWorld`: ordinary GameUi/character
capability gates must not treat equipment-session admission as a normal world
Join. Existing ordinary entry paths retain their behavior.

## Remaining integration boundary

This is the actual lobby state machine and codecs, not a replacement Host or fake
server authorization. Tests intentionally use synthetic transport receipts to
exercise client admission and negative cases; prior native/TCP/Store tests remain
separate. Normal `NewConfiguredWorldMain` uses a GameConnection receive loop,
whereas `NewMultiPartSelectedClient` currently owns a Stream reader. They must not
be attached simultaneously. A future packet-dispatch adapter needs one reader,
explicit mode negotiation, lifecycle/timeout retirement, and real server support.
No default lobby, GameUi, Host startup, schema14 save or account permissions change.
No full Client/Host build, native UI rerun or full-suite claim belongs to this slice.

Run this project and `tests/NamedLobbyWireReview` against the existing verified
Shared assembly with `SharedAssemblyDirectory`, sequentially under the unchanged
120-second / 1024-MiB total / 768-MiB process guard. No dependency rebuilds or stubs.
