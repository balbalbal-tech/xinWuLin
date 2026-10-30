# Isolated server motion lifecycle authority

```sh
dotnet run --project tests/OrdinaryMotionLifecycleAuthoritySmoke -- "$PWD" "$PWD/client/assets/maps"
```

Requires the shared DTO from the motion-lifecycle component. This adds no Host hook, opcode, Join field or Main integration. The lifecycle component uses the real Host navigation catalog in its native-path test: a blocked direct segment is traversed through three valid corners in21 steps of at most0.4m. Active remains active until the last native corner is consumed and its caller explicitly acknowledges final-position publication. That acknowledgement is a fixture input here, NOT evidence of an actual root commit.

Other checks cover command replacement, monotonic connection-scoped counters, epoch/life retirement, death, blocked/cancelled terminals, backward/off-route rejection, native refusal, callback reentry, overflow faulting and disposal. Coordinates certify presentation scope only and do not grant task CAS, damage or position authority. The ordinary Host still uses its prior behavior until a separately tested opt-in hook is integrated.
