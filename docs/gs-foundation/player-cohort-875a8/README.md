# Three independent initial members at Player+875a8, +90be8 and +90e88

This finite slice implements the real initial constructor calls 4d92d8 -> 4f367a, 4d92ea -> a83328 and 4d92fc -> 4f2e1e. It returns actual owned initialized storage and header objects, separately or through one fixed source-order cohort. It does not modify the existing fixed37 prefix. Its next source boundary is 4d930e -> 92dba8 / +90ec8. The independent unresolved inventory is24 before acceptance and21 only after these three members are independently accepted; a future composition does not reduce that inventory again.

## Storage, writes and knownness

The address-named +875a8 member holds exactly 0x9624 bytes. It executes four 0x2588-byte clears in order, then the final DWORD at +9620. Five separate source-knownness transitions record only completed writes. CLR allocation zeros are not source evidence. Views read the actual owned backing. The following28 bytes before the next initializer remain Unknown and are not allocated by this member.

The +90be8 member holds a KAffairData tree child at+1b8, an actual three-null-word vector header at+238 and an actual circular header at+250. Its 63 original write operations include repeated tree/header defaults, two body clears and22 function-identity/zero pairs. Only scalar storage [0,168) and [260,29c) is allocated. Internal holes [168,1c0),[1c4,1c8),[1e8,238) and the final four-byte placement gap stay Unknown. The22 exact GOT-backed KMasterPrenticeProcess method identities have NativeCallable=false. Neither an executable callback nor a default successful result is supplied. The KAffairData name is supported by its exact destructor symbol; the enclosing member remains address-named.

The +90e88 member holds two actual vector headers at+00/+18, then DWORD+30 and QWORD+38. Its eight original writes leave [34,38) Unknown. Source class names are not inferred from nearby disassembler annotations. Represented extents are not native sizeof or pool-capacity claims.

Original source writes inside already accepted header constructors are represented after their actual returned child is held. Managed faults are injectable at those return boundaries, not inside their unchanged constructors. The new four clears and tail write are individually executed and fault-tested. Partial histories preserve completed source writes even when NEW cleanup subsequently removes storage.

## Source cleanup and NEW lifetime

Full original FDE [4da29c,4dacd6) has an independently decoded normal returning path of264 instructions,42 unconditional jumps,52 direct member/base calls, and one root-vptr store. Normal pool release 4bba96 -> 4bd930 calls it at4bda21; the known constructor rollback also calls it at4bbc81. No exact method symbol exists at4da29c. The role is established by actual call/argument behavior and the KPlayer vptr, not an adjacent symbol.

On this complete normal path, the +90be8 cleanup at4da6c2 is followed by the +87558 cleanup at4da6f5; no member cleanup call/read/write/free is emitted for+875a8. Its SourceCleanupEntry is therefore null, and its cleanup basis explicitly states NormalFreshParentEmitsNoMemberCall. No fabricated standalone destructor is supplied. The full constructor-EH and parent cleanup direct-call inventories are preserved, but this implementation does not claim LSDA selection, all exception paths, every other callee's transitive behavior, or all-state native trivial destructibility.

The +90be8 fresh cleanup at4f36c0 reads the held list link, then the five held vector fields, then held tree left/root: eight source reads, zero source writes or allocation releases. +90e88 cleanup at4f2e88 reads five fields of the second vector then five of the first. The null/self branches skip populated destruction. Reads operate on those exact owned headers; they do not substitute precomputed readiness. Additional color/count/opposite-link checks are explicitly NEW fresh-state guards, not claimed extra original reads.

Nonfresh tree/vector/list state refuses cleanup while retaining every actual child. The cohort continues draining other independently cleanable members in reverse construction order. A NEW cleanup exception retains the failed cohort or member for retry. Tests restore only deliberately poisoned fresh preconditions; production has no repair. NEW array clears and reference drops occur only after required source fresh cleanup succeeds and are separately counted. They are not original native frees. Borrowed views retain their actual owner and become unavailable when cleanup begins or disposal completes.

## One shared delta and evidence

The sole shared production change is AttributeConstruction/Recovered_FreshAttributeParts.cs: three fixed vector factories (a8c3d4,4f3b66,4f3bee) and one fixed circular factory (a8c3ee). Before SHA256 is02b6d6d5be6d04c9789b59edefbbc5ef330d6a063b7b833ced1b62510c24e8a1. Exact before bytes and reversible patch are retained. No arbitrary source-entry constructor is exposed.

The tree directly reuses the accepted 4f3ebe representation after proving the same nine source writes, in the same order/offsets/widths. SourceEntry9ba724 and ReusedRepresentationEntry4f3ebe remain separate. The original a83328 path did not call4f3ebe. CharacterConstruction is unchanged.

The19 dependencies are copied byte-exactly. Evidence pins the original ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf, eight parent/construction FDEs,35 adjacent spans, exact relocation identities, source writes, unknown intervals and fresh cleanup reads. One merged disassembly capture also includes two bytes past FDE4f6ad4; these are retained and checked only as captured prefix bytes, not claimed as a complete following instruction/function. Full needed component FDEs are checked separately. All work uses static original reads and our managed tests. Original GS/native/Lua execution, worlddb and the paused column16 branch are excluded.

## Reproduction

Source the approved SDK environment and set DOTNET_GCHeapHardLimit=0x20000000, DOTNET_PROCESSOR_COUNT=2, UseSharedCompilation=false, DOTNET_CLI_USE_MSBUILD_SERVER=0 and MSBUILDDISABLENODEREUSE=1. All builds are serial.

```sh
python -B tools/gs_player_cohort_875a8/check_whitelist.py --published-root "$PUBLISHED_ROOT"
python -B tools/gs_player_cohort_875a8/check_shared_delta.py
python -B tools/gs_player_cohort_875a8/run_checks.py --elf "$ELF"
python -B tools/gs_player_cohort_875a8/prepare_history.py --published-root "$PUBLISHED_ROOT" --output runtime/before-review
python -B tools/gs_player_cohort_875a8/run_before.py --root runtime/before-review --elf "$ELF"
python -B tools/gs_player_cohort_875a8/test_compiled_mutants.py --output runtime/mutants-review
python -B tools/gs_player_cohort_875a8/prepare_isolated_validation.py --published-root "$PUBLISHED_ROOT" --output runtime/source-only-review
python -B runtime/source-only-review/tools/gs_player_cohort_875a8/run_checks.py --elf "$ELF" --new-only
```

The initial new-suite Debug/Release run passes813,357 assertions and223 bounded failure/refusal cases per configuration, including69 exposed member construction boundaries and21 cleanup callbacks; both builds have zero warnings/errors. Static verification passes968 bounded corruption negatives. Only the new suite and necessary unchanged Attribute regression are run; the17 unrelated component suites are not repeated. The exact before Attribute source tree provides the baseline comparison: before/current Debug and Release each pass713,693 assertions with byte-identical complete managed stdout, and all builds have zero warnings/errors. The old Attribute test source is unchanged. All14 bounded compiled behavioral mutants build and are rejected after a passing baseline. A clean source-only copy passes all7 checks in Debug/Release with the same813,357 assertions/223 failures and byte-identical managed result. All33 source/tool/project files and the three behavior-evidence inputs match the tested copy; no bin/obj/cache was copied. Full server compilation and publishing remain parent acceptance work.
