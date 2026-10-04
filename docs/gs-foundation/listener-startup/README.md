# Actual Linux-x64 loopback listener startup

This slice closes the normal-domain listener factory0x4a7f5d and the immediately following nonblocking operation0x4a6fd6 using actual .NET sockets. It creates an IPv4 stream listener, sets the precise original SO_REUSEADDR option, binds, listens with source argument8, makes the same socket nonblocking and transfers it into a real managed owner. Partial failures and disposal attempt the source SO_LINGER(1,0) policy before closing that same socket.

The existing GsRawIngressInspect uses this owner in place of its inline listener construction/disposal. Its output and raw-peer behavior are unchanged. The pool, raw ingress owner/parser and accepted-peer setup remain untouched. No new readiness flag or extra diagnostic executable was added. Full native listener/event-pump initialization, accepted-peer handshake, authenticated sessions and GS startup remain incomplete.

## Explicit supported domain

`Recovered_LinuxX64LoopbackListener.Recovered_Create(address, port)` supports only Linux x64 little-endian, canonical four-component ASCII-decimal IPv4 addresses in127.0.0.0/8, and ports0..65535. Text length is bounded9..15 before splitting. Octets with leading zeros, abbreviated/octal/hex forms, hostnames, whitespace, IPv6, malformed addresses, null/empty and non-loopback addresses are rejected before socket creation. No DNS lookup or all-interface bind occurs. Port0 requests an actual ephemeral local port; a nonzero port remains subject to the OS's binding rules.

These restrictions and managed exceptions are NEW policies. The original helper uses inet_addr and changes its0xffffffff result to address0; null/empty input also selects0. That source fallback could bind all interfaces and is deliberately not exposed. The source narrows an int port to its low16bits; this API explicitly refuses out-of-domain values.

## Framework semantics verified, not assumed

An initial real test correctly rejected the ordinary .NET `SocketOptionName.ReuseAddress` implementation: on installed .NET8.0.31 it enabled both kernel SO_REUSEADDR and SO_REUSEPORT, allowing a second live listener on the same endpoint. The occupied-port invariant was retained. The delivered implementation instead calls the official `Socket.SetRawSocketOption` API with **level1, option2, bytes01 00 00 00**. Actual raw readbacks establish SO_REUSEADDR=1 and SO_REUSEPORT=0. It never writes an extra option to compensate.

