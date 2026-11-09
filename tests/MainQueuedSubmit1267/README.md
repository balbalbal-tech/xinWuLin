# Explicit queued Submit1267

Incremental single-file patch over main153022 plus the independently reviewed Visit patch bc47bf87844e64b6009b12a29c11e52bf23638327e998b9137c209c397c106e0. Apply Visit first. This worker made no main changes or publication.

BeginSubmit1267Async accepts an explicit selected verifier entity. The real service checks the existing reviewed source verifier and contact; a Publisher row is not treated as authority. SubmitReady must preserve the exact root, have empty pages and empty receipt. The handoff then retains the exact new snapshot as its private one-use confirmation. Submit1267Async requires that same owner/current snapshot reference and consumes the capability before sending. Any successfully issued read/Inspect/movement/Begin/Cancel/Restore/Visit clears it. Invalid local arguments do not harm the valid owner. Rejected/retired states cannot reuse it.

Submitted requires root+1/new hash and a codec-validated64hex receipt. The client displays only server-confirmed data; it does not calculate or apply rewards. OutcomeUnknown retires the connection without automatic retry or Restore. This is duplicate-send prevention, not a general exactly-once retry/recovery protocol.

## Actual scope and evidence

78 Compile entries,134 input pins, actual current Store/Core builds and the unique Shared donor, same existing single receiver/Pump. Real TLS selected/unified route, temporary synthetic account/certificate pin only. Original source1267 verifier is objID13547/entity100013547/prototype1068, distinct from publisher13548. Setup uses real prior business transactions to level3. The network test performs actual source Begin/ACK/Accept, legal timed navigation to Guide target, Visit, then legal movement to the real Verifier and Stop before BeginSubmit/Submit.

normal-01:46 checks,exit0,44.15s,group557740/process555812KiB. Publisher identity rejected; copied snapshot rejected without retiring legitimate owner; Inspect invalidates the previous capability; a fresh verifier confirmation succeeds; task Completed and original650 experience reward occur once; returned receipt equals persisted reward receipt; consumed capability cannot send again and root stays exact. Store factory.Open after owner release preserves history and committed bytes.

unknown-01:45 checks,exit0,36.62s,group566048/process564116KiB. Only after the actual server has committed Submitted does a controlled wrapper capture the committed root/bytes and change the reply to OutcomeUnknown. Receiver retirement and EOF show no automatic second Submit. The one650 reward/receipt remains durable across Store reopen. This is not evidence of all real network-loss modes, and Unknown does not mean the reward was absent.

Both modes used identical fixed inputs; all input and output hashes are recorded. Both first attempts passed. Original120s/1024MiB group/768MiB process and2.25GiB startup/2.125GiB early stop/2GiB reserve remained. Final monitored target7,569,408B<12MiB; free2,435,915,776B. No resource failure and lock released.

No UI, Actor interaction, verifier-row negotiation, normal Main, production listener/PKI,1268/1269 completion or Directory/process restart is claimed. Existing CompletionController is not attached and no second reader is opened. The old fixture handoff-reflection comment was inherited from Approach; here it accesses the same coordinator-owned handoff for explicit legal movement/Visit/Submit, not a fabricated candidate. No credentials, binaries or saves are in the delivery. Seven text files plus the one-file incremental production patch form the exact local package; absolute paths identify the cloud evidence rather than a portable standalone build.
