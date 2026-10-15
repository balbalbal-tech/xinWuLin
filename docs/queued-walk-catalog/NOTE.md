# Verified original skill type catalog for queued walk

## Source identity and recovery

Source: https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/skill/skills.txt

The fixed root tree points to settings tree e812d8b278d1877bd6653133e1e1a97da4bcfc7d. Its recursive response had 1694 entries and truncated=false. The file is Git blob965d2b04a914b5aa486dfa7ddb920beb4487b56d, size470245. GitHub code search had returned no result, which was not evidence of absence.

The connector's fetch_file(encoding=base64) supplied UTF-8-transcoded text, not the original GBK bytes. Direct blob UTF-8 reads failed. Strict UTF-8 decode followed by strict GBK encode, preserving every CRLF, recovered470245 bytes. SHA1("blob 470245\\0" + bytes) exactly matches the fixed tree's965d2b04a914b5aa486dfa7ddb920beb4487b56d. SHA256 is6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5. There were no replacement characters, truncation, guessed rows, or lossy corrections. The production base64 stores those original bytes once, not the intermediate UTF-8 content.

The other two resources opened before the original row loop were also recovered and Git-blob checked:
- skills_compose.txt:1702 bytes, blobf010f5d92b716d1efec98235939e7c3d055702c1; SHA2569c846c5c9ba6836932f68b96fa81bd8a03a1444d874f92bbf1534bc77d56ea25
- skills_gather.txt:1826 bytes, blobde50c940d1eadd015edcc704caea5094406458f7; SHA2561902347f6f2cf86cd2fb4c65b162be927ee8aae11e8db6ed0251ce86c8332927

## Minimal source projection

The immutable NEW catalog projects only the original ID map and record Type used by5D7250. It does not create a full native SkillManager, execute Lua, initialize skill effects/levels, or claim all native loader stages completed. It verifies the actual three resources before materializing the type map. Resource failure raises an error; it is never replaced by an empty-success catalog.

Original ELF was never executed. Static evidence uses SHA256ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. The preceding zero-skill batch contains the manager-load, lookup, and admission disassembly used here.

Source sequence:
1.6BED31 clears previous manager state.6BED47,6BED99,6BEDEB require opening skills,compose,gather respectively before processing rows.
2.6BEF53 starts row2, with loop limit6BFB40..58 covering all data rows.
3.ID defaults to-1 and Type to-2 if unavailable. The pinned original table has2895 complete data rows, each with61 columns and explicit signed-decimal ASCII ID/Type. The finite parser refuses an unexpected layout or nondecimal cell; it makes no claims about generic malformed-file parsing.
4.6BEFF3..6BF019 computes signed Type%100 before validation.6BF01F..6BF04A skips ID<=0, ID>65535, or reduced Type outside[-1,50].
5.6BF11B stores reduced Type;6BF3A8 rewrites-1 to0. This table has18 such rows. Raw Type301 occurs for IDs30172 and30174 and becomes1.
6.The control flow from the initial range check through6BF9DE was inspected. Name/association table work has no further row rejection or Lua/external-initialization-success gate. The only normal row skip before insertion is the initial ID/Type range branch. Exceptions are not modeled as successful loading.
7.6BF9DE increments record count.6BFA16..28 assigns map[ID]=record index, so the last accepted duplicate would win. This fixed table has no duplicate IDs. Later faction/route rejection checks occur after insertion and do not remove the type entry. Post-loop association resolution uses manager+198, not the type map+108.

All2895 original rows pass the ID/Type range checks. IDs range1..30220. The current N+1388 is still read as a signed WORD: table keys32768..65535 would not match a negative current ID. In this snapshot all keys are below32768; negative inputs and missing positive IDs correctly return-1 via actual catalog lookup. No unsigned reinterpretation is used.

## Admission integration

The existing BindMetricQueuedZeroSkillDomain hook name is retained to avoid rewriting the independently maintained Heartbeat consumer. Its body now binds the verified fixed catalog to one exact held root/authority. Shared immutable data carries no actor state. A mismatched binding refuses. Each admission freshly reads current N+1388.

Only actual lookup type14 enters action checks. The original short-circuit order is fresh action15 read, fresh action14 read, fresh action16 read. Matching any rejects at5AD343 before A8,1448,or caller Player40000. Original ID151 is the sole type14 entry. Other types, including absent(-1) and normalized0, skip these action reads.

A8 bit2,1448 bit400000,the second N+15C read,and correctly ordered caller Player40000 retain the preceding restored behavior. Type5 still requires a real native subworld/command-map provider and explicitly refuses at that boundary. This batch expands type lookup only; combat remains unimplemented.

## Validation

The test independently projects the original file into a signed65536-entry byte vector. Expected SHA256 is189abec673aae6025b3e6c65321cf807bee6de1a193907b6dcba1032c49011df. It compares every signed WORD through the production catalog, including negative/missing entries, all2895 present IDs,-1 normalization,and301 remainder.

Actual Registry/Player/root/FIFO scenarios cover type14 actions14/15/16, same actions with type0, normal nonzero walk through heartbeat, actual current-ID/action mutation between admissions, source tail and Player40000 ordering, Unknown/refusal nonmutation,and foreign root/authority binding rejection. See VALIDATION.json for the final run. No full Host smoke or native program execution is claimed.

The older QueuedWalkZeroSkill and MetricQueuedPureGuards suites are updated with the new supported-domain expectations. Their historical run logs are preserved; old assertions that deliberately expected a nonzero lookup boundary or omitted the now-restored kind2 tail are not retained as current behavior requirements.
