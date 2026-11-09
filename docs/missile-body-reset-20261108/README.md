# Held managed missile body reset

New C# component actually mutates an exclusively owned 0x120-byte managed image using the verified e23670/e2d462 reset sequence. This is not a native destructor, original object allocator or game-pool retirement. The API takes a Span and rejects any nonexact size before changing bytes; caller ownership is a requirement, not a runtime capability inferred from a buffer.

## Source sequence and preserved bytes

1. e2d462 calls memset(this+8,0,0xf0), clearing exactly[8,F8).
2. e23670 writes int32−1 at+2C, then+90, then+5C.
3. Bytes[0,8) and[F8,120) remain unchanged, including the embedded node and its+114 count.

Therefore resetting a body does **not** detach its node. The original695770 path performs region removal and conditional association cleanup before this reset, then calls f6108e for pool reclamation. The component neither invokes nor skips those steps on a live object: it runs solely on managed images and does not claim complete destruction. Even when bytes are reset, retained membership and pool handles must not be assumed retired.

## Evidence and verification

Static source evidence from the research lane's `06da7e1b35ec893b82567cbefd5d5014f1eecbff` is retained with its provenance reference adjusted to this branch's already-published source pins. This lane independently verified the whole authorized derived ELF SHA256, six bounded function/PLT byte ranges, available FDEs and the memset JUMP_SLOT relocation. No binary execution or emulation. Original binary files are not committed.

Standalone .NET8 checked-context build:0 warnings/0 errors.73,999 checks pass:256 patterns across every byte of the0x120 object, repeated reset idempotence, invalid lengths without mutation, and guard bytes around a sliced owner buffer. Tests execute the production component's actual writes, not just a desired-state projection.

```sh
dotnet build tests/MissileBodyReset/MissileBodyReset.csproj -c Release -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false
dotnet tests/MissileBodyReset/bin/Release/net8.0/MissileBodyReset.dll
python3 tests/MissileBodyReset/check_source.py /path/to/authorized/derived.data
```

Only new files added. No frozen runtime path, full Host/Client build, Lua, native GS execution or gameplay. Not connected to original pool identity, callbacks, region membership or recycle queue. A full lifecycle must establish those dependencies before applying equivalent writes to real owned objects.
