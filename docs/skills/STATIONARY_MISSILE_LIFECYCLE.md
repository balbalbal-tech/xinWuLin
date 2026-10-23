# Shared stationary missile lifecycle

This is a bounded refactor of the existing NEW accepted-Core-frame mechanism for roots 38, 39 and 41. It is not the native per-missile visit clock and does not register additional skills or interpret NextSkill, buffs or child operations.

The three existing owners still validate Allocation first, with the same stage/ordinal domain and exception precedence. Their timing remains: 38 has (delay,life) (2,8), (7,13), (0,6); 39 has (1,7), (4,10), (0,6); 41 has (9,15). Source proof comments and original SHA references are retained. Each owner passes its original frame-order diagnostic and explicitly maps the four possible evaluator results; an unknown action fails closed.

The shared evaluator makes only Wait/Activate/ProbeCollision/Retire decisions. It receives no skill ID, target UID, collision capability, random state or child executor. Allocation, source row checks, collision rectangle/order, selection and damage RNG, stage scheduling, all world/creation gates and costs remain unchanged. The real BusinessServer tick and MobilePracticeSkillPolicy ledger replay continue through MobilePracticeMissileSource and the three wrappers.

Counterintuitive existing boundaries are intentional: an unactivated object still activates after life expiry; activation cannot collide on the same frame; a recorded collision waits on that frame and retires on the next. Invalid allocation wins over invalid frame input.

## Actual development checks

Release Host/reference test build: zero warnings and errors. Checked test executable passed 178836 checks, including original-function oracle comparisons over 178752 inputs, seven allocation timelines and compiled IL call-site checks. Separately, a reflection-only executable loaded the old and new real Host DLLs in separate processes: each produced 178752 ordered outcomes with SHA256 f0baad95a04570b80b9ee68e47ce1adbb1fa4058295241a84b5fc47a6b84ef0c. Outcomes include exact exception type/message, not just successful actions. These are bounded edge-case comparisons, not an exhaustive proof over all integers.

The old oracle retains the previous function bodies with only method/type qualifications renamed. The separate Golden project accepts a Host DLL path; run it separately for the old and new DLL, then compare output. The primary project references the actual Host with its existing test friend assembly, not a stub. The initial test build failed because oracle method names shadowed type names; only test names were corrected. This failed log remains local. No production workaround was added.

The build snapshot is the previously verified Town-preflight/Type1 dependency closure with these four production overlays, not a fresh full-repository checkout. Current main 99d8c53 baselines for all three modified files were matched. The 712 distinct cached project XML files from the previous bounded 1159-project scan have no direct Compile links to these three owners; this is not a claim that every possible external consumer was inspected.

No listener, live Store transaction, network, game, native GS executable or deployment was run. IL call-site evidence is not live transaction evidence. No original binary, full source table or Lua file is included in this batch.