The official API accepts platform-specific option identifiers; its availability is also confirmed in the installed .NET8 reference XML. [Microsoft's API reference](https://learn.microsoft.com/en-us/dotnet/api/system.net.sockets.socket.setrawsocketoption?view=net-10.0) and the local installed shim fingerprint are recorded in `evidence/framework-raw-api.json`. Static inspection of that official shim's SystemNative_SetRawSockOpt function proves a direct setsockopt call without the mapped option conversion. The tests independently check observable behavior; no runtime source/version inference substitutes for those results.

A second explicit NEW normalization is required for honest integration: source socket(2,1,0) selects TCP for this Linux IPv4 stream domain, but .NET preserves requested ProtocolType.Unspecified in accepted-socket metadata. The unchanged raw ingress owner correctly requires TCP metadata. The new factory therefore requests ProtocolType.Tcp. Tests prove both source-default0 and explicitTCP select actual kernel SO_PROTOCOL=6, and real accepted sockets retain TCP metadata. The original numeric protocol argument is not claimed to have been reproduced literally.

Nonblocking is applied through Socket.Blocking=false. Tests exercise empty Accept and require actual WouldBlock before connecting an own peer, rather than relying only on the managed property. This establishes the normal-domain effect; exact native fcntl call/error quirks and framework-internal descriptor flags are not claimed equivalent.

An optional strace attempt on the new managed probe was denied by the environment's PTRACE permissions. That exact action was stopped and not retried. No syscall-trace-based claim is made. Independently authorized official raw-option readbacks and static installed-shim inspection provide the results above.

## Actual ownership and source mapping

The approved original GS input is pinned at SHA-256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf, source revision5988037fa7f800370581c30c23d3b12a37655a9c. Exact method symbols at the inspected addresses were not recovered; nearby disassembler labels are not adopted as names.

-0x4a7fad calls the verified socket import with source family2/type1/protocol0
-0x4a8009 calls setsockopt with level1/option2, a four-byte value1 and source length4
-0x4a8045 calls bind with the16-byte IPv4 address structure;0x4a802b calls htons on the narrowed port
-0x4a8056 supplies listen argument8;0x4a805d calls the verified listen import
-0x4a8083 invokes source cleanup on failure, then0x4a8088 stores-1;0x4a809d publishes the resulting descriptor to the caller's output
-Caller0x4ab393 invokes that factory, then0x4ab3aa calls0x4a6fd6 on the same descriptor. That helper calls fcntl commands3/4, ORs0x800 and reports the latter call's zero return
-0x4a7086 attempts SO_LINGER using level1/option13 with the eight-byte pair(1,0), then invokes close. Both native returns are ignored. The delivered Linux-x64 owner uses raw option bytes01 00 00 00 00 00 00 00 before actual Socket.Dispose. This is abortive-close policy, not a graceful-delivery promise or native ABI equivalence

The factory retains its candidate locally until all real operations and owner allocation succeed. An exception closes only that unpublished candidate and rethrows the actual OS exception or explicitly NEW injected exception. The published owner borrows its actual Socket to the existing own-peer probe while retaining lifetime responsibility. The borrower must not change options, close it or register it with another owner. Dispose is idempotent and prevents further borrowing. Linger-setting SocketException/ObjectDisposedException does not prevent the final actual close; translating source ignored return values to this framework behavior is NEW.

Tests use an internal friend-only fault/observation seam. Named NEW failures occur before creation or after each actual completed OS step; they do not fabricate successful OS calls. Actual SocketException/AddressAlreadyInUse remains distinguishable. Internal observation callbacks read the real option while its descriptor is still open; a deliberately throwing observer still cannot bypass Dispose in finally. The production factory supplies no callbacks or injection.

## Accepted-peer setup remains separate

The retained source evidence also bounds4a77fe and4aa2ca without implementing either:

-4a77fe requires its opaque producer4a75cb to return nonzero. When a buffer exists, it uses two bytes of headroom, writes low16(size+2) and requires complete-send helper4a7244 to return1. Its temporary buffer is released on every exit. A producer-success/no-buffer branch cannot be selected by a stub
-The supplied timeout pair(0,1000) reaches the write-readiness helper as poll timeout1ms, repeated while partial sends advance pointer and decrease remaining count. This is not proved as a one-millisecond total handshake deadline
-4aa2ca makes the accepted descriptor nonblocking, owns a real KG_Buffer, installs callback/state inputs and sets SO_SNDBUF before finally storing the descriptor in stream+0x28. Failure clears/releases buffer ownership while the accept caller still owns the descriptor

No producer body/state/payload was extracted in this slice, and no credential was inspected. Connectivity, a listening socket or socket options cannot stand in for those prerequisites. The NOP decode wrapper remains unsupported compatibility evidence, not successful plaintext decode. No original GS/native library/Lua execution, application dispatch, worlddb authority, public bind or external traffic is introduced.

## Tests and exact change scope

The managed suite runs Debug and Release. Seven scenarios cover compiled Listen(8) argument and raw-linger-before-close order, actual option readback at operation boundaries before Bind as well as after creation, empty nonblocking Accept/WouldBlock, own-peer accept and bytes, strict validation-before-create,84 named boundary-injection runs,12 real occupied-port errors, post-disposal rebind, observer-failure cleanup and100 success/failure cycles. The final cycle's actual descriptor inventory is compared before/after. Counts and recorded outcomes are in `evidence` and `validation.json`; the source backlog argument is never presented as exactly eight effective kernel queue slots.

Thirteen compiled behavioral mutants target mapped/broadened options, protocol metadata, blocking, backlog and actual Listen argument, disabled reuse/linger, missing/reordered close, missing failure cleanup, endpoint guards and stale borrowing. Static tests cover32 instruction spans,21 calls,ten verified imports,seven bounded function fingerprints, altered bytes/imports, wrong ELF and exact dependency/change hashes.

Only two existing files change: `tools/GsRawIngressInspect/Program.cs` and its project. `probe-before-hashes.json` pins both exact original files. The verifier reverses only the allowed listener-construction/disposal changes and new project reference and requires those original hashes, preventing unrelated edits. Existing raw test sources and runtime dependencies are independently pinned and unchanged. The unchanged raw-probe subprocess tests pass, including32 real peers/640 envelopes; its32-peer JSON is byte-identical to the prior probe. All new output is source, tests, small evidence and documentation; no executable/archive/original assets are included.

Use existing .NET8/Python3, set GS_ELF to the pinned input as data, then run:

```
bash tests/GsFoundation.SocketStartup/run-tests.sh
python3 -B tests/GsFoundation.SocketStartup/run_mutations.py
```

Build/test products remain under ignored runtime outside server's compile glob. No live public service is started. The parent clean-server integration and final publication are separate checks. Allocator exhaustion, historical libc/kernel identity, full event-pump/SIGPIPE configuration and native accepted-peer setup are not claimed complete.
