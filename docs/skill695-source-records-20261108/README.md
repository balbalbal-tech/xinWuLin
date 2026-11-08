# Original 695 Lua to owned effect records

Original source: balbalbal-tech/gs commit 5988037fa7f800370581c30c23d3b12a37655a9c. Skill695 script is `script/skill/npc技能/万剑归宗.lua`, Git blob f2a664cae9eed1a7b076724635b706583edb6b9c (1033 bytes). Included helper `script/skill/skillfunctions.lua` is blob 2df0ce373692db6a3e2b807351070e50c304bce7 (7016 bytes). Both unchanged GBK byte files are present under source and reverified before evaluation. Related loader and source provenance evidence is independently documented by the evidence lane in its skill695-effect-inputs batch.

`generate.py` executes these exact Lua bytes in installed system Lua5.4, not original GS or the historical Lua engine. NEW compatibility supplies getn(table)=#table and floor as integer-valued mathematical floor. Include is restricted to the pinned helper path; helper is loaded first. IO, OS, package loading and file execution globals are removed. This is a separate isolated validation process under the unchanged resource guard, not the frozen701 Lua adapter or registration chain.

For physical levels1..20, all six categories are queried at indices1..3 (360 queries). `generated.json` preserves real string results versus the numeric -1 end marker. The component consumes the generated DAMAGE category strings without rewriting them and populates 20 held effect records using the previous original-name-table producer. STATE and IMME return numeric -1 and create no records. Missile properties are verified separately, not sent to the effect-record writer.

The damage string has nine zero coefficients followed by Z=2000*level, then probability A/B/C=0 and D/X=100. These are original helper defaults and interpolation output, not asserted damage or HP changes. Tests separately verify record offsets, original damage_life name index, three channel counts, and missile properties vanish_after_collide=1 / damage_interval=-1.

## Reproduce

Run the original run_bounded.py guard with 120s, 1024MiB total and 768MiB per process around a shell that first runs `python3 tests/Skill695SourceRecords/generate.py`, then `dotnet run --project tests/Skill695SourceRecords/Skill695SourceRecords.csproj -c Release -p:UseSharedCompilation=false -p:BuildInParallel=false`. The installed liblua5.4.so.0 and normal .NET8 toolchain are prerequisites.

This validates real source data to the owned effect table. It does not establish runtime MaxExpand acceptance for every tested level, complete skill construction/cache identity, candidate admission, receiver channel application, health changes, or Host integration. No original server binary was executed and no frozen entry was modified.
