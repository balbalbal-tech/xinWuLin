# Normal manual-level ledger TCP smoke

Run against a checkout containing the default generic foundation, the normal ledger patch, and the exact normal client-state/viewmodel changes. Provide an absent fresh-save directory and the existing native maps directory:

```sh
dotnet run --project tests/NormalManualLedgerClientWireSmoke -- "$PWD" /tmp/normal-ledger-fresh "$PWD/client/assets/maps"
```

The suite uses the ordinary server and valid trusted fresh Career 2 creation to complete the source-1204 dialogue and earn 70 XP. It does not change default Career 1, invent XP, alter level costs, or bypass source eligibility. It then reads the ledger, opens a capability, confirms level 1 to 2 for 10 XP, and reconnects. Available XP becomes 60 while source-earned XP remains 70. The unnegotiated legacy wire-5 projection is checked separately; the physical save is schema 12.

This suite links actual client state and viewmodel sources. Its confirm request is issued through the viewmodel callback. It checks exact normal identity, duplicate response refusal, repeat-button refusal, receipt display text, and three local negative identity-admission cases. This is not a Godot Main or rendered-control test.
