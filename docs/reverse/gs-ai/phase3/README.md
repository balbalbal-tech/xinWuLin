# Frozen GS AI Phase3 publication package — Phase8 category index

This immutable incremental package adds the24-slot/23-class registry index,
constructor/member/vtable evidence, conditional template AI mapping, and bounded
active/passive/wander/escape/anchor branches. See payload/PHASE8.md and
payload/RECOVERED_AI_CATEGORIES.pseudo.cpp first. It does not replace production AI.

## Review with the existing frozen packages

1. Materialize Phase2 using its own materialize_review.py and frozen Phase1.
   This produces a writable complete Phases1..7 analysis tree. Do not substitute
   the Phase2 package root (which is itself an overlay) for a materialized base.
2. Run `python3 materialize_review.py --base <materialized-phase2> --verify-only`
   from this package. It only verifies hashes, not native execution.
3. Run with `--output <new-review-directory>` instead of `--verify-only` to create
   a fresh complete Phases1..8 analysis tree. It refuses an existing destination.
4. In that writable copy, provide the four independently authorized original
   inputs through GS_AI_INPUT_DIR per the earlier publication guide, then run
   `python3 verify_phase8.py`. It uses readelf/objdump and in-memory original
   decompression/byte comparison only. No old GS executable is run or emulated.
5. Optional exact configuration check:
   `python3 verify_phase8_config.py --npcs <authorized-original-npcs.txt>`.
   This reads/hashes the same-commit file; it never executes Lua or table content.
6. Run the existing isolated .NET8 tests via tests/ScalarCheck.csproj and its empty
   NuGet.Config. Phase8 full harness:684740 PURE assertions, zero build warnings
   or errors. Pure arithmetic tests are not evidence of original-program execution.

Neither frozen package should be modified in place. Native verifiers write maps,
so run them only in the materialized review tree. No native binaries, full tables,
credentials, runtime state, caches or compiler artifacts are included here.

## Boundaries

- Exact original class names are dynsym vtable evidence, not DWARF field layouts.
- Registry1 and3 are not interchangeable: token41 vs49 changes event targeting,
  one inactivity-expiry branch and stuck→Escape gating. Passive5 lacks proactive
  member50 search but retains attack/chase/current-location wandering.
- Area10 can request its mutable creation-associated anchor and return0, so a
  chase fallback may follow in the same tick. This is not guaranteed home arrival.
- Escape9 and baseline restoration are not a return-home operation. Local F24
  postprocess is recovery/ledger-reset evidence, not a move-home flag.
- The exact same-commit NPC table has no AI7/8 rows. AI32 exists, but being outside
  one conditional switch does not prove absence of every other behavior path.
- Specialized class internals, full patrol/container/respawn semantics, live
  loading, GS→Unity567–570/11971/2006–2009 joins and actual damage remain unknown.

Publication map suggests docs/reverse/gs-ai/phase3; root controls Git/publication.
