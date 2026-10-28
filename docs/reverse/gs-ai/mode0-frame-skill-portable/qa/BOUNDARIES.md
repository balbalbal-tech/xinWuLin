# Formal QA and evidence boundaries

## Current state
Portable candidate only. All five `*-upstream-result.json` files are exact outputs of earlier author-run workspace projects; their PASS strings are **not** evidence that this relocation has run. Independent reviewer must run this package's five projects, preserve compiler logs/actual results and verify hashes before/after. No expected-result substitution. Upstream tests were regular builds; do not claim isolated poisoned-ancestor review unless separately performed and recorded.

Required reviewer steps: (1) run verifier; (2) copy package to an unrelated temporary path, with poisoned Directory.Build.props/targets/Packages above it; (3) sequentially build/run each explicit project with resource limits; (4) compare actual scenario/check counts AND values/status to exact upstream results; (5) verify frozen payloads unchanged; (6) record actual portability/isolation outcome. Full source/native semantics review is additional, not implied by matching tests.

## Known failed/corrected author iterations
- First Mode0LookupCheck build failed with seven CS0103 diagnostics: test call named arguments mistakenly used `=` instead of C# `:`. Zero tests executed. The failure was preserved upstream; no retry occurred before root authorization.
- Final mode0 source here uses corrected r2 Program; evidence/syntax-only.diff and syntax-proof.json show exactly seven named-call syntax corrections, no changed assertions/source behavior. Author retry then passed20/34.
- Frame cold r1 had a statically found fixture error: INT_MIN frame with old F20 would trigger age expiry before intended elapsed test. Corrected cold r2 synchronizes F20 to keep target age0. Neither obsolete candidate was run.
- Frame cold r2 also omitted original Tick caller's GOT1E8DF68 read before Frame helper. Original E09427/E09431 proves required read order. Final r3 adapter restores it and tests mutation/missing-root behavior. r3 passed11/44. This package contains only final r3 compile inputs.

## Strict recovered/not-recovered distinction
Mode0Lookup is a partial control projection, not the1,350B full6C0140 function. Cache miss/allocation/construction/destruction/init remain required; returning null is allowed only on original proven rejection branches. Unknown virtual targets and dead/unregistered canonical objects do not default success.

Frame4D4A8A is an existing20B source getter, now composed, not another newly recovered AI function. Caller world-root read precedes fresh global-root/frame load. Original frame cadence, server timers, object scheduling and production actor storage remain unknown. Tick timing cases intentionally stop at required RNG or Position, not movement or cast success.

KSkill6B13E4/6B1400 are complete27B/65B field-read functions, preserving signed32-to64 extension and modulo64 address math. Their valid memory domain is explicit; native fault/lifetime equivalence is not claimed. KSkill6AA77E is189B total original source but only existing!=0/marker!=0 no-callee branch is implemented. existing0 requires6A59B6 before any marker read; marker0 requires6A6200 before marker write. No fake initialized object.

Original KSkill constructor/vtable evidence conditionally establishes function binding for the captured table, not arbitrary runtime objects or Unity resources. Canonical live wrappers and same backing are test bridge requirements. No name/ID hard join or proof live GS manager/cache storage exists.

Consumer's Gate/Dispatch remain explicit success fixtures; packet sender records observations, not delivery. Mode0Consumer virtual28/10 are also explicit fixtures. KSkillConsumer replaces those with actual source leaves and original table; special skill replacement still stops at required slot20/Timing/FP. Queue pop may already occur before failure, with no invented rollback. Actual skill cast/damage or whole monster AI is not enabled.

Original relation/search constraints continue to apply to Frame's reused search: wrap32 abs+sum, initial best65535, strict comparisons; no-target Tick can early-return via virtual eligibility/timeout/F08. No mathematical-unbounded distance or unconditional search claim.

## Publication constraints
Do not publish just the five csproj files. The whole manifest closure, source/data copies, NuGet.Config and QA evidence are required. Paths in closure.json `origin` identify provenance only and are not compiler/runtime dependencies. Future changes must make a new verified candidate, not silently modify frozen source or the upstream counts.

## r2 correction: marked is not initialized-success
Further original static inspection of6A6200..6A7145 shows rowId<=1 returns without skill/config access; empty LvlSetScript returns after earlier config work; failed script lookup logs then returns. Caller6AA77E ignores helper return and then writes marker1. Thus a nonzero marker establishes only the original **marked/skip-load** control branch, never successful script/attribute loading or a usable original skill. Existing==0 has an earlier6A59B6 boundary that is not closed by the rowId<=1 skip. Do not port that skip as a normal initialization success.

The implementation's behavior remains source-consistent: it tests the marker and preserves required uncovered branches. Names InitializedOnly6AA77E, actualKSkillField10AndInitialized28 and historical test labels/expected JSON are intentionally unchanged, but their “initialized” wording is historical shorthand ONLY. Reviewer reports, publication notes and user-facing summaries must call it marked-only/no-callee/skip-load, not successful initialization. No code or expected-result change accompanies this clarification.

Evidence: original full helper FDE6A6200..6A7145 (3909B); guard6A6228/622F ->6A7135; empty string6A6C63..6A6C6C ->6A7138; missing script6A6C97..6A6CDA ->epilogue; existing included original6AA77E assembly shows ignored return then marker write. Separate author scope gs-ai-skill-init-level-scope-r1-20261028 pins both full loader FDEs and callgraph; no original execution used.
