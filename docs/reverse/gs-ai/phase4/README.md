# Frozen GS AI Phase4 publication package — Phase9 script/SMAI boundary

This immutable overlay adds actual native source-field→OnCreate and registered
script-export→SMAI/current-pointer/point-queue chains. The missing original brain
script bodies remain explicit: these chains are NOT asserted to join for AI32.
Read payload/PHASE9.md and payload/RECOVERED_SCRIPT_AI.pseudo.cpp first.

## Reproduce in a new analysis copy

1. Materialize Phase3 using its frozen helper and an exact materialized Phase2.
   A Phase3 overlay package root is NOT a complete materialized base.
2. `python3 materialize_review.py --base <materialized-phase3> --verify-only`
   checks all package/base/result file hashes without writing or running binaries.
3. Replace `--verify-only` with `--output <new-directory>` to make a fresh complete
   Phases1..9 analysis tree; existing destinations are refused.
4. In that writable copy only, set GS_AI_INPUT_DIR to the separately authorized
   original input directory from earlier guides. Run `python3 verify_phase9.py`.
   It uses readelf/objdump and byte/hash comparison, not GS/Lua execution/emulation.
5. Optional `python3 verify_phase9_config.py --npcs <authorized-original-npcs.txt>`
   validates the exact Git blob and selected fields; it does not execute Lua or
   fetch source. The saved tree response is a fixed GitHub observation, not a new
   online recheck. Exact same-commit coexistence is not live loading equivalence.
6. Existing isolated .NET8 tests: tests/ScalarCheck.csproj and empty NuGet.Config.
   Entire pure harness713639assertions PASS; pure tests are not original execution.

Verifiers write evidence maps: do not run them in any frozen package/base. No
original binary, full table, script body, credentials, runtime data, compiler
artifact or cache is shipped. Root alone handles Git; production remains unbound.

## What changed / what did not

- 107AI32source rows:101nonempty behavior-script paths,75unique;6empty. AI2also
  has one nonempty script row. The original creation callback is not AI32-exclusive.
- Native registration of ChangeNpcToFight, AddUnitStates, PushAiParam and
  ClearAiParam is tied to original table symbols/relocations and caller bytes.
- ChangeNpcToFight and AddUnitStates(type7) can select0..23, but update current
  pointer only, NOT baseline. Factory slot16 remains unpopulated.
- SMAI17/18/19 queued idle reads5DWORD records at actor+1008 and can request
  command2;19 requeues BEFORE pop and drops a full-queue requeue. It returns0 even
  after requesting movement. Decision/request is not actual move/arrival.
- The75brain files are absent only from the exact committed script subtree.
  AI32row→specific script action/native AI/graph/runtime/Unity567–570 remains unknown.

Publication suggestion: docs/reverse/gs-ai/phase4; frozen Phases1/2/3 stay untouched.
