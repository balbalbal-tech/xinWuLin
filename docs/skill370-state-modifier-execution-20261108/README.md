# Skill370 STATE modifier and record continuation

The actual5c4904 caller writes final stack argument1 at5c4c6a before5b5670. At5b5a48 the modifier selector stays0; only a zero final argument selects2. Thus STATE347 must use the original calling NPC+1928's type0 map, not the existing damage-only type2 wrapper and not any owner substituted for five base attributes.

`ApplyReachedStateFactorModifier` consumes the live STATE record44/3C, applies the already recoveredcc214e finite map arithmetic, writes44, and reaches5b5b82 for M<=0. A NEW preflight rejects positive M before writes because its second modifier/minimum branch is not implemented by this method. Missing type0 entries preserve input even when type2 has the same skill/effect key.

The existing non-kind13 probability calculation now supports its explicitly selected record table; its old channel0 API remains unchanged. Original370 STATE records have probability A/B/C0,D/X100, so the tests obtain100 while retaining the independently adjusted44. No RNG,710f22, final STATE scaling, duration or held registration is executed.

Tests use16 original evaluated STATE records from the prior source artifact. Nonempty modifier maps and actor attributes are explicitly observed synthetic owners, not a claimed live source. Kind13 proxy probability remains rejected. In particular370's Type3 infinite duration and B58 registration with fifth argument1 are downstream and are not routed into the previously recovered fifth0 holder.

Evidence: existing full5b5670.asm and the independently read full5c4904.asm in the state-effect-finalization-boundary evidence directory; no frozen script/constructor or rejected commit is imported.

Validation:412 STATE/source checks and1111 unchanged695 regression checks passed in3.01+3.01s under the original shared lock/resource guard. No guard trigger, Host or original executable run.
