# Schema18 Active recovery and owner-binding publication faults

Fixed production base8641dee28f9d9e4773f05372ce0087b962e9e602. This commit changes tests/evidence only. All86 unchanged formal dependency DLLs matched their pins; actual Store/Core and source binding are compiled.

Three fresh, independent roots follow real1207→70XP→manual level3→original1267 acceptance. They then cold-open the actual Active root and enter a new real MapJournal owner:

- normal: acknowledged Active binding, then original landmark8, original verifier and650 once.
- before: inject IOException at BeforeCommitPublish of the binding. The store faults and cannot query success. Cold-open proves no binding committed; a fresh capability on a new owner may reuse the known-unpublished operation ID.
- after: inject IOException at AfterCommitPublish of the binding. Cold-open proves the exact binding committed. Re-preparing that operation rejects; a new owner uses a new binding operation.

Both fault paths preserve the exact two business entries, original Active instance,70XP and equipment. Old capabilities cannot replay. Outcome queries cannot write. Recovery does not skip the landmark or pay a task reward. All three paths continue through real movement/visit/650 submission, actual upgrade, exact cold reward history and a later Completed rebind that cannot pay again. Business records remain4 despite independent bindings. Rehashed reward and binding-source substitutions reject.

Results under the unchanged120s/1024MiB group/768MiB process guard:
- Source build10.04s,0warnings/errors.
- normal31.59s:51 checks.
- before31.58s:59 checks.
- after31.84s:60 checks.
- 170 checks total; every run exit0, no guard triggered. Peak build group393908KiB; runtime peak304192KiB.

No old profile, manifest or production policy changed.18 equipment and default Host/UI remain disabled. These are injected I/O exceptions at actual Store publication boundaries, not simulated OS power loss.1268/1269 cold rebinding remains separate coverage. No previously protected run was repeated; fixture saves and binaries are outside Git. The equipment lane separately integrated8641 with its UI branch and verified18 cannot enter16/15 equipment or16Factory; that work is not re-counted here.
