# Command2 dispatch wrapper and initial movement-preparation rejection

New isolated fixed-command2 source slice, not complete movement preparation.
Exact baseline: balbalbal-tech/xinWuLin@8ab189de44e613318319b0f7b3ad645b7fd3cff1.
No original GS/Lua/APK/held program executes. No ordinary AI/skill/registry
integration changes. Existing Escape9 enqueue, command2 gate and full5AF3CC
consumer are reused unchanged, not claimed as newly recovered.

## Instruction-backed boundary

5AE43E clears actor byte158, observes three QWORDs at12F0/12F8/1300,
then reads the dispatch command. Table1387714 command2 goes to5AE4CC and
calls5B63E0. Only that observed command is admitted here. The latter reads
current command twice (original comparisons18 and24); each must still be2.
The original5D6EDA getter sign-extends queue byte78. If remaining count>1,
5B6435 returns0. This is AFTER the unchanged consumer has already popped its
head: initial queue3 means remaining2 and real rejection; initial queue2
means remaining1 and continuationRequired. Neither path rolls back the Pop.
At5B643F continuation remains Required, before action27/4D4906 and5CF304;
no default success, action install, navigation, position writes or packet send.

On normal rejection only, dispatcher reads byte158: exactly1 preserves current
fields; any other byte restores the three saved QWORDs in original write order.
This is not a finally block. A Required/fault preserves every earlier reached
write, including clear158 and consumer Pop/raw snapshot. Observation callbacks
are synthetic tests of read/write ordering, not native concurrency/exception ABI.
The original slot is not required2 after legitimate Pop and its newly exposed
head may contain another command. Current dispatch/preparation exact2 admission
occurs only at their actual original read sites; no silent cached-domain widening.

Pinned historical assembly: phase2/payload/evidence/5ae43e.asm
(blob41f52a15e324935ef7f727a1ec9afaa0b37cbe26),5b63e0.asm
(blob976e1a8aebfce080cf9d68d4338e8e0df7dad713),5d6eda.asm
(bloba25ff3de046b56a1c40b805ab2060cc5f33bab73), and exact relative table
phase2-native-map.json. These are published static evidence, not a fresh ELF.
The next unimplemented preparation includes action/attribute/position/region
callees; this packet does not bypass them or implement unrelated skills.

## Isolated managed tests

25 synthetic same-backing cases: real recovered enqueue plus explicit fixture
backlogs; pop-before-rejection; zero/one remaining Required; signed count leaves;
restore flag0/1/2/255; fresh snapshot/command reads; missing memory and partial
writes; oldaction21 gate; canonical identity rejection. No gameplay fixture claim.
Explicit .NET8 Compile/None/Restore inputs, old source bytes pinned independently.
Build90s/run30s, group6GiB/process4GiB under the runtime owner's lock. Source-freeze
status only: pending runtime result. Do not sum repeated old modules as new recovery.
