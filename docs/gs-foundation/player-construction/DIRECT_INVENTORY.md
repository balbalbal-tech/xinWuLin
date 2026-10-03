# Complete direct normal-constructor inventory

Entry 0x4d9010; normal return 0x4d9c59. All 90 normal calls are listed. No call here is executed by the managed leaf implementation. No exact original method symbol exists for the internal target entries; PLT import names below are proved via JUMP_SLOT relocations, not nearest-symbol annotations.

“Unclosed” means the transitive writes/reads/effects are not proved here. A placed child does not acquire an assumed size from the next placement. Original pointers are represented only as static metadata.

## First phase: base and embedded construction

| # | Call site | Target | this placement | Second argument | Footprint / existing proof |
|---:|---|---|---|---|---|
| 1 | 0x4d9026 | 0x4f3376 | +0x0 | unproven / unused here | Core closure previously proved; child/header knownness preserved; not Player completion |
| 2 | 0x4d9048 | 0x4f3ebe | +0x70 | unproven / unused here | fresh tree header previously proved; writes within 0x30; unknown prefix/padding |
| 3 | 0x4d905a | 0x63016c | +0xc0 | unproven / unused here | callee transitive footprint unclosed |
| 4 | 0x4d906c | 0x828760 | +0x1a0 | unproven / unused here | callee transitive footprint unclosed |
| 5 | 0x4d9086 | 0xadd244 | +0x268 | Player | callee transitive footprint unclosed |
| 6 | 0x4d9098 | 0x4f4032 | +0x2e0 | unproven / unused here | callee transitive footprint unclosed |
| 7 | 0x4d90aa | 0x44af68 (_ZNSsC1Ev) | +0x350 | unproven / unused here | callee transitive footprint unclosed |
| 8 | 0x4d90bc | 0x4f2ce2 | +0x35c | unproven / unused here | closed leaf; eight constant DWORD stores; [Player+0x35c, +0x37c) |
| 9 | 0x4d90ce | 0x761718 | +0x3a8 | unproven / unused here | callee transitive footprint unclosed |
| 10 | 0x4d90e0 | 0x4f3438 | +0x50f8 | unproven / unused here | callee transitive footprint unclosed |
| 11 | 0x4d90f2 | 0x54180c | +0x5148 | unproven / unused here | callee transitive footprint unclosed |
| 12 | 0x4d9104 | 0x80133c | +0x51c8 | unproven / unused here | callee transitive footprint unclosed |
| 13 | 0x4d9116 | 0x868254 | +0x52d8 | unproven / unused here | callee transitive footprint unclosed |
| 14 | 0x4d9128 | 0x5100ac | +0x5b20 | unproven / unused here | callee transitive footprint unclosed |
| 15 | 0x4d913a | 0xa6396c | +0x5cd8 | unproven / unused here | callee transitive footprint unclosed |
| 16 | 0x4d914c | 0x52f1e4 | +0x5cf0 | unproven / unused here | callee transitive footprint unclosed |
| 17 | 0x4d915e | 0xdb8ddc | +0x5eb0 | unproven / unused here | callee transitive footprint unclosed |
| 18 | 0x4d9170 | 0x4ffd78 | +0x5f00 | unproven / unused here | callee transitive footprint unclosed |
| 19 | 0x4d9182 | 0x4f247e | +0x5f28 | unproven / unused here | callee transitive footprint unclosed |
| 20 | 0x4d9194 | 0x4f24a4 | +0x5f48 | unproven / unused here | KIndexNode previously proved; 0x20-byte write extent |
| 21 | 0x4d91a6 | 0x4b9cfa | +0x5f70 | unproven / unused here | callee transitive footprint unclosed |
| 22 | 0x4d91b8 | 0x4f3598 | +0x5fa0 | unproven / unused here | callee transitive footprint unclosed |
| 23 | 0x4d91ca | 0x517060 | +0x5fd0 | unproven / unused here | callee transitive footprint unclosed |
| 24 | 0x4d91dc | 0x4b9cfa | +0x6028 | unproven / unused here | callee transitive footprint unclosed |
| 25 | 0x4d91ee | 0x4f283c | +0x6058 | unproven / unused here | callee transitive footprint unclosed |
| 26 | 0x4d9200 | 0xaaa044 | +0x6838 | unproven / unused here | callee transitive footprint unclosed |
| 27 | 0x4d9212 | 0x4f41c0 | +0x68c8 | unproven / unused here | callee transitive footprint unclosed |
| 28 | 0x4d9224 | 0x7e6104 | +0x68f8 | unproven / unused here | callee transitive footprint unclosed |
| 29 | 0x4d9236 | 0x51eba8 | +0x47120 | unproven / unused here | callee transitive footprint unclosed |
| 30 | 0x4d9248 | 0xa8d350 | +0x871a8 | unproven / unused here | callee transitive footprint unclosed |
| 31 | 0x4d925a | 0x4e8970 | +0x87220 | unproven / unused here | callee transitive footprint unclosed |
| 32 | 0x4d926c | 0x4f4248 | +0x87260 | unproven / unused here | callee transitive footprint unclosed |
| 33 | 0x4d927e | 0x4f2db6 | +0x872b0 | unproven / unused here | callee transitive footprint unclosed |
| 34 | 0x4d9290 | 0x4f42e0 | +0x872e8 | unproven / unused here | callee transitive footprint unclosed |
| 35 | 0x4d92a2 | 0x4f2a98 | +0x87328 | unproven / unused here | callee transitive footprint unclosed |
| 36 | 0x4d92b4 | 0xa2491c | +0x874f8 | unproven / unused here | callee transitive footprint unclosed |
| 37 | 0x4d92c6 | 0xa3cfa4 | +0x87558 | unproven / unused here | callee transitive footprint unclosed |
| 38 | 0x4d92d8 | 0x4f367a | +0x875a8 | unproven / unused here | callee transitive footprint unclosed |
| 39 | 0x4d92ea | 0xa83328 | +0x90be8 | unproven / unused here | callee transitive footprint unclosed |
| 40 | 0x4d92fc | 0x4f2e1e | +0x90e88 | unproven / unused here | callee transitive footprint unclosed |
| 41 | 0x4d930e | 0x92dba8 | +0x90ec8 | unproven / unused here | callee transitive footprint unclosed |
| 42 | 0x4d9320 | 0x4f2b8a | +0x90fc8 | unproven / unused here | callee transitive footprint unclosed |
| 43 | 0x4d9332 | 0x93c30c | +0x91008 | unproven / unused here | callee transitive footprint unclosed |
| 44 | 0x4d9344 | 0x982888 | +0x91048 | unproven / unused here | callee transitive footprint unclosed |
| 45 | 0x4d9356 | 0xab66de | +0x91060 | unproven / unused here | callee transitive footprint unclosed |
| 46 | 0x4d9368 | 0x79d8e4 | +0x910b8 | unproven / unused here | callee transitive footprint unclosed |
| 47 | 0x4d937a | 0xbcd1fc | +0x910d0 | unproven / unused here | callee transitive footprint unclosed |
| 48 | 0x4d938c | 0x4f44a4 | +0x91130 | unproven / unused here | callee transitive footprint unclosed |
| 49 | 0x4d93a6 | 0xb8b8ac | +0x91158 | Player | callee transitive footprint unclosed |
| 50 | 0x4d93c0 | 0xb9789c | +0x91168 | Player | callee transitive footprint unclosed |
| 51 | 0x4d93d2 | 0xc71398 | +0x92980 | unproven / unused here | callee transitive footprint unclosed |
| 52 | 0x4d93e4 | 0xc8784e | +0x92998 | unproven / unused here | callee transitive footprint unclosed |
| 53 | 0x4d93f6 | 0xcb4d98 | +0x929b0 | unproven / unused here | callee transitive footprint unclosed |
| 54 | 0x4d9408 | 0xd037da | +0x92a10 | unproven / unused here | callee transitive footprint unclosed |
| 55 | 0x4d941a | 0xd0bef8 | +0x92a50 | unproven / unused here | callee transitive footprint unclosed |
| 56 | 0x4d942c | 0xd13b5a | +0x92aa0 | unproven / unused here | callee transitive footprint unclosed |
| 57 | 0x4d943e | 0xd1b3d4 | +0x92aa8 | unproven / unused here | callee transitive footprint unclosed |
| 58 | 0x4d9450 | 0xd2258a | +0x92c70 | unproven / unused here | callee transitive footprint unclosed |
| 59 | 0x4d9462 | 0xd303e6 | +0x92e38 | unproven / unused here | callee transitive footprint unclosed |
| 60 | 0x4d9474 | 0x4f452c | +0x92e40 | unproven / unused here | callee transitive footprint unclosed |
| 61 | 0x4d9486 | 0xd9eeb4 | +0x92e68 | unproven / unused here | callee transitive footprint unclosed |

