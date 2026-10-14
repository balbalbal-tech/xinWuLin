# Independent review: global +0x24 time producer

Result: PASS for the corrected final finite study. No blocking findings remain. Reviewed 2026-10-14 UTC.

## Exact accepted identities

- Study REPORT.md SHA256 `a27f1a7ae5036b18f851c57668f1330175ad7ae0462522a1b023a3aa7e343653`.
- Study PINS.json SHA256 `accd1d7d4d3a3b9c1b8a60b9110d7a3e0ea65627359ed104ea82eb04baf30989`.
- ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.
- Exact 28 pinned files plus PINS and ten existing input identities rechecked. Fourteen complete narrow ASM ranges total 1,559 bytes; all match original ELF load segments. Another 900 distinct bytes in retained search contexts also match.

## Confirmed source facts

1. WorldSet reads the current frame DWORD through global GOT, tests `(frame & 15)==0`, then calls imported time with null at6e8267. All bit patterns participate; no positive-frame check, dedup or wall-clock interval is implied.
2. The full RAX time result is saved as a QWORD. Low32 is copied into EDX; the global destination GOT is freshly loaded after the call; DWORD global+0x24 is written at6e827d. No failure/range check intervenes: returned -1 storesffffffff, and2^32 stores0. Unavailable time must remain a failure, not invented zero.
3. The full saved64-bit sample then feeds localtime. Its minute DWORD +4 and hour DWORD +8 are read in that order before the system-time getter/callback; event-center getter/callback follows using the captured tm pointer. There is no source tm-null guard. Failures after the global write preserve that committed prefix.
4. Existing accepted-core ordering is frame increment, all-world message pass, then WorldSet update. The refresh block occurs before the per-world update loop. Active Region Player phases later perform their own time(NULL), save64 bits and pass that same Region-stage sample to reached Players.
5. Therefore global+1c is the wrapping accepted-frame counter; global+24 is a cached low32 seconds-valued time sample; Region T is a separate full64-bit sample. Neither equality nor monotonicity is guaranteed. Sixteen eligible frame values do not establish a fixed wall-clock period, and the queue's signed wrapping threshold is not a new29-second timer.

## Independent identity/search checks

Parsed ELF dynamic symbols, relocations, GNU symbol versions and PLT instructions directly. GOT1e8e4c8 identifies g_GlobalVariable at1f67ea0; PLT44b9d8/44b868 resolve through their actual JUMP_SLOT relocations to time/localtime@GLIBC_2.2.5. The similarly named g_GlobalValue is not the target.

Parsed ELF sections/program headers independently. Field1f67ec4..c7 is in .bss NOBITS within the RW LOAD memory extension beyond its file-backed extent. Initial zero-fill is proven only for the process image. Constructor/startup fragments do not establish complete live initialization or rule out transitive writes; startup seed and adjacent +1c/+20 writes are distinct.

Independently reproduced the exact lexical search over the pinned full listing: 3,973,834 physical lines,4,952 GOT comments,4 exact+24 candidates,9 nearby candidates,0 matched address formations,1 immediate whole-global constructor call and0 absolute-comment matches. Every recorded context and named direct-call list matches. This verifies the stated rules, not symbolic or exhaustive alias coverage. Local-input bases remain unresolved aliases; BYTE+25 may overlap the +24 DWORD if its base aliases global. Only the three proven global+20 DWORD stores are known to end at+23.

## Review corrections closed

- Extended world-to-Region evidence through6d982c so the final two-byte jne is complete; extraction/verification now rejects .byte and (bad). Earlier truncated-range identities are superseded.
- Replaced categorical local-input non-alias wording and the related blanket non-overlap sentence with correctly bounded statements. No expanded reverse-engineering search was needed.

## Safe reuse in a finite clock component

The reached WorldSet block can be recovered with exact frame gating, mandatory time observation, fresh destination mapping, low32 store and preserved full64 sample. To claim normal completion through6e82c5, keep localtime, exact tm field reads, system-time task getter/callback and event-center getter/callback as reached synchronous boundaries until separately recovered. A smaller write-only prefix must explicitly stop before those unresolved operations rather than imply completed WorldSet work.

Keep existing raw32 consumers unchanged. Do not source global+24 from frame+1c, Region T, a per-Player Now call, a new periodic scheduler or a fabricated initial zero. Actual WorldSet opportunity, surrounding earlier services, storage lifetime, callbacks and live Host scheduling remain outside this proof. The result establishes one confirmed writer under a finite survey, not the only possible writer.

## Limits and audit records

No original GS execution/emulation, SDK, Host changes, candidate edits, Git or Library actions. Only static source/ELF analysis and Python checks were performed. Imported time/localtime functions were not invoked. This is research acceptance, not acceptance of an implementation or production integration.

- `global-raw-counter24-review-20261014/frozen-audit-final.json` SHA256 `64d5716b4ca7e08c5eb47985ebca3c8f67451e47e1b5811a70f955ea1b6c5f52`.
- `global-raw-counter24-review-20261014/metadata-audit-final.json` SHA256 `b820770ecb86c00b9ac054b503e00e6701a53fcdceb6c0cf499cc631df936ac9`.
- `global-raw-counter24-review-20261014/search-audit.json` SHA256 `7e30d33bea0337b60cf98a6f35630ed7d3afb59990ec2e4bb205166833339d7e`.
