# GS foundation reconstruction

Static recovery from pinned GS files and ELF bytes, followed by independently tested managed modules. Original GS is never executed. No module depends on worlddb or client-exported gameplay tables.

## Evidence snapshot versions

Each stage's frozen source-file checksums describe that stage's committed revision. A later tested composition may intentionally change an earlier Bootstrap/CLI file; the old manifest remains historical evidence and is not silently rewritten to bless the new code. Use the corresponding stage commit to reproduce its complete original manifest, and the newer integration's dependency/change hashes and regression checks for current behavior. Test runners write current outputs under ignored `runtime`, never over frozen evidence.

## Stage 1: KAPK input reader

[Format, source symbols and bounds](pak/README.md), [immutable file hashes](pak/SHA256SUMS).

The standard-library Python reader is a reproducible static reference, not yet the production .NET configuration adapter. It handles stored, compressed and fragmented members and hashes original path bytes. Both original packages have been fully decoded without writing their members: 57,585 entries / 183,683,341 output bytes; exact aggregate digests reproduced independently after integration. Sixteen tests and twelve original instruction-range checks pass. Original map-list bytes and the 113-byte Quanzhou `.wor` are included as fixtures, with code-page limits documented. Full PAKs/ELF are not duplicated in Git.

Run from the repository root, supplying your local original inputs:

```sh
export GS_PAK_INPUTS=/path/to/gs/data
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
(cd docs/gs-foundation/pak && python3 -B -m unittest -v test_gs_pak.py)
python3 -B docs/gs-foundation/pak/verify_witness.py "$GS_ELF"
python3 -B docs/gs-foundation/pak/gs_pak.py "$GS_PAK_INPUTS/settings_s.pak" --verify-all
python3 -B docs/gs-foundation/pak/gs_pak.py "$GS_PAK_INPUTS/maps_s.pak" --verify-all
```

Missing original packages cause the three package-dependent unit tests to report a skip; a synthetic-only run is not full acceptance. Explicit full-package runs above must reproduce the checked-in `evidence/*-validation.json`. Package names/IDs do not prove NPC script execution or GS-to-Unity resource mappings. Loose-file precedence and configuration parsing are separate layers.

## Stage 2: application-frame validation and handler directory

[Recovered rules and original name/address mapping](network/README.md). The maintained C# module lives in `server/GS/Network`; standalone tests in `tests/GsFoundation.Network`. It validates the pinned original length table and exposes 71 proven handler names as metadata. All business execution remains unavailable, and no socket/login/session implementation is claimed. Post-integration validation passed six .NET scenarios covering all opcode/variable-length boundaries plus five ELF verifier tests. Build products are isolated under `runtime`, outside the parent server's source glob.

```sh
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
python3 -B tools/gs_network/verify_elf.py
python3 -B tests/GsFoundation.Network/test_elf_verifier.py
dotnet run --project tests/GsFoundation.Network/GsFoundation.Network.Tests.csproj
```

## Stage 3: native managed package reader

The maintained .NET reader now lives in `server/GS/Pak`, with [source-address mapping and byte ownership guarantees](pak-dotnet/README.md). It reads original bytes directly without spawning Python. The 26-category suite and full 57,585-member pass reproduced both frozen Python aggregate digests after integration; build has zero warnings/errors. Directory CRC and defensive bounds are explicit NEW hardening. The module does not yet mount packages or parse INI/Tab/Lua.

```sh
dotnet run --project tests/GsFoundation.Pak/Recovered.GsPak.Tests.csproj -- \
  "$GS_PAK_INPUTS" runtime/gs-pak-validation.json
```

## Stage 4: INI/Tab byte semantics (static reference)

The [KIniFile/KTabFile contract and reference tests](../gs-server-authority/config-loading/README.md) preserve case-sensitive signed-byte hashing, hash-collision identity, default/missing/empty distinctions, raw-byte truncation, TAB cells and blank-row numbering. Thirty reference tests and 197 original ELF/configuration checks pass. Normal startup chooses loose-file open first, then package open if it fails; a successfully opened malformed file is not automatically replaced from PAK. The special KTabFile pre-transform branch and production managed text adapter remain incomplete.

## Stage 5: local connection indices and raw records

[Original allocation/removal trace and scope](connections/README.md). The managed pool preserves the proven dense index/ inverse-index order and five original diagnostic labels. Ten .NET scenarios and five static verifier tests pass after integration. Pool identities, checked generations and serialization are NEW safety measures. This is local bookkeeping only: authentication, real connections, role attachment and full native disconnect remain unimplemented. The audit also corrects `0x4862f2` to a no-op, with actual adjacent cleanup at `0x4862fc`.

```sh
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
python3 -B tools/gs_connections/verify_elf.py
python3 -B tests/GsFoundation.Connections/test_elf_verifier.py
dotnet run --project tests/GsFoundation.Connections/GsFoundation.Connections.Tests.csproj
```

## Stage 6: injected lifecycle and world heartbeat phases

[Original names, source addresses and machine-visible limits](lifecycle/README.md). `KSwordOnLineSever`, `KCoreServerShell`, world message/update passes, active-region stages and player-to-NPC composition are represented in a separately tested scheduler. Twelve scenarios / 87 checks and 37 original-byte checks pass after integration. Entity callbacks and generation policy are explicitly NEW adapters. Full startup dependencies, original clock defects/CPU fallback, live game services and persistence are not implemented. Ordinary verification writes only under `runtime`, leaving frozen evidence unchanged.

```sh
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
export DOTNET=/path/to/dotnet
bash tests/GsFoundation.Lifecycle/run-tests.sh
```

## Stage 7: managed plaintext configuration readers

