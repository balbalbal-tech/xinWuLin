# Player pre-checker segments: isolated source composition

## Delivered scope

`Recovered_PlayerPreCheckerSegments` implements the three source intervals
`[4dc0c2,4dc257)`, `[4dc288,4dc353)`, and `[4dc368,4dc640)` and the small
`4cddf6` arithmetic leaf. These intervals contain 27 direct call sites. Ten sites
remain mandatory external synchronous calls; the remaining sites compose the
already recovered task, queue, pre-checker and runtime-state components or local
source-proven arithmetic/flags. None of the three intervals contains a source
function-exit path. A normal endpoint produces `ReachedEnd`; exceptions propagate
with the committed prefix. A callee's normal zero result is never converted into
an invented segment exit.

The class implements the existing `INew_PlayerBoundaries` without changing
`New_PlayerLifetime`. Its ordinary `51ec10` boundary now invokes the genuine save
callback using `P+47120`. Special exit, offline exit and OfflineLive prelude remain
mandatory explicit external boundaries. Target frame rate remains mandatory.
The outer NPC resolution uses fresh global/pool reads and the genuine raw
`4bb42e` helper, including index zero and global/pool reads before rejection of a
negative index. It does not substitute `4e3452`, which has different guards and
fresh-index semantics.

## Storage and ownership

`New_PlayerSegmentMemory` borrows one finite `Recovered_PlayerTaskStorage`, one
finite `Recovered_PlayerTaskConfiguration`, and one mandatory external storage
object. It constructs the existing `New_PlayerTaskSharedMemory` over these exact
objects. DWORD/QWORD reads and DWORD writes touching owned task/config storage go
through that adapter, including its overlap, crossing, lifetime and per-byte-known
checks. They cannot fall through to a second external task dictionary. Constructor
padding remains unknown. Task owner `P+47100` and timer owner `P+87130` remain
different source fields.

External byte/WORD reads and byte writes are used for the actual Player latch,
timed-call byte and signed NPC levels. These widths reject touching/crossing the
owned task/config regions because the reused owned adapter does not expose those
operations. This is an explicit NEW finite API restriction. All external widths
must alias the same backing bytes and reject unknown data. The fixture does so
with one byte dictionary, not separate per-width maps. The runner constructs the
real setter, leaves, queue consumer, save callback and runtime-state leaf against
the exact same facade. The real checker integration test also uses that facade.
The existing read-only cohort is not treated as a writable owner or copied back.

The runner requires the context's `P+68f8` to match its bound task storage. Later
segments require the existing context's actual saved NPC. These are NEW binding
checks, performed before gameplay reads. The context is created/bound by the
unchanged Lifetime component, not constructed by reflection or a public fake NPC
setter. Direct segment APIs are finite entry points; the Lifetime adapter is the
source-order orchestration path. Borrowed objects remain owned by the caller.

## Source-order precision

- Prefix: signed64 wrapping `T-0xb6d0`, exact `%86400`, off-boundary byte store;
  otherwise latch/link guard, second fresh link before function GOT, synchronous
  `64f77a`, latch clear, fresh global counter read and separate global destination.
  Task339 local survives access rejection and callback mutation. Local zero still
  resets Task33a, including initial zero/same-value paths.
- WorkA: signed frame `%1080`; raw global+24 before link before function GOT.
  Genuine local queue precedes chat singleton and configured-task increment.
  The `0x144` byte is tested once; after normal first timed callback the second is
  still called even if the byte changed. Queue-created flag0x10 only reaches the
  unchanged outer exit gate after all WorkA source work has completed.
- WorkB: state exactly1 and signed16 level>54; raw elapsed subtraction; signed
  frame `%10800`; fresh level at the saved visit NPC for upper calculation, then
  `4e4864` independently resolves its fresh NPC. Upper base/scale offsets are
  relative to freshly formed `global+28`. The counter expression performs each
  low32 multiply/add before signed truncating division by100. Scalar zero still
  reaches factor/prior/store/fresh-read/upper clamp. There is no lower clamp.
- Date: old Taska26 is captured before `localtime(saved T)`. Nine bytes are cleared
  after that call, then tm day(+c), month(+10)+1, year(+14)+1900 are read in that
  order. `snprintf` receives capacity9 and pinned format address0x136351d; `atoi`
  receives the same buffer. The format text and date helper bodies are not guessed.
  Signed strict date advance invokes both actual setters and notification even if
  a setter normally returns0. Later `%90` and flag reads are fresh; Taska25+5 and
  `P+683c` use the captured requested local despite callback changes to storage.

