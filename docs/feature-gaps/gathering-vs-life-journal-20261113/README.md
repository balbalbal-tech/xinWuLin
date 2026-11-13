# Original gathering is not the read-only life-skill journal

This is a fixed-source comparison, not a runtime acceptance report. Original source: jian2Code@28a9d045. Current comparison: xinWuLin@11a72723. No production code or FEATURE-GAPS index changes.

## Original gathering flow
The gathering page sends 605 with the selected table row ID, count and optional item ID. Its callback requests 603 CollectionInfo (mask 16), whose fields include collection ID/count, used item and finish time. The local display compares that finish time with AppTime.RealServerTime; reaching the deadline requests fresh collection information. Claiming is a separate explicit 606 action. An RPC callback alone does not establish inventory credit or durable settlement.

The AppTime getter divides local Unix milliseconds plus an offset by 1000. This identifies the getter's seconds scale, not an observed server timestamp or monotonic-clock guarantee. The page's gather makeTime display and quantity handling belong to LifeGatherSkill, not the crafting table or a GS recipe.

The active gathering page also consumes the four resource counters from LifeSkillRefreshJLandQIValue. That event case does not update nextRecoverTime. Original cache/page behavior is source evidence, not behavior the reconstruction must copy.

## Current read-only surfaces have narrower, different contracts
MobileLifeSkillProtocol explicitly implements standalone 603 SkillInfo4 only, not the combined original page query30 or collection mask16. It checks the exact skill-row count and body length. MobileBootstrapClient tracks request sequence, character, connection and authentication ownership, retires stale display data, and has a 5000ms query timeout.

The separate GS journal is NEW version1 on 2985/2986. It carries GS Level/Maximum and actor revision, not original mobile Experience/Grade. Neither of these selected journal contracts is proof that original gathering, resource recovery or claiming was restored. This is a bounded conclusion about these files, not a whole-repository absence claim.

## Remaining evidence
No original table rows or ID equivalence, 605/606 server implementation, tool durability/fees, actual synchronized clock, network delivery, item settlement or native layout was verified here. Keep gathering restoration as a separately scoped feature and validation task. Do not map it to GS54 or infer crafting timing from gather table display.

evidence.json binds eight whole source files to fixed Git blobs and records exact excerpts. The comparison used static reads only.
