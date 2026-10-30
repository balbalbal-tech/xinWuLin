# Original GS data recovery and fresh static verification — 2026-10-30

**The exact original-derived ELF has been restored and checked as data. No GS
code was executed, loaded or emulated.** This removes the missing-original-input
blocker for bounded static work; it does not restore a running server or prove
that this GS build matches the current client data.

## Exact source and result

The repository input is [`SO2GameSvrD` at `balbalbal-tech/gs` commit
`5988037fa7f800370581c30c23d3b12a37655a9c`](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/SO2GameSvrD).
Its GitHub Contents metadata returned the exact file's download URL; that URL was
used unchanged for only that file. No credential file was read, and no token or
download URL containing a token is retained in this packet.

| Input/result | Bytes | SHA256 |
|---|---:|---|
| Packed repository file | 4,940,324 | `882c89f3d328fbfcabe0d80746c3c6ee122270928dcc71a3c1a4ab5e27dbe884` |
| Reconstructed original-derived ELF | 26,589,960 | `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf` |

The packed input's independently recomputed Git blob SHA is
`dc8bf07d56e203fba4999f2c08d2f87ad8c903cc`. The derived file is ELF64,
little-endian, x86-64, EXEC, entry `0x44c2f0`; the GNU Build ID is
`89802bf6f9431c8a89b21b19955acd50bf4a07c7`. These match the previously published
[`phase1` provenance](../gs-ai/phase1/README.md). Both `readelf` and the pinned
Python ELF-note parser independently observed that Build ID.

## Data-only reconstruction

`restore_pinned_elf.py` uses only Python standard-library LZMA decoding and ELF
metadata parsing. It is intentionally **not a generic UPX unpacker**. It requires
the exact packed-file hash/blob, five exact block headers, decoded lengths and
decoded SHA hashes, the exact ELF layout and the full expected output SHA.

All five observed packed LZMA blocks are decoded. Four supply the exact original
file's header, two loadable-region payloads and trailing section data. The
additional 3,089-byte decoded block is verified separately and **not assigned an
original-file offset**; no claim about its native behavior is needed. The
18-byte alignment gap between the ELF's two PT_LOAD file ranges is zero-filled.
The final 26,589,960 bytes match the independently published complete SHA.

The recovery run materialized a non-executable, read-only `.data` file. The
reproducibility run then reconstructed it again in memory and compared all bytes
to that file (`existingBytesCompared: true`, exit `0`). The script can optionally
create a new `0400` data file using exclusive creation; it never overwrites one.
No external unpacker, new software installation, original loader or native
runtime was used. Original binary files are not included in this packet.
Both entry points explicitly reject optimized Python (`-O` / `PYTHONOPTIMIZE`)
before any input read, subprocess or output creation; required assertions cannot
be silently disabled while a PASS is printed.

## Fresh checks, separate from historical test receipts

The unchanged published verification scripts were run against the newly
restored ELF, not merely read for their old PASS values:

- Command producer: **12 FDEs / 1,251 bytes**, 15 calls, 30 conditional branches,
  86 critical instructions, caller slices, required-callee pins, root relocations
  and the 61-byte pool-helper identity all pass.
- Command validation: **12 FDEs / 2,425 bytes**, 36 calls, 71 conditional branches,
  64 critical instructions, caller slice, required-callee pins and six root
  relocations all pass.
- Initialized-registry setter/slot3 slice plus published Escape/Area/Disengage
  evidence: **11 code spans / 2,882 bytes** match their expected SHA hashes and
  all emitted assembly bytes; **two vtables / 496 bytes** and all listed slots
  match. This includes `E0B932` and `EscapeRequestE0A4C2`.

These package counts overlap and must **not be summed as distinct newly
recovered functions**. Byte identity is not proof of complete semantic recovery,
native reachability, or production behavior. Unknown skill queries/effects,
full Escape-current tick, FP/navigation, allocator/lifetime and command
consumption still remain required. Skill-wide development remains paused.

The earlier same-backing adapter packet's `originalElfAvailable: false` and
`newOriginalByteVerification: false` described its earlier test run correctly.
That frozen packet is unchanged; these later receipts establish a new state.

## Reproduce without executing GS

From a repository-layout copy, with the packed source and derived data held
separately:

```sh
python docs/reverse/gs-original-static-restore-20261030/restore_pinned_elf.py --packed /path/to/SO2GameSvrD.packed.data --existing /path/to/derived.data
python docs/reverse/gs-original-static-restore-20261030/verify_restored_controls.py --elf /path/to/derived.data
```

The second command invokes only Python, `readelf` and `objdump`, and emits its
fresh result to stdout. `evidence/restoration.json` and
`evidence/fresh-controls.json` are the actual successful outputs from this run.
