# Map25 real four-core CPU QA, 2026-11-12

Actual csc/run/guard/outer exited 0. Nine ordered labels include two exact identity refusals; the nine ground samples form one label, not nine extra checks. All samples around configured entry(70.40000534057617,78.9333381652832) returned finite groundY 0. Production sampler counts 797 shapes / 1272 surfaces. Legacy sidecar camp(61,49.9) was not substituted for configured entry.

Original map/navigation/ground/rendering bytes total 43,151,238 and match official source base 4ebfb0947c8226674f49b836e39b38cae71da152. Map25 was already converted; this reused existing bytes, without download or reconversion. Actual production NewMapBundleIdentityContract, NavigationMesh, SourceGroundSampler and configured selection/admission were called. No Catalog construction or full 189/full 31 admission.

The 887 target / 873 unique texture values are declarations only in this CPU run. All textureBytesVerified, textureDecoded, mapLoaded, fullCatalog, playerEntry and storeStarted flags are false. A separate later ZIP recovery of the PNG originals does not retroactively expand this run. No PNG/Image/texture/mesh/loader/Entry/Store/GPU action occurred.

Three source files, compile/run logs and report preserve exact actual bytes. Portable PDB document SHA256, CodeView and console PE identity were checked. Identity projection replaces source paths with filenames and omits the Shared path; original identity hash is retained. Copied/raw Shared identity was verified, but no runtime loadedSharedMVID or in-memory PE observation was made.

Budget was scaled for 70,118,631 decoded JSON bytes and overlapping buffers:GC512MiB, single/group RSS 1024/1280 MiB, 120/30/30 s, 16 MiB + 64 KiB output. Actual metrics are recorded. Guard used three preflight and two postflight empty scans; independent post-outer inspection performed three additional empty scans, confirmed original process identities gone and acquired/released the singleton lock.

## Reproduction

`python -B reproduce.py` performs static packaged evidence verification only; this path was executed. Optional `python -B reproduce.py --repo /path/to/exact/checkout --prepare /new/output` validates repository inputs and production source then writes a portable net8.0 project referencing shared/Jianxia2.Shared.csproj and inputs.json. That optional preparation path was not executed and no portable rebuilt artifacts were compiled/run. Future build/run needs its own bounded authorization and may yield different Shared/build identities. Do not substitute new identities for historical results.

No assets, binaries, machine paths, fonts/cache/tools or production changes are included. This is a finite CPU pre-loader check, not complete default gameplay.
