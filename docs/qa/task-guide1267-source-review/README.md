# Original public Guide1267–1269 source review

Dependency: task-talk1207-journal-navigation-20261108 at1c306b119.
This is a review-only source packet, not a live deployment or gameplay release.

The existing verified NPC catalog contains the public level3 chain:
1267 唐门任侠唐晋 →1268 昆仑剑尊云羲和 →1269 最后一战.
Publisher/verifier source spawns progress13548→13547→13546→13545 on map1.
Career mask0 is retained as source data, not a newly granted character right.
Each task has one Guide condition (landmark8,7,6 respectively),650 source reward,
no item reward/script action, and4/2/1 original ordinary acceptance pages.

The extractor verifies both NPC roles agree on the complete quest row, the exact
prerequisite chain, gates, reward fields, ordinary page sequence and text hashes.
It also reads the original worlddb.bin with exact SHA53a80b38… and the previously
independently audited landmark_point table SHA b54b5729…: all81 rows, unique IDs,
finite coordinates, zero unread bytes. Selected target rows carry both original
binary-row and canonical decoded-row hashes. No coordinate is inferred from an
ID or copied from an NPC position.

Original binary provenance: jx2Res commit80d85636b0cd82bd5f334a2a6a360f507f4abdb7,
path vn.adnx.jx2/assets/worlddb.bin,3607550 bytes. The binary is not republished.
Layout corroboration: tools/Quest1203IndependentReview/audit_source.py; indexed
block decompression: tools/decode_unity_worlddb.py. The generated review packet
records exact input/decoder/table/row identities and retained source fields.

Regeneration uses tools/task_sources/review_guide1267.py with the canonical
npc-readonly-source.v1.json.gz, an output JSON, --worlddb <verified-original>
and --self-test. Mutants alter the source career, level, prerequisites, item
reward, dialogue text and worlddb bytes; they must be rejected rather than
creating a plausible substitute task.

No current source configuration, authority, protocol, account, character, task,
reward or save is changed. Existing six-task admission remains intact. Runtime
integration/reachability, exact original completion behavior and reward chance
semantics remain separate work; raw chance0 is not silently reinterpreted here.

Actual result:7 extraction/negative checks passed,2.26s, peak107888KiB under the
existing120s/1024MiB-total/768MiB-process guard. No protection failure or retry.
The three decoded map1/type1 targets are preserved exactly, including source
names that differ from the task titles. Such differences are not corrected by
inference. This data recovery does not establish route reachability or task
completion semantics; no engine, Host, TCP or production build was run.
