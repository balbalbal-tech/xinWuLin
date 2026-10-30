# NormalGenericKillDeferredSmoke

Requires the normal same-root Kill integration and Store ordinary RuntimeHit history patch. Run against an absent fresh directory; never an existing user save.

```sh
dotnet run --project tests/NormalGenericKillDeferredSmoke -- "$PWD" /tmp/normalgenerickilldeferredsmoke-fresh
```

Actual Store/Core/coordinator, permissive geometry and explicit fixture clock. This is not a TCP or native-navigation proof. Tests same-connection already-attached Core: durable uncredited kill, owner death, no write while dead, real entry/revive, full alive ACK reconciles exactly once without a second Attach or RootResume.
