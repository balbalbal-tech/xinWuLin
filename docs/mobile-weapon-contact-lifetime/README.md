# Mobile weapon-supplier contact lifetime

## Verified production entry and preimage

The negotiated NEW mobile weapon test supplier at 野叟 is a real existing entry: BusinessMain.MobileStarter261 opens BusinessMain.MobileIronSpear; it queries state, opens contact, renders the received spear/catalog options, and dispatches TryClaimWeaponSupply. This patch changes no grant or gameplay rule.

Read-only GitHub `fetch_file(ref=main)` returned `client/Networking/MobileBootstrap/MobileBootstrapClient.IronSpear.cs` blob `866984e83fdabecb944c9cfc4d8fe18a19c27b79`, 10,252 bytes, SHA256 `8382fc967ea098cefe1c5c3314598b5fceaaa4fb26b1ec73ea1815495588759c`. Those bytes equal the current client-source inventory entry and local input. The full checked metadata is in `main-preimage-proof.json`.

## Concrete stale capability

BusinessServer.MobileIronSpear.Open stores a finite contact with `Now + 60000`. Its View and Claim paths require the captured monotonic contact age to be in `[0,60)` seconds, and the pre-commit contact validator checks that lifetime again. After expiry the server no longer exposes CanClaim and rejects an old token.

Before this patch, the client did not consume `ContactExpiresUnixMs` at all. A stationary owner could leave the weapon supplier open beyond 60 seconds: IronSpear still returned Ready and the old CanClaim/token; the UI still enabled both spear and supplemental catalog claims; TryClaimWeaponSupply sent that expired contact. The existing owner/NPC/distance checks do not test elapsed lifetime. No server bypass or duplicate award is asserted; this is a known-stale clickable capability and rejected request.

## Minimal client-only correction

Only `MobileBootstrapClient.IronSpear.cs` and a small pure `MobileIronSpearContactLifetime.cs` change production behavior.

* The IronSpear snapshot getter, TryClaimWeaponSupply and SubmitIronSpear apply the expiry projection using the existing `_unixMilliseconds` delegate.
* With no pending request, a nonempty contact whose advertised expiry is at/before now is locally revoked. Only ContactToken, ContactExpiresUnixMs, CanClaim, and each supplemental row's CanClaim change. Claimed, wire item identity, bag/equipment location, owner identity, all revisions, request ID, saved/enabled status and existing diagnostic code remain unchanged.
* The projection is one-way and identity-stable after revocation. It does not infer failed or successful receipt, remove claimed items, reset inventory, renew contact, or automatically resend/Open/claim. Ready continues to mean the retained receipt/ownership information is known; it no longer carries claim capability after expiry.
* Pending requests retain their prior contact snapshot for receipt handling. Expiry never clears a pending ID or deadline and never cancels a possibly committed claim. ReceiveIronSpearControl, Correlate, inventory/ledger validation and RetireIronSpear are byte-for-byte unchanged. Existing scope/owner retirement remains separate.
* The existing request deadline remains **120,000ms** through `_milliseconds`, independent of the server's **60,000ms** contact. The existing incoming validation runs before confirmed ownership is stored. A late successful claim reply normally has no contact and its confirmed ownership remains visible.
* Submit rechecks the **current exact, nonempty, not-expired token**, after the caller may already have constructed a request and after its second Tick. A previously constructed old token cannot pass merely because it was once nonempty. This extra contact requirement applies only to Claim; StateRequest and Open still recover/refresh explicitly without old contact.
* The UI already reads the snapshot every process cycle, includes ContactToken in its render signature and rechecks snapshot reference on callbacks. Revocation changes that signature and removes the existing enabling fields. A stale retained callback is rejected by the unchanged reference check. No new UI text is required.
* TestSupply already compares its acknowledged state object with IronSpear.Value before proceeding. A contact revoked while idle stops that stale automated step; it does not silently acquire a new permission. Successful Claim receipts without contact remain unmodified and their original inventory-confirmation checks still run.

The server remains authoritative under timing races or clock skew. All original/NEW source actions, source equipment definitions, permissions, costs, grants and persistence are untouched. The earlier Starter261 lifetime packet is not modified.

## Evidence and boundaries

45 deterministic checks link the actual production pure helper and actual current Shared assembly. They cover a DTO with formerly enabling button fields becoming non-enabling, exact 59,999/60,000/60,001ms boundaries, old versus current token, pending old-lease inputs, fresh Open-token inputs, late confirmed-claim inputs, unchanged complete ownership fields, nested input immutability, idempotence, clock rollback after revocation, catalog/legacy null handling and large timestamps. The helper reads the advertised server expiry rather than hardcoding 60 seconds.

These are **pure DTO/predicate checks**, not executed network flows, UI clicks, server grants, or persistence. The source-path audit separately verifies current input hashes, unchanged receive/validation/retirement suffix, getter/caller/submit wiring, UI consumption and TestSupply correlation. Full client integration/compile remains root-owned; this component did not compile the full client, start Godot/server/listeners, send game traffic, grant items or save user state. Other mobile menu families were not mechanically patched.

Pure component build: 0 warnings, 0 errors. Results and exact read-only source evidence are in `component-result.json` and `scope-proof.json`.

## Reproduce pure checks

```sh
dotnet build tools/mobile-weapon-contact-lifetime/MobileWeaponContactLifetime.csproj -c Release \
  -p:SharedAssemblyPath=/absolute/current/Jianxia2.Shared.dll
# Optional: -p:ClientSourceDirectory=/absolute/candidate/client
# Run the emitted MobileWeaponContactLifetime.dll for JSON evidence.
```
