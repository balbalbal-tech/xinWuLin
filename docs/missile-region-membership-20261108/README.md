# Executed finite missile region membership

This new component actually owns and migrates managed intrusive nodes through the existing `server/GS/IntrusiveLists` project. Unlike the preceding arithmetic projections, its tests execute real unlink/append operations and verify membership and order. It remains a **NEW finite same-world owner**, not the native global missile pool or a game integration.

## Newly recovered source

Source `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c:SO2GameSvrD`, blob `dc8bf07d56e203fba4999f2c08d2f87ad8c903cc`, was retrieved by the parallel source-research lane and statically decoded with the repository's five-LZMA-block decoder. No original GS execution. Evidence first published in `d08426ff937b014b3bb862db6be6f6e362073f49` is copied here with attribution; this lane independently rechecked derived ELF SHA256, all8 FDE ranges and1,048 function bytes. Neither packed nor unpacked binary is committed.

6dd394 checks index>0, index<global+14 and pool slot+2c identity. Negative old/new region, or new region+1f80==0, goes to the0xfa1 message boundary. This is not proven synchronous destruction. Normal flow calls6cf252 then6cf16c. Removal unlinks embedded missile+f8 when count+114>0 and decrements that node count. Addition requires count==0, appends the same node to region+98, then increments count. Count is **not** region population. Same-region movement still removes/reappends, changing order. No direct missile+90 write occurs in this function.

## Implemented and deliberately restricted

The component holds private slots, private region lists and canonical count0/1. `AttachForSetup` is explicitly NEW setup, not6954a6 allocation. `Move` executes source remove/add order, retaining the same node identity. Invalid index is a no-op; absent owned slots/regions remain unavailable. Invalid or not-ready regions return a message boundary without actually enqueuing anything. No missing observation becomes a synthetic native failure.

NEW safety restrictions: same-world only; stable slot identities; owned reciprocal lists; old membership must match; count must be1 on entry. Noncanonical native counts, cross-world resolution, dynamic pool replacement and corrupt links are not emulated. The recovered list library's existing bounds/checks remain intact. Maximum slot count makes target-list capacity sufficient without relaxing its guard.

`Region` in inspection is managed membership bookkeeping, **not** a write to native field+90. The prior coordinate projection and this owner are not automatically connected to a world. The original caller must supply real pool identity, lifecycle, topology and synchronization before any runtime integration.

## Validation

Actual referenced IntrusiveLists project plus component tests build with0 warnings/0 errors.3,021 checks pass: real cross-list movement, same-list tail reorder, source count retention, invalid index no-ops, missing observations, message-boundary no-mutation, foreign-old-region rejection, and1,000 alternating migrations with reciprocal-member snapshots. These are managed component integration tests, not stubs or gameplay.

```sh
dotnet build tests/MissileRegionMembership/MissileRegionMembership.csproj -c Release -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false
dotnet tests/MissileRegionMembership/bin/Release/net8.0/MissileRegionMembership.dll
python3 tests/MissileRegionMembership/check_source.py /path/to/authorized/derived.data
```

Only new component/tests/evidence files changed. No frozen runtime path, original binary execution, Lua, network listener, full Host/Client build or gameplay. Remaining integration blockers include real missile pool allocation/retirement,0xfa1 consumer and game tick ownership.
