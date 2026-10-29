# Held strategy restore on the same backing

Actual recovered C# test: **14 scenarios / 45 checks PASS**, 4.298 s, zero compiler warnings/errors. No original GS code was executed. This is not production AI or recovered allocation/lifetime.

The new adapter connects canonical retained actor+EF8 and strategy views to the existing OwnershipCore, without rewriting its setters. A8/B0 words and all fresh strategy/table reads share the exact byte backing used by captured original scheduler dispatch. The bridge fixture is the tested fixed-constructor specialization, not another business-memory store.

Restore captures baseline once, invokes the current strategy callback before writing A8, and preserves repeated current reads. Same-pointer restoration still calls the callback; null baseline is not replaced by a guessed strategy. Only proven 55ADB6 (returns0 without object writes) is bound. Other dynamic callbacks remain Required. Canonical/liveness checks are test-domain admission, not additional original instructions or recovered strategy allocation.

The actual timeout branch now reaches unchanged RestoreBaseline58B2A4, then original target clear and scheduler stamp, stopping at RequiredConsumer. Strict timeout equality does not restore. Tests preserve missing-byte failures, null third receiver, callback-time baseline changes, dead/foreign identities and unbound default restore. This says nothing about stopping movement, returning home, healing, registry selection or full strategy lifetime.

The first compilation failed CS9124 because a primary-constructor parameter was both captured and saved. It remains preserved. The successful source only switched to the already saved fields; no assertion/algorithm was weakened.

## Reproduce in the repository

```sh
dotnet restore docs/reverse/gs-ai/scheduler-retention-ownership-20261029/tests/OwnershipRetentionCheck.csproj --configfile docs/reverse/gs-ai/scheduler-retention-ownership-20261029/NuGet.Config
dotnet run --project docs/reverse/gs-ai/scheduler-retention-ownership-20261029/tests/OwnershipRetentionCheck.csproj -c Release --no-restore
```

The final relative project links existing published dependencies without copying them. Its exact Compile/data bytes were reconciled to the actual isolated run; this final relative layout was not separately re-executed. evidence/verification.json records the actual outcome, original callback bytes, source hashes and independently fetched dependency refs. Existing sources are not claimed re-verified at a newer HEAD merely because this package is added.
