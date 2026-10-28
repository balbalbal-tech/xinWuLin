# Skill type query — bounded original control, still required tree find

Recovered `5D7250`/`5D7476` and six directly used wrappers/iterator helpers:
8 complete FDEs,395 bytes,8 call sites. Static original ELF verification PASS.
41 C# scenarios /62 checks /132 strict operations PASS, identical normal and
poisoned-ancestor copied build results,0 warnings/errors. No GS execution/emulation.

## Actual decision value

Frozen ValidationCore queries skill classification for types14/20/50, using both
actual signed-short skill ID and selected low16 ID. This module recovers the exact
manager-to-classification portion, not the meaning/implementation of those skills.
ID is **not an array index**: manager address+108 map produces a signed slot from
node+24; slot selects the array record at fresh manager QWORD+C8 plus slot*76+24.
A negative mapped slot or end iterator returns−1. Positive slots have no original
upper-bound check; no null-base protection, enum coercion or cache is invented.

## Remaining required boundary

`ISkillTypeNative.Find4F596A(mapAddress,ref localSignedKey)` is still REQUIRED.
Its182-byte source FDE is byte/FDE pinned, NOT implemented. Its original tree
lower_bound/comparator semantics and actual backing are not replaced by a .NET
Dictionary or default-success callback. Test find responses are explicit fixtures.
The two memory read methods are also required real storage projections. No
production manager object/address or lifecycle mapping is supplied.

`4F3858` forwards the key byref. `4F387E→4F5A20→4F94C8` constructs end iterator
as mapAddress+8 without reading external memory. `54AFBE` compares the local
iterator words; `54AFE0` obtains node+20; its caller reads signed DWORD+4.
These original stack-local words are represented by ref ulong locals, not foreign
memory or escaped pointer identities. The required find callback cannot retain a
native pointer to the local key. Supported calls require valid accessed storage;
original invalid-memory/crash behavior is not represented by silent defaults.

Tests cover end iterator, signed-negative slot, large positive slot/64-bit multiply,
raw signed classification, null node not conflated with end, fresh same-ID results,
byref local key mutation, wrapping addresses and missing callback/memory failures.
No change to frozen ValidationCore/Related32 or production gameplay. This stage
narrows Query5D7250 but does not close the original skill registry/tree or AI bridge.

## Reproduce

`recovery-20261024/sdk/dotnet run --project gs-ai-skill-type-query-companion-20261028/tests/SkillTypeCheck.csproj -c Release`

`python3 gs-ai-skill-type-query-companion-20261028/verify_source.py --elf cloudlane-task-native-inventory/derived.data`

Source repository/commit/blob/wholeELFSHA/BuildID, complete PT_LOAD/FDE ranges,
bytes and instruction transcripts are pinned in source-map.json and evidence/.
Author tests are not independent root review.
