# Retained Sub1 selection primitive

This is an equivalent extraction of the existing Luohan selector into a shared internal primitive. It does not admit 2376/2380 or any new skill, change the current default profile, create a new RNG owner, or add a child damage event.

LuohanSubSelection remains the compatibility adapter: only177/179, the same LuohanSubTrace, the same error code for invalid source/RNG domains, the same explicit QA modifier inputs, and the same child-availability fallback. It delegates probability and ordered byte draws to SubSkillSelection. Sub2 is deliberately absent in this primitive; its probability-zero attempt still draws. A selected child substitutes the stage dispatch, not an additional hit. Caller-owned target validation and damage are outside this primitive.

The retained equation is clamp(baseProbability + trunc0(attribute9f * factor /100) + add105 + addE3 + signed16Record + byteBonus,0,100). Factor is a probability coefficient, not a damage multiplier. No implicit native actor values or initialization are introduced.

The source basis is the checked-in whole-cast/RECOVERED_CONTRACT.md section B, which explicitly reconstructs a pre-reset review. Its original runtime35-next disassembly package was not restored. The current code and five retained vectors are independently reread from pin0bc20f8; this change is not a new original-ELF verification.

Tests compare complete serialized traces against a test-only, class-name-renamed copy of the original selector, retain the five selection vectors, independently cover signed-byte and255 wrap arithmetic, old domain errors and factor/truncation. Current production ActiveSkillService is exercised in-process through its explicit isolated-QA preparation, actual Cast, real transition dispatch, isolated canonical target HP, production history validation, JSON coldread and duplicate replay. Save callbacks are test-local; these are not durable full BusinessStore cold-open or network tests. No listener, original GS, Lua execution, client, old save or deployment is used.

The next2376/2380 increment requires a separately versioned opt-in identity, owned acceptance witness/seed, actual Host/Store selected damage, source-cost preservation and durable replay. This extraction alone is not that complete increment.