The maintained [KIniFile/KTabFile C# readers](config-dotnet/README.md) now preserve the accepted byte contracts directly, without invoking Python. Post-integration Release build passes 953 checks against 65 fixed-reference cases, 6,810 matrix cells, 72 hash vectors and four original non-secret fixtures; oracle regeneration is byte-identical. `KTabFile` requires an explicit confirmed-plaintext mode and rejects unknown/pre-transform-required inputs. Filesystem selection and the original KAes path-selector/transformation remain separate, unimplemented by this reader.

```sh
dotnet run --project tests/GsFoundation.Configuration/Recovered.GsConfiguration.Tests.csproj -- \
  tests/GsFoundation.Configuration/reference-vectors.json
```

## Stage 8: explicit file-source precedence

[Mount and cold-lookup rules](filesystem/README.md) now have an immutable in-memory C# adapter with origin metadata. Twenty-five categories / 49 assertions and fifteen code-range witnesses pass after integration. Exact/lowercase loose-open observations precede the first matching successful package; empty or malformed opened content is not silently replaced. The pinned input inventory distinguishes two mounted KAPK files, one rejected PACK file and two absent configured packages. Host-disk root/symlink handling and the original warmed global ID cache are not implemented by this layer.

```sh
dotnet run --project tests/GsFoundation.Files/Recovered.GsFiles.Tests.csproj -- \
  "$GS_PAK_INPUTS" runtime/gs-files-validation.json
python3 -B docs/gs-foundation/filesystem/verify_evidence.py "$GS_ELF"
```

## Stage 9: transport envelope evidence

[Concrete async stream and framing audit](transport/README.md) resolves the ingress receive implementation inside the ELF: 2/4-byte little-endian total lengths including headers, with optional identify byte and payload transform. The inspected initial client path uses a five-byte header; other handshake phases alter width. Seven static verifier tests pass after integration. This stage does not implement a socket, transform, authentication or login. The existing application-opcode length table and Godot JSON format are separate layers.

## Stage 10: plaintext/pre-transform selector evidence

[The original KTab selector](../gs-server-authority/config-selector/README.md) uses `settings/xx_config.ini`, cached initialization state and exact original request-path bytes. The pinned loose and package copies agree: `Switch=0` selects plain on cold start. Twenty control-flow tests and 417 original-byte checks pass after integration. Enabled matching paths remain unsupported-transform; file suffixes are not evidence. Missing/open-failure retries and configuration appearing between factory/stream calls are recorded. No keys or transformation algorithm are included.

## Stage 11: actual read-only configuration entry

[`GsConfigInspect` and the bootstrap composition](bootstrap/README.md) now read explicitly supplied original files using the maintained .NET modules. Post-integration acceptance passes ten C# scenarios / 54 checks, seventeen actual CLI checks and twenty-three original-byte checks. The original input set yields version `309` from `GameSvrVerion`, settings source key2/mount0, two mounted KAPK files, one rejected PACK file and two not-supplied packages. `ConfigurationReadSuccess=true` is a narrow inspector result; `ServerReady=false` is permanent in this entry. No servercfg credentials, relative-cwd guessing, lifecycle launch, DB/login, TAB auto-detection or original GS execution occurs. The CLI accepts explicit file arguments, never resolves INI/member names into arbitrary disk paths, and is not an atomic hostile-filesystem sandbox.

See the module README for exact input bindings and repeatable CLI examples; tests write only under ignored `runtime`.

## Stage 12: unverified raw-envelope buffer

[The bounded in-memory transport splitter](envelope/README.md) handles explicit 2/4-byte length modes, optional identify-byte location, fragmentation, concatenated frames and retained partial tails. Post-integration Release validation passes thirteen scenarios / 704,616 assertions and ten ELF verifier tests. Every result remains `Recovered_UnverifiedRawEnvelope`: no identify verification, payload decoding, application dispatch, authentication or socket is provided. Sticky faults, safe mode changes, owned copies and allocation-before-cursor-commit are documented NEW policies.

## Stage 13: GS map and fixed NPC record inputs

[Direct map/region parsing](map-inputs/README.md) now reads original bytes rather than client spawn exports. Post-integration validation passes eighteen categories / 412 assertions, fourteen ELF ranges and sixteen source strings. The pinned Quanzhou map describes 540 inclusive region candidates: 301 present members and 239 absent members, with 38 fixed NPC records across 36 regions. Both C# reports exactly match an independent original-package scan. Absent members are not automatically treated as whole-map failure. ServerCount chooses the worldset filename; ServerIndex is a separate caller-supplied assignment selection. These are input descriptors only: no NPC instantiation, script execution, gameplay grants or Unity resource mapping is implied.

## Stage 14: receive callback contract and decoder blocker

[The static callback audit](transport-callback-contract/README.md) now proves original parameter order, marker state arithmetic, opposite identify/decode success conventions, and failure rollback of state but not the consumed cursor. Twelve independent verifier tests, three full function hashes, twenty-six instruction witnesses, six call targets and two callback relocations pass after integration. The pinned `KSG_DecodeBuf` contains argument preparation followed by five NOPs; a functioning transformation is not established. No substitute decoder, valid-state generator, handshake, authentication or dispatch is implemented. Raw envelopes remain unverified.

## Stage 15: original fixed-NPC definition references

[The byte-preserving NPC catalogue](npc-definition/README.md) resolves all 38 Quanzhou fixed records through paired name replacement, template-name hashes and 20 resource keys in each of two separately labelled original-source profiles. Post-integration Release validation passes 22 categories / 1,654 assertions, seventeen ELF ranges and five literal strings; independent raw-package scans reproduce both full reference chains. Loose and package tables differ and are not mixed. Unused record words +72/+74/+76 remain unnamed, table row numbers are not template IDs, and script-file existence does not establish registration. No NPC creation, script execution or Unity model binding occurs.

## Stage 16: managed table selection state machine

[The explicit C# selector](config-selector-dotnet/README.md) classifies proven cold plaintext inputs and preserves cached initialization, failed-open retry, factory/stream ordering and exact path matching. Post-integration Release build passes 285 checks against 36 fixed Python cases / 39 steps plus the original package member and forty allowed configuration fields. Oracle regeneration is byte-identical. Unknown source/state and insufficient observations stay Unsupported; transformation and writable modes remain unavailable. The module retains only permitted field projections and fingerprints, with no full configuration export or automatic reload.

## Stage 17: original map queries through the inspection entry

[The optional Map100 CLI integration](map-inspection/README.md) reads original map-list/worldset/wor/region bytes through the same mounted-source selector. Post-integration tests pass 97 map assertions and seventeen new CLI checks; the prior 54 bootstrap assertions and seventeen CLI checks also remain green. The real input produces 540 candidates, 301 readable / 239 absent members and 38 fixed raw records, with both independent reference digests reproduced. An explicit loose wor edit changes computed bounds, hash and source; malformed present input is rejected without fallback. NEW cumulative budgets and first-decode-failure termination avoid partial scans being called complete. World/NPC creation, scripts and ServerReady remain false.

## Stage 18: NPC/player heartbeat entry decisions

[The actor entry contract](actor-heartbeat/README.md) preserves the actual 32-bit NPC same-frame gate and write-before-kind-11 order, plus the player's exact-second latch arithmetic. Post-integration Release validation passes 26 categories / 52,080 assertions and 300 original-byte/branch/call/RTTI checks. Results explicitly stop at an unrestored NPC body or an unexecuted player call; no entity is updated by this module. Player task handling precedes the missing-NPC return in the source, so it is not silently moved behind an association guard. Original body calls remain a finite static directory, not empty-success implementations.

## Stage 19: session routing predicates and clock units

[The session/entity-gate contract](session-routing/README.md) separates numeric function return, dispatch attempt and authentication. Nineteen static tests verify fifteen function hashes, sixty-six instruction spans and forty-three calls. The packet path's nonnegative association predicate and the separate maintenance ownership comparison are documented independently. The connection deadline addition is now proved to be 90 logical frames, while last-activity wall time uses a separate field. Connection comments and test captions were updated without changing behavior; all 69,877 pool assertions remain green. No session transition, authentication, arbiter result or packet execution is supplied.

## Stage 20: live-source NPC definition inspection

[The optional NPC-definition CLI path](npc-inspection/README.md) composes the actual Map100 queries, selected file origins, cold table selector and definition readers. Each complete original package/explicit-loose profile resolves 38 records to 20 template/resource keys; their different name-replacement behavior remains visible. Post-integration acceptance passes 52 new assertions and 32 CLI checks, all prior bootstrap/map assertions and CLI checks, plus both old runner entry points and 23 bootstrap ELF checks. An explicit loose-template edit changes the actual resolved resource and source hash. Missing/unknown selector, pre-transformation, collisions and incomplete inputs never become invented NPCs. The result remains a read-only catalog, with no Lua, entity or model instantiation.

## Stage 21: script registration and startup source contracts

[The script-registry audit](../gs-server-authority/script-registry/README.md) proves rooted loose-directory discovery, optional manifest filtering, name/hash registration and separate lazy source loading. Post-integration checks pass 224 portable / 366 full-input assertions against the original ELF, packages and raw source blobs. Pinned loose script_init disables its two Init rows; the package enables them. Datacenter has an independent C++ startup attempt and remains conditional on successful registration/loading and later event initialization. Missing script_s.pak therefore does not establish that no loose registration route exists. No Lua executor, live registry or dynamic NPC effect is claimed.

## Stage 22: managed script-startup catalogue

[The byte-only startup reader](script-startup/README.md) preserves original row order, nonzero Enable semantics, clipped raw script/function cells, optional manifest prefix rules and explicit selector observations. Post-integration Release validation passes 566 checks against the actual package/loose inputs; 49 independent Python cases regenerate byte-identically. The pinned loose profile produces zero table-call candidates, the package produces two, and the absent manifest stays NotSupplied. Candidates are distinct from registrations, source loading and execution; there is no filesystem scan or Lua host. Undefined integer overflow and allocation bounds have explicit NEW rejection policies.

## Stage 23: fixed raw NPC command FIFO

[The five-slot actor command queue](actor-commands/README.md) implements six-int32 storage, full rejection, native wrap order, cursor-only Clear and kind-only Pop. Post-integration Release tests pass eleven scenarios / 464,067 assertions plus fifteen static verifier tests. Input/output copies and valid-cursor guards are explicit NEW managed policies. Source consumption pops before a later opaque validator, so removal never means execution. Admission, immediate commands, skills, movement, authentication and tick execution remain outside this storage module.

## Stage 24: original Barrier and MapTrap grids

[The RegionGrid reader and static query](region-grid/README.md) restore the original 16×32 Barrier array and MapTrap-script-ID runs. Post-integration Release tests pass 23 categories / 571,934 assertions; independent original-package/ELF checks pass 1,839 checks and reproduce the same 301-member digest. Source triangle equalities, signed GS coordinate division and cell/region order are preserved. Short-file loading clears Barrier but retains the explicitly supplied prior trap state. A package-member miss alone never creates a zero grid. Dynamic occupancy, pathfinding, movement admission, trap execution and Unity coordinates remain outside this query API.

## Stage 25: actual script-startup source inspection

[The optional script inspection entry](script-inspection/README.md) reads the real selected manifest/script_init sources in original order using one explicitly isolated cold selector model. Post-integration tests pass eight scenarios / 48 assertions and 31 CLI checks; Bootstrap, map and NPC old runners were each executed independently and remain green. The original package/loose result is 2/0 call candidates; changing an explicit Enable produces 1 with a changed hash. Cross-feature duplicate loose bindings are rejected before CLI reads. Missing manifest, source rejection, parser failure and cumulative-budget failure remain distinct; no registry, Lua or callbacks are executed.

## Stage 26: segmented actor indices and raw identity steps

[The actor-pool subset](actor-pool/README.md) implements proved per-block slot selection/reuse, separate storage/membership observations, the exact 32-bit identity step and delayed-delete equality decision. Post-integration Release validation passes twelve scenarios / 883,918 assertions plus nineteen static verifier tests. The original Player dimensions reserve six block-zero slots, giving 1,794 usable indices. Player and associated NPC share identity but keep distinct indices. Missing object-block construction consumes no slot or identity; constructors, native cleanup and live actor/heartbeat binding remain unrestored. New local generations are separate safety metadata, never authentication.

## Stage 27: callable original-source world-map queries

[The world-map query API](world-map/README.md) binds one immutable descriptor/source pair and returns static Barrier codes, MapTrap IDs and independent known/unknown/rejected field states at original GS integer coordinates. Post-integration Release validation passes 27 categories / 925,292 assertions; 1,498 independent package/dependency checks reproduce 462,336 original point results. Private bounded caching never stores caller prior state or crosses source profiles. Missing regions stay unobserved, short files require explicit prior for retained traps, and code 0 never implies movement admission. The full-map fixture explicitly raises the entry cap to 540; default remains 512.

## Stage 28: complete independent Character reset fragment

[The Character reset implementation](actor-initialization/README.md) now performs the complete direct write set of source helper `0x5ffada`: ten scalar fields, a 60-byte clear and the subsequent one-byte `0x20` overwrite. Post-integration Release tests pass nine scenarios / 130,444 assertions plus twenty static verifier tests. Identity, kind, heartbeat stamp and command-queue observations remain unchanged or explicitly unknown. Ordered constructor/template/Player evidence records later writes and unresolved prerequisites; this fragment does not announce a ready NPC or bypass attribute/subobject initialization.

## Stage 29: original-coordinate point query entry

[The bounded point-inspection CLI](point-inspection/README.md) now accepts up to 64 explicit original GS coordinate pairs and uses the same byte-derived map descriptor/source. Post-integration tests pass seven scenarios / 46 assertions and 25 CLI checks; all four prior runners were independently rerun with unchanged assertions. Original triangle 1/0, cross-region trap IDs, outside 255, unknown regions, short-file prior requirements and a deliberate loose-grid edit are verified. Assignment/metadata gates remain; an unrelated bad region never changes the requested point's own evidence. Results retain Movement=NotPerformed and independent field knowledge.

## Stage 30: closed owner and NPC index initialization operations

[The actor-subobject implementation](actor-subobjects/README.md) closes the actual sole callee of NPC index setup: owner assignment plus six zeroed dwords, its null-owner wrapper, and the ordered three-index/self-association writes. Post-integration Release tests pass ten scenarios / 180,842 assertions and twenty-two static verifier tests. Managed reference identity is preserved without pretending to be a native pointer or registered KNpc. Attribute cleanup/preparation still includes unlinking, virtual cleanup and conditional event-owner attachment; those prerequisites are recorded rather than replaced by memset or success callbacks.

## Stage 31: closed normal Core/Character construction

[The normal-construction module](character-construction/README.md) now creates actual held Core/Character state by composing every proved normal callee: two independently owned fresh tree headers, KNode→KIndexNode type transitions, null-owner initialization and Character reset. Post-integration Release validation passes twelve scenarios / 395,186 assertions plus nineteen static verifier tests. All twenty normal calls are closed; nine native exception-unwind calls are retained as unimplemented evidence. Empty containers come from original stores, never a shortcut for clearing live trees. Identity and unwritten padding stay unknown unless explicitly observed; no NPC/Player, pool materialization or world registration is claimed.

## Stage 32: explicit legacy clock arithmetic

[The isolated clock reference](clock-reference/README.md) preserves the original wrapped frame expression, raw CPU fallback threshold, accepted-frame statistics, division faults and nested baseline reset with two ordered timeval observations. Post-integration Release validation passes 27 scenarios / 100,501 assertions and 73 independent checks, including 24 cross-language vectors and four unchanged default-scheduler files. Missing samples and the forced-path diagnostic remain explicit pending program points; no clock, log or world call is invented. The historical starting-microsecond omission is represented only in this reference; the default monotonic scheduler is unchanged.

## Stage 33: complete NPC child +0x1058 construction and reuse

[The bounded child module](npc-construction-prerequisites/README.md) implements the complete three-function constructor/reset closure with exact byte/DWORD writes. Post-integration Release validation passes twelve scenarios / 1,524,964 assertions and eighteen static verifier tests. Construction establishes only 31 bytes; two 79-byte tails remain unknown or retain explicit observations. The reuse reset preserves +0xb8/+0xbc, unlike construction. Its 189-byte observation prefix is explicitly not native sizeof. A nine-child dependency inventory records the remaining NPC/attribute prerequisites without skipping their side effects or claiming pool-ready entities.

## Stage 34: concrete intrusive node/list operations

[The owned-node module](intrusive-lists/README.md) implements eleven original finite entries: KNode/dual-sentinel construction, forward/backward queries, before/after insertion, append and unlink. Post-integration Release validation passes 25 scenarios / 1,492,014 assertions and 661 independent checks. Source no-op ordering and pointer-write order are retained; duplicate, cross-list and sentinel mutations have explicit NEW atomic rejection. Nodes can be detached and reused without implicit deletion. Attribute construction may reuse the fresh list, while virtual destruction and region membership side effects remain separate.

## Stage 35: complete normal fresh attribute construction

[The attribute constructor](attribute-construction/README.md) composes all 26 concrete children and final scalar/owner writes of source `0x60633c`. Post-integration Release validation passes fourteen scenarios / 713,693 assertions and eighteen static verifier tests. Eighty normal paths, 93 calls and 201 expanded writes establish disjoint child ranges and exact preservation; all 484 unwritten bytes in the bounded 3384-byte representation remain unknown. Published tree/list implementations are reused with ten dependency hashes unchanged. This closes normal construction, while attribute cleanup `0x606ee2`, complete NPC construction and pool materialization remain separate.

## Stage 36: complete normal region construction and separate reset

[The region state module](region-construction/README.md) holds six independent concrete lists and the complete source constructor/reset write sets. Post-integration Release validation passes twenty scenarios / 930,371 assertions and 72 independent checks; direct default-project dependency builds also pass. Construction establishes MapTrap zero while Barrier stays unknown, with 2,092 unwritten bytes preserved across the source's 8,072-byte extent. The separate 3,588-byte reset preserves lists, Barrier, MapTrap and activation. Explicit grid-decision composition is distinguished from a native loader or inferred file failure; no missing PAK member silently creates a region.

## Stage 37: coordinate assignment on held regions

[The additive placement operation](region-placement/README.md) writes the eleven original coordinate/packed-ID DWORDs directly on the existing region state, with exact low16/32-bit-wrap behavior and preserved lists, grids and unknown bytes. Post-integration tests pass fourteen new scenarios / 178,724 assertions and 107 independent checks; unchanged constructor/reset tests pass twenty scenarios / 930,394 assertions and 72 checks, including the documented extra reflection checks. Default-project builds also pass. Two prior files have explicit old/new hashes; the historical freeze remains intact. Separate index arithmetic/store does not complete the unresolved path context, neighbor-index loop or world-array setup.

## Stage 38: internally constructed fresh attribute reset

[The fresh-only reset factory](attribute-fresh-reset/README.md) internally constructs actual attribute state, follows the proved `0x606ee2` path and retains all 26 child identities. Post-integration Release validation passes fourteen scenarios / 697,234 assertions and 22 static verifier tests. Seventy-six reachable entries, 29 branches and 37 field reads are justified by prior constructor/reset writes; nonempty, unknown-owner and nonself inputs do not silently succeed. Only a no-argument factory is exposed, with 223 bounded-prefix bytes still unknown. Reused cleanup and full NPC construction remain unimplemented, including preservation across the other NPC child constructors.

## Stage 39: packed-neighbor indices on held regions

[The bounded neighbor operation](region-neighbors/README.md) now writes the eight source index DWORDs using exact signed16 deltas, signed32 dimension tests and wrapped index arithmetic. Post-integration tests pass fifteen new scenarios / 459,878 assertions and 92 independent checks; unchanged constructor and placement suites pass twenty / fourteen scenarios respectively, with the constructor's 72 original checks also passing. Unknown packed bytes trigger explicit NEW all-input admission with no writes. The actual lists and every non-index observation remain unchanged. Historical revision manifests stay intact; full path context, array setup and member loading are still separate prerequisites.

## Stage 40: exact +0xef8 header prerequisites

[The two header constructors](npc-child-ef8/README.md) close eight source functions and ten ordered QWORD writes per 80-byte prefix, preserving distinct embedded records. Post-integration Release validation passes ten scenarios / 517,596 assertions and eighteen static verifier tests. The first logically empty outer temporary still requests a real 64-byte pointer map before node allocation, copy and mandatory temporary destruction; those are not skipped or called complete. This checkpoint establishes only the finite local helper footprints, not whole-child preservation or NPC readiness.

## Stage 41: original byte path context

[The owned path context](path-context/README.md) closes prefix mutation, the parent/dot reduction order and distinct loose/package byte builders. Post-integration Release validation passes 24 scenarios / 202 assertions and 326 independent checks, including 244 complete-buffer vectors that preserve post-NUL bytes. Default-project builds also pass. Required prior storage, null/empty/lookahead differences and NEW bounds remain explicit. Existing FileSource/Pak bytes are unchanged, broader raw outputs are not silently admitted into their canonical subset, and no host CWD change, file opening or world setup occurs.

## Stage 42: complete allocation-size arithmetic

[The source element-count helper](allocation-arithmetic/README.md) preserves the full 64-bit unsigned `0x591bf9` branch: inputs above 511 return one, smaller nonzero inputs divide 512 by width. Post-integration Release validation passes seven scenarios / 166,266 assertions and six static tests. Zero explicitly reports a managed division exception rather than a fabricated count or native process fault. This finite arithmetic performs no allocation and grants no container readiness; the managed storage/lifetime adapter remains separate.

## Stage 43: conditional empty-storage allocation/lifetime contract

[The +0xef8 contract](ef8-allocation-contract/README.md) records 123 conditional local entries and all twelve successful allocation/release events, including independent held copies and node-before-map temporary release. Twenty post-integration static tests pass. Original 64-byte maps retain seven locally unwritten slots; 504/500-byte payloads remain locally uninitialized. TCMalloc bodies and hook dispatch are identified but unexecuted, with callback noninterference explicitly conditional. This evidence checkpoint supports a separate NEW managed backend; it does not ship that backend or claim native allocator equivalence.

## Stage 44: actual source-driven region-array layout

[The bounded normal layout phase](region-array-layout/README.md) now creates and places actual owned regions from the byte-backed descriptor, using exact stem formatting and the recovered prefix/coordinate/reset/index sequence. Post-integration validation passes eleven new scenarios / 1,772,231 assertions and 678 independent checks; four prior suites and default-project builds also pass. Original Map100 creates 540 regions and 4,320 checked neighbor indices; editing its raw rect creates four objects. All construction precedes the source publication marker, NEW refusal preserves explicit partial state, and Barrier remains unknown. Member loading, NPC creation and whole-world readiness are not claimed.

## Stage 45: owned managed empty +0xef8 storage

[The explicit NEW managed adaptation](ef8-managed-storage/README.md) now creates real map/node backing arrays, independent held copies and the exact normal temporary-release sequence. Post-integration Release validation passes sixteen scenarios / 272,082 assertions, eighteen observation/dependency tests and the twenty original contract tests. All eight injected failures clean up without publishing a child. The twelve storage events stay distinct from two late scalar stores and later NEW owner disposal. Unknown map slots, node payloads and 176 scalar bytes remain unknown; TCMalloc, native hooks and complete NPC readiness are not claimed.

## Stage 46: source-ordered held region-member effects

[The bounded member loader](region-member-loading/README.md) applies original Barrier and MapTrap effects directly to existing regions, retaining earlier writes when later reads fail. Independent post-integration validation passes seventeen scenarios / 936,111 assertions, 1,910 checks, five unchanged regression suites and ordinary default-project builds. All 301 supplied Map100 members agree with the independent original-PAK projection; 36 stop before NPC processing and 265 before virtual file release. The 239 unobserved candidates receive no loading writes. Only the explicitly observed whole-open-failure branch closes through outer return one; positive member completion and world readiness remain unclaimed.

## Stage 47: consecutive NPC +1228/+1240 fresh children

[The two-child construction component](npc-child-1240/README.md) creates the original fresh vector and two owned tree headers, applies scalar writes, then clears the same proved-null headers in source order. Independent post-integration Release validation passes twelve scenarios / 150,482 assertions and eighteen static tests, plus all three unchanged Character/Attribute/FreshReset suites. Twenty-one normal paths close without node allocation or callbacks; 31 bytes remain unknown in the bounded prefix. Two public factory additions are verified against complete before/after source hashes. Complete NPC construction, reused cleanup and pool readiness remain separate.

## Stage 48: actual layout through the configuration entry

[The opt-in layout inspection](layout-inspection/README.md) composes the real byte-backed map descriptor with actual held region construction and reports bounded state/identity digests. Independent post-integration validation passes six scenarios / 52 assertions, 47 CLI checks, three full-state cross-language oracles and three byte-identical historical CLI comparisons. All five old runner entrypoints also pass independently, retaining ten assertion files unchanged. Original Map100 produces 540 regions / 4,320 neighbor stores; an original rect edit produces 4 / 32. Explicit caller observations are fingerprinted only, partial construction remains visible, and earlier map-scan failure retains exit two. Member loading, registration and server readiness are still false.

## Stage 49: NPC +1388 and actual +144c queue ownership

[The next source-order pair](npc-child-1388/README.md) preserves the two-byte child constructor and owns the existing concrete five-slot FIFO with its exact cursor initialization. Independent Release validation passes eleven scenarios / 565,846 assertions, fifteen static tests and the unchanged FIFO suite of eleven scenarios / 464,067 assertions. Historical constructor observations retain 187 / 120 unknown bytes despite later real queue mutations; NEW backing values do not rewrite source knowledge. No earlier source/test file changed. Admission, execution and complete NPC construction remain separate.

## Stage 50: real KPlayer construction inventory and closed leaf

[The player construction audit](player-construction/README.md) proves the real pool call, KPlayer vtable/RTTI and native array stride, inventories 90 normal direct calls / 100 stores, and separates 53 unwind calls. The independently implemented +35c leaf owns exactly 32 source-established bytes. Post-integration Release validation passes 601,896 assertions, the exact ELF verifier and eight mutation-rejection checks; seven dependencies and four shared files remain unchanged. This is a direct dependency inventory with one finite prerequisite, not a complete transitive Player footprint or constructed player. [Integration verification](player-construction-integration.json) is outside the strict frozen artifact directory.

## Stage 51: owned package-file release and four-slot recycling

[The concrete managed lifetime adapter](packfile-release/README.md) implements the proved exclusive normal close/recycle/holder sequence with real privately owned bytes, generation-safe leases and four actual cache slots. Independent post-integration Release validation passes eighteen scenarios / 30,096 assertions, 7,581 independent checks and three identical default-reference results. Full-pool retirement performs both source close passes; failed ownership validation retains the holder resource. NEW managed disposal and locking remain explicit, native allocators/hooks never run, and the unchanged region-member loader still stops before release until separately tested composition.

## Stage 52: complete fresh NPC +1928 child

[The late-child component](npc-late-children/README.md) constructs three actual independent tree headers, then clears the same instances in the two source-proved three-iteration loops. Independent Release validation passes eight scenarios / 204,214 assertions, twenty static tests and the unchanged Character suite of twelve scenarios / 395,186 assertions. All 39 ordered writes and 52 bounded unknown bytes are retained. The preceding +14d8 allocation/container chain and following root/reset operations are documented only as pending evidence, without moving them or granting full NPC readiness.

## Stage 53: complete fresh Player +c0 prerequisite

[The source-closed child](player-child-c0/README.md) owns two independently proved vector headers, preserves four prior-write read preconditions and performs all fifteen source writes with the same child identities. Independent serial Release validation passes 831 assertions, fifteen static rejection checks and three unchanged Attribute/FreshReset/NPC-child C# suites. The bounded state has 100 known bytes and eight unknown prefix bytes; two exact additive factories are the only shared edit. Bare parallel Restore also fails in the integrated tree with exit one and no diagnostic error; the verified build uses ordinary references with `-m:1`. [Integration details](player-child-c0-integration.json) retain that unresolved limitation. No complete Player or pool readiness is claimed.

## Stage 54: concrete region-member session ownership

[The NEW owned-session composition](owned-region-member/README.md) couples actual region writes to actual package leases, with separate source-boundary and adapted-release results. Independent serial Release validation passes sixteen scenarios / 1,204,226 assertions, 4,285 cross-checks, two unchanged module suites and identical default-reference results. For original Map100, 265 members complete managed release, 36 retain resources at NPC processing until explicit cancellation, and 239 remain unobserved. Both steady byte owners and the three-copy admission peak are accounted for; cancellation preserves prior region writes. Positive original outer results remain null, and no NPC/world readiness is invented.

## Stage 55: source-named CMemberTongInfo construction

[The Player +1a0 prerequisite](player-child-1a0/README.md) uses the exact vtable/RTTI-proved original type name while keeping the constructor address-qualified. Its complete six-function normal closure establishes concrete scalar/vector state and a symbolic vptr, preserving seven unknown bytes and the unassigned later +c0 field. Independent serial Release validation passes 643 assertions, twelve static rejection checks and three unchanged regression suites. One exact vector factory addition is the only shared change; no complete Player or guild behavior is inferred from the type name. [Integration evidence](player-child-1a0-integration.json) records the supported serial build mode.

## Stage 56: complete local NPC +14d8 with owned backing

[The six-member child](npc-child-14d8/README.md) retains four concrete tree headers, one vector header and an actual 512-byte pair array, following all source fills, initialization and three same-instance fresh clears. Independent serial Release validation passes sixteen scenarios / 821,211 assertions, twenty-four static tests and the unchanged Character suite. Both 188-write success and 59-write native-null paths are proved; the managed failure-before-publication policy remains explicitly NEW. Sixty bounded bytes remain unknown, native allocator/hooks are unexecuted, and the root store/full reset still require composition before any whole-NPC completion claim.

## Stage 57: exact Player +268 owner association

[The bounded owner-association leaf](player-child-268/README.md) clears exactly two bytes and retains the identical typed owner parameter without dereferencing it. Independent serial Release validation passes ninety assertions, nine static rejection checks and the unchanged ActorSubobjects suite. Six padding bytes stay unknown; explicit null differs from unknown, and the real Player callsite is separately proved to pass its own this identity. No shared file changed or Player/authentication readiness is inferred. [Integration evidence](player-child-268-integration.json) records the exact scope.

## Stage 58: original fixed-NPC record read prefix

[The source-ordered record workspace](fixed-npc-entry/README.md) preserves actual cursor position, 208-byte knownness and the unsigned script-length branch: lengths above 127 clear only the first script byte without consuming a tail. Independent serial Release validation passes thirteen scenarios / 1,462,964 assertions, 4,673 cross-checks, the unchanged Maps suite and identical default-reference outputs. All 38 original records are tested as independent entry observations, not a completed creation loop. Nonempty script lookup, name replacement, AddNpc and post-creation actor work remain distinct gates; an insufficient observation is never called a native short-read result.

## Stage 59: Player +2e0 three-pointer prerequisite

[The five-function local closure](player-child-2e0/README.md) owns the exact three-null-pointer representation, establishing only its 24-byte source footprint. Independent serial Release validation passes 92 assertions, ten static rejection checks and four unchanged regression suites. One exact factory addition is the sole shared edit. The next +350 call is a proved undefined std::string constructor import and remains unimplemented; the earlier +35c result does not bypass it. [Integration evidence](player-child-2e0-integration.json) keeps those source-order limits explicit.

## Stage 60: versioned external string boundary

[The finite static investigation](player-string-boundary/README.md) proves the GLIBCXX_3.4 constructor/assignment/destructor bindings, provider requirement, COPY relocation and scoped caller-side representation uses. Post-integration verification passes seventeen mutation-rejection cases, exact ELF reproduction and metadata-only inspection of 195,695 archive entries. Original provider bytes remain unresolved; BSS zeros and the old ABI version do not supply their runtime contents. The later empty assignment stays distinct. This stage proposes but does not implement a NEW managed semantic adapter; [integration evidence](player-string-boundary-integration.json) records the boundary before that separate implementation.

## Stage 61: owned member loading through the configuration entry

[The opt-in owned-member inspection](owned-member-inspection/README.md) connects the actual held layout, original raw member request and selected package provenance to owned region loading/release. Independent serial Release validation passes five scenarios / 81 assertions, 65 CLI checks, 2,236 original-byte/state checks and four identical pre-integration CLI comparisons. All six earlier entrypoint runners pass with twelve assertion sources unchanged. Real pending NPC/object boundaries are reported and explicitly cancelled; header counts never become spawn counts, absent observations remain absent, and all session/pool ownership returns to zero. Positive original outer returns remain unknown, and no world readiness or entity creation is claimed.

## Stage 62: actual script-registry production boundary

[The finite registry audit](script-registry-instance/README.md) separates filename-hash membership, a real KLua value, loaded source and executable function state. Independent verification passes 223 static checks over 45 instruction ranges / 5,251 bytes, reproduces two evidence files exactly and retains ten unchanged dependencies. Normal insertion constructs and resets a runtime-associated object before publishing its pointer; catalogue rows cannot create runtime hits. Lua 4.0 strings, the 10,000 stack argument and added trap-hook/context fields are proved, while compatibility with upstream 4.0.1 remains unestablished. No runtime or script is executed and no fake registry facade is introduced.

## Stage 63: explicit managed empty byte-string ownership

[The NEW bounded byte-string adapter](owned-byte-string/README.md) implements actual owned default storage and a separate same-object empty assignment, with preparation-before-commit failure policy and checked managed disposal. Independent serial Release validation passes 4,324 assertions, seventeen unchanged static rejection cases and seven separately compiled behavioral mutants; a fresh nineteen-file snapshot repeats the build, assertions and contract checks. All five prior dependencies remain unchanged. The old imported function bodies, native layout/capacity, allocation and exception equivalence remain unknown; this profile only supplies explicit managed value semantics for later composition. [Integration evidence](owned-byte-string-integration.json) records those limits.

## Stage 64: source-ordered Lua context-selection leaf

[The complete f86ce1 leaf](lua-context-selection/README.md) mutates two actually held observed DWORDs, preserving negative-first return, signed bounds, optional reads and both output-alias write orders. Independent serial Release validation passes fourteen scenarios / 417,538 checks plus 3,830 exact-byte/model checks over 1,870 vectors. Three deterministic outputs match, two evidence files regenerate and the prior 223 registry checks still pass. Missing observations remain unavailable at their exact read points; this component creates no VM, registry value or runtime-ready token.

## Stage 65: complete fresh NPC local construction

[The actual held NPC constructor](npc-fresh-construction/README.md) now closes the fresh normal path through 0x5a9102: all source-ordered children, same-instance Attribute reset before Character reset, and both post-reset owner bindings. Independent Release and Debug validation each pass 21 scenarios / 681,621 assertions, with thirty static tests and four unchanged public regression suites. A clean production candidate also builds without warnings/errors. The root owns real trees/lists/FIFO/backing, and both current owner references identify that same root. All nine injected backing failures release their resources before publication; 1,353 source-unwritten bytes remain unknown. This completes the local construction operation under explicit NEW managed allocation policy; pool materialization, index/identity assignment, templates and world registration remain separate.

## Stage 66: Player +3a8 actual members and fresh cleanup

[The bounded Player member](player-child-3a8/README.md) owns a real tree, 25 small objects, 950 partially known records and the final null-resource child. Its normal constructor and fresh cleanup preserve the full source ordering; the first sixteen bytes of every partial record remain unknown. Independent serial Release validation passes 94,760 assertions, sixteen static negative cases, two prior-byte patterns and the unchanged 395,186-assertion Character regression. All 978 NEW failure checkpoints and a fresh 25-file snapshot pass. No shared file changed; the later 76193c owner/resource initializer and whole Player remain separate. [Integration evidence](player-child-3a8-integration.json) records the exact boundaries.

## Stage 67: actual owned Lua fresh-table state

[The bounded f8f6e8 table component](lua-fresh-table/README.md) owns headers, node arrays and the real linked identities while preserving source header publication before node allocation. Independent serial Release validation passes fourteen scenarios / 67,867 checks plus 1,396 original-byte/state checks over 110 vectors. Three deterministic results match and the earlier context-selection suite still passes. Node payloads and the initial first-free field retain explicit unknownness; actual budget failure keeps the published prefix until explicit NEW cancellation preserves the older tables. Normal managed completion remains separate from any native return, VM, GC or registry claim.

## Stage 68: source index writes on the actual held NPC

[The complete 5ae3ee operation](npc-index-setup/README.md) now writes the three index locations and six reset DWORDs on the same held root, binding +118 to that actual root in source order. Independent Release/Debug each pass fourteen scenarios / 898,677 assertions; sixteen new static tests, thirty unchanged root static tests and six unchanged C# suites also pass. The clean full-server candidate builds without warnings/errors. Constructor history and every held resource remain intact, and the NEW trace retains only the latest ten writes. All int32 bit patterns follow the raw helper; membership, identity, template and world admission remain separate.

## Stage 69: Player +50f8 tree prerequisite and remaining call inventory

[The next source-ordered member](player-child-50f8/README.md) owns the independently matched tree representation and closes its fresh cleanup without inventing prefix/owner values. Independent serial Release validation passes 405 assertions, ten static negative cases, two prior-byte patterns and the unchanged Character regression; a fresh thirty-file snapshot repeats the results. No factory or shared source changed. The accompanying original-byte-verified ninety-call inventory identifies 48 remaining distinct initial member targets and 23 uncomposed later local call sites; these are explicit remaining work, not a whole-Player readiness claim. [Integration evidence](player-child-50f8-integration.json) records the test scope.

## Stage 70: actual NPC blocks behind the local index pool

[The bounded owned block component](npc-block-materialization/README.md) constructs stride-minus-one real independent NPC roots, then publishes their exact references only after every constructor completes. Local reserved-zero slots remain empty; reservation returns the same held root without assigning its source index or identity. Independent Debug/Release each pass nine scenarios / 371 assertions, 43 source/arithmetic checks and three unchanged regression suites; the default-reference result is identical and the clean full server builds without warnings/errors. Failures reverse-dispose actual temporary roots while retaining older blocks. Cleanup separately reports earlier external disposal instead of taking credit for it. Native pool initialization, whole-pool bookkeeping, activation and world registration remain separate.

## Stage 71: heartbeat entry on the same concrete NPC

[The held-root heartbeat entry](npc-heartbeat-entry/README.md) performs the real stamp write before later kind/index reads, closes three proven early-return paths and stops precisely before unsupported bodies. Independent Debug/Release each pass seventeen scenarios / 48,643 assertions, 22 static tests and unchanged root/index/block regressions. A [public-API integration test](../../tests/GsFoundation.NpcEntityPrefixIntegration/README.md) adds 25 checks through actual block construction, reservation, index setup, frame gating, storage reuse and owner disposal. A positive-index body remains pending after the stamp write; a later same-frame return does not retroactively complete it. The supplied stable-frame observation is explicitly NEW, and no AI/world tick or native program is executed.

## Stage 72: two consecutive actual Player member prerequisites

[The +5148/+51c8 cohort](player-cohort-5148/README.md) constructs an owned small-child/tree/reset sequence and five real dual-sentinel lists, preserving exact sparse knownness and reverse fresh cleanup. Independent serial Release validation passes 10,497 assertions, fourteen static negative cases, four prior-byte patterns and seven compiled behavioral mutants. Both old Character/IntrusiveLists suites pass; a fresh 38-file snapshot and clean full-server candidate also pass. Symbolic destructor stores are exercised on actual held view state, not inferred from a constant report. No shared source changes, complete Player or next +52d8 allocation are claimed. [Integration evidence](player-cohort-5148-integration.json) records the boundaries.

## Stage 73: same-held-word context-producer write blocks

[The two finite producer blocks](lua-context-array/README.md) preserve optional old-output writes, the subsequent actual count reread, current/count updates and final optional output, including whole-word aliases and unknown-state partial effects. Independent Release validation passes fourteen scenarios / 193,209 checks plus 1,681 source/model checks; both older context/table suites and eight strict compatibility cases pass. The original selection body and existing enum values remain unchanged. The old verifier accepts only the exact reversible reviewed addition while rejecting altered or missing evidence; historical manifests remain intact. Actual context-array construction, the VM and registry are still separate. The clean full server also builds without warnings/errors.

## Stage 74: cold NPC pool and authoritative source bookkeeping

[The cold-pool component](npc-pool-initialization/README.md) now starts from the proved explicit constructor writes, owns the same real registry/dense maps and first NPC block, and maintains one current +14 word through lazy creation, reserve and release. The unusual source rule is retained: first reservation after lazy creation does not perform the existing-empty-block decrement. Independent Debug/Release each pass ten scenarios / 43,497 assertions, 74 source checks, five unchanged regression entrypoints and an identical default-reference result. The clean full server builds without warnings/errors. Native ignored helper failures, allocator/metadata ordering differences, delayed managed exposure and NEW rollback remain explicit; this is not whole-server readiness or warm native cleanup.

## Stage 75: source identity write on the same held NPC

[The complete 4d4878 scalar operation](npc-identity-store/README.md) writes all uint32 identity patterns directly to the current owned root, preserving other bytes, resources and histories. Independent Debug/Release each pass thirteen scenarios / 76,853 assertions, eighteen static checks and four unchanged Release regressions. A [public cold-pool integration](../../tests/GsFoundation.NpcIdentityPrefixIntegration/README.md) adds 24 checks across index/identity/heartbeat prefix, duplicate identities, storage reuse and disposal; the clean full server builds without warnings/errors. The separately proved source seed is 10000, but its encompassing startup remains unclosed and no counter state or registry admission is manufactured. [Integration evidence](npc-identity-store-integration.json) records those boundaries.

## Stage 76: actual Player +52d8 managed backing prerequisite

[The explicitly NEW managed member](player-child-52d8/README.md) owns 320 real bytes and initializes forty ordered record pairs before the final source root-null write. Independent Release validation passes 122,012 assertions, all 87 failure checkpoints, fifteen static rejection cases, four prior-byte patterns and eight compiled behavioral mutants. A fresh seventeen-file snapshot repeats the checks; the clean full server builds without warnings/errors. Actual clear/drop lifetime and field provenance are tested. Native malloc-null continuation is separately evidenced rather than conflated with managed failure; allocator/EH equivalence and whole Player remain unproved. [Integration evidence](player-child-52d8-integration.json) records the exact scope.

## Stage 77: actual owned context-array producer composition

[The bounded normal producer](lua-context-array-owned/README.md) grows real array storage and creates actual tables through the same borrowed selection/table state, preserving source write order and partial failure effects. Independent Release validation passes eighteen scenarios / 129,038 assertions plus 1,132 byte/model checks. Three unchanged older suites pass; four default-reference outputs and two regenerated evidence files match exactly, all 58 dependencies remain unchanged, and the clean full server builds without warnings/errors. Cancellation releases only its pending table while retaining the array/count/current prefix. Exclusive lifetime, allocation budgets and error handling remain explicit NEW boundaries; no VM or script-registry readiness is claimed. [Integration evidence](lua-context-array-owned-integration.json) records the results.

## Stage 78: fixed GS configuration flows into an actual NPC pool

[The source configuration projection](config-npc-pool/README.md) reads the exact game_setting.ini path and seven original integer getters, then passes the actual NPC maximum to the real cold pool. Independent Debug/Release each pass nine scenarios / 225 assertions, 72 source checks and eight unchanged regression suites; nineteen builds and the clean full server pass without warnings/errors. The original PAK value60000 and default30000 remain distinct, unobserved files do not become fake open failures, and selected decode/parse failures never fall back. Edits to the real member drive actual one/two-root small pools. The deployment target is now2000; its explicit full-file override and real199-root capacity validation are separate following work, not claimed by those small fixtures. [Integration evidence](config-npc-pool-integration.json) records the scope.

## Stage 79: four consecutive Player member prerequisites

[The +5b20/+5cd8/+5cf0/+5eb0 cohort](player-cohort-5b20/README.md) owns compact scalar/knownness state, a real typed null-vector child and descriptive function identities. Independent Release validation passes 139,713 assertions, 115 failure checkpoints repeated three times, seventeen static rejection cases, eight prior-byte patterns and eight compiled behavioral mutants. An eighteen-file fresh snapshot repeats the results and the clean full server builds without warnings/errors. Tests verify actual cleanup rewrites, preflight rejection and borrowed lifetime. No shared source changed; whole Player and the remaining later phases are separate. [Integration evidence](player-cohort-5b20-integration.json) records the measured local allocation scope and proof boundaries.

## Stage 80: actual identity-registry node ownership

[The fixed-count node component](identity-registry-nodes/README.md) owns real40-byte storage, preserves32 unknown link/color bytes, and implements source pair copying, mapped-value writes and normal local release. Independent Debug/Release pass seventeen scenarios / 100,884 and100,877 assertions respectively, plus twenty static tests and a clean full-server build. Parent review removed a post-publication return-object allocation; compiled IL checks now enforce the allocation-free result path. Actual red-black linking remains a following explicit NEW adaptation, not a manufactured registry result. [Integration evidence](identity-registry-nodes-integration.json) records the revised payload and exact test scope.

## Stage 81: complete deployment configuration override to2000

[The explicit full-file deployment profile](npc-capacity-2000-override/README.md) changes only MaxNpcCount60000 to2000, preserving every other field and original CRLF byte. Independent Debug/Release each pass forty assertions with identical results, and the staged Git blob hash is checked against the tested140-byte file. Original PAK/member hashes remain unchanged. The actual parser reports2000 slots, stride200 and199 first-block roots; this profile test deliberately uses the old eight-root audit budget and verifies truthful rejection. Compact capacity and activation are following independent work. [Integration evidence](npc-capacity-2000-override-integration.json) records that precise boundary.

## Stage 82: actual compact storage for the2000-slot target

[The explicit compact representation](npc-compact-runtime/README.md) preserves the same root type, real children, source plan, typed identities, unknown bytes and histories while materializing rich snapshots only on request. Independent Debug/Release each pass nine new scenarios / 396,511 assertions and thirteen unchanged regression suites; thirty historical static tests and a clean full-server build also pass. Parent tests actually construct199 and1990 roots under a512MiB managed cap, exercise all valid slots and Full/reuse boundaries, then release every root with zero weak survivors. Full-pool active retained memory is315,455,536 bytes and process RSS373,186,560 bytes in this local run. The old audit8/32 limits remain unchanged; compact selection and logical budgets are explicit. [Integration evidence](npc-compact-runtime-integration.json) keeps historical proof, current behavior and local memory samples distinct. Config/cold-pool composition follows separately.

## Stage 83: actual Lua tag rows on shared accounting

[The bounded tag component](lua-tag-table/README.md) initializes and grows real128-byte rows while mutating the same TableOwner accounting state. Independent validation passes fourteen scenarios / 138,376 assertions and1,430 source/model checks. Four unchanged old C# suites pass against the new assembly with nine outputs identical to the exact historical tree; ten strict compatibility cases, four default outputs and two regenerated files also pass. Ten Release builds and the clean full server have zero warnings/errors. Six initial rows occupy eight allocated slots but charge768 source bytes; unknown spare rows remain unknown. The legacy strict scripts intentionally reject changed hashes and require this aggregate cross-version workflow. [Integration evidence](lua-tag-table-integration.json) separates those proofs; no VM or script-registry readiness is implied.

## Stage 84: complete2000 configuration-to-compact-pool composition

[The explicit compact entry](config-compact-npc-pool/README.md) now reads the full2000 override and constructs the real199-root first block, then supports all1990 valid slots through the same cold owner and source bookkeeping. Independent Debug/Release each pass305 boundary assertions and11,989 actual-capacity checks, plus eleven unchanged regression suites. Twenty-nine builds,146 source checks,205 composition checks and the clean full server pass. Old Config/Cold JSON exactly matches a genuine pre-change snapshot. Parent full-pool incremental managed retention is314,076,360 bytes, RSS382,099,456 bytes, with every root released and zero weak survivors. Original60000/default30000 are rejected without clamping, and audit behavior remains unchanged. [Integration evidence](config-compact-npc-pool-integration.json) records actual configuration, capacity and remaining startup/AI boundaries.

## Stage 85: actual identity-to-index registry

[The owned registry](identity-registry/README.md) now performs unsigned lower-bound queries, real node insertion and explicit NEW red-black balancing, preserving duplicate-key node identity and later caller index overwrites. Independent Debug/Release pass eighteen scenarios / 2,036,600 and2,036,487 assertions,26 static checks and unchanged node regressions. Tests cover permutations, full4096-node populations, random ordering, allocation failure, both actual NPC storage modes and source-ordered release. Emitted IL checks protect the nonallocating publication tail; the clean full server builds without warnings/errors. This is a standard-semantics managed adaptation of the unresolved imported rebalancer, not native ABI/tree-shape equivalence. [Integration evidence](identity-registry-integration.json) records the scope.

## Stage 86: Player +5f00 through +5f70 prerequisites

[This four-member cohort](player-cohort-5f00/README.md) owns the source-proved null-vector/reset states and reuses the exact KIndexNode/dual-sentinel factories. Independent Release validation passes14,861 assertions, twelve failure boundaries repeated sixteen times, fifteen static rejection cases, eight prior-byte patterns and eight compiled behavioral mutants. A fresh36-file snapshot, both unchanged Character/IntrusiveLists suites and the clean full server pass. The +5f28 destructor remains unproved: its NEW disposal deliberately does not run the separately recovered reset. Current symbolic vptr cleanup is tested on held wrapper state while constructor snapshots remain historical. [Integration evidence](player-cohort-5f00-integration.json) records the distinctions; whole Player and its capacity remain separate.

## Stage 87: executable configuration and actual pool-lifetime probe

[The separate GsNpcPoolInspect CLI](npc-pool-cli/README.md) reads explicitly supplied original settings and the complete 2000 profile, then constructs the actual 199-root first block or explicitly reserves all 1990 usable roots. Independent Debug/Release each pass 38 subprocess cases / 304 assertions and nineteen exception/lifetime checks, including partial-budget refusal and cleanup before broken output. Seven unchanged old inspection modes and their independent oracles pass; 320 dependency/provenance checks, the default-reference tool and clean unchanged server build pass. All actual roots are released before bounded JSON output. This executable probe does not complete server startup, template initialization or world registration. [Integration evidence](npc-pool-cli-integration.json) records the result and remaining boundaries.

## Stage 88: actual NPC reservation-to-registry creation prefix

[The private owned creation context](npc-creation-prefix/README.md) composes the actual pool reservation, same-root index writes, ordered held identity-counter stores, same-root identity readback and real registry mapping. Independent Debug/Release each pass eighteen scenarios / 14,929 assertions, 27 static checks, unchanged registry/cold-pool regressions and a clean full-server build. Tests preserve partial effects at every selected mapping failure, distinguish Full diagnostics from managed budget refusal, and verify actual cleanup. It stops before the unclosed template initializer at 5ad3f6; no completed creation or world activation is claimed. [Integration evidence](npc-creation-prefix-integration.json) records the exact boundary.

## Stage 89: actual Lua stack backing and source accounting

[The finite stack initializer](lua-stack-storage/README.md) now allocates actual 16-byte cells and source-ordered typed positions on the same accounting owner as tables/tags. Independent validation passes fourteen scenarios / 17,423 checks plus 10,988 source/model checks. Five old suites produce twelve results identical to their historical versions; seventeen Release builds, nine compatibility cases, default references, byte-evidence regeneration and the clean full server pass. The physical forty-cell reserve is allocated but excluded from the original source accounting charge, and every payload byte remains unknown. This closes one actual storage prerequisite without implying VM-ready state or Lua execution. [Integration evidence](lua-stack-storage-integration.json) records the exact proof and compatibility boundaries.

## Stage 90: Player event-node and life-skill-list prerequisites

[The +5fa0/+5fd0/+6028/+6058 cohort](player-cohort-5fa0/README.md) owns the actual event-node/scalar/sentinel/payload states with source-ordered repeated data clearing. Parent review fixed retained views keeping cleared backing arrays; the delivered NEW cleanup now clears and drops their private references. Independent Release validation passes227,158 assertions,33 failure boundaries repeated eight times, nineteen static negatives, eight incoming patterns, nine compiled mutants, a fresh36-file snapshot and both unchanged old suites. The clean full server builds without warnings/errors. The +5fd0 original destructor remains unproved and is not substituted with a reset. [Integration evidence](player-cohort-5fa0-integration.json) records the corrected lifetime and remaining whole-Player boundary.

## Stage 91: concrete template name/row values and queries

[The actual held template fragment](npc-template-query/README.md) imports exact raw GS names/row identifiers, preserves unique-key first-value retention, deep-copies actual values and returns one owned zero fallback on misses. Independent Debug/Release each pass eighteen scenarios / 26,141 assertions, 29 static checks and a clean full-server build. The full Pack profile creates3811 real held values; the full loose profile has4672 keys and truthfully refuses the current4096-key domain, releasing all private allocations without publishing a partial owner. Numeric bytes remain unknown and cannot silently read as zero. [Integration evidence](npc-template-query-integration.json) records the tested query subset; complete loose capacity and the numeric loader follow separately.

## Stage 92: actual Lua dual-bucket initialization

[The finite two-bucket owner](lua-bucket-storage/README.md) now publishes two actual eight-byte buffers in source order, updates the shared accounting/size/count state and reads the second bucket to copy its value into the first. Independent validation passes fourteen scenarios / 727 assertions and6,347 source/model checks. Six old suites retain fifteen identical outputs;25 Release builds, ten strict compatibility cases, default references, evidence regeneration and a clean full-server build pass. The second-allocation failure preserves the first buffer, while NEW cancellation frees only owned resources. [Integration evidence](lua-bucket-storage-integration.json) records the data-flow and lifetime checks; keyword insertion and full VM creation remain later boundaries.

## Stage 93: actual Player task-storage constructor backing

[The +6838/+68c8/+68f8/+47120 cohort](player-cohort-6838/README.md) closes four further local prerequisites, including262,144+2,048 actual backing bytes and source-ordered scalar writes. Independent Release validation passes2,371,467 assertions, twenty failure boundaries repeated four times, eighteen static negatives, eight incoming patterns, ten compiled mutants and a fresh17-file snapshot; the clean full server passes. The large unknown fourth-member prefix is neither allocated nor filled with invented zeros. Retained views and partial failures verify real clear/drop behavior. [Integration evidence](player-cohort-6838-integration.json) records the bounded allocation sample and unproved destructors; this does not implement task permissions, rewards or whole Player.

## Stage 94: exact original Lua string hash

[The complete f8eacf hash](lua-string-hash/README.md) now operates directly on actual supplied bytes, preserving the64-bit step/arithmetic and the source's unusual one-byte pointer increment. Independent validation passes eleven scenarios / 1,319 assertions and2,372 source/model checks, including201 input vectors and512 actual byte perturbations. Length boundaries, high-bit bytes, overflow and a distinguishable incorrect-stride implementation are covered. Both evidence files regenerate identically and the clean full server builds without warnings/errors. [Integration evidence](lua-string-hash-integration.json) records this finite function; string ownership/insertion/growth follow separately.

## Stage 95: complete loose-template capacity with preserved old entry points

[The explicit NEW8192 profile](template-query-capacity/README.md) now holds and queries all4672 original loose-template keys using the same actual single-tree algorithms. Independent Debug/Release each pass eleven scenarios / 4,063,518 assertions, all four unchanged old C# suites,102 historical static tests and ten exact-delta checks; the clean full server passes. The prior4096 APIs remain unchanged in behavior, and8193-key refusal releases actual state without publishing a partial owner. Parent full-loose held increment is4,883,840 managed bytes in this isolated sample. [Integration evidence](template-query-capacity-integration.json) records exact three-file changes and memory scope; numeric template fields and complete loading remain later work.

## Stage 96: independent later Player members and a real config boundary

[The +87220/+87260/+872b0 members](player-independent-87220/README.md) now own actual scalar/function-identity state and distinct fresh tree headers. Independent validation passes28,285 assertions, eighteen failure boundaries repeated sixteen times, eighteen static negatives, six incoming patterns, ten compiled mutants, old Character regression, a fresh37-file snapshot and the clean full server. The original momentum.ini member is verifiably readable, but preceding +871a8 still requires its real rule loader; flag1 also follows an open-failure return and cannot mean successful load. [Integration evidence](player-independent-87220-integration.json) records these three independent components without claiming to cross the earlier whole-Player order gap.

## Stage 97: source Tab integer getter and explicit conversion domain

[The f5afd8 getter](tab-integer-getter/README.md) preserves raw cell status, caller defaults and the fixed31-data-byte truncation boundary. Independent Debug/Release each pass fourteen scenarios / 39,023 assertions and the953 unchanged Configuration assertions;24 new static checks,193 historical source checks, frozen hashes and the clean full server also pass. NEW non-ASCII/overflow refusals retain the prior cell observation rather than fabricating an original return. Direct calls on explanatory rows are separated from source-name-qualified rows, which have no refusals in the tested original column2. [Integration evidence](tab-integer-getter-integration.json) records this getter only; no NPC numeric fields are assigned yet.

## Stage 98: actual Lua string lookup, insertion and bucket growth

[The owned string path](lua-string-storage/README.md) now uses the same actual bucket owner for full-byte lookup, node creation, linking/count updates and source-ordered resizing. Independent validation passes seventeen scenarios /13,828 assertions and2,069 source/model checks; eight old suites retain twenty identical outputs. Thirty-six builds, seventeen compatibility cases, exact reconstruction of143 historical files, default references and the clean full server pass. Same-hash strings with different tails remain distinct. Failed growth preserves the actual inserted prefix; old arrays expire while existing string identities survive successful growth. [Integration evidence](lua-string-storage-integration.json) records the explicit managed-reference adaptation; keywords, GC and full VM creation remain separate.

## Stage 99: section existence and source-ordered INI integer pairs

[The two INI getters](ini-momentum-getters/README.md) now preserve exact section-hash identity, caller priors,63-byte truncation and partial assignment. A comma writes second before first, including aliased outputs; a later NEW conversion refusal retains the earlier write. Independent Debug/Release each pass16,731 new assertions,953 unchanged Config assertions and39,023 current Tab assertions. Twenty-eight static negatives, ten compiled mutants, a44-file fresh snapshot repeating both configurations, historical frozen/source checks and the clean full server pass. [Integration evidence](ini-momentum-getters-integration.json) records these prerequisites without claiming the momentum loader or preceding Player gap is closed.

## Stage 100: actual first template integer field across both full profiles

[The bounded first-field import](template-initial-integers/README.md) now executes original column2/default/status handling and stores its low byte at+44 in the same held value. Independent Debug/Release each pass seventeen scenarios /2,718,597 assertions, nineteen static checks, unchanged Query/Capacity/Tab suites against historical and current assemblies, and a clean full-server build. All3811 Pack and4672 loose keys are actually held, with69 known bytes and295 still unknown per value. A separate twelve-column diagnostic preserves the Pack high-byte and loose50000000000 refusals; that larger import is not shipped. [Integration evidence](template-initial-integers-integration.json) records the exact5f7122 continuation and remaining libc/loader boundaries.

## Stage 101: actual source keyword initialization on owned strings

[The keyword loop](lua-keyword-initialization/README.md) interns the exact eighteen source literals and writes marks3..20 on their actual held nodes, only after each intern/growth return. Independent validation passes fourteen scenarios /49,386 assertions and660 source/model checks; every keyword has before-allocation and after-insert failure coverage. Nine unchanged suites retain24 identical outputs,163 historical files reconstruct exactly, sixteen compatibility cases and eleven current/default Release builds pass. The clean full server has zero warnings/errors. Partial failure retains earlier marks and the current inserted prefix without inventing a normal return. [Integration evidence](lua-keyword-initialization-integration.json) records the same-owner behavior; full VM creation and script execution remain separate.

## Stage 102: original integer-provider and locale evidence

[The read-only atoi contract](atoi-runtime-contract/README.md) now pins imported symbol versions/relocations, the GS four-byte result store and all three direct setlocale callsites. Independent validation passes nineteen source/negative tests, a full executable-section reference scan and nine bounded input metadata queries. The supplied inputs do not identify the old libc build or actual locale. [Integration evidence](atoi-runtime-contract-integration.json) therefore preserves the50000000000 overflow and high-byte-tail boundaries without inventing HP values or changing production conversion behavior.

## Stage 103: actual momentum General rule from original package data

[The owned General rule](momentum-general/README.md) now executes the three source clears and eight ordered queries on one real56-byte backing through Files/PAK/INI. Independent Debug/Release each pass2,373 new assertions and unchanged INI/Config/Files regressions;26 static negatives and six prior-byte patterns pass. The original package produces all fourteen expected integers byte-for-byte. Worker validation also kills fourteen compiled mutants and reproduces a fresh32-file snapshot; the parent clean full server passes without warnings/errors. Repeated calls preserve actual priors and partial writes. [Integration evidence](momentum-general-integration.json) records the limited NEW resource adaptation; Specified rules, world mapping, shared flag and the earliest whole-Player gap remain open.

## Stage 104: explicit bounded ASCII-digit / equals-tail conversion adapter

[The separate NEW getter](tab-ascii-equals-tail/README.md) handles the two actual Pack cells whose ASCII numeric prefix ends at an equals sign before high-byte suffix data. Both return4 with explicit route provenance; the strict getter remains unchanged and the loose50000000000 overflow remains refused. Independent Debug/Release each pass sixteen scenarios /224,854 assertions,24 exact-delta/negative tests, all five unchanged suites against historical/current assemblies,22 clean builds and the clean full server. Parent integration caught and corrected a sparse-directory-only test before the successful full-checkout rerun. [Integration evidence](tab-ascii-equals-tail-integration.json) records the distinction; no native-libc identity, HP wrap or larger template import is claimed.

## Stage 105: actual new-table push with the source full-stack boundary

[The bounded stack operation](lua-stack-table-push/README.md) now creates a real table on the same owner, writes that same identity into the captured slot, re-reads top for the type write and advances only on the normal branch. Independent validation passes eighteen scenarios /1,628 assertions and1,634 source/model checks. The first full path retains the actual writes and limit+40 before stopping at the unresolved error call; it cannot reenter as successful growth.183 historical files,26 outputs from ten unchanged suites, seventeen compatibility cases, twelve current/default builds and the clean full server pass. [Integration evidence](lua-stack-table-push-integration.json) records actual lifetime and unknown-byte boundaries; the next reference-record call and full VM remain separate.

## Stage 106: twelve actual template fields with bounded conversion provenance

[The explicit twelve-field fragment](template-twelve-integers/README.md) now holds all3811 Pack keys with89 known bytes per364-byte value and twelve owned getter observations. Independent Debug/Release each pass twenty-one scenarios /1,638,488 assertions,32 static/negative checks, five unchanged suites on historical/current assemblies and22 clean builds; the clean full server passes. The full loose input still refuses unchanged50000000000 at row4948/column5, releasing4666 preceding values/observations and all private indices without returning a partial owner. Parent held managed increment is5,404,624 bytes in this bounded local sample. [Integration evidence](template-twelve-integers-integration.json) records explicit NEW conversion and memory categories; column16 and complete template initialization remain open.

## Stage 107: actual ordered Specified momentum rules and world mapping

[The owned Specified loop](momentum-specified/README.md) now reads the same original INI into General and then processes each rule, real vector append and WorldID mapping before advancing. Independent Debug/Release each pass943 new assertions and six unchanged suites;27 static negatives and six prior-byte patterns pass. All16 rules and464 actual tree bindings reproduce the independent source oracle exactly. The32-file historical General bridge and clean full-server build pass; worker validation also covers sixteen compiled mutants and a fresh102-file snapshot. [Integration evidence](momentum-specified-integration.json) records explicit NEW resource limits, private RB adaptation and terminal partial effects. Native global publication, attempt flag, INI release and whole Player remain separate.

## Stage 108: actual Lua reference records, release and reuse

[The independent reference owner](lua-reference-records/README.md) now saves actual stack values into real24-byte records, preserves original charge/count/pop order and builds a real free chain on release. Independent validation passes nineteen scenarios /6,274 assertions and1,509 source/model checks;120 actual operations cover80 tables,41 records and39 reuses.203 historical files,28 outputs from eleven unchanged suites, seventeen compatibility cases, thirteen current/default builds and the clean full server pass. [Integration evidence](lua-reference-records-integration.json) records lifetime and unknown-pointer limits. The -2 marker does not implement weak-reference/GC behavior; protected initialization and full VM remain open.

## Stage 109: actual owned loopback raw ingress and lifetime probe

[The bounded raw ingress](raw-ingress/README.md) now binds each actually accepted managed loopback socket to one private pool lease/generation, raw parser and bounded queue. Independent Debug/Release each pass thirteen scenarios /2,491 assertions using109 actual socket pairs; old pool/parser/network and callback/session regressions pass. The separate CLI actually owns32 simultaneous peers and observes640 copied unverified envelopes, then closes listener/streams/pool before output. Static/CLI negatives, worker's ten compiled mutants and a fresh snapshot, plus the parent clean full-server build pass. [Integration evidence](raw-ingress-integration.json) records this NEW composition. It does not perform original accept/setup, identify/decode, login, native disconnect or application dispatch; ServerReady remains false.

## Stage 110: actual owned Linux-x64 loopback listener factory

[The listener factory](listener-startup/README.md) now creates and owns a real socket through precise reuse-address, bind, Listen(8), nonblocking and linger-before-close operations. Independent Debug/Release each pass seven scenarios /2,189 assertions, including288 real sockets,12 occupied-port errors and descriptor-count stability. Eight static test methods, unchanged raw ingress /2,491 assertions, probe subprocess tests and the clean full-server build pass. The actual32-peer/640-envelope output remains byte-identical to the prior raw probe. [Integration evidence](listener-startup-integration.json) records exact Linux raw options and the explicit NEW TCP metadata adaptation. Native accepted-peer setup, opaque payload production, identify/decode/authentication and complete startup remain separate.

## Stage 111: actual owned INI arena cleanup and four-slot same-instance recycling

[The resource-owned INI path](ini-clear-recycle/README.md) now parses into actual held arena blocks, executes source-order Clear, and recycles the same KIniFile body through four real cells. Independent Debug/Release each pass1,564 new assertions and nine unchanged suites;30 function spans and43 static negatives pass. The original momentum resource reproduces17 sections/152 keys/21,124 used bytes, with65,568 backing bytes including its header. Historical102-file Specified and32-file General bridges, the original frozen Config suite and clean full-server build pass. A review-found teardown test gap was corrected: four distinct cached objects are drained after the first deletion fails. [Integration evidence](ini-clear-recycle-integration.json) distinguishes worker's19 compiled mutants and134-file fresh snapshot. Cursor/block-size retention and real same-instance ownership are implemented; delayed file access, loader composition, original attempt flag and whole Player remain separate.

## Stage 112: actual fixed zero-upvalue startup closure on the held stack

[The startup closure](lua-startup-closure/README.md) now owns a real32-byte closure, publishes its actual identity, updates the same source counter and writes it to the held stack. Only a normal stack return permits the fixed function identity and kind writes; full-stack errors retain the actual earlier effects without executing an error function. Independent Release acceptance passes eighteen scenarios /13,980 assertions,2,843 source/model checks, nineteen compatibility cases and thirteen current/default builds. Twelve prior C# suites pass, with31 outputs matching the independently executed historical results;221 source dependencies reconstruct exactly. The clean full server passes. [Integration evidence](lua-startup-closure-integration.json) separately records the worker's72 historical builds and the narrowed IL-proof documentation. Actual global-table assignment, protected initialization and full VM remain open.

## Stage 113: actual KG_Buffer backing and reference lifetime

[The bounded KG_Buffer adapter](transport-buffer/README.md) now holds shared private bytes across real references, returns post-decrement counts and releases its backing only after the last reference. Independent Debug/Release each pass nine scenarios /200,343 assertions, including84 explicit failures,64 captured-backing scrub checks and2,000 concurrent per-operation iterations. Seven static tests verify50 instruction spans/28 calls/20 function hashes/five virtual slots; the clean full server passes. Independent review prompted an isolated body-limit test with spare byte/reference capacity; worker validation kills all14 mutants. [Integration evidence](transport-buffer-integration.json) records the exact source-class rename and NEW allocator/initialization/budget boundaries. Native KG_Memory, Async setup, callbacks, descriptor publication and full startup remain separate.

## Stage 114: same owned INI reader through momentum rules and real Release

[The owned-reader composition](momentum-owned-reader/README.md) now sends one actual resource lease through General and the unchanged Specified/vector/world-map loop, then performs real Release before returning an independent result. Original input still produces16 rules/464 bindings; the cached body can be reacquired under a new generation without reviving the old lease or changing earlier results. Independent Debug/Release each pass857 new assertions and ten old suites; nineteen static negatives, exact134/102/32 historical source bridges and the clean full-server build pass. [Integration evidence](momentum-owned-reader-integration.json) separately records the worker's12 killed mutants and154-file fresh snapshot. Release failures cannot publish a successful result. Actual file Open/Length/Read/FileRelease and the original attempt flag remain the next dependencies; constructor-allocation failure has structural coverage only.

## Stage 115: actual initial context array and stable slot0 table

[The initial-context producer](lua-initial-context/README.md) now executes the fixed TableOwner stores, allocates the actual5120-slot array, initializes its24-byte entries, creates the same owner's FreshTable(16), and only then publishes slot0/count/current. Later table-root changes leave the original slot0 identity intact. Independent Release acceptance passes seventeen scenarios /261,197 assertions,411 source/model checks,36 compatibility cases, eight historical-source layers and thirteen old static verifiers. Thirteen current old suites retain33 outputs; fifteen current/default builds, one original enum-guard build and the clean full server pass. [Integration evidence](lua-initial-context-integration.json) records the exact two production deltas and one versioned test assertion. Earlier72 historical builds are explicitly reused. Actual global-name assignment/tag dispatch, protected initialization and full VM remain open.

## Stage 116: actual fresh KG_AsyncSocketStream construction and lifetime

[The fresh-only Async stream](async-stream/README.md) now executes the source-named constructor hierarchy and exact known-field writes, holds real bounded references, and performs fresh cleanup only on the zero-count final path before NEW ownership removal. The unwritten+0x98 remains unknown until cleanup writes it; padding remains unclaimed. Independent Debug/Release each pass eight scenarios /9,124 assertions,72 explicit failures,32 actual objects/64 references and1,600 concurrent lifetime iterations. Seven static tests and the clean full server pass; worker validation kills sixteen compiled mutants. [Integration evidence](async-stream-integration.json) distinguishes field provenance from native ABI and qualifies shutdown-race coverage. No buffer/socket/setup installation was added; original accepted-stream initialization and its opaque producer remain separate.

## Stage 117: actual ten-slot package cache and delayed member reads

[The nonfragment package cache](package-member-cache/README.md) now selects real metadata without decoding, owns decoded backing only when Read is called, and preserves ID/hint/usage/eviction/copy/cursor order. Descriptor disposal leaves cache data alive; replacement and shutdown release the actual backing. Independent Debug/Release each pass602 new assertions and58,025 unchanged Pak assertions over both complete archives:57,585 entries/183,683,341 decoded bytes. Sixty-eight static negatives and the clean full server pass; independent review found no blocker in the exclusive-use profile. [Integration evidence](package-member-cache-integration.json) records the worker's18 killed mutants and21-file fresh snapshot. Whole VFS/KPackFile/INI composition and the original attempt gate remain the next dependencies.

## Stage 118: official Lua 4.0-family source correspondence

[The read-only upstream comparison](lua-upstream-comparison/README.md) pins two official source archives and nineteen function definitions against the fixed GS ELF. Independent verification passes266 checks over3,653 original function bytes, while all production files remain unchanged. The selected definitions are identical in4.0 and4.0.1, so the exact patch baseline remains unresolved. The sequential-byte string hash is confirmed upstream behavior; the context array, hook/layout and protected-context changes remain GS-specific. [Integration evidence](lua-upstream-comparison-integration.json) records this limited correspondence and the concrete next global-table prerequisites. No upstream interpreter or original program was built or run.

## Stage 119: actual owned mode-0 setup payload and bounded field consumer

[The memory-only setup producer](setup-payload/README.md) now owns a real42-byte KG_Buffer, consumes the supplied first-use scalar and exact two uint32 advances, then writes the ten original bytes in order. Only the32 bytes proved unread by the same-ELF consumer receive NEW deterministic zeros. Independent Debug/Release each pass eight scenarios /79,796 assertions,37 failure cases and800 concurrent outputs; the unchanged buffer suite passes200,343 assertions. Direct source witnesses,101,791 pure arithmetic checks and the clean full server pass. Review found and closed a one-slot failed-publication regression gap; worker validation kills seventeen mutants. [Integration evidence](setup-payload-integration.json) distinguishes tested concurrent outputs from untested shutdown races. Actual headroom/send/setup, process-global clock binding and Async initialization remain separate.

## Stage 120: actual closed VFS and normal KPackFile/KAloneFile lifetime

[The normal-stream VFS](vfs-pack-open/README.md) now performs exact/lowercase loose selection and package lookup, moves real temporary state into four-slot file owners, reads through the same descriptor/cursor, and releases actual handles while preserving decoded cache backing. Independent Debug/Release each pass419 new assertions/72 exceptional prefixes and the unchanged Cache602, Files49, PackFileRelease30,096 and Pak58,025 suites. All143 static negatives, the21-file original cache reconstruction and clean full server pass. The original momentum resource remains undecoded through Open/Length, reads10,824 exact bytes, and reopens the same body under a new generation. [Integration evidence](vfs-pack-open-integration.json) records24 worker-killed mutants and the76-file clean snapshot. Same-arena INI loading and the original attempt gate remain the next concrete dependencies.

## Stage 121: actual mode-0 header in the held KG_Buffer headroom

[The fixed headroom operation](setup-headroom/README.md) now writes2c00 into the last two reserved bytes of the same actual buffer. Payload, sizes, references, budgets and generator state remain unchanged. Independent parent validation builds three separate before/current source/test profiles in both configurations: historical counts remain Buffer200,343/Producer79,796, while new suites pass200,380/79,851. Eleven before hashes, six reversible deltas, six source instruction spans and the clean full server pass. [Integration evidence](setup-headroom-integration.json) records38 worker-killed mutants, including seven new header cases, and the exact test limits. Real send/setup, lazy actual-clock binding and accepted-descriptor integration remain unimplemented; no network is used by this slice.

## Stage 122: actual string-key nodes and closure value copies

[The real table-node slice](lua-table-nodes/README.md) now performs interned identity lookup, nil-main insertion and same-key closure overwrite on the held nodes, preserving firstfree and unknown-pointer semantics. Review found an unfinished-string-producer admission gap; the final NEW guard reads the actual pending resize field and blocks writes until normal completion, while lookup remains diagnostic. Independent acceptance passes26 scenarios/974 assertions,740 source/model checks and34 compatibility cases. All265 historical dependencies, nine source layers, fourteen old static verifiers and fourteen current C# suites/35 outputs remain exact; sixteen current/default builds and the clean full server pass. [Integration evidence](lua-table-nodes-integration.json) records explicit reuse of older historical build matrices. General collisions/rehash, global assignment and protected initialization remain open.

## Stage 123: actual same-arena file-to-INI load and rule consumption

[The real INI file loader](ini-file-load/README.md) now connects Open, actual INI acquisition, Clear, Length, one length+4 arena allocation and direct Read to the same parser. Full count alone enters Parse; empty, missing, short reads and exceptions preserve their distinct effects. Independent Debug/Release each pass1,126 assertions/52 exceptional prefixes and fifteen unchanged behavioral suites;56 new static negatives and all three original strict historical checkers pass. The supplied momentum produces17 sections/152 keys, then16 rules/464 bindings, followed by real Release and same-body generation reuse. The clean full server passes. [Integration evidence](ini-file-load-integration.json) distinguishes22 worker-killed mutants and the251-file fresh snapshot. Shared global rule publication, original attempt gate and52-byte Player constructor remain the next composition.

## Stage 124: actual same-backing setup send on owned Linux loopback

[The Linux sender](setup-send-linux-x64/README.md) now composes real Produce, ref-state commit, same-buffer header, pinned44-byte libc poll/send and temporary Release. Independent Debug/Release each pass8 scenarios/147 assertions with eight own socket pairs: four full44-byte deliveries and two actual shutdown/reset failures. Binding-conflict/load-failure child processes verify pre-Produce refusal and native-reference cleanup; eleven exceptional syscall sequences remain explicitly modeled. Exact old core tests retain200,380/79,851 assertions. Source/ABI witnesses and the latest clean server build pass; its151 Compile items exclude all three component directories and unsafe remains confined to the Linux assembly. [Integration evidence](setup-send-linux-x64-integration.json) records18 worker-killed mutants and the earlier149-item worker baseline. Clock, original accept and Async/decoder/authentication integration remain open.

## Stage 125: actual fixed cold Lua initialization normal chain

[The fixed cold initializer](lua-cold-startup/README.md) now composes actual cold fields, one recovery frame and shared selection, context0, stack/buckets/keywords/tags, reference table/record, closure, real_ERRORMESSAGE assignment and captured-top pop. Its protected-control replacement and disposal are explicitly NEW; original setjmp/EH/GC and scripts are not executed. Review found and fixed public pending-context cleanup after normal startup and early Tables disposal. Independent acceptance passes72 scenarios/26,208 assertions,941 source/model checks and41 compatibility cases. All287 historical files, ten source layers, fifteen current old suites/38 JSON outputs, seventeen current/default builds and the clean full server pass. [Integration evidence](lua-cold-startup-integration.json) records actual managed-exception prefix preservation. Library registration and complete VM/host execution remain open.

## Stage 126: actual shared Player momentum gate and local member

[The shared momentum member](player-momentum/README.md) now executes the original cold/warm attempt gate over the same real General/vector/map owner, same-arena INI chain and actual Release. Normal Missing and short-read null still set the attempt byte; failures preserve shared prefixes without manufacturing a normal return. The fixed50-byte diagnostic has a real NEW owned destination, and each member owns its52-byte written footprint. Independent Debug/Release each pass3,453 assertions with37 failure prefixes and sixteen unchanged suites;63 source negatives, exact251/154/102-file historical reconstructions and the clean full server pass. [Integration evidence](player-momentum-integration.json) separately records22 worker-killed mutants. This closes one independently counted initial member, reducing that inventory from29 to28; an actual enclosing Player construction prefix and whole Player remain separate. The [documentation-only revision](player-momentum-documentation-revisions/accepted-stage126/revision.json) aligns its README with acceptance and preserves the original frozen text and manifest.

## Stage 127: actual first-use clock and persistent setup service

[The Linux setup clock](setup-clock-linux-x64/README.md) now samples the pinned existing system time function only after actual buffer allocation, keeps the low32 value and retains the generator across connections and real send failures. Independent Debug/Release each pass seven scenarios/186 assertions, nine actual own-loopback setup calls and isolated resolver refusal. Eight calls deliver44 bytes; the failure branch leaves peer byte count unobserved. Three original suites retain exact counts in separate before/current source snapshots, seven instruction spans and five installed-header hashes verify, and the latest clean full server builds0/0 with156 main Compile items. [Integration evidence](setup-clock-linux-x64-integration.json) separately records twelve worker-killed mutants. Original accept/event ownership and initialized Async cleanup remain the next concrete dependencies; the callable operation does not establish server readiness.

## Stage 128: actual base-library registration prefix

[The fixed base registration](lua-base-registration/README.md) now executes eight original entries over the actual cold receiver, retaining e8=-1 and context0. It replaces the initial error closure through the proved tag5/value-copy path, then stops at the ninth foreach collision with the real pushed closure and interned string still owned. Independent Release acceptance passes45 scenarios/1,364 checks,598 source/model checks,941 cold checks and25 compatibility cases. Eight clean builds preserve seven original closure/node/cold JSON outputs across before/current graphs;315 dependency files reconstruct exactly, and the clean full server builds0/0. [Integration evidence](lua-base-registration-integration.json) records the actual ownership and failure boundaries. The35-entry table is statically verified; complete library registration, function execution and server startup remain open.

## Stage 129: one actual owner for the first33 Player constructor calls

[The Player construction prefix](player-construction-prefix/README.md) now holds the real base and32 members in original order, including the same shared momentum owner and following three constructors. The +268 child references that same owner; the derived vptr is recorded after the actual base return. Independent Debug/Release each pass530,409 assertions and73 failure boundaries, with seventeen unchanged component suites,42 static negatives and370 exact dependencies. The latest clean full server builds0/0. [Integration evidence](player-construction-prefix-integration.json) distinguishes14 worker-killed mutants and a single warm CLR allocation measurement. Real cleanup preserves failed owned resources for explicit retry. Construction stops before4d9290→4f42e0/+872e8;28 independently unresolved initial members and complete Player/pool/startup remain open.

## Stage 130: actual acceptor startup ownership and epoll lifetime

[KG_SocketServerAcceptor startup](acceptor-startup/README.md) now owns a real loopback listener and epoll descriptor through the proved constructor/Init/Clear sequence. Source fd fields retain their actual write timing; separate NEW ownership prevents cleanup of unacquired descriptors. Explicit cleanup closes epoll before the listener, retiring each old handle once. Independent Debug/Release each pass nine scenarios/1,338 assertions and two isolated binding refusals; all five old before/current suites retain their counts. Thirty-eight instruction spans, eighteen function hashes and the latest clean full server pass, with four dependency DLLs and main unsafe disabled. [Integration evidence](acceptor-startup-integration.json) distinguishes twelve worker-killed mutants and model-only rare errors. No original signal setting is changed. Native accept, setup-to-Async installation and authenticated service startup remain open.

## Stage 131: independently owned Player+872e8 fresh member

[The next Player member](player-child-872e8/README.md) now owns the same proved fresh header representation and reads its actual root during cleanup. Full normal closures match after only known call displacements are normalized; the original4f42e0 entry is kept distinct from the managed4f3ebe representation reuse. Independent Debug/Release each pass881 assertions/eight refusal or failure cases and395,186 shared-header checks. Thirteen full FDE functions, six equivalence pairs,35 static negatives, twelve unchanged dependencies and the clean full server pass. [Integration evidence](player-child-872e8-integration.json) records ten worker-killed mutants and acceptance of this prerequisite, reducing independently unclosed members from28 to27. The actual prefix remains33 calls until a separate source-order composition extends it; nonempty cleanup, native EH and whole Player remain open.

## Stage 132: real Lua node chains and22 completed base registrations

[The node-chain path](lua-node-chains/README.md) now follows actual same-owner links, inserts at a chain head, scans the real firstfree field, and copies into the actual lookup slot. Base registration completes22 entries, including the existing string-bucket growth, then retains the settag push/intern prefix before unimplemented resident-node relocation. Independent Release acceptance passes88 scenarios/3,473 checks,4,997 source/model checks and33 compatibility cases. Nine clean builds preserve seven unaffected old JSON outputs; the original eight-entry base is separately rerun on its before graph. All346 baseline files reconstruct exactly and the clean full server builds0/0. [Integration evidence](lua-node-chains-integration.json) records41 strings,24 closures,top1,firstfree25 and sourceB0=165935. Relocation, node rehash and executable libraries remain open.

## Stage 133: actual native accept and one owned connection candidate

[The native accept segment](accept-candidate/README.md) now accepts real own-loopback peers into one preallocated owning SafeSocketHandle, preserves source errno branches and validates the actual address/Socket metadata. Native accepted descriptors stay blocking across wrapping; the listening descriptor alone is nonblocking. Independent Debug/Release each pass nine scenarios/810 assertions and six current old suites; exact before-source runs and fourteen compiled mutants are separately recorded from worker validation. Twenty-six source spans, two installed framework assemblies/IL contracts and the clean full server pass. [Integration evidence](accept-candidate-integration.json) records the corrected exact-once disposal counter and fd-reuse coverage. A candidate is a NEW ownership segment; setup, epoll registration, Async installation and authenticated service startup remain open.

## Stage 134: fixed34-call Player prefix on the same owner

[The extended Player prefix](player-construction-prefix34/README.md) now includes the actual +872e8 member while preserving the fixed33 entry and same +268 owner identity. Independent Debug/Release each pass556,796 new checks/73 failures and the unchanged33 suite at530,409/73. Three reversible source deltas,404 dependencies,407 reconstructed historical files,39 static negatives and the clean full server pass. Prior independently measured33 PASS output/JSON and361,016-byte allocation match the current33 path; the34 path measures361,176 bytes for that one warm operation. [Integration evidence](player-construction-prefix34-integration.json) separates ten worker-killed mutants and the NEW cleanup rules. The new prefix stops at4d92a2→4f2a98/+87328; the independent-member gap remains27 and full Player/pool/startup remains open.

## Stage 135: actual resident-node relocation and31 base registrations

[The relocation path](lua-node-relocation/README.md) repairs the real predecessor link, moves five8-byte words with their raw/known/reference state, and clears only the old main-slot next pointer before writing the new key. Both actual relocations complete; registration then reaches tinsert, publishes its key and7→2 link, and stops before node rehash with the value still source nil. Independent Release acceptance passes116 scenarios/4,842 checks,9,226 source/graph/word-copy checks and30 compatibility cases. Nine clean builds preserve seven unaffected old outputs; the22-entry suite runs on its exact before graph. All382 baseline files reconstruct and the clean full server builds0/0. [Integration evidence](lua-node-relocation-integration.json) records50 strings,33 closures,top1,firstfree0 and sourceB0=166612. Rehash and remaining library/host execution remain open.

## Stage 136: accepted candidate through actual mode0 setup

[The candidate setup composition](candidate-mode0-setup/README.md) captures the actual acceptor selector and sends through the existing persistent process service with the candidate’s real state pair. First-attempt failure closes that owner while preserving committed outputs; successful and concurrent repeat admission preserves the prepared connection. Independent Debug/Release each pass nine scenarios/467 checks and seven current old suites, with39 actual candidates,24 complete44-byte envelopes and nine real shutdown-send failures per run. Twenty-eight source spans and the latest clean server build pass0/0. [Integration evidence](candidate-mode0-setup-integration.json) distinguishes fifteen worker-killed mutants and worker before-source runs. This closes the setup segment only; Async construction, epoll ADD, Async Init and authenticated startup remain open.

## Stage 137: three independently owned Player members after+872e8

[The next three members](player-cohort-87328/README.md) now execute their actual constructor/fresh-cleanup behavior in source order, including proved KAntiPlugin metadata, a real circular header and four non-callable creator identities. Nonfresh cleanup refuses and retains the affected owner while the group drains its other members. Independent Debug/Release each pass7,560 checks and35 failure/refusal cases;19 complete source functions, six header reuse pairs,44 static negatives and the latest clean server build pass0/0. [Integration evidence](player-cohort-87328-integration.json) separately records unchanged Attribute before/current output at713,693 checks per configuration and ten worker-killed mutants. Independent unclosed members reduce27→24; the actual Player prefix remains34 calls until a separate composition. The next+875a8 cleanup and full Player remain open.

## Stage 138: actual unpublished Async direct destruction

[The unpublished Async owner](async-unpublished-owner/README.md) constructs the existing real object, then executes its direct destructor and managed ownership drop without source Release or FreshCleanup. Reference count stays1, +98 stays unknown and the source-known byte count stays144. Independent Debug/Release each pass eight scenarios/13,086 checks; four static tests and the latest clean server build pass0/0. [Integration evidence](async-unpublished-owner-integration.json) separately records the unchanged old before/current suite and fifteen worker-killed mutants. This adds one production file with zero existing production edits. Source allocation/deallocation aliases are documented without inferring a unique C++ expression. Init resource cleanup, installed lifetime and epoll ownership remain open.

## Stage 139: fixed37-call Player construction on the same owner

[The37-call entry](player-construction-prefix37/README.md) directly owns the three accepted members after+872e8, preserving fixed33/fixed34 and the same +268 owner identity. Independent Debug/Release each pass558,349 checks/80 failures;45 source negatives, four reversible changes,458 unchanged dependencies and the latest clean server build pass0/0. [Integration evidence](player-construction-prefix37-integration.json) distinguishes worker before/current comparisons and ten killed mutants. The old34 test changes only its strict API-shape assertion; original behavior/PASS/JSON remains equal. One warm37 operation allocates361,928 CLR bytes,752 above34. The path stops before4d92d8→4f367a/+875a8; independent unclosed members remain24 and full Player is not ready.

## Stage 140: actual64-node rehash and all35 base registrations

[The fixed rehash path](lua-node-rehash/README.md) owns both actual node blocks, publishes and initializes64 nodes in original order, reinserts each old non-nil value, then releases the old block before completing pending tinsert. All35 registration entries now finish. Independent Release acceptance passes143 scenarios/7,027 checks,20,510 source/graph/phase checks and47 compatibility checks;418 before files reconstruct exactly and the latest clean server builds0/0. [Integration evidence](lua-node-rehash-integration.json) distinguishes the worker’s14 builds/15 identical old outputs. NEW public Pop/context gates protect pending rehash. Final state is64 nodes,firstfree57,53 strings,36 closures,top0 and sourceB0=168120. The10,080-byte tracked backing/slot budget is not total CLR peak; source net growth is1,280. The base opener still stops before_VERSION string insertion and executable libraries remain open.

## Stage 141: actual KG_Buffer data identity and synchronous alias

[The data alias](buffer-data-alias/README.md) exposes the same actual payload backing to trusted friend code through an owned synchronous borrow. It preserves source reference counts, invalidates identity after final Release, and rejects reentrant release/disposal or conflicting borrows. Independent Debug/Release each pass eleven scenarios/1,506 checks, four static tests and the latest clean server build0/0. [Integration evidence](buffer-data-alias-integration.json) separately records twenty necessary old runs and nineteen worker-killed mutants. The sole production change is the Buffer allocator. Already-extracted Span values cannot be remotely revoked; internal callers must use them only within the borrow lifetime. Async Init/resource cleanup and epoll installation remain open.

## Stage 142: real string TValue in the base opener tail

[The string tail](lua-base-open-tail/README.md) interns and pushes `Lua 4.0`, assigns it as a real tag3 value to_VERSION at node57, pops once, then pushes the first foreachvar string. Independent Release acceptance passes41 scenarios/1,352 checks,7,422 source/full-graph checks and35 compatibility checks;457 exact before files and the latest clean server build pass0/0. [Integration evidence](lua-base-open-tail-integration.json) separates the worker’s14 builds/15 unchanged old JSON outputs. Actual string backing, mixed-type overwrites, failure prefixes and final owner cleanup are tested. The result has56 strings,36 closures,top1,firstfree56 and sourceB0=168256. Execution stops before f96b99’s nup1 closure; the base opener and executable functions are still incomplete.

## Stage 143: next three actual Player members and proved cleanup paths

[The+875a8/+90be8/+90e88 members](player-cohort-875a8/README.md) now own their actual initialized storage and header representations. The first executes four clears plus a DWORD store; complete normal-parent evidence proves no extra member cleanup call there. The other two read their actual fresh headers before separately labeled managed release. Independent Debug/Release each pass813,357 checks/223 failures,968 source negatives and the latest clean server build0/0. [Integration evidence](player-cohort-875a8-integration.json) distinguishes the unchanged Attribute matrix and fourteen worker-killed mutants. Unknown holes and22 non-callable identities remain explicit. Independent unclosed members reduce24→21; the actual Player prefix stays37 until a separate composition.

## Stage 144: real one-upvalue closures and base opener return

[The compatibility loop](lua-base-compatibility-loop/README.md) constructs four separate48-byte closures with real string upvalues, completes the actual global writes/pop and reaches the base opener return. Independent Release acceptance passes45 scenarios/383 checks,11,552 source/full-graph checks and23 compatibility checks;491 exact before files and the latest clean server build pass0/0. [Integration evidence](lua-base-compatibility-loop-integration.json) separates the worker’s12 builds/12 identical old outputs. Publication/accounting, top decrement, separate value-word/reference copies and late function/kind writes retain their real failure prefixes. Final state is59 strings,40 closures,top0,firstfree50 and sourceB0=168590. Host f67f8c→f993bb and registered function execution remain open.

## Stage 145: fixed40-call Player construction on the same owner

[The40-call entry](player-construction-prefix40/README.md) directly holds the three accepted +875a8/+90be8/+90e88 members in the actual Player owner, preserving fixed33/34/37 and the same +268 identity. Independent Debug/Release each pass1,981,144 checks/87 failure cases;51 source negatives, five reversible changes,514 unchanged dependencies and the latest clean server build pass0/0. [Integration evidence](player-construction-prefix40-integration.json) distinguishes the worker’s before/current comparison and fourteen killed compiled mutants. Two old tests change only their strict API-shape assertion. One warm40 operation allocates404,184 CLR bytes,42,256 above37; this is not native size or pool capacity. The path stops before4d930e→92dba8/+90ec8;21 independent positions and full Player remain unresolved.

## Stage 146: actual eleven-entry host registration

[The fixed host table](lua-host-library-registration/README.md) creates eleven actual zero-upvalue closures on the same receiver, replaces the original error entry, preserves mixed string/upvalue values and performs three real relocations plus64→128 string-bucket growth. Independent Release acceptance passes54 scenarios/562 checks,24,897 source/full-graph checks and23 compatibility checks;521 exact dependencies and the latest clean server build pass0/0. [Integration evidence](lua-host-library-registration-integration.json) distinguishes the worker’s12 builds and12 identical old JSON outputs. Final state has69 strings,51 closures,top0,firstfree34 and sourceB0=169883. Function identities remain inert; execution stops before f991cc→f869de(16), so userdata, standard streams and host return remain open.

## Stage 147: actual Async Init and UnInit resources

[The internal resource core](async-init-resources/README.md) now performs real candidate/nonblocking setup, Buffer allocation/GetSize/same-backing GetData and ordered cleanup through the matching owned Socket. Reentrant or foreign cleanup refuses before changing ownership, and natural descriptor reuse is tested. Independent Debug/Release each pass nine scenarios/492 checks with51 actual candidates; twelve static tests and the latest clean server build pass0/0 with one Async type identity and five foundation DLLs. [Integration evidence](async-init-resources-integration.json) separately records44 matching old runs and eighteen compiled mutant nonzero exits, including cleanup refusals that may obscure the first assertion. The formal construct→epoll ADD→Init→transfer accept path remains unimplemented; callback identities are inert and full ServerReady remains false.

## Stage 148: three actual Player members after+90ec8

[The+90ec8/+90fc8/+91008 members](player-cohort-90ec8/README.md) preserve the actual clear/count cleanup prefix, proved KAntiBotMan metadata and the third complete empty cleanup. Nonfresh count rejection retains the actual owner and completed clear; constructor-failure rollback is explicitly NEW. Independent fresh-source Debug/Release each pass6,241 checks/54 failure cases; seven complete member FDEs,155 static negatives and the latest clean server build pass0/0. [Integration evidence](player-cohort-90ec8-integration.json) distinguishes fourteen worker-compiled mutants and their corrected structured-failure recognizer. No shared production files change. Independent unresolved positions reduce21→18; actual Player construction remains40 calls until these members are composed. The next following member+91048 and full Player remain open.

## Stage 149: actual zero-reference Async resource lifetime

[The source Release path](async-resource-release/README.md) now decrements the same body’s sole initial reference1→0, executes actual UnInit, restores the destructor vptr and drops the exact owned body. NEW partial failure retains that owner and resumes remaining cleanup without another decrement or repeating a completed UnInit. Independent Debug/Release each pass eight scenarios/203 checks with21 real loopback candidates; four static groups/29 negatives and the latest clean server build pass0/0. [Integration evidence](async-resource-release-integration.json) separates twelve identical old before/current runs and eleven compiled mutant nonzero exits. The unsupported general reference domain, formal epoll installation and event lifetime remain open; failure direct destruction is preserved as a distinct path.

## Stage 150: actual first userdata object, payload and tags

[The fixed userdata path](lua-userdata-initialization/README.md) now owns a real56-byte object and its16-byte interior view, charges the source53 bytes, publishes the actual bucket/stack references and appends real tags6/7 into the payload. Independent Release acceptance passes43 scenarios/542 checks,1,560 source/byte-model checks and35 compatibility checks;551 exact dependencies and the latest clean server build pass0/0. [Integration evidence](lua-userdata-initialization-integration.json) separates the worker’s14 builds and12 identical old JSON outputs. Unknown bytes, partial stack/limit effects and typed-reference replacement remain explicit. NEW resource disposal does not simulate original GC. The path stops before f99210’s userdata TValue copy; library function execution and standard-stream setup remain open.

## Stage 151: fixed43-call Player construction on the same owner

[The43-call entry](player-construction-prefix43/README.md) directly owns the next three accepted members, preserving the same +268 identity, old capacities and stage values. Independent fresh-source Debug/Release each pass6,562 checks/98 failure cases across88 construction boundaries;64 source negatives, six reversible deltas,562 unchanged dependencies and the latest clean server build pass0/0. [Integration evidence](player-construction-prefix43-integration.json) separates eight exact old before/current output comparisons and fourteen worker-killed behavioral mutants. Strict old API tests have only documented additive migrations. One warm43 operation allocates405,608 CLR bytes,1,424 above40; this is not pool capacity. The path stops before4d9344→982888/+91048, with18 independent positions still unresolved.

## Stage 152: real userdata upvalues and nine library registrations

[The nine-entry path](lua-userdata-library-registration/README.md) duplicates the actual userdata TValue, creates nine separate one-upvalue closures sharing its head object, performs the real global writes and pushes_INPUT. Independent Release acceptance passes60 scenarios/846 checks,15,317 source/full-graph/byte checks and26 compatibility checks;586 exact dependencies and the latest clean server build pass0/0. [Integration evidence](lua-userdata-library-registration-integration.json) separates the worker’s12 builds and11 identical old JSON outputs. Two actual node relocations retain unrelated string and closure values. Final state is strings79,closures60,top2,firstfree18 and sourceB0=171058. The path stops before f99293 string-reference storage; registered functions, stdio and GC remain unexecuted.

## Stage 153: actual unpublished epoll registration and retirement

[The registration owner](epoll-registration/README.md) now performs real ADD/DEL with an actual body/candidate/epoll binding, non-reused NEW keys and bounded uncertain-retirement records. Independent Debug/Release each pass eight scenarios/310 checks with42 actual candidates, including real kernel event keys, EEXIST/ENOENT, copied-event rejection, descriptor reuse and concurrent closing. Five static groups/27 negatives and the latest clean server build pass0/0. [Integration evidence](epoll-registration-integration.json) separates24 identical old runs and fourteen compiled mutant nonzero exits. Close-return observations remain distinct from IsClosed/default values. The same-body formal install/ownership-transfer helper and production event pump are still unimplemented.

## Stage 154: three actual Player members after+91048

[The+91048/+91060/+910b8 members](player-cohort-91048/README.md) own actual vector/tree/circular/scalar state with3/17/1 constructor writes and5/2/0 normal cleanup reads. Nonfresh refusal retains real owners after the proved read; complete empty helpers have exact byte evidence. Independent fresh-source Debug/Release each pass5,236 checks/90 failure cases;66 source spans,327 negatives, the reversible two-factory change and the latest clean server build pass0/0. [Integration evidence](player-cohort-91048-integration.json) distinguishes the unchanged713,693-check Attribute matrix and fourteen worker-killed mutants. Independent unresolved positions reduce18→15; actual Player construction remains43 calls until a separate composition. No business class names or native sizeof are guessed.

## Next foundation stages

- Connection/session ownership, transport framing and original payload handlers after their separate evidence audits
- Close the remaining concrete NPC/Player constructor prerequisites without inventing empty object state
- Concrete world/actor services beyond the tested scheduling boundaries, with original names and evidence

See [overall plan](../gs-reconstruction/README.md) and [NPC/quest source audit](../gs-server-authority/npc-quest/README.md). Existing client-reference gameplay remains a historical fixture, not an input to these modules.

## Stage 155: actual string references and userdata IDs

[The two string saves](lua-string-references/README.md) retain the same actual reference array, copy real interned strings and knownness in source order, and write the returned IDs into the original userdata payload. Independent Release acceptance passes44 scenarios/851 checks,4,091 source/row/knownness checks and26 compatibility checks;619 exact before dependencies and the latest clean server build pass0/0. [Integration evidence](lua-string-references-integration.json) separates ten worker builds and eleven identical old JSON outputs. Mixed table/string growth, overwrite, reuse, partial failures and disposal are tested. Final payload is1,2,6,7 with count3,top1,strings80 and sourceB0=171150. Execution stops at f992cc before standard-stream argument preparation; FILE resources, GC and registered function execution remain open.

## Stage 156: source-only first stdin wrapper contract

[The first-wrapper contract](lua-stdio-input-contract/README.md) proves the two-level stdin import, actual userdata lookup/insertion, pointer-based1→2 bucket relink and tag6 publication order, with distinct explicit-close and GC behavior. Parent Python acceptance passes189 portable checks and206 with optional recovery provenance;14 source pins,12 ranges/2,011 bytes,66 instructions,17 calls and4 imports match. [Integration evidence](lua-stdio-input-contract-integration.json) records equal source/symbol results and symbolic cases, bad-index rejection and the index-free wrapper check. The proposed real resource lease/pin mapping is explicitly NEW and unimplemented. Runtime remains at f992cc; the future conditional first-input boundary is f992f0. There is no stdio I/O, pointer observation, C# implementation or new runtime pass.

## Stage 157: bounded static contract for Player+910d0

[The member contract](player-910d0-contract/README.md) pins the complete85-byte/20-instruction constructor, five ordered writes covering92 bytes, the4-byte unknown placement gap and the actual memset import. Parent validation reproduces six full FDEs and203 bounded negatives, including semantic mutations that bypass whole-span hashes. [Integration evidence](player-910d0-contract-integration.json) records the strict eight-file candidate and unchanged two inputs. The complete normal fresh-parent traversal has264 instructions/42 jumps/52 calls and no direct receiver for this member; transitive, nonfresh and exceptional behavior remains outside that conclusion. No C# implementation is supplied, the original type name remains unknown, and the independent unresolved count stays15.

## Stage 158: fixed46-call Player construction on the same owner

[The46-call entry](player-construction-prefix46/README.md) directly owns the accepted +91048/+91060/+910b8 members on the same Player root, preserving all five older fixed entries and +268 identity. Parent fresh-source Debug/Release each pass11,779 checks/142 failure cases over94 construction boundaries;129 source negatives, seven reversible changes,619 dependencies and the latest clean305-file server build pass0/0. [Integration evidence](player-construction-prefix46-integration.json) separates the worker’s39 builds, ten exact old before/current comparisons and fourteen rejected compiled behavioral mutants. A warm46 operation allocates407,496 CLR bytes,1,888 above43; this is not native size or pool capacity. The path now stops before4d937a→bcd1fc/+910d0. Independent unresolved positions remain15; the earlier inert recovery archive is preserved, and full Player/ServerReady remain incomplete.

## Stage 159: actual formal accept and installed ownership

[The fixed accept helper](formal-accept/README.md) now composes actual mode0 setup, same-body construction, epoll ADD, Init and joint ownership transfer in source order. Failed setup closes its real candidate before the next accept; pre-Init, pre-transfer and installed cleanup use distinct verified paths. Parent fresh-source Debug/Release each pass12 scenarios/460 checks with136 actual loopback clients; seven static groups/six negatives and the latest clean main build pass0/0. [Integration evidence](formal-accept-integration.json) separates the worker’s24 historical builds/32 runs and14 compiled mutants (12 assertions, two related resource guards). Five shared production files and three new files preserve the five-DLL graph and old tests. NEW bounded ownership, DEL and explicit Dispose rules remain labelled. Native Init0/rare errno limitations are documented; batch accept, event dispatch, cipher execution, authentication and full ServerReady remain open.

## Stage 160: actual first input userdata binding with a NEW resource owner

[The first-input path](lua-stdio-input/README.md) owns the actual external userdata,1→2 bucket migration, tag6 and_INPUT global value using a real temporary host resource and stable pin/lease identity. The mapped address is explicitly NEW; original FILE values remain unknown and initialization performs no I/O. Parent Release acceptance passes62 scenarios/1,594 checks,7,981 source/64-node/35-phase model checks and124 compatibility checks;58 source pins and the latest clean main build pass0/0. [Integration evidence](lua-stdio-input-integration.json) records two allocation-failure leaks caught in review and corrected before publication, the worker’s final new/default checks and unchanged fifteen prior old JSON comparisons. Four shared files and four new partials retain mixed-value failure prefixes and actual cleanup ownership. Final sourceB0 is171195 with80 strings,60 closures and top1; the path stops atf992f0 before_OUTPUT. Executable libraries/GC/full VM remain open. [Verified recovery inputs](../gs-reconstruction/RECOVERY_INPUTS.md) records the restored source, original PAK fingerprints and official SDK for future recovery.

## Stage 161: actual92-byte construction for Player+910d0

[The independent constructor](player-910d0-owned/README.md) executes five proved writes on one owned92-byte array, with per-write knownness and A5-poisoned tests. Parent fresh-source Debug/Release each pass18,404 checks/109 failure cases; six original FDEs,203 existing and43 new contract negatives, eight exact evidence dependencies and the latest clean main build pass0/0. [Integration evidence](player-910d0-owned-integration.json) separates the worker’s seventeen builds and fourteen rejected compiled behavioral mutants. No shared source changes. Managed guard/clear/drop and retained-owner rollback are explicitly NEW; original cleanup remainsUnknown/unexecuted and the4-byte placement gap staysUnknown. This independent leaf is not yet part of fixed46 and does not reduce the15 unresolved positions.

## Stage 162: bounded batch-accept and event ownership contract

[The provider contract](accept-batch-contract/README.md) proves batch helper returns, the real+40→stream+98 store, separate capacity inputs, reverse Release rollback and the packed12-byte event-copy boundary. Parent read-only verification reproduces28 ranges,12 direct/6 indirect call sites,four function hashes,four corrupted-evidence refusals and six current source pins. [Integration evidence](accept-batch-contract-integration.json) distinguishes newly accepted owning records from borrowed readiness records and preserves the accepted prefix on event-copy failure. This is static evidence only: fresh batch code, event scratch storage/lifetime resolution, application admission and receive/dispatch remain separate implementation work.

## Stage 163: bounded output and standard-stream alias contract

[The next-stdio contract](lua-stdio-next-contract/README.md) proves_OUTPUT plus the two input/output aliases can stop atf9935c after actual2→4 userdata growth, while preserving the64-node global table. Parent standalone verification passes630 checks over2,080 source bytes,13 calls,11 dependencies,64 symbolic bucket cases and256 projected node rows. [Integration evidence](lua-stdio-next-contract-integration.json) separates the later_STDERR-triggered mixed64→128 global rehash and the NEW same-group resource coordination needed for safe mapped identities. This adds reproducible static evidence only: the temporary output resource, three-call runtime and later GC/library-return path are not accepted by this contract.

## Stage 164: complete fresh-source contract for Player+91130

[The next member contract](player-91130-contract/README.md) proves three24-byte constructor stores and an actual ten-function/five-read fresh cleanup route, retaining16 unknown placement bytes. Parent static replay verifies15 member FDEs/604 bytes, five parent-support FDEs, the full264-instruction/52-receiver parent path and138 bounded negatives. [Integration evidence](player-91130-contract-integration.json) keeps the real null branch distinct from the first excluded nonfresh edge and unknown native EH. This is source evidence only, with no C# change or inventory reduction; the previous+910d0 cleanup remainsUnknown and fixed46 is unchanged.

## Stage 165: actual fresh owning accept batches

[The fresh batch](accept-batch/README.md) executes the actual formal helper, writes the same installed stream +98 field, and publishes owning rows with source flags and count order. Parent fresh-source Debug/Release each pass eight scenarios/169 checks with42 actual own-loopback clients;28 source ranges, four evidence negatives, six scope groups/six negatives and the latest clean314-file server build pass0/0. [Integration evidence](accept-batch-integration.json) separates eight worker historical builds/16 runs and12 compiled mutant failures (11 assertions, one related slot guard). The two shared edits and two new files retain the five-DLL graph. Explicit NEW bounds/ownership keep helper-2 success, helper failure rollback, partial current-owner retention and retry after actual release failures distinct. Accepted rows own references; readiness rows are borrowed. Packed event storage/consumption, the combined provider, sessions/authentication and full ServerReady remain open.

## Stage 166: actual output resource and standard-stream aliases

[The output and alias path](lua-stdio-output-aliases/README.md) creates a distinct real temporary output resource, performs actual2→4 userdata growth, and binds_OUTPUT/_STDIN/_STDOUT to the held objects through source global writes and pops. Parent fresh-source Release passes101 scenarios/2,917 checks,23,649 source/full-graph/phase checks and129 compatibility checks;57 before pins and the latest clean316-file server build pass0/0. [Integration evidence](lua-stdio-output-aliases-integration.json) distinguishes the worker’s eight builds and seven exact old JSON matches from two raw topology files whose only differences are real GC pin residues and independently validated bucket links. Three shared and two new files retain the first-input endpoint. NEW resource leases/pins do zero content I/O and do not recover native FILE values. Final sourceB0 is171335,strings82,closures60,top1 and firstfree2. The path stops atf9935c;_STDERR,mixed64→128 rehash,GC/library return and full VM remain open.

## Stage 167: actual fresh Player+91130 header ownership

[The independent member](player-91130-owned/README.md) holds the actual4f6aee header and performs three source constructor writes plus five fresh cleanup reads with the actual last-read null branch. Parent fresh-source Debug/Release each pass11 groups/3,918 checks/62 failures;15 member FDEs,five parent-support FDEs,138 negatives, the one-line reversible factory delta and the latest clean318-file server build pass0/0. [Integration evidence](player-91130-owned-integration.json) separates the worker’s27 builds, unchanged713,693-check Attribute results and14 compiled behavioral mutants, including the preserved earlier incomplete mutation attempt. Original nonfresh cleanup/native EH and16 placement bytes remainUnknown; the separate managed fresh-domain guard/drop is NEW. Independent unresolved initial positions reduce15→14 by accepting position48. The prior+910d0 original cleanup remainsUnknown, and strict fixed46 construction/composition is unchanged.

## Stage 168: exact packed event storage and borrow contract

[The event-reader contract](epoll-event-contract/README.md) closes real12-byte scratch resize/Get[0],epoll_wait timeout0 and the borrowed output-copy boundary. Parent static replay verifies31 byte ranges,48 calls,14 function hashes,11 branches,five PLT bindings,15 managed inputs and five corrupted-evidence refusals. [Integration evidence](epoll-event-contract-integration.json) preserves scratch Count versus returnedN,31→32 growth to capacity62, and rejection of installed Release before retirement while an event lease is active. Source failure in the later combined provider can retain an owning accepted prefix. This is evidence only: real scratch storage,event resolution/borrowing and combined application dispatch are not implemented by this stage.

## Stage 169: exact owner-reference contract for Player+91158

[The next member contract](player-91158-contract/README.md) proves a44-byte constructor storing the actual same Player reference, then aBYTE andDWORD zero, and a complete10-byte empty cleanup called on the correct parent receiver. Parent verification reproduces two member FDEs/54 bytes,five parent-support FDEs,the complete264-instruction/52-receiver normal parent route and169 negatives;three copied dependencies match published bytes. [Integration evidence](player-91158-contract-integration.json) retains three unknown placement bytes and unknown original type/size. The companion fixed48 plan is explicitly NEW managed composition with strict fixed46/default33 preserved and+910d0 original cleanupUnknown. No C# implementation or inventory reduction is included; the current independent count remains14.

## Stage 170: bounded STDERR and mixed-value global rehash contract

[The next stdio contract](lua-stdio-stderr-contract/README.md) proves the new key-triggered64→128 global rehash,63 old values with slot2 skipped,and three actual closure relocations while retaining string/userdata identities. Parent standalone verification passes6,868 checks and six corrupt-input refusals across25 dependencies,3,616 instruction bytes,25 calls,256 distinct-resource bucket cases and128 possible alias cases. [Integration evidence](lua-stdio-stderr-contract-integration.json) separates the source projection from unimplemented runtime behavior. The proposed continuation ends atf99380; it needs a narrowly scoped internal resource-lifetime proof during pending rehash without weakening public address access. Actual_STDERR initialization,GC registration,library return and function execution remain unimplemented.

## Stage 171: actual borrowed Player root at+91158

[The independent member](player-91158-owned/README.md) stores the actual typed root reference, then the provedBYTE/DWORD zeros, retaining13 typed/scalar bytes and three unknown placement bytes. Parent fresh-source Debug/Release each pass3,049 checks across four knownness prefixes and32 failure cases;169 original and54 adapter negatives,14 unchanged dependencies and the latest clean320-file server build pass0/0. [Integration evidence](player-91158-owned-integration.json) separates the worker’s17 builds and14 compiled behavioral mutants. Original cleanup is the fully proved empty function; the actual managed reference drop is NEW and never disposes the borrowed root. Zero shared production edits. Independent unresolved initial positions reduce14→13 by accepting position49; strict fixed46 and the prior+910d0 original cleanupUnknown remain unchanged.

## Stage 172: actual packed wait and live installed event borrowing

[The event reader](epoll-events/README.md) owns real packed12 scratch storage, executes timeout0 epoll_wait on its held handle, preserves raw/count write prefixes and validates actual installed identities under a synchronous lifetime scope. Parent fresh-source Debug/Release each pass11 scenarios/291 checks/28 own-loopback clients;40 current pins,eight scope negatives,31 source ranges/five evidence negatives and the latest clean322-file server build pass0/0. [Integration evidence](epoll-events-integration.json) separates16 worker historical builds/24 runs and12 compiled behavioral mutants. Five shared edits,two new files and the exact two-line Startup fixture migration preserve the project graph. Release admission refuses active event borrowing before retirement or PendingFailure changes; disposing a borrowed scope consumes no connection ownership. Scratch Count remains the request even when N differs. Native negative wait/EINTR remain unforced. The combined owning/borrowed provider,application sessions and full ServerReady remain open.

## Stage 173: shared-output mixed accept/event contract

[The bounded composition contract](mixed-accept-contract/README.md) fixes the original batch-then-event order on one output array/count and preserves owning accepted records when the later event stage returns0 or a NEW managed exception interrupts the operation. Parent static verification reproduces20 published ranges,eight direct calls,three function hashes,three indirect Release sites,seven branches,five managed pins and five corrupted-evidence refusals. [Integration evidence](mixed-accept-contract-integration.json) separates the proposed two-shared/one-new implementation from accepted runtime behavior. Preparation reserves actual ownership and partial-output storage; cleanup ends event borrowing before releasing retained owners. The current whole-frame borrow does not support the original caller's in-frame Release, so the first combination remains a limited observation domain. No production code, new .NET execution or readiness claim is included.

## Stage 174: explicit NEW49 same-root Player composition

[The fixed NEW49 entry](player-construction-prefix49/README.md) extends the actual existing owner with the three accepted+910d0/+91130/+91158 objects and exposes its managed cleanup policy in both its name and diagnostic. Parent fresh-source Debug/Release each pass12 groups/11,275 checks/183 intentional failures;98 static negatives,734 unchanged dependencies,eight exact shared deltas and the latest clean324-file server build pass0/0. [Integration evidence](player-construction-prefix49-integration.json) verifies the worker's41 raw build records,12 complete historical output/JSON comparisons and14 compiled targeted behavioral mutants. The original fixed33–46 entries/default33 and stage0–8 retain their boundaries. Actual same-root references, reverse cleanup and retained-owner retry are exercised. This is explicitly NEW managed composition: original+910d0 cleanup staysUnknown/null/unexecuted, independent unresolved positions remain13, and the next call is4d93c0/+91168. No full Player or ServerReady claim is made.

## Stage 175: exact shared-script-ID contract for Player+91168

[The bounded member contract](player-91168-contract/README.md) proves two instance writes and the current-value-dependent update of KMeridian::ms_nExpChgScriptId, using the already accepted raw path hash. Parent static replay passes four member FDEs/135 bytes,one reused hash FDE/172 bytes,the complete normal parent cleanup path,five current-value cases and484 negative checks. [Integration evidence](player-91168-contract-integration.json) keeps load-image zero initialization distinct from unresolved startup writers. The fixed path hashes to0x80e65837 with all32 bits preserved; no once flag or script execution is inferred. Normal cleanup is empty; a future managed reference drop must be NEW. Only9 instance bytes are represented,6159 placement bytes/native size/type remainUnknown, and the independent gap count stays13. No managed code, NEW50 entry or readiness change is included.

## Stage 176: actual Player+91168 shared current-value lifetime

[The independent member](player-91168-owned/README.md) holds the real borrowed Player, writes the BYTE, reads the same shared current DWORD and calls the accepted path hash only on the captured zero branch. Parent fresh-source Debug/Release each pass29,452 checks/142 intentional failures,22 constructor snapshots and two captured-read cases;484 original and38 adapter negatives,16 dependencies and the latest clean324-source-plus-three-file server build pass0/0. [Integration evidence](player-91168-owned-integration.json) verifies74 worker raw logs covering17 builds and14 targeted compiled mutants. High bits remain intact and a later managed failure preserves an already-written global. Original empty cleanup is distinct from NEW reference drops and retained-owner retries. Zero shared production edits. Independent initial gaps reduce13→12 by accepting position50; strict46/default33/NEW49 do not expand. Original global startup writers,6159 placement bytes,native type/size and+910d0 cleanup remain unresolved. No script execution or ServerReady claim is included.

## Stage 177: actual shared-output mixed accept/event observation

[The combined operation](mixed-accept/README.md) runs the real accept batch then event append on one reserved output/count, retaining genuine owning resources and partial writes on failure. Parent fresh-source Debug/Release each pass13 scenarios/259 checks/34 own-loopback clients;38 before pins,ten scope groups/eight negatives,eight unchanged resource bodies and the latest clean327-source server plus three overlays pass0/0. [Integration evidence](mixed-accept-integration.json) verifies the existing Batch/EpollEvents before/current eight builds/eight runs and four exact recorded-output comparisons. The initial test nullable compile failure and later validator path-filter correction are preserved; six Python path cases now reject unlisted production inputs under any directory name. No C# production changed after first compilation. Two shared files plus one new file preserve the project graph. Actual pending helper identity,source count0 with retained cleanup,EndBorrow-before-Release and slot reuse are exercised. Native negative wait is unforced. The full-frame observation still cannot host the original caller's in-frame Release; captured provenance/per-row validation,application handlers and ServerReady remain open.

## Stage 178: exact three-DWORD contract for Player+92980

[The next member contract](player-92980-contract/README.md) proves the complete42-byte constructor's ordered0/0/0xffffffff stores and ten-byte empty normal cleanup, with the exact parent receiver. Independent replay verifies52 member bytes,the full normal parent path and84 targeted negative cases, including changed write order with identical final bytes. [Integration evidence](player-92980-contract-integration.json) preserves unknown field types,class name,native size and12 placement bytes. No root/global/context dependency or source cleanup writes are invented. This is static evidence only: no managed code or prefix expansion, and the independent initial-gap count remains12.

## Stage 179: actual-provenance and short-row-access contract

[The bounded access contract](event-record-access-contract/README.md) uses genuine counted event rows, privately prepares a frame, ends the actual old borrow and then publishes using nonthrowing stores. Independent static replay verifies eight source ranges,four calls,two functions,four indirect sites,nine current code pins,eleven lifetime groups and five bad-evidence refusals. [Integration evidence](event-record-access-contract-integration.json) keeps this NEW access policy separate from original caller behavior. The proposed one-shared/one-new implementation reuses the actual existing scope and live validator for each row, adds no wait,count,row or owning reference,and requires the real owner's Release only after that row borrow ends. Original caller clear,handlers and authentication remain unimplemented; no runtime pass is claimed here.

## Stage 180: actual three-DWORD Player+92980 lifetime

[The independent scalar member](player-92980-owned/README.md) performs the three actual ordered uint32 bit stores and tracks their knownness; proved empty cleanup preserves the real fields while NEW lifetime release invalidates views. Parent fresh-source Debug/Release each pass6,718 checks/23 intentional failures and seven poisoned-construction snapshots;84 source and16 adapter negatives,eleven dependencies and the latest clean328-source-plus-two-file server build pass0/0. [Integration evidence](player-92980-owned-integration.json) verifies42 raw logs for nine builds and six selected compiled risk rejections. No shared production code,root/global/context argument or prefix factory is added. Independent initial gaps reduce12→11 by accepting position51; strict46/default33/NEW49 remain unchanged. Original field types,class,native size,12 placement bytes and+910d0 cleanup remain unresolved. The next boundary is4d93e4/+92998; full ServerReady remains false.

## Stage 181: exact resetting cleanup contract for Player+92998

[The next member contract](player-92998-contract/README.md) proves that both construction and normal cleanup call the same helper: write DWORD1,then clear exactly12 bytes at+4 through the bound memset call. Independent replay verifies three complete FDEs/102 bytes,the actual normal parent receiver,PLT/GOT/arguments and155 targeted negative cases. [Integration evidence](player-92998-contract-integration.json) distinguishes immutable construction history from current bytes and knownness: NEW rollback through the proved cleanup can establish all16 bytes while the failed constructor history stays partial. Original libc microscopic write order/atomicity,field types,class,size and8 placement bytes remainUnknown. This is static evidence only; no managed implementation or inventory reduction is claimed, and the current initial-gap count stays11.


## Stage 182: independent original-name Lua hook-word setters

[The three complete exported setters](lua-hook-setters/README.md) now exchange the actual same-ColdStorage +b8/+c0/+c8 64-bit words and return their prior values, retaining the exact original names lua_setcallhook/lua_setlinehook/lua_settraphook. Static checks cover all144 original bytes, three exact exports and33 cold-store bytes. Debug/Release each pass9 scenarios /17,200 assertions, including4,096 independent byte-model operations; five compiled wrong implementations are rejected. Unchanged ColdStartup72/26,208 and OUTPUT-alias101/2,917 regressions pass against baseline and candidate, and the full Release server builds with zero warnings/errors. ColdStartup outputs and alias result summaries match; address-dependent raw stdio graphs are explicitly not called byte-identical. This is opaque interface-state exchange only: no hook, original native code or Lua is executed, no VM readiness is granted, and the paused_STDERR/mixed64→128 continuation and f9935c startup boundary remain unchanged. [Acceptance evidence](lua-hook-setters/evidence/acceptance.json) records334 exact baseline pins and the two-file production delta.


## Stage 183: same-owned Lua stack argument inspection

[The read-only stack API group](lua-stack-inspection/README.md) now inspects actual same-owner stack height/space, positive/negative indices, raw types, C-closure kind and the exact exported luaO_typenames data. Seven complete original functions total425 verified bytes; their unexported function names remain address-qualified. Debug/Release each pass10 scenarios /15,560 assertions, including7,168 index-oracle cases and1,100 no-write traversals. Four unchanged suites pass with nine JSON outputs identical to their baseline; six compiled mutants are rejected and the full server builds with zero warnings/errors. Genuine table/string/closure/userdata fixtures need no global/stdio/rehash setup. OriginalNoValue, unknown source state and NEW owned-domain rejection stay distinct. This group performs no conversions or function execution and does not advance f9935c or either paused branch. [Acceptance](lua-stack-inspection/evidence/acceptance.json) records339 baseline pins and the one-file additive production delta.


## Stage 184: actual finite nil/number/settop stack operations

[The scalar-stack group](lua-scalar-stack/README.md) now writes real64-bit numeric payloads, type-only nils and source-ordered positive/negative settop effects on the same owned cells. Four exact compatibility deltas let all old reference writers clear numeric knowledge at their actual payload overwrite, while nil/pop retain previous payloads. Five full ELF ranges total590 verified bytes; the f89a38/f89a75 error calls remain explicit unexecuted boundaries with real prefixes and no retry. Debug/Release each pass20 scenarios /33,130 assertions, including1,024 random bit patterns and512 mixed operations. Fourteen unchanged old C# suites pass101,046 assertions in each baseline/current matrix with31 deterministic outputs identical; raw address-dependent stdio graphs are not claimed identical. Ten compiled mutants fail as expected and final full-server Release compilation is clean. [Acceptance](lua-scalar-stack/evidence/acceptance.json) records360 baseline pins, four reversible source changes and one additive implementation. No startup, global/stdio/rehash, error-execution or VM-readiness boundary advances.