## Later phase: constructor body calls

| # | Call site | Target | this placement | Second argument | Footprint / existing proof |
|---:|---|---|---|---|---|
| 62 | 0x4d9584 | 0x76193c | +0x3a8 | Player | callee transitive footprint unclosed |
| 63 | 0x4d95ac | 0x80139c | +0x51c8 | Player | callee transitive footprint unclosed |
| 64 | 0x4d95c6 | 0x9c1fac | +0x50f8 | Player | callee transitive footprint unclosed |
| 65 | 0x4d95e6 | 0x4f2ddc | +0x872b0 | unproven / unused here | callee transitive footprint unclosed |
| 66 | 0x4d95f2 | 0x4e478a | +0x0 | unproven / unused here | callee transitive footprint unclosed |
| 67 | 0x4d9620 | 0x8e32c6 | +0x90fc8 | unproven / unused here | callee transitive footprint unclosed |
| 68 | 0x4d9632 | 0x8f26dc | +0x87328 | unproven / unused here | callee transitive footprint unclosed |
| 69 | 0x4d9644 | 0x92dc10 | +0x90ec8 | unproven / unused here | callee transitive footprint unclosed |
| 70 | 0x4d9741 | 0x763d96 | +0x3a8 | unproven / unused here | callee transitive footprint unclosed |
| 71 | 0x4d9753 | 0x4f45b4 | +0x87260 | unproven / unused here | callee transitive footprint unclosed |
| 72 | 0x4d9808 | 0x761c66 | +0x3a8 | unproven / unused here | callee transitive footprint unclosed |
| 73 | 0x4d9824 | 0x44b268 (memset) | +0x6800 | 0 (0x0) | exact direct memset footprint; [Player+0x6800, +0x680c) |
| 74 | 0x4d9836 | 0x53a1a0 | +0x5f28 | unproven / unused here | callee transitive footprint unclosed |
| 75 | 0x4d9848 | 0x4f27b6 | +0x6058 | unproven / unused here | callee transitive footprint unclosed |
| 76 | 0x4d9862 | 0x4f2798 | +0x6058 | Player | callee transitive footprint unclosed |
| 77 | 0x4d989b | 0x4f29fc | +0xc0 | unproven / unused here | callee transitive footprint unclosed |
| 78 | 0x4d98ad | 0x801762 | +0x51c8 | unproven / unused here | callee transitive footprint unclosed |
| 79 | 0x4d997c | 0x44b268 (memset) | +0x871f8 | 0 (0x0) | exact direct memset footprint; [Player+0x871f8, +0x87208) |
| 80 | 0x4d99db | 0x510db4 | +0x5b20 | unproven / unused here | callee transitive footprint unclosed |
| 81 | 0x4d99f2 | 0x5175f8 | +0x5fd0 | 0 (0x0) | callee transitive footprint unclosed |
| 82 | 0x4d9a04 | 0x4ffdd0 | +0x5f00 | unproven / unused here | callee transitive footprint unclosed |
| 83 | 0x4d9a2b | 0x44b268 (memset) | +0x87150 | 0 (0x0) | exact direct memset footprint; [Player+0x87150, +0x87160) |
| 84 | 0x4d9a37 | 0x4e2856 | +0x0 | unproven / unused here | callee transitive footprint unclosed |
| 85 | 0x4d9b26 | 0x44b268 (memset) | +0x5898 | 0 (0x0) | exact direct memset footprint; [Player+0x5898, +0x5b20) |
| 86 | 0x4d9b4b | 0x828876 | +0x1a0 | 0 (0x0) | callee transitive footprint unclosed |
| 87 | 0x4d9b65 | 0xa6ff56 | +0x875a8 | Player | callee transitive footprint unclosed |
| 88 | 0x4d9b7e | 0x44b848 (_ZNSsaSEPKc) | +0x350 | ELF address 0x136351c | callee transitive footprint unclosed |
| 89 | 0x4d9be9 | 0x4f45ce | +0x91130 | 30 (0x1e) | callee transitive footprint unclosed |
| 90 | 0x4d9c21 | 0x44b268 (memset) | +0x91178 | 0 (0x0) | exact direct memset footprint; [Player+0x91178, +0x92978) |

