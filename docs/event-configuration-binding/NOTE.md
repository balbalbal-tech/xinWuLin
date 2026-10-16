# Original event configuration read owner

Fixed ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. GS_FUNCTIONS.json records 13 complete FDEs, instruction bytes matched to PT_LOAD; original ELF never executed.

## Real producer and table

Startup 4B0A85 selects literal 135DD50 `\script\online_activites\online_activites.txt`; 4B0A96 invokes C3FB6E on g_EventManager. Failure prints at 4B0AAB and startup continues; it is not a successful loaded owner. Constructor C3FB28 sets pointer, count(+8), initialized(+C) zero. C3FB6E first releases previous storage via C3FFDA (pointer/count reset), opens the table through F5A0D4, obtains ITabFile+28 row count and subtracts one. Nonpositive data count fails. Success allocates count*0xE0, reads all eight columns in order, then publishes +8 count and +C=1. This candidate only admits a successfully loaded fixed immutable read snapshot; missing files and changed bytes fail explicitly rather than claiming original startup failure was success.

Record columns: 1 signed integer ID at +0; 2 signed integer Open at +4; 3 script path at +8 capacity80; 4 server function at +58 capacity32; 5 player function at +78 capacity32; 6 StartDate signed integer +98; 7 EndDate signed integer +9C; 8 description +A0 capacity64. Integer defaults zero, string default empty. Each record reads table row position+2. IDs in column1 do not drive Count/Open lookup.

Official directory at fixed GS 5988037fa7f800370581c30c23d3b12a37655a9c confirms blob e81c16fddb1728f83b272b33eb6caf05f367b308, 21671 bytes. Uploaded raw file matches this Git OID and SHA256 4fe7e06bbb6896677fb3b56c91d92fe50d8c0c70028634ce8fc62094bfc30f14. Actual table has169 rows,168 data records; every raw second-column value is0. The implementation must read these cells through KTabFile, never return a hardcoded closed-event count.

## Lua read contracts

GetEventCount registration name154BFA9/tablefile18990A0→E2E0B5→C40568. Ignores arguments, reads signedI32 owner+8, pushes one Lua number.

GetEventOpen name154BF9C/tablefile1899090→E2E02E. No argument returns zero results. Otherwise lua_tonumber then CVTTSD2SI signedI32; C40514 rejects index<=0 or >Count with-1, otherwise positional record(index-1)+4. Wrapper converts-1 to Lua0 and pushes one number. Nonnumeric/nil conversion is zero; extra arguments are ignored.

GetEventStartDate E2DF28→C40464 and EndDate E2DFAB→C404BC have the same argument/index conversion. Read record+98/+9C. Invalid/native value-1 produces one Lua nil (F859B2), not Open's numeric zero. Otherwise one signed number. Their units are decimal YYYYMMDDHH values from configuration, not epoch seconds or GS frames. Original gf_CheckEventDateEx first returns0 on Open==0; only an open record samples date("%Y%m%d%H") then checks inclusive Start and exclusive nonzero End (End0 means unbounded).

## Initialization/Player dispatch, not periodic reload

Only direct C3FB6E caller in full ELF disassembly is startup4B0A96. No periodic configuration reload caller was found. Startup4B0CA2 separately calls C40026: require owner+C, iterate records, require Open nonzero, nonempty script and server function, resolve script with F5680B, then invoke7EDC15 with Start/End and literal format at14DDF01. This is execution, not needed for the finite read snapshot and not implemented by it.

Only direct C401D4 caller is674B57, following actual EventCenter D6D774 dispatch at674B41 and using the same Player pointer. It requires initialized owner, Open, script, player function and nonnull Player; resolves via6F641C, obtains global parameter4D49B8, and calls4B223A with actual Player/script function/start/end. This is a separate positive-Player execution chain; it is not enabled by the candidate. No new timer or event-refresh policy follows from these calls.

## Current consumer

activity_normal_head.lua921 reads actual count, loops1..Count and calls gf_CheckEventDateEx. The verified all-closed file reaches the original early return for all168 records. Count/Open are therefore sufficient to preserve this specific construction path without date or Player substitutes. Candidate source is event-configuration-binding-next; independently validated on the passed module-login-construction-leaves native preimage af9c1c7eaaca7691286af28b375bb4a81d16fceab4f6c71169ccbe88a7bb1083. Start/End and open-event execution remain unavailable. Autoexec full Prepare has not yet passed.

## Validation and explicit admission

Driver41807 completed naturally with exit0: GCC -Wall/-Wextra/-Werror produced no diagnostics; Debug build had zero warnings/errors. Nine focused checks exercised exact original table loading, all168 actual Open fields, positional bounds, changed-file rejection, duplicate/late install rejection, actual Lua numeric conversion/result arity, two VMs sharing one immutable configuration owner, and absent-provider failure. A separate process against the previous Include5 native DLL verified the actionable missing-capability diagnostic. Final production bytes were compared to the compiled source.

LoadFixed requires this exact source identity and a successfully parsed KTabFile. It derives Count and each Open value from that one loaded table, then retains immutable values. It does not claim that unimplemented full native record allocation, event script initialization or startup-failure behavior ran. It exposes no arbitrary-table setter; changed/open-event inputs remain outside this fixed sample. EnableEventConfiguration requires this actual loaded owner before any root is loaded, and has a unique paired-native capability probe. Existing date constructor ABI is unchanged. Count/Open are unavailable when no owner is installed. No Start/End, Player, script execution or activity-refresh API is added. Windows native compilation was not performed.
