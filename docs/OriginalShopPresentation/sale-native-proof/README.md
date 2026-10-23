# Same-binary Sale source index proof

This is static source evidence, not an enabled shop, purchase implementation, or runtime test. It updates the former unresolved index hypothesis in SOURCE_CONTRACT.md without overriding that document's CanTransact=false boundary. Original source revision: balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c.

## Input and execution boundary

Original SO2GameSvrD: 4,940,324 bytes, Git blob dc8bf07d56e203fba4999f2c08d2f87ad8c903cc, SHA256 882c89f3d328fbfcabe0d80746c3c6ee122270928dcc71a3c1a4ab5e27dbe884. The existing repository data-only Python decoder docs/gs-static-recovery/tools/static_unpack_sample.py (Git blob 55f0604b048c1784be44f3171ec11c60e65fd17f) and its pinned five-block metadata (Git blob 0646690d04a3068b97e5c68b1b73bef3dbc1f120) were fully read before reuse. Input, five block lengths/hashes and final 26,589,960-byte output were checked. Each decode is bounded by the pinned block size; decoder dictionary is 64 MiB. Final SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf.

The archived decoderProof fields are prior provenance; its checksum fields record that prior recovery. This run rechecked input, block and final SHA values, not an additional independent Adler calculation. ELF was only read with file/readelf/nm/objdump and byte slicing. No original/unpacked ELF, shared object or Lua executed. No UPX/software installed. Neither executable is committed here.

## Address chain

All addresses are virtual addresses in the exact unpacked binary. Synthetic nearest-export names printed by objdump are not function identifications.

- Registration name Sale is at VA0x154cea2 / file0x114cea2. Its pointer/function pair at file0x189a0c0 binds function0xe47d8d. Function0xe47d8d converts argument1, then 0xe47e73–0xe47e76 subtracts1 and calls0x6fdbc6. Sale(30) supplies internal shop index29. Rate default100 is observed; optional-argument and complete rate semantics are not generalized by this proof.
- Open consumer0x6fdbc6 stores shop index in player+0x35c and rate in+0x36c. It constructs a six-byte packet with first byte0x32, second0, WORD shop index and WORD rate. This is not proof that any Unity uiType equals either30 or29.
- KBuySell loader gets table height minus header for shops at0x6fccbb–0x6fcce0 and width at0x6fcce3–0x6fcd05. At0x6fce3c–0x6fce53 it calls integer getter with row=shopIndex+2, column=slotIndex+1, default=-1. Positive values are decremented at0x6fcf03–0x6fcf08; -1 remains empty. Zero is NOT treated as an absent cell by the native branch; future importers must not silently discard zero/invalid references.
- KTabFile vtable VA0x1c269a0, object vptr+16, slot0x50 resolves0xf5afd8. This getter subtracts1 from both supplied row/column, calls0xf5b6f0 and uses atoi only on a nonempty cell. Otherwise it writes the caller default.
- Grid builder0xf5a90c begins at raw offset0,row0,col0; it recognizes TAB/CR/LF and CRLF, records raw offsets/lengths, and does not skip the first line. Empty cells return-1 from0xf5b6f0. Therefore native table row31 is physical source line31, including header line1.
- Goods loader0x6fc72a onward uses goodsArrayIndex+2 as table row. It reads columns1–4 with default-1, column6 with default0, column7 with default1, columns8–9 with default0. Positive column9 zeros column6 at0x6fc8ba–0x6fc8c1. This proof does not claim the table's column5 directly initializes runtime level: the examined construction call at0x6fc8ef passes literal1 and the full item construction chain is not yet audited.

Consequently Sale(30) selects physical buysell line31, with24 nonempty source references among200 columns. Reference126 selects native goods index125 and physical goods line127. All24 exact source rows, original terminators and raw fields are preserved in sale30-source-rows.json. Blank column7 has observed getter default1; reference2605 explicitly has quantity99. Names from column11 are source annotations, not verified item/template aliases.

## Reproduction

Use existing static decoder only with the pinned original input to obtain a separate unpacked data file. Then run Python verify.py --source-dir <directory> --unpacked <unpacked-file>. source-dir must contain SO2GameSvrD, drugstore-original.lua, buysell.txt, goods.txt with the pins in native-evidence.json. The verifier is read-only, bounded, and checks instruction/registration/vtable bytes and all24 joined source rows. It does not emulate or execute native code, and its arithmetic is a model of the reviewed instructions rather than a native runtime test. Raw sources are not bundled; they must be supplied lawfully from the pinned repository.

## Remaining production boundary

No transaction is authorized by these facts. The next production contract must separately bind fixed OriginIdentity plus source-script digest, current runtime UID/generation/creation/world/selection/known scope, real distance and negotiated capability. Inventory/item aliases and transaction/currency semantics need their owning subsystem. New typed interaction sessions must target the real fixed NPC and cannot route replies through fixture24860 or silently widen legacy241/240. No task, stock or currency may be inferred from the display name. Generic configuration import can use this verified index rule for the same binary/source format, with explicit unsupported/malformed input rejection and source pins; it must not enable purchases merely because24 rows can be read.
