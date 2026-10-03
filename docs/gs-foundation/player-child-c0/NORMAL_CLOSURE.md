# Closed normal call and write inventory

All calls are resolved below. These are static source relationships, never calls into the original executable. Relative addresses are local component offsets, not native pointers.

## All 25 transitive normal calls

| Site | Target | First argument |
|---|---|---|
| 0x630186 | 0x6379d0 | ['local', 8] |
| 0x6379e3 | 0x637da2 | ['local', 8] |
| 0x637db5 | 0x6385e4 | ['local', 8] |
| 0x6385f7 | 0x638b36 | ['local', 8] |
| 0x638b49 | 0x638e0e | ['local', 8] |
| 0x630196 | 0x6379ea | ['local', 48] |
| 0x6379fd | 0x637dbc | ['local', 48] |
| 0x637dcf | 0x638622 | ['local', 48] |
| 0x638635 | 0x638b50 | ['local', 48] |
| 0x638b63 | 0x638e18 | ['local', 48] |
| 0x6301a2 | 0x4f29fc | ['local', 0] |
| 0x4f2a0f | 0x4f2a5e | ['local', 0] |
| 0x4f2a75 | 0x4f38e2 | ['local', 8] |
| 0x4f38ff | 0x4f5a4c | ['local', 8] |
| 0x4f5a63 | 0x4f6356 | ['local', 8] |
| 0x4f5a7d | 0x4f6364 | 0 |
| 0x4f6386 | 0x4f9b12 | 0 |
| 0x4f9b30 | 0x4fcd8e | 0 |
| 0x4f2a85 | 0x4f3906 | ['local', 48] |
| 0x4f3923 | 0x4f5a90 | ['local', 48] |
| 0x4f5aa7 | 0x4f6426 | ['local', 48] |
| 0x4f5ac1 | 0x4f6434 | 0 |
| 0x4f6456 | 0x4f9b86 | 0 |
| 0x4f9ba4 | 0x4fcdc8 | 0 |
| 0x4f2a35 | 0x44b268 | ['local', 73] |

## All 15 ordered writes

| Site | Component offset | Width | Value |
|---|---:|---:|---:|
| 0x638600 | 0x8 | 8 | 0 |
| 0x63860b | 0x10 | 8 | 0 |
| 0x638617 | 0x18 | 8 | 0 |
| 0x63863e | 0x30 | 8 | 0 |
| 0x638649 | 0x38 | 8 | 0 |
| 0x638655 | 0x40 | 8 | 0 |
| 0x4f5a8a | 0x10 | 8 | 0 |
| 0x4f5ace | 0x38 | 8 | 0 |
| 0x4f2a8e | 0x20 | 8 | 0 |
| 0x4f2a18 | 0x28 | 8 | 0 |
| 0x4f2a35 | 0x49 | 32 | 0 |
| 0x4f2a3e | 0x49 | 1 | 0 |
| 0x4f2a46 | 0x69 | 1 | 0 |
| 0x4f2a4e | 0x6a | 2 | 0 |
| 0x4f2a58 | 0x48 | 1 | 0 |

## All 25 bounded function ranges

These ranges are fully byte-checked. The constructor range includes its separately excluded unwind instructions; the normal path follows its unconditional jump past that cleanup.

| Entry | Exclusive end | SHA256 |
|---|---|---|
| 0x63016c | 0x6301f2 | 98652cfbfdb2fbc3e65918ed0aa4d60eb9768806b90a2e7cbbf1ba2b33c61a10 |
| 0x6379d0 | 0x6379ea | 8923d1b09e91c36f42e354df7eb0ada77550ba581f75001bda4dd5b9e18ed206 |
| 0x6379ea | 0x637a04 | 8923d1b09e91c36f42e354df7eb0ada77550ba581f75001bda4dd5b9e18ed206 |
| 0x637da2 | 0x637dbc | e027f7a4ff37144036d35c6d25c5b76ae3e26f9edfa61658be887ad7c0133e21 |
| 0x637dbc | 0x637dd6 | e9e034d6739619909b81994b57efe15134319f96eccafebd383e01269b44ccdd |
| 0x6385e4 | 0x638621 | a4bde0d18c08aba1b571ac7499dc1a6fc35bf251240ae164526fe0874b61ab52 |
| 0x638622 | 0x63865f | 77b4b367e269857d66498bbbc7af17d5ac658e23c72e9871d4cc54581f458bba |
| 0x638b36 | 0x638b50 | e9ecfccd256ee30879d79ec8893e827d0bdd1dd97c16ec1c94683ad8b630b4ce |
| 0x638b50 | 0x638b6a | 4bdeabadde03af4a36906102c93368858222b1ecb4b890c2a28c927709c62f1e |
| 0x638e0e | 0x638e18 | 101b438b70c7389090b67c13030bc857d51ed21d89b263c20d1d48d5b931287e |
| 0x638e18 | 0x638e22 | 101b438b70c7389090b67c13030bc857d51ed21d89b263c20d1d48d5b931287e |
| 0x4f29fc | 0x4f2a5e | 52ae698f57043ce28b03d66008bc6eb4a21d9378373df6a6737b49bd68fb1a95 |
| 0x4f2a5e | 0x4f2a98 | a5e0552920b38b71374368bdcf16970a4d015320e79c479bb49c0fd8663b28fa |
| 0x4f38e2 | 0x4f3906 | 2ca277c9c7ea16c53dc160d9b492dd61808018bba6d60156d1140df7da28cfe0 |
| 0x4f3906 | 0x4f392a | 0dfab6332997d1bfd71009e2a760ddcfce47d8ffd8dab15d6d58645f1c2976ba |
| 0x4f5a4c | 0x4f5a90 | 4981b743351e2157bef927200316cf98bcb2d852f6200270502c0f698aa6ab10 |
| 0x4f5a90 | 0x4f5ad4 | 7b1eb2e2640fff1e59f5660507d6a8ebb3b9f78e9e3bb6934df0a6a72c9acae0 |
| 0x4f6356 | 0x4f6364 | fd4d82f0ac533aee9dec0b5a439a9a7bc5b56bef555b90813732cdf53a90cdb6 |
| 0x4f6426 | 0x4f6434 | fd4d82f0ac533aee9dec0b5a439a9a7bc5b56bef555b90813732cdf53a90cdb6 |
| 0x4f6364 | 0x4f638d | db1f9a170cdd9a840413717852cdcdf7ab75edd4e3a284657115e0a97044a4c9 |
| 0x4f6434 | 0x4f645d | f6119c344acc1a5311e96a04fd0366421761fcb32d2f0e26ab0b3fe4acf4196a |
| 0x4f9b12 | 0x4f9b37 | 4aaead607e5cf0f3e479eb63a253839da1ec339c360c24b8b99afe23ee63e872 |
| 0x4f9b86 | 0x4f9bab | 6f007d5fb7c00657ef82a60e7de353dd046a2b00d86b611b2c2600e2c34d9ee5 |
| 0x4fcd8e | 0x4fcd9c | 5141bc6b0b06c7332f019cb68642f2b47bded5d3540b9bb0170ce569e3579682 |
| 0x4fcdc8 | 0x4fcdd6 | 5141bc6b0b06c7332f019cb68642f2b47bded5d3540b9bb0170ce569e3579682 |

## Excluded unwind calls

| Site | Operation |
|---|---|
| 0x6301b9 | call   4f3fc4 |
| 0x6301d6 | call   4f3f56 |
| 0x6301e4 | call   44b828 |
