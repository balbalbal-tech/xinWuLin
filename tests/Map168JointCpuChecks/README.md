# Map168 four-core and entry-nine CPU checks

This package preserves the exact executed Program.cs and GlobalUsings.cs, actual compile/run logs and report, twelve ordered check names, and the six actual expected-error outcomes. SourceGroundSampler is linked from the existing production path; SOURCE-IDENTITY.json pins its executed raw bytes. INPUTS.json contains repository-relative paths and hashes for the real configuration, four cores and 98 texture targets / 95 unique contents. No raw asset or executable copies are published here.

The accepted run used source/input baseline db9bd250, SDK 8.0.428, runtime 8.0.34 and Shared SHA256 a47504ed54fe21a8eb06d5c40640dd20b776164673ae0c1e3c3868d3e23310a7. Compile, run and independent actual-tool outer validation each exited 0. The package is proposed against publication baseline 3993cd78; that does not change the executed source baseline.

## Reproduction recipe, newly prepared and not executed

python -B tests/Map168JointCpuChecks/reproduce.py

This validates published test/report/log bytes without starting a compiler. To validate a matching checkout/assets/Shared and print concrete direct-csc/run commands:

python -B tests/Map168JointCpuChecks/reproduce.py --repo REPO --sdk DOTNET_SDK_8_0_428_ROOT --shared VERIFIED_SHARED_DLL --out NEW_PRIVATE_OUTPUT

Use your own absolute paths. The script prints commands only, creates no output and performs no download. A matching restored raw asset checkout is required; missing files are not substituted. The recipe reproduces the three explicit source documents and 163 framework references plus Shared. Different source paths may change PDB/PE bytes; no byte-identical rebuild is claimed. The portable recipe has not been compiled or run.

Before actual execution, provide a reviewed bounded supervisor and fresh counted HOME/TMP/XDG directories, privately owned XDG_RUNTIME_DIR, DOTNET_EnableDiagnostics=0 and DOTNET_GCHeapHardLimit=0x10000000. Copy the verified Shared DLL to the output and write the printed runtimeconfig. The measured window used 120 seconds overall, 30 seconds compile, 20 seconds run, 512/640 MiB single/group RSS, 16 MiB allocated output, separate 64 KiB external evidence, 64 KiB per log and 256 KiB per report. These were sampled stop limits, not OS reservations. This portable script does not implement those controls or grant permission to execute.

## Exact boundary

The caller reads the real config row 168 and invokes production policy, bundle, registered-road and ground-sampler code. It stops before UnloadMap and performs no image decoding, ImageTexture, renderer, collision, Entry, Store or Main operation. It does not invoke Catalog, because compiling the full current config would also read 170. Option-set enumeration is not full catalog admission. The positive navigation identity result is canonicalization self-consistency, not server negotiation. Registry geometry/matrix digest constants are not claimed to be fully enforced by the current source.

ACTUAL-REPORT.json contains one real ground shape, 250 surfaces and nine successful samples with height 0. This is actual ground sampling, not a synthetic plane. The preceding r2 window failed on an unidentified transient special output entry before compiler success. That failure remains failed; see the QA record. Neither this CPU result nor the older historical PNG test establishes map loading or original-navigation equivalence.
