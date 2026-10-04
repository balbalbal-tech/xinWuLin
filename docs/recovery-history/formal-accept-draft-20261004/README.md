# Formal accept recovery checkpoint: uncompiled, untested draft

**This checkpoint is inert recovery material, not an accepted production change.**
The C# draft has never been compiled or run. It must not be included in a server
build or described as a working formal accept implementation. The patch is saved
for manual review and later validation; nothing in this directory applies it.

The original workspace disappeared during the first draft. This reconstruction
uses the restored source snapshot of commit
`10949494120078b8002107fa65d36751e01cf623`. The restored selection has no `.git`;
this document does not assert a local HEAD or create replacement Git history.
The recovery proof was independently checked against SHA-256
`b776e9678ef36e5b1a309d97dff1e2a45b230b5c7b4274ffabd42622f197f7fc`.

`draft-manifest.json` pins 27 source/project dependencies, the exact five shared
before/after files, and three added files. `formal-accept.draft.patch` contains
all eight draft changes. No baseline Init, UnInit, Release, Buffer, DataAlias,
SendOnce, native syscall body, or project graph is changed. The existing graph
still has one AsyncStream type identity across the five foundation DLLs; this
checkpoint has not built that graph.

Static validation reads the pinned GS ELF as data. It checks 19 small ranges,
18 direct calls, four whole-function hashes, the Release vtable slot, the exact
helper return-local assignments `-1/-2/1`, and allocation/deallocation aliases.
The six code-check groups and six negative cases are text/structure checks in
Python, not C# compilation, IL verification, compiled mutation tests or runtime
acceptance. The saved result makes those limits explicit.

To repeat only the read-only checks, provide the restored source root and the
approved data-only ELF:

```sh
python3 docs/recovery-history/formal-accept-draft-20261004/verify_checkpoint.py \
  --source-root /absolute/path/to/restored/target \
  --elf /absolute/path/to/SO2GameSvrD.unpacked.elf
```

This checks the original source, reconstructs the patch in memory, verifies its
after hashes and small static invariants, and reads ELF bytes. It writes no
production file and invokes no compiler, original binary, vendor code or Lua.
SDK installation and all .NET/runtime validation remain pending.

## Intended boundary

The proposed public entry is
`NewLinuxFormalAccept.Recovered_AcceptOne(acceptor, out NewLinuxInstalledAsyncOwner? owner)`.
Its intended supported source return domain is `1`, `-2`, `-1`; the separate
explicit cleanup retry returns a NEW pending-record count. NEW refusal,
allocation and managed failures remain exceptions. Supported inputs come from
the actual fresh owned loopback acceptor, fixed mode0/identify2 profile.

The fixed proposed chain is actual native accept -> real setup -> actual Async
construction -> real epoll ADD -> same-body real Init -> joint ownership
transfer -> output. Failed setup closes its actual candidate and accepts again.
It does not propagate setup0 as the helper result. Original EINTR retries and
EAGAIN/fatal distinctions stay in the unchanged native candidate implementation.
There is no callback or success flag standing in for ADD, Init or ownership.

Source caller-local fd and initialized values are observations: they do not
authorize close, borrowing or transfer. The proposed success tail records the
source fd=-1/initialized1 only after real Init and all actual owner/pair/record,
source-prefix and private-authority checks. Managed buffer/data identities and
noncallable original symbol identities remain distinct from raw source values.

## Cleanup and ownership

The lock order is acceptor -> candidate -> body/arena -> buffer. Existing native
control borrows end before resource cleanup. There are three distinct lifetimes:

- Before completed Init: retire any registration under the explicitly NEW DEL
  policy, complete actual acquired-buffer cleanup if required, direct Destructor
  and deallocation-equivalent managed Drop, then close the actual candidate
- Init returned1 but transfer has not occurred: NEW managed-exception policy
  performs actual UnInit, records this call's return immediately, then uses the
  direct Destructor/Drop path. The source count remains1. A retry skips UnInit
  only after that return journal, never because generic Phase is Uninitialized
- After successful transfer/output: the installed owner invokes the unchanged
  source Release1->0 core on the same actual body. Its existing zero-count
  continuation completes UnInit, Destructor and Drop without a second decrement

The original arena dictionary retains the same physical member until Release
removes it. Transfer separately revokes the old public candidate/body closing
rights and ordinary resource access, including already-borrowed sessions.
Their Dispose still unlocks on the creating thread. The registration session's
success epilogue explicitly skips RetireAll, DEL and observation callbacks.
The final joint stores/output have no allocation, syscall, fault injection or
diagnostic call. This is statically reviewed intent; runtime tests are pending.

The old arena knownness-copy entry also rejects installed ownership before
reading the body. This entry-specific guard leaves the underlying RequireLive
unchanged so actual Release can still verify and remove the same arena member.
The draft does not claim isolation against arbitrary malicious friend-assembly
calls. The unchecked internal Release-journal store has exactly one production
caller, the unchanged fixed Release core.

Acceptor shutdown permanently invalidates its event generation and closes its
original epoll/listener in the existing order. An exact retained installed owner
has a cleanup-only session that remains usable afterward, without ordinary
registration admission, opening a new epoll, or retrying a retired integer.
Source resource Release remains separate from epoll shutdown. No production
event reader or dispatch API is added; installation is not authentication,
implemented cipher execution or server readiness.

## NEW limits and uncertainty

There are at most32 active/pending formal ownership slots. They are reserved
before acquiring a candidate; exception records use preallocated fields and do
not append unbounded logs. The original separate epoll active/uncertain-record
limit32 still applies. The same arena owns actual receive buffers with the
existing 2MiB backing budget and maximum65536 payload. These are independent
NEW limits, not a promise that32 maximum-size buffers fit: backing also costs8
bytes each, so only31 such buffers fit that byte budget.

Keys and generations use the unchanged nonreused process sequence. DEL is NEW,
and successful DEL does not make a copied old event reusable. Failed/uncertain
DEL and epoll close retain the existing bounded observed/returned diagnostics.
A closed managed handle does not establish successful kernel unregistration.

The new installed owner has no finalizer or background reaper. Explicit Dispose
is required. Failure after cleanup starts retains the exact owner and prefix for
explicit retry, including after acceptor shutdown. Losing a wrapper before any
Dispose is outside PendingFailure retry: it still occupies its retained slot.
This checkpoint makes no abandoned-owner or rare native-close-error runtime
claim. Existing SafeHandle behavior is unchanged; no source cleanup is newly
scheduled from a finalizer.

`remaining-tests.md` lists the required next verification. No runtime result from
the previously accepted component slices is counted as a result for this draft.
