# Successful setup to Async initialization: dependency boundary

This is a static plan. The delivered production change only supplies a constructed, resource-empty unpublished object and direct destruction. It does not associate that object with a candidate, register epoll, run Async Init, or install a callable transport.

## Three distinct cleanup chains

1. **Caller direct destruction before successful Init.** `0x4ab53a` initializes flag -0x2c to zero. The constructor is `0x4ab63a→0x4aa182`; epoll ADD is `0x4ab68f→0x44ae48`; Init is `0x4ab6d8→0x4aa2ca`. A failed ADD/Init reaches `0x4ab704`. The zero flag makes `0x4ab70e` skip `0x4ab71c→UnInit`. The caller then invokes direct destructor `0x4ab73b→0x4aa2ae`, source deallocation `0x4ab743→0x13543c0`, and finally closes its remaining fd `0x4ab75b→0x4a7086`. This must not use FreshCleanup or source Release.
2. **Init's internal failed prefix.** At `0x4aa4b4..0x4aa509`, non-null +0x58 alone authorizes virtual buffer Release (`0x4aa4e4`), followed by conditional +0x58=null (`0x4aa4ea`). Size +0x60 and data +0x68 are always reset (`0x4aa4f6`, `0x4aa501`). It does not close the caller fd, undo nonblocking, clear all states/callbacks or initialize +0x98. Only buffers actually acquired by a future managed implementation may be released. The remaining source field prefix survives until direct destruction.
3. **Successfully initialized full UnInit.** `0x4aa50e..0x4aa62b` clears transform/identify state and callback fields, conditionally releases the receive buffer, clears data/size/cursors, conditionally closes +0x28 if it is not -1 (`0x4aa608`), stores -1 (`0x4aa611`), then writes +0x98=0 (`0x4aa61c`). Last-reference finalization `0x4aa62c` calls UnInit, destructor and source deallocation at `0x4aa64b/65e/66a`. The current direct owner intentionally cannot enter this resource-owning lifecycle.

## Source Init actions and actual resources

Init first checks fd != -1, peer non-null and both size arguments nonzero. It stores the 16-byte peer (+0x40/+0x48), sentinel values (+0x30/+0x38), cursors and both produced setup states (+0x78/+0x7c). `0x4aa396→0x4abc0a` copies states into identify +0x18/+0x1c. `0x4aa3a0→0x4a6fd6` changes the real accepted fd to nonblocking. This must occur here; the existing accepted candidate remains blocking through mode0 setup.

`0x4aa3b7→0x4a2e48` acquires the actual receive buffer. Virtual GetSize (`0x4aa3f2`) and GetData (`0x4aa418`) publish +0x60 and +0x68. The current allocator owns real managed storage but exposes no suitable receive-data alias/lease. Its public NewCopyPayload is a copy and cannot implement original GetData aliasing; its internal 42-byte mode0 send borrow is a different bounded domain. A future fixed actual receive-storage lease needs an explicit allocator scope and cleanup rules.

After selecting callback identities, Init calls `setsockopt(fd, SOL_SOCKET=1, SO_SNDBUF=7, &size, 4)` at `0x4aa487`. Only success writes fd to +0x28 (`0x4aa49c`), writes +0x98=0 and returns 1. The caller only then writes its local fd=-1 (`0x4ab6e6`) and initialized flag=1 (`0x4ab6ed`). These source writes are not managed ownership authority. A future transfer must move the same actual SafeSocketHandle owner only after all fallible initialization and publication steps are accounted for; no second owning wrapper or raw integer fallback close.

Original outer caller `0x4860b0` supplies receive request 8192, send argument 1048576, transform mode 0 and identify selector 2. These must be captured from the actual originating acceptor fields (+0x0c/+0x10/+0x18/+0x1c) under its gate rather than inferred from a public flag. Current candidate retains mode only. The kernel's effective send-buffer size may differ from the requested integer.

## Callback identity storage versus execution

Mode0 selector `0x4a73f6` selects the block at `0x4a7477`. GOT 0x1e89c68 binds `_Z13KSG_EncodeBufmPhPj` at 0x4ad166; GOT 0x1e8e3f8 binds `_Z13KSG_DecodeBufmPhPj` at 0x4ad130. Stores at `0x4a74de/4a74e9` copy those identities. Identify selector 2 (`0x4a757d`) stores outgoing null and incoming `_Z22KSG_VerifyIdentifyCodePhPj` at 0x4ad3a6 via GOT 0x1e8c8d8. Init's selector calls (`0x4aa443`, `0x4aa45d`) only store these identities; they do not execute the selected callbacks. Init's indirect buffer GetSize/GetData/Release calls are distinct.

The existing transport-callback-contract report proves the supplied Encode/Decode wrappers contain five NOPs after argument preparation. Missing transformation behavior blocks compatible callback execution, not storage of exact verified inert symbol identities during Init. A future initializer may represent identities as non-callable metadata. It must not manufacture a success delegate, raw bypass, usable-stream claim or ServerReady state. This slice stores none of them.

## Epoll registration is a separate actual lifetime

The original caller constructs a packed 12-byte event: events=0x80000001 at `0x4ab66c`, actual object pointer at offset4 (`0x4ab677`), then epoll_ctl ADD=1 at `0x4ab68f`, before Init. A future .NET implementation needs a private bounded identity associated with the actual body; zero, original ELF addresses or a readiness token cannot substitute for that identity.

The existing acceptor closes epoll before listener. A long-lived DangerousAddRef on its epoll SafeHandle would delay actual close and break that ordering. SafeSocketHandle does not expose all native close results; deleting a managed identity merely because IsClosed is true cannot be assumed safe for all rare native-close outcomes. A separate NEW registration/unregistration/identity-retirement design must close this boundary before any real ADD. The original failure path has no explicit DEL; any required managed DEL policy must be labeled NEW. No epoll_wait, event dispatch or arbitrary callback is needed in the present slice.

Linux primary references: [epoll_ctl](https://man7.org/linux/man-pages/man2/epoll_ctl.2.html), [epoll lifetime](https://man7.org/linux/man-pages/man7/epoll.7.html), [close](https://man7.org/linux/man-pages/man2/close.2.html). They describe registration data, explicit deletion and descriptor/open-file-description lifetime. They do not establish the .NET owner policy above.

## Expected later shared scope, not approved edits in this payload

Actual receive-storage lease: TransportBuffer allocator plus an explicit AsyncStream project dependency. Candidate association/Init: accepted-candidate partial state, fixed mode0 service state visibility, acceptor locked admission, and SetupSend project reference to AsyncStream. Main server would then need to exclude duplicated AsyncStream compilation: it currently implicitly compiles these types while SetupSend has no AsyncStream project reference. Cross-module composition must verify that the main server and the standalone DLL do not each supply different same-named managed types; the real body must have one assembly identity. Native nonblock/setsockopt/epoll_ctl must use the already held pinned-libc exports, without a second resolver. Epoll identity registration and cleanup need their own reviewed ownership contract first. Exact before hashes and APIs must be fixed for each later slice; none of these changes are included here.
