# Skill-map find: source-backed read-only lookup composed with SkillTypeQuery

13 newly recovered complete FDEs /611 bytes, plus8 frozen query/helper FDEs
/395 bytes. All25 call sites in the combined static set target a recovered
function in that set. Source verifier checks whole ELF hash, PT_LOAD/FDE bounds,
exact bytes/instruction transcripts, call targets and exact reused C# source.
This closes **only this read-only skill lookup path**, not the original AI runtime.

20 C# scenarios /46 checks /202 observed storage operations PASS. Normal and
poisoned-ancestor copied builds give identical JSON,0 warnings/errors. No original
GS execution or emulation; fixtures construct artificial pointer trees explicitly.

## Exact source algorithm

`Find4F596A` first captures header map+8 then reads root QWORD map+10. Its
`LowerBound4F940A` follows actual memory: signed node key at+20; left pointer+10
when !(nodeKey<requestedKey), otherwise right pointer+18. Best starts at header.
When traversal ends it returns an iterator over best, compares with end and,
when not end, **freshly reads** the candidate key for requestedKey<candidateKey.
End is reconstructed on rejection. This is not a .NET Dictionary lookup or an
ID→slot shortcut, and the implementation neither inserts nor repairs nodes.

Both comparator views preserve DWORD read order: node read before ref-key read
in lower_bound, ref-key captured before node read in final comparison. Unused
comparator receiver is ignored because its complete original FDE ignores it.
Pointer helpers add+20/return pair address; iterator helper locals do not escape.

The exact frozen `SkillTypeQuery` source invokes this implementation through its
previous required ISkillTypeNative callback. The same ISkillTypeMemory backing
supplies tree, signed mapped slot, manager+C8 array pointer and classification
record. No unknown native callback remains **inside this bounded composition**;
**two memory methods remain required** for any real backing. Manager identity,
original node construction/balancing/population, lifetime and registry-to-current
monster mapping are still absent. No production binding/registration is added.

## Tests and domain

Hand-constructed finite tree uses signed extrema, negative/zero/positive keys,
left/right traversal and missing-key/end behavior. Query composition checks the
actual slot→record classification, negative slot rejection and no pre-find array
cache. Mutation cases prove fresh final key and left child reads, exact comparator
operand read order and base changed during traversal. Empty/wrapped-address/missing
storage cases are explicit. Test callbacks mutate only test storage/ref locals;
they are not added original engine hooks.

Original loop has no cycle guard/budget. Supported domain is finite traversals
with every accessed byte valid for the call. No equivalence for invalid/cyclic
structures, arbitrary native pointer faults, data races or lifetime exhaustion is
claimed. No manufactured defaults and no conventional-map sorting repair.

## Reproduce

`recovery-20261024/sdk/dotnet run --project gs-ai-skill-map-find-companion-20261028/tests/MapFindCheck.csproj -c Release`

`python3 gs-ai-skill-map-find-companion-20261028/verify_source.py --elf cloudlane-task-native-inventory/derived.data`

Original repository/commit/blob/SHA/BuildID are in source-map.json. Author validation
is not independent root review. Previous query/composition/related packages remain
frozen and unmodified. No production AI, Store, Git or original binary execution.