## Direct constructor stores

These 100 writes belong to the normal constructor itself. They are evidence-only, not extra implemented Player defaults. Intervening callee effects remain unclosed; do not interpret this as a final-state model.

| Site | Player-relative offset | Width | Value kind | Value |
|---|---:|---:|---|---|
| 0x4d903a | 0x0 | 8 | vtable | 0x1c20cf0 |
| 0x4d948f | 0x178 | 4 | constant | 0x0 |
| 0x4d949d | 0x180 | 8 | constant | 0x0 |
| 0x4d94ac | 0x8720c | 4 | constant | 0x0 |
| 0x4d94ba | 0x278 | 4 | constant | 0x0 |
| 0x4d94c8 | 0x27c | 4 | constant | 0x0 |
| 0x4d94d6 | 0x280 | 4 | constant | 0x0 |
| 0x4d94e4 | 0x284 | 4 | constant | 0x0 |
| 0x4d94f2 | 0x6884 | 4 | constant | 0x0 |
| 0x4d9500 | 0x6880 | 4 | constant | 0x0 |
| 0x4d9512 | 0x47100 | 8 | player | 0x0 |
| 0x4d951d | 0xb4 | 4 | constant | 0x0 |
| 0x4d952b | 0xb0 | 4 | constant | 0x0 |
| 0x4d9539 | 0xa0 | 8 | constant | 0x0 |
| 0x4d9548 | 0xa8 | 8 | constant | 0x0 |
| 0x4d9557 | 0x871a4 | 4 | constant | 0x0 |
| 0x4d9565 | 0x91150 | 4 | constant | 0x0 |
| 0x4d958d | 0x3a8 | 4 | constant | 0x2 |
| 0x4d95cf | 0x87318 | 4 | constant | 0x0 |
| 0x4d95fb | 0x6870 | 4 | constant | 0x0 |
| 0x4d9609 | 0x90fc0 | 4 | constant | 0x0 |
| 0x4d964d | 0x8731c | 4 | constant | 0xffffffff |
| 0x4d965b | 0x8719c | 4 | constant | 0x0 |
| 0x4d9669 | 0x3a0 | 4 | constant | 0x0 |
| 0x4d9677 | 0x3a4 | 4 | constant | 0x0 |
| 0x4d9685 | 0x910c8 | 4 | constant | 0x0 |
| 0x4d9693 | 0x910cc | 4 | constant | 0x0 |
| 0x4d96a1 | 0x87320 | 4 | constant | 0x0 |
| 0x4d96af | 0xbc | 1 | constant | 0x1 |
| 0x4d96ba | 0x37c | 4 | constant | 0x0 |
| 0x4d96c8 | 0x47108 | 4 | constant | 0x0 |
| 0x4d96d6 | 0x4710c | 4 | constant | 0x0 |
| 0x4d96e4 | 0x47110 | 4 | constant | 0x0 |
| 0x4d96f2 | 0x47114 | 4 | constant | 0x0 |
| 0x4d9700 | 0x47118 | 4 | constant | 0x0 |
| 0x4d970e | 0x4711c | 4 | constant | 0x0 |
| 0x4d971c | 0x68f4 | 4 | constant | 0x0 |
| 0x4d972a | 0x87198 | 4 | constant | 0x0 |
| 0x4d975c | 0x8720c | 4 | constant | 0x0 |
| 0x4d976a | 0x178 | 4 | constant | 0x0 |
| 0x4d9778 | 0x180 | 8 | constant | 0x0 |
| 0x4d9787 | 0x5f64 | 4 | constant | 0x0 |
| 0x4d9795 | 0x5f60 | 4 | constant | 0x0 |
| 0x4d97a3 | 0x87210 | 4 | constant | 0x0 |
| 0x4d97b1 | 0x87180 | 4 | constant | 0x0 |
| 0x4d97bf | 0x144 | 1 | constant | 0x0 |
| 0x4d97ca | 0x130 | 1 | constant | 0x0 |
| 0x4d97d5 | 0x8720c | 4 | constant | 0x0 |
| 0x4d97e3 | 0x6820 | 4 | constant | 0x0 |
| 0x4d97f1 | 0x92a90 | 4 | constant | 0x0 |
| 0x4d986b | 0x6020 | 4 | constant | 0x0 |
| 0x4d9879 | 0x6024 | 4 | constant | 0x0 |
| 0x4d9887 | 0xc | 4 | constant | 0x0 |
| 0x4d98b6 | 0x87194 | 4 | constant | 0x0 |
| 0x4d98c4 | 0x87188 | 4 | constant | 0xffffffff |
| 0x4d98d2 | 0x87218 | 4 | constant | 0x1 |
| 0x4d98e0 | 0x87190 | 1 | constant | 0x0 |
| 0x4d98eb | 0x8718c | 4 | constant | 0x0 |
| 0x4d98f9 | 0x8717c | 4 | constant | 0x0 |
| 0x4d9907 | 0x87214 | 4 | constant | 0x0 |
| 0x4d9915 | 0x871e8 | 4 | constant | 0x0 |
| 0x4d9923 | 0x871f0 | 4 | constant | 0x0 |
| 0x4d9931 | 0x871ec | 4 | constant | 0x0 |
| 0x4d993f | 0x871f4 | 4 | constant | 0x0 |
| 0x4d994d | 0x5fbc | 4 | constant | 0x0 |
| 0x4d995b | 0x5fb8 | 4 | constant | 0x0 |
| 0x4d9985 | 0x92a98 | 4 | constant | 0x0 |
| 0x4d9993 | 0x92a94 | 4 | constant | 0x0 |
| 0x4d99a1 | 0x358 | 4 | constant | 0x0 |
| 0x4d99af | 0x87138 | 1 | constant | 0xff |
| 0x4d99ba | 0x87139 | 1 | constant | 0xff |
| 0x4d99c5 | 0x8713a | 2 | constant | 0xffff |
| 0x4d9a0d | 0x380 | 1 | constant | 0x0 |
| 0x4d9a40 | 0x2c8 | 4 | constant | 0x0 |
| 0x4d9a4e | 0x2cc | 4 | constant | 0x0 |
| 0x4d9a5c | 0x2d0 | 4 | constant | 0x0 |
| 0x4d9a6a | 0x2f8 | 4 | constant | 0x0 |
| 0x4d9a78 | 0x2fc | 4 | constant | 0xffffffff |
| 0x4d9a86 | 0x686c | 4 | constant | 0x0 |
| 0x4d9a94 | 0x871a0 | 4 | constant | 0x0 |
| 0x4d9aa2 | 0x6874 | 4 | constant | 0x0 |
| 0x4d9ab0 | 0x6878 | 8 | constant | 0x0 |
| 0x4d9abf | 0x87164 | 4 | constant | 0xffffffff |
| 0x4d9acd | 0x87168 | 4 | constant | 0x0 |
| 0x4d9adb | 0x8716c | 4 | constant | 0x0 |
| 0x4d9ae9 | 0x87170 | 4 | constant | 0x0 |
| 0x4d9af7 | 0x87174 | 4 | constant | 0x0 |
| 0x4d9b05 | 0xb8 | 4 | constant | 0x0 |
| 0x4d9b2f | 0x8721c | 4 | constant | 0x0 |
| 0x4d9b87 | 0x300 | 4 | constant | 0xffffffff |
| 0x4d9b95 | 0x5f20 | 4 | constant | 0x0 |
| 0x4d9ba3 | 0x5f24 | 4 | constant | 0x1 |
| 0x4d9bb1 | 0x87318 | 4 | constant | 0x0 |
| 0x4d9bbf | 0x90fc0 | 4 | constant | 0x0 |
| 0x4d9bcd | 0xb8 | 4 | constant | 0x0 |
| 0x4d9bf2 | 0x91148 | 4 | constant | 0x0 |
| 0x4d9c00 | 0x9114c | 4 | constant | 0x0 |
| 0x4d9c2a | 0x92978 | 4 | constant | 0x0 |
| 0x4d9c38 | 0x929a8 | 8 | constant | 0x0 |
| 0x4d9c47 | 0x87160 | 4 | constant | 0x0 |

