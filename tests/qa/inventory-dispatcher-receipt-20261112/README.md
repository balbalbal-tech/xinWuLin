# Equipment receipt through the real dispatcher

Independent compile and runtime completed: 8 cases, 44 assertions, console exit0. This suite adds the real ConnectionReceiveDispatcher and the complete GameConnection owned-stream reader to the precise equipment Main receive method. It does not change production. The earlier two-console10/88 suite is separate proof; its old failed compile window is not rewritten by this result.

## Real components and remaining doubles

Real GameConnection, its lifecycle/multipart partials, ConnectionReceiveDispatcher, FrameCodec, Packet, protocol codec and equipment state are used. OwnedInputStream supplies scripted encoded inbound bytes in seven-byte reads without TCP. MainMethod.cs is the exact published equipment receive method; this is not the complete Main class or its ReceiveLobbyOrOther routing chain.

FrontendTick and the current-owner predicate are explicit adapters. Presentation and Manual refresh scheduling are doubles; direct state calls construct requests. No outgoing-send pipeline, server/Store, full player navigation, Godot/native/GPU or network proof is claimed. Refresh counts are scheduling calls, not network requests. ReplaceOwner updates transport/generation but does not rebuild equipment context: that scenario proves old callbacks stop, not that a new owner consumes correctly.

## Cases

- Known commit with queued unknown/replay: only the consumed commit schedules refresh.
- Hidden view still accepts its valid commit.
- 64 unknown packets consume the first drain budget; commit waits for the next drain.
- Owner replacement after first packet prevents a second old-owner callback.
- Current malformed JSON reaches the rejection callback.
- Replacement inside a throwing callback suppresses old error delivery to the new owner.
- EOF blocks admission of an already queued commit.
- Frontend notice adapter preempts dispatch.

Counts by case are6/6/6/6/5/5/5/5=44. Ready contributes two and Commit contributes two. Each CASE is printed only after await-using cleanup waits for every actual ReadEnded task and verifies stream disposal. EOF waits for the real reader finally, not a sleep assumption. The stream cannot fake successful outbound writes.

## Dependencies and build recipe

Compile the six included C# files and the seven production sources listed by repository-relative paths in dependencies.json. Do not compile the full Main beside the fixture partial. Use the164 pinned references:163 .NET8 reference assemblies plus Jianxia2.Shared built from shared/. Shared supplies the real wire/codec types; no copied large production sources or binaries are included.

Actual build used direct csc from SDK8.0.428/runtime8.0.34, target exe, C#12, nullable enabled, deterministic, portable PDB with SHA256 embedded-source checks, optimize disabled, TRACE, explicit references with nostdlib/noconfig. The private DispatcherReceipt.InputIdentity resource captured all exact sources/references/argv. Dedicated console refout validation checked zero CLI ref entry, resolved ReferenceAssemblyAttribute and297 tiny throw-null methods; it did not reuse the generic library DLL-only gate. All13 PDB documents and embedded sources matched. This recipe is not a claim that ordinary project MSBuild/fullClient was run.

Run the independently verified target with dotnet exec --fx-version 8.0.34 --roll-forward Disable. A reproduction must create its own input-identity resource and maintain exact source/reference provenance; existing proof hashes are not substitute artifacts. No internal guard, private workspace path or SDK/asset copy is published. result.json and case-output.txt preserve the narrow actual result.
