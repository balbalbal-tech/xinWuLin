# Default NEW training equipment inbound mutation deadline

First bounded run: unchanged production baseline12 reproduced a known ordering gap; isolated candidate160 checks passed (includes prior Receipt66 behavioral checks). Production State has NOT yet been modified. Portable Deadline.csproj links repository State and requires candidate SHA in evidence/source-pins.json before equivalent replay.

Actual normal Main drains packets before RefreshTrainingEquipment/Tick. Existing Tick marks Prepare/Confirm unknown at elapsed>=30000, but previous Receive had no matching deadline check. At exact30000 the baseline proves Receive-first publishes success whereas Tick-first keeps unknown. This is a real typed-state sequence reproduction with synthetic protocol replies, not an actual network/Main/Host run.

Minimal patch checks the SAME elapsed threshold only after matched request/session and only for Prepare/Confirm; it marks OutcomeUnknown and retires prompt, then retains the complete receipt validation/reconciliation path. Legal late reply still updates Last; unknown prevents VerifiedSnapshot publication and future mutation. No rollback of known receipt, retry, new request or relaxed authority. Read-only requests unchanged. Ten-second Prepare capability expiry is distinct from thirty-second mutation timeout.

Candidate coverage: Claim/Equip/Unequip at29999/30000/30001 without Tick; unmatched request/session cannot poison live state; late invalid receipt still faults; Prepare at9999/10000/30000/30001; original66 checks. Baseline12 is evidence of an old bug, NOT12 successful product requirements. No full-client/native UI/persistence claim.

Both actual-state projects compile current standalone protocol and AppearanceState directly,0W0E, no Shared reuse.5.52s combined;group314520KiB/process163444KiB,946176 cumulative stage bytes.Original90s/768/512MiB/10MiB and disk/runtime.lock/guard unchanged.14 inputs including production State and Main unchanged; lock reacquired/released. Raw logs,PE/PDB remain local; byte-identical log.txt and source snapshots here. Existing successful historical tests remain untouched.