## Unwind-only calls

These 53 calls occur after the normal return, in compiler-generated exception cleanup. They are never counted as normal construction. Entire source-byte witnesses are retained in the JSON. No exception rollback is translated.

| Site | Target |
|---|---|
| 0x4d9c6c | 0xd9ef10 |
| 0x4d9c8b | 0x4f4546 |
| 0x4d9caa | 0xd303fc |
| 0x4d9cc9 | 0xd225c2 |
| 0x4d9ce8 | 0xd1b40c |
| 0x4d9d07 | 0xd13b70 |
| 0x4d9d26 | 0xd0382c |
| 0x4d9d45 | 0xcb4e18 |
| 0x4d9d64 | 0xc87868 |
| 0x4d9d83 | 0xc713c2 |
| 0x4d9da2 | 0xb978c6 |
| 0x4d9dc1 | 0xb8b8d8 |
| 0x4d9de0 | 0x4f44be |
| 0x4d9dff | 0x79d8fe |
| 0x4d9e1e | 0xab67d0 |
| 0x4d9e3d | 0x4f2c18 |
| 0x4d9e5c | 0x93c32e |
| 0x4d9e7b | 0x4f2ba6 |
| 0x4d9e98 | 0x92dbf6 |
| 0x4d9eb7 | 0x4f2e88 |
| 0x4d9ed6 | 0x4f36c0 |
| 0x4d9ef5 | 0xa3cfe4 |
| 0x4d9f14 | 0x4f2b36 |
| 0x4d9f33 | 0x4f2ab4 |
| 0x4d9f50 | 0x4f3660 |
| 0x4d9f6f | 0x4f3646 |
| 0x4d9f8e | 0x4f362c |
| 0x4d9fad | 0x4f2e02 |
| 0x4d9fcc | 0x4f41da |
| 0x4d9feb | 0xaaa04e |
| 0x4da00a | 0x4f28d8 |
| 0x4da029 | 0x4be8c0 |
| 0x4da048 | 0x4f35c4 |
| 0x4da065 | 0x4be8c0 |
| 0x4da082 | 0x4f3530 |
| 0x4da0a1 | 0x4f3512 |
| 0x4da0c0 | 0xdb8e4c |
| 0x4da0df | 0x52f382 |
| 0x4da0fe | 0xa639a2 |
| 0x4da11d | 0x5100de |
| 0x4da13c | 0x86827e |
| 0x4da15b | 0x4f34d2 |
| 0x4da17a | 0x4f3474 |
| 0x4da199 | 0x4f3456 |
| 0x4da1b8 | 0x76185c |
| 0x4da1d7 | 0x44c1a8 |
| 0x4da1f6 | 0x4f404c |
| 0x4da215 | 0xadd278 |
| 0x4da234 | 0x82880a |
| 0x4da253 | 0x4f33c0 |
| 0x4da270 | 0x4f33a6 |
| 0x4da289 | 0x4bbf96 |
| 0x4da297 | 0x44b828 |
