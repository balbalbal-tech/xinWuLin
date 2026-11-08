# Original effect source identity producer

Restores70f3a4's reached70f49c..70f511 on the existing unpublished activation record: clearSourceIndex28 andIdentity24, write argument38 from stack40, then only positive stack30 looks up the NPC pool. Missing source leaves both identity fields0. Found source writes index28 BEFORE reading NPC+08 through4b9eca into identity24, and returns the actual source reference for subsequent initialization.

This is not complete allocation/registration. Entry assumes constructor, item copy and skill write have already happened. Found-source continuation stops BEFORE itsD2 field/type-specific DC flag branch; missing/nonpositive-source path resumes at70f564. Later skill metadata/level/duration work remains outside this component. Source binding is captured once, not re-resolved and rewritten at each effect activation.

Composition proves the original producer and the existing60dbae consumer agree: replacing a pool slot with anotherUID yields null source at activation; missing slot also yields null; both still invoke effect application. Synthetic explicit slot objects are used solely for this test, not called the real NPC pool. MatchingUID is the original gate, not a newly added generation guarantee.

Read-only live-interface inspection found the current public captures are lifetime-bound movement observations; the actual registry's NPC reservation/bind and fresh-root identity producers belong to restricted construction/registration paths. This change neither edits them nor fabricates a live adapter. Safe actualHost binding still requires an authorized existing exact pool lookup with verified lifetime and record construction continuation.

NEW managed safety: only unpublished records can capture, automatic replay is blocked, callback failure preserves prior writes and prevents later append. Unknown UID is never filled from pool index. No rollback, network delivery, full damage orHost integration is claimed.

Validation: new source-capture regression and existing activation regression each passed in3.01s under unchanged120s/1024MiB/768MiB guards, no trigger. Counts are recorded in logs.
