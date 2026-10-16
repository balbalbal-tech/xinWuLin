# Finite original scheduled announcement -> mobile 75

Status: validated local implementation. Driver95330 naturally exited0; 48 actual TCP/provider checks passed; Debug0 warnings/errors. Both native libraries were compiled with -Wall -Wextra -Werror and zero diagnostics.

## Source execution

Fixed GS 5988037fa7f800370581c30c23d3b12a37655a9c. The four exact scripts in SOURCE_PINS.json each define main with one Msg2SubWorld literal. Original CP936 bytes and original path bytes are retained independently from Unicode filenames. No Include, Lua4 transform, resource-model inference, OS command, or external announcement service is involved.

The existing Recovered_SystemTimeTask loads the complete pinned systemtimetask.txt (SHA256 bd35e2bbced0d165f0ea7f992cadede3d8cdbda91a9ea887257a055de7658f8f). Its real row selection calls Execute7eda68. First 04:59 selects the original northern-boss announcement. The fourth announcement is preceded by an unsupported CallBoss at every configured equal-time slot, so it is preloaded but not reachable in this finite scheduler domain. Other task types remain in the table; selecting an unsupported task fails the finite driver rather than skipping or advancing it as successful. This driver is explicitly local/test-domain; it is not wired to Host Poll.

7EDA68 resolves a preloaded root by the original signed-byte filename hash, writes PlayerIndex=0, PlayerId=0, SubWorld=-1 in that actual root, resolves and calls main with no Lua arguments, and restores normal stack/module context. The dedicated byte-function owner captures the actual Lua reference and validates it before execution. It is not represented by an ASCII or UTF8 FixedLuaFunctionReference.ModulePath. Four exact raw paths are individually registered, deduplicated by hash and exact byte equality; mismatching same-hash registration is refused. Native additionally checks the requested module hash before execution.

E48AD1 Msg2SubWorld calls 703D6C with EDI=0. It does not consult the SubWorld Lua global. 703D6C's zero-target path traverses actual online Player links, and the original PC message is 0x3D/subcode8. This PC layout is not sent to the mobile client.

## Explicit NEW mobile adaptation

Original mobile jian2Code 28a9d045635b830e32b03ef55364de13c1c4f6d8 GameSessionHandler.HandleDesignMessage (opcode75) reads sbyte channel, uint32 flags, String16 UTF8 text; channel1 is server chat. The finite mapping uses channel1/flags0 and no trailing format arguments. This is a declared cross-version adaptation, not an original GS packet equivalence.

The Host sender uses the actual peer collection under its gate, Ready + current PlayerConnection + actual lease validation; it does not use map/AOI filtering or a caller-provided recipient list. The original short GBK text is strictly decoded as CP936, then the codec strictly encodes UTF8. Empty/NUL/invalid encoding/oversized values fail; there is no multibyte truncation. Four original messages are below the 512-byte source threshold.

The callback exists only during the synchronous invocation and cannot survive its managed lease. Normal Lua failure produces the original result0 and a required log; the scheduler normally ignores that result. Mandatory broadcast-provider exceptions fail and retire this finite owner. This is not a rollback of any frames already queued.

## Build and boundaries

Depends on the final complete-login native c353f30a0bc5f18ec9c0daf79d9dd6f0c9b9d15b84c212fc56d0b452549b66a3 and its IncludeLib dependencies. New module_loader_scheduled_main export requires matched fixed_module_lua rebuild, including Windows --with-module-loader and the existing optional-export probe. Old native is rejected with scheduled_announcement_native_rebuild_required.

The mobile75 codec/receiver/cache is supplied by its separate validated batch. No NPC, reconnect, positive-Player Lua, complete calendar/WorldSet pipeline, BOSS creation, or battlefield domain is enabled by this candidate.

The Host outbound profile originally silently rejected opcode75. The candidate adds it only to the existing metric output subset; the new producer still requires Ready and an actual current Player lease. The existing queued-frame exact-ticket, selection-stamp, session-stamp, recovery, and slow-peer gates remain in force. Source dispatch logging samples the actual Core.Frame through the existing ReadMobileSaveOwnerFrame path.

Windows builder/probe were read from official main: build_native_windows.py blob4fbbee81a2a28a31f34b33e03b468f53c6b73f2e and probe_native.py blob80cb31922f885c2887f9fd7049fd0beb99e4535d. --with-module-loader builds the included C source, and the module-loader probe discovers all managed DllImport symbols. The actual Linux symbol-only probe resolved all23 imports including the new export; the previous native binary failed precisely at module_loader_scheduled_main. This does not claim a Windows runtime test.

## Validation history and reproducibility

71510 stopped at a missing official NPC script-binding compilation dependency. 47097 compiled but exposed the real outbound whitelist omission: original main ran yet75 was silently discarded. 41602 delivered the original announcement correctly but stopped at the test helper attempting forbidden JSON Ping. Final95330 uses the original native3/4 connection-clock FIFO fence and passed all48 checks. These earlier failures were not relabeled as successful runs.

Run tests/ScheduledAnnouncementTcp with five arguments: source tree, original maps_s.pak, fresh output directory, server-business/ModernLua/data/scheduled-announcements, and tests/SystemTimeTask/Resources/systemtimetask.txt. The test has no third-party recipient. Its independent fourth-root check executes the original main through a local collecting provider; it does not claim the source schedule can skip the preceding CallBoss.

The local tested dependency snapshot contains the declared final login/oldSys/calendar/AuthResume/75 dependencies. Two read-only official C# dependency files had an additional trailing LF from local text materialization; their precise tested SHA256 values are recorded separately, and no changed code tokens are claimed official bytes. Exact original Lua files retain their original byte hashes.
