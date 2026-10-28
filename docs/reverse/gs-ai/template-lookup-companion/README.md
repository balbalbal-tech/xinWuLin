# Original template lookup — unsigned map and embedded fallback address

21 complete original FDEs /936 bytes /25 calls statically checked. All calls in
this read-only lookup set target recovered functions.16 local C# scenarios /21
checks /64 storage operations PASS; normal/copied poisoned-ancestor builds agree,
0 warnings/errors. No original binary execution/emulation or production binding.

The earlier all-package C# scan found no recovered Lookup5F816A implementation;
this is not repeated Phase26 work. Only original template READ lookup is included,
not constructors, balancing, resource population or any allocation/init subsystem.

## Critical differences from skill map

- Template comparison45D3A8 is **setb unsigned**, not skill comparison464AA0's
  setl signed. Negative int parameters are compared as their DWORD unsigned bits.
  Tests place0,INT_MAX,INT_MIN and−1 in unsigned order and verify hits/misses.
- Lookup hit returns **node+24 inline template address**, not a loaded pointer.
- Lookup miss returns **manager+60 embedded fallback address**, not null. This
  does NOT supply or initialize fallback contents. They still require real memory.

The original lookup constructs a zero local iterator, finds, obtains end, compares
and returns pair+4 or manager+60. The tree read chain uses root+10, header+8,
key+20 and child+10/+18, with exact lower_bound and final fresh-key comparison.
Both projections of unsigned comparator preserve first operand read before second.
All local/pointer arithmetic preserves original64-bit wrapping.

15 tree/helper FDEs are compared against the skill path at instruction level.
Evidence records call-target/local-branch relocation normalization and explicitly
permits **only the setb-vs-setl difference**. This is a structural comparison,
NOT semantic equivalence or permission to use signed SkillMapFind. The new core
implements unsigned operations separately. verify_source.py reruns that comparison
and validates both sets' FDE/byte hashes, as well as the full template source graph.

## Limits

Two memory projection methods remain required. Finite traversal and valid accessed
storage are the supported domain; no cycle cap, missing-key insertion, null-pointer
skip, storage defaults or lifecycle repair is added. Missing original memory fails.
Template view/lifecycle binding and byte44 read are not production-implemented.
No claim that a real original manager or fallback was recovered from NEW Host.

Tests cover unsigned extremes, fallback vs inline hit, fresh final keys/left links,
comparator order, stack-local iterator helpers, wrapping addresses and missing
storage. This narrows the required Lookup5F816A control for Validation but does not
enable production AI or substitute unknown navigation/effects with success.

Run tests/TemplateCheck.csproj with pinned local SDK and verify_source.py --elf
cloudlane-task-native-inventory/derived.data. Source-map pins repository, commit,
blob, SHA and BuildID; evidence stores complete disassembly. Author tests are not
independent root review. Previous frozen packages are unchanged; no Git writes.
