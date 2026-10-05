# Output binding and standard aliases

This finite continuation begins at f992f0, completes `_OUTPUT`, `_STDIN`, and `_STDOUT`, and stops at f9935c before stderr is loaded. It builds on the published first-input revision2 at4ce319cfc936204cfdec90251dd59cd5fa742566. The three shared before files match the reviewed next-stdio contract byte for byte; no target or previous frozen stage is changed.

The original GS, Lua VM, registered function bodies, real stdin/stdout, and user files are not executed or accessed. Resource setup creates only explicit NEW temporary files. The initializer borrows mapped identities and performs no resource content read, write, or close.

## Real resource group and ownership

The existing public input-owner and lease names remain compatible. Each owner has an explicit Input or Output role. The input factory retains24 bytes of real pinned identity storage and its existing bit selector. The output factory requires a live input owner for the same receiver, creates a distinct real temporary FileStream, and joins the input's actual group gate. Its40-byte pinned identity backing supports bounded offsets0/8/16/24 for all four real low-two-bit hash residues. These witnesses are NEW managed-host mappings, not native FILE pointers or original process observations.

Both owners share only the synchronization gate. Their streams, pins, revoke flags, and borrow counts remain independent. Host Dispose takes that gate and never takes a receiver lock. Every userdata lookup or producer step verifies all held external objects belong to the same group and still have live leases before using any address, cached hash, or chain state. A foreign group is rejected before any attempt to acquire its gate. Either owner can revoke independently; the physical resource remains held until its own last lease releases. The established receiver mutation domain remains exclusive.

A lease is allocated successfully before the checked borrow-count publication. Producer preparation transfers its borrowed lease only after all result/operation allocations succeed. The previous revision's allocation cleanup remains intact. A new output body owns a distinct borrowed lease. Aliases borrow the actual surviving body lease, so a released original caller lease is not reused. An alias operation releases its temporary borrow after its normal push; it never gives the existing object a replacement lease or creates a second header.

## Source behavior

All three calls use f97815 with the original control payload, whose+8 field is actually read as tag6. Each call captures its stack destination before f8efb2 lookup. Hashing is `uint32(mapped identity >>3) & uint32(size−1)`. Full payload identity is compared before tag, and the requested−1 check remains after the actual tag comparison.

A distinct output miss allocates the actual40-byte external header, writes mark0, nextNULL, length0, tag0 and the external identity, then charges37. It links the old head, publishes the new head, and changes count2→3 with size2 still held. Growth allocates four actual slots and clears each one in source order. It visits old bucket0 then1, saves each old next, reads its real payload witness, computes the four-slot hash, rewrites next and publishes the new head. Three objects move: control, input, output. Old size/pointer reads are checked where the source rereads them. The old bucket is released before source b0+16, size4, and pointer publication. Only then does the miss write tag6.

`_STDIN` and `_STDOUT` take the real positive lookup branch and return the original input/output headers. They skip body allocation, mark/tag rewrites, count changes and bucket growth. Captured stack payload, independently reread type/top, actual global lookup/tag dispatch, userdata TValue copy, and captured pop still execute for each binding.

The three global insertions reuse the proven chain branch: `_OUTPUT` goes to12/free8, `_STDIN` to8/free7, `_STDOUT` to7/free2. They preserve the full64-node graph,58 closure-valued globals, and the actual `_VERSION` string. `_INPUT`/`_STDIN` share the input object; `_OUTPUT`/`_STDOUT` share output. No userdata relocation or64→128 node rehash is added. The next `_STDERR` key would exhaust firstfree and needs a separate mixed-value rehash recovery.

For raw10000, the normal endpoint has source b0171335, strings82, closures60, userdata count3/size4, top1 and firstfree2. The source increment is37+16+43+44=140. `_OUTPUT` was already interned; only the two alias strings add source string charges.

## Tracked backing and failures

Tracked backing is not total CLR or original native heap allocation. Runtime headers, object fields, exception objects, FileStream internals and GCHandle table costs are not claimed as measured.

- New body:40 raw +40 knownness +8 actual lease reference slot =88
- External owner-reference array:8→16 bytes; the old and new arrays are simultaneously held until publication, giving a24-byte owner-array peak
- Old two-slot bucket:34 tracked bytes; new four-slot bucket:68; simultaneous bucket peak102
- New alias strings:86 and88 tracked bytes; existing node userdata reference backing is reused
- Receiver net increase:88+8+34+86+88=304 bytes
- Separate host pin backing: input24 and output40 bytes

The new owner array is actually allocated, copied, and retained before body allocation. A body-budget failure preserves this reached NEW metadata without claiming source allocation or source charge. Allocation, link, owner revocation, unknown-head, source-field, stack, string and global failures retain the real reached prefix. Old/new buckets and both external bodies have independent ownership, so cleanup does not depend on a partially rewritten source chain. Releasing an owner never invents original EH/GC/fclose, source accounting subtraction or successful continuation.

## Source scope and verification

Exactly three existing files change: `New_TemporaryInputOwner.cs`, `Recovered_StdioUserdata.cs`, and `Recovered_StdioInputInitialization.cs`. Two new files implement the finite producer and compositor. Before bytes, reversible deltas, pinned dependencies, exact ELF ranges and an independent graph/phase model are included. The old first-input public entry still stops at f992f0; other legacy initialization and Capture domains retain their behavior.

Source the verified SDK environment and run `bash tests/GsFoundation.LuaStdioOutputAliases/run-new.sh`. The bounded aggregate is `python3 -B tests/GsFoundation.LuaStdioOutputAliases/run-aggregate.py` with `GS_FOUNDATION_REPO` and `GS_ELF` pointing to the pinned foundation and decoded ELF. It uses serial Release builds, two processors, a512MiB GC limit, and disabled shared compilation. It runs new/default plus only the first-input, userdata-initialization and nine-entry before/current suites. No recursive historical matrix or full main-server build is performed by this stage.

The first-input legacy fixture contains actual GC pin residues. Before/current comparisons independently validate each emitted bucket topology against those residues, then compare all other fields. Raw files are also reported as byte-identical or different; legitimate address-layout differences are never described as identical raw output.

The final new and default-project runs each passed 101 scenarios /2917 checks. Each independently passed 23649 source/full-graph/phase checks, and exact compatibility verification passed 129 checks. All 8 serial Release builds reported 0 warnings and 0 errors. The three old before/current suites retained 62/1594, 43/542 and 60/846. Seven of nine old JSON files were byte-identical. The first-input vectors and phases differed only in actual pin residues and their independently validated derived bucket/link topology; all other fields matched. Both raw versions and exact difference paths are included. No original native code, resource content I/O, Debug, full main-server build, or recursive historical matrix was executed by this stage. All task-owned temporary input/output files were released.
