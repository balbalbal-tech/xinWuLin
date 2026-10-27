# NEW quest 1201 persistence and authority

This is a separate, explicitly NEW worlddb quest 1201 implementation. It is not the original GS task engine and does not migrate any prior save. Original source data selects the publisher, verifier, condition dialogue and 70 experience value; the isolated policy defines the temporary eligibility and reward interpretation.

## Frozen components

- `model`: immutable source-pinned pure quest model.
- `storage`: one aggregate owns name, world position, current inventory and the sole quest snapshot/experience authority. Immutable commit records publish by compare-and-swap under an exclusive lease. Opening validates the commit chain and latest aggregate. Historical snapshot byte validation is an explicit separate operation.
- `authority`: authenticated world/session fence, NPC identity/range check, expiring single-use server dialogue nonce and final-page acknowledgment. Read-only previews never progress the quest.
- `durability`: Linux file/directory fsync backend, or Windows fixed local NTFS process-crash backend. Backend identity is hard-pinned in the profile and commit chain. There is no implicit migration between platforms/contracts.

The store's outer inventory JSON converter uses UTF-16 Ordinal comparison, just like the embedded model. Canonically equivalent but ordinal-distinct strings such as `é` and `e\u0301` must remain separate keys and retain the same inventory hash across culture changes. Duplicate exact JSON keys still fail closed.

## Verification

Latest root package evidence is `recovery-verification/latest.json`; that points to a fresh, timestamped receipt and three independent test-program outputs. Earlier reports are retained and must not be confused with the final source pins. Recovery verification does not overwrite historical reports.

Run from the repository root using .NET SDK 8 and Python 3:

```
python server-business/Quest1201/recovery-verification/run.py --policy config/new-configured-world/quest1201-new-policy.v1.json
```

The policy SHA-256 is checked before execution. All generated fixture directories are isolated under this package's recovery-verification runs. They contain synthetic test characters only, and are excluded from the deliverable. The harness requires Linux for the storage evidence; running this Linux harness is not Windows validation.

Actual Windows NTFS/native execution: **NOT_RUN**. No Windows power-loss durability claim. The helper's local-drive/reparse/path checks are not a hostile concurrent-directory security sandbox. The caller must use an application-controlled save directory.

Compilation and these component tests do not prove client interaction or real engine success. Host integration, transport and actual Godot acceptance are separate evidence owned by their respective test packets. Failed or uncertain post-publication I/O latches the store; recovery reopens and reconciles actual committed state rather than replaying a reward blindly.
