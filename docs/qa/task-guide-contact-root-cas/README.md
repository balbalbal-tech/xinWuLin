# Reviewed contact capabilities bind the full shared root

Base b392e1d25e0eb3c2b82879f5182ce078f2996a60; schema17 is not included. Production changes are confined to CombinedGuideRootJournal.cs. No schema, profile manifest, source reward or persisted format changes.

The Core contact capability binds task revision and world context. An actual equipment claim changes the shared Store revision/hash without changing that world context. Previously the caller could prepare a task contact, claim equipment, pass the newer expected snapshot and confirm the old contact. This missed the issue-root CAS discipline used by ordinary Generic capabilities.

All six combined reviewed Accept/Submit preparation methods now use a session-local helper that records the exact evidence reference, root hash and Store revision. Confirmation consumes this binding and rejects a foreign, retired or cross-root capability before Core execution. The owner/session gate and Core's actual NPC, expiry, world, source and phase checks remain required. A fresh capability can be prepared against the updated root. Binding is transient and never changes saved history.

Evidence:
- Before build7.78s,0warnings/errors; actual test26.82s,19checks then ordinary failure because the obsolete contact was accepted. No guard triggered.
- After build6.27s,0warnings/errors; actual test27.08s,29checks pass. Actual equipment claim, obsolete/repeated contact rejection, unchanged claimed root, fresh preparation, Active acceptance and byte-exact cold history all pass.
- Original1267 submission/650XP and history regression: build3.76s,0warnings/errors; runtime31.09s,43checks pass, including exact650 receipt, shared XP/manual upgrade and rehashed receipt negatives. No guard triggered.

All86 formal DLL pins matched. Tests compile all actual Store/Core production sources plus reviewed source binding with unchanged formal dependencies. Each process uses the original120s/1024MiB group/768MiB process guard. No fullHost/Client build, UI/TCP integration or GS261–267 authorization is claimed. No protected run was repeated. Only project source/tests/logs are committed, not fixture saves or binaries.
