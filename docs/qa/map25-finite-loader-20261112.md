# Map25 finite native loader evidence

One finite loader invocation passed 16 labels/checks, not 16 separate scenes. It used seven unchanged production source files, four real cores and 887 texture target files representing 873 distinct PNG contents. The actual counts were 6965 draw instances, 2322 mesh-cache entries, 887 textures/materials, 1490 tilemap draws, 160 animation instances and 3067 native collision triangles. Six loaded module identities were observed; controlled-deployment-map identities are not hashes of in-memory PE bytes or proof of actual backing paths for mapped modules.

Fixture and bootstrap were independently compiled and raw PE/PDB/ScriptPath-verified before native execution. Their actual empty compiler logs, identities and projected exec/poll/result receipts are included. Native dual logs and business report preserve original bytes. The loaded report and tool receipts replace absolute evidence-root paths with placeholders and are explicitly projections, with original hashes preserved. No resources, tools, fonts or caches are republished.

The initial native r1 guard was never executed: review found it parsed only work.log. The executed r2 validates both complete logs, each error set, required label sequence and exact production-summary event projection. In this actual run the two 1028-byte logs were also byte-identical. This correction did not recompile the fixture/bootstrap or alter production source.

Sorter checks establish unique rank coverage only, not correct source layer/order for every instance. Unload checks cover tracked per-loader resources, not empty global sorter/shader caches, driver-memory return, or rollback after a nontransactional load failure. This is not full Catalog, Main, Ready/Auth, player Entry, Store, network or GPU rendering proof.

Run `python -B reproduce.py` for static package verification only. Optional preparation takes --repo, --sdk, --engine-root, --shared and --out and prints two compiler recipes; it does not launch SDK or native. That optional preparation path has not been executed, and rebuilt artifacts have not been compiled or run. A fresh native reproduction requires independently validated actual rebuilt identities, exact deployment, private HOME/TMP/XDG, resource supervision and new approval, not reuse of historical MVID values.

Original assets are referenced by repository-relative path/hash. PNG proof was published with cc5f8847721401aaf5ae32776537dfd4b0134672. Local hash closure and Image decoding are complete; official texture directory metadata covered only 20 targets and left 867 unqueried, not proven absent.

## Actual resource observations

Whole duration 15.373 seconds; native work 5.875 seconds. Peak observed RSS: 1,259,233,280 bytes single process and 1,302,851,584 bytes group including supervisor. Allocated output 87,056,384 bytes plus 8,192 bytes external evidence. These are sampled observations, not universal upper bounds. The exploratory limits were 180/120 seconds, GC 768 MiB, RSS 3/3.5 GiB and output 256 MiB plus 64 KiB. Two guard post-scans and three independent actual post-scans were empty, the original PID/start identity disappeared, and the lock was independently reacquired/released.
