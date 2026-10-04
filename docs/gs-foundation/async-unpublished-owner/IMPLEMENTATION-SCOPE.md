# Approved scope and immutable baseline

This independent staging payload adds one production source file:
`server/GS/AsyncStream/New_UnpublishedAsyncArena.cs`.
There are **zero existing production edits**. The existing AsyncStream project implicitly includes the new source; the main server already includes this directory. No new project reference, native export, network action or external package is needed.

The baseline commit actually read is recorded in `baseline.json`. The three unchanged production inputs and their SHA-256 pins are:

- `KG_AsyncSocketStream.cs`: `110097d8a42604cf6ab651358b09359ab5de7d35593b7afe86af1e966185d22a`
- `Recovered_AsyncStreamArena.cs`: `186224219f014981f75b139678ace2d723a0fd7284f77768aa6b5e4f16500f4e`
- `GsFoundation.AsyncStream.csproj`: `2515bbb9d338ef0698a744d5019b2a60d0bead37f35dae33b8f8f42a9b3e1bc3`

Exact copies of these and the required prior Async regression sources/fixture are under `before/`. They are comparison fixtures, not additional runtime implementations. Original ELF and shared verified ELF reader remain external, opened read-only through `GS_ELF` and `GS_NETWORK_VERIFIER`.

The fixed NEW public surface is `NewUnpublishedAsyncArena(int objectLimit=32)`, `NewConstruct`, `NewDiscard`, `NewInspect`, `NewCopySourceKnownness`, `NewLiveObjects`, `ObjectLimit`, and `Dispose`, plus one sealed opaque `NewUnpublishedAsyncObject : IDisposable`. A discard status describes only this managed lifetime. It does not claim the original accept routine's return or readiness.

There is no public source-object reference, scalar setter, retain, borrow, resource-installation, arbitrary callback, usable stream or transport-ready token. Internal test access is restricted to `GsFoundation.AsyncUnpublished.Tests`. The sealed fixed fault probe introduces no arbitrary callable observer.

The next slice may correct the accepted-candidate XML phrase “No setup/send”: the candidate class itself exposes no borrowing API, while the independent fixed mode0 setup service already executes. That is recorded here without expanding this zero-shared-file scope.
