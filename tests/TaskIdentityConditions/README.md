# Explicit task identity and sex condition consumers

Base: 8632ca1149fcd256f9cbb6f52817c0af0deb62e8. Four modified production leaves were independently fetched at this exact pin and their Git blobs verified. The independent candidate also includes the two production changes between0bc20f8 and8632ca1 (configured equipment resource and Liuhe arithmetic), byte-matched to8632ca1.

## Source semantics and bounded implementation

Original gtask_head.lua check_taskid lines1163–1177 reads the bitmap for the supplied task ID when state1 is requested. Only check_ex_task lines1237–1242 uses currentID minus1. Source sex lines1258–1268 accepts exactly1 (male) or2 (female), comparing GetSex directly. source-semantics.json records the pinned byte hash and small excerpts.

This increment supports only TaskID(id,1), with ID1–1240, and Sex1/2. It deliberately does not implement TaskID state0/unaccepted or state2/accepted. Unknown kinds, unsupported states, noncanonical numbers and extra executable arguments still reject. Existing enum values are unchanged; new kinds are appended.

## Exact production scope

1. StarterStory/StarterStoryConditionRules.cs: strict parser and one canonical sex matcher.
2. StarterStory/StarterStoryMobileV2Capabilities.cs: admit those two typed conditions, retaining all independent NPC, source-item, reward, route and equipment gates.
3. StarterStory/StarterStoryService.MobileV2.cs: specified task identity reads actual task history through Complete(player,key); sex reads the persisted canonical player.Gender. Existing full-state validation binds identity to immutable creation records before committing.
4. BusinessStore.MobileTaskFlow.cs: re-evaluate conditions against the incremental completed set before adding the current finish; never use the final set to prove an earlier receipt. Sex uses the same matcher and the immutable validated player identity.

Legacy StarterStoryService and StarterStoryMobileCapabilities switches retain their existing default-deny/whitelist behavior and are not widened. No save schema changes. No task-ID-specific branches. No default resource, NPC binding, item table, bundle, equipment capability or task264–267 activation changes.

## Test boundaries

NEW tasks250–253 exist only inside a fresh test output directory as task-content-overrides.json and enter through normal source catalog parsing/compilation. Two tasks reuse identical TaskID261+Sex1 condition rows. Real creation and Accept/Finish operations generate all success history. Positive female sex mapping is a consumer test only: the current MobileV2 fresh male-only profile is not widened.

Cold negative tests intentionally damage copies of newly generated test state: reorder task251 ahead of its required261 completion, change gender without changing the immutable creation identity, and remove prerequisite receipts while retaining bits. These are not claimed to be legitimate business-generated saves. A correctly ordered save is actually reopened unchanged. No old user save, original executable, network listener, or deployment is used.