## Mandatory boundaries and failure policy

The five business function signatures represent two `64f77a` sites, two `64926e`
sites, and `4e6e18`, `4e6ea8`, `4e6c82`. Three separate date methods bring the total
to ten unknown direct sites. All provider references are mandatory. Normal return
means the provider actually supplied that synchronous operation; unavailable
behavior must throw. No production no-op, all-zero table, empty mission mapping,
implicit clock, synthetic date, `Today` convenience or network sender is supplied.
Test doubles are explicitly synthetic observations and make no live-state claim.

Reached task stores, mission traversal, event dispatch, native sender boundary,
queue unlink/append, timestamps and diagnostics remain those of the reused
components. Exceptions are not swallowed, turned into `ReachedEnd`, retried or
rolled back. The caller chooses the queue's existing NEW finite iteration budget;
unsupported stable tags and budget exhaustion retain their existing committed-
prefix behavior. This is not a recovered native queue limit.

Existing TaskStateBinding's NEW completed-load gate is retained. It distinguishes
provider usability from native getter behavior and does not prove successful table
opening: a normally observed null-open is a completed load with FF entries. The
native constructed-zero/raw-prefix observations and explicit FF reset semantics
remain those of that unchanged module. No automatic database fill is added.

## Global+24 provenance addendum

The separately frozen `global-raw-counter24-study` now establishes a producer:
WorldSet `6e7f4e`, when fresh frame+1c has `(frame & 15)==0`, calls `time(NULL)` at
6e8267 and writes its low32 value to global+24 at6e827d. A returned -1 is stored as
FFFFFFFF before later calls. This is a periodically sampled epoch-seconds low32
value, distinct from Region's saved full64 `T` and accepted-frame+1c. It does not
prove P+300's producer/units or a fixed elapsed-time interval between qualifying
frames. The new runner preserves original raw32 subtraction and all reused
consumer comparisons. No sampling scheduler is added, and frozen older leaf
comments describing then-unknown provenance are not edited.

Final addendum identities: REPORT
`a27f1a7ae5036b18f851c57668f1330175ad7ae0462522a1b023a3aa7e343653`, PINS
`accd1d7d4d3a3b9c1b8a60b9110d7a3e0ea65627359ed104ea82eb04baf30989`.
Earlier intermediate addendum identities are superseded.

## Evidence and validation

`SOURCE_PINS.json` records direct comparison of four contiguous ASM ranges,1,376
bytes, against the original static ELF. The three interval bytes are1,336 and the
4cddf6 leaf is40 bytes. The pinned composition plan records the exact27-call
alignment and unchanged outer gates. Its REPORT SHA256 is
`2322a2f6c9ac6076b0c031f5b3d5bf11c879f1fbc724d2e5df49009a1029c5fd`; PINS SHA256 is
`5aec385fb4782235cdb6e65539b9d50e920b37d1c283a4fa426a191a52b70708`.
Original GS is never executed.

Final Debug and Release each pass100 named harness cases with zero failures,
warnings or build errors. All32 directed compiled semantic mutations fail their
named independent assertion. The retained final42 DLL/PDB bindings and154 unique
source documents match;50 explicit build inputs remain unchanged after the final
build. Both build servers report successful shutdown. These counts are harness
cases and identity checks, not a claim of100 independent live business scenarios.

Final build/test results, input identities, DLL/PDB bindings and semantic mutation
results are recorded in `BUILD_INPUTS.json`, `PDB_CLOSURE.json` and retained logs.
The harness covers exact access widths/order, task/config shared ownership,
mandatory-provider failure prefixes, real persistent intrusive lists, source
local-vs-fresh values, signed/wrapping math, dates and unchanged Lifetime gates.
The real recovered checker slot8 advances through the actual checker drain; it is
not replaced by a successful callback counter. Synthetic fixtures do not prove
live task configuration, NPC pools, active missions or player qualification.

## Explicit limits

This is isolated composition, not Host registration, a complete Player update,
full constructor/reset pipeline, persistence, database completion, network packet
mapping, timed sampler or production provider implementation. No movement snapshot
or NEW actor-pool membership substitutes for the raw source NPC pool. Remaining
special/offline boundaries, unknown business bodies, date helper implementation,
real mission mapping and transport stay external. Existing Lifetime qualification,
constructor/cleanup events, counter tail and checker fresh reads are unchanged.
