# Direct production sorter: 12 boundary checks

The actual production SourceRenderOrder type, reused from the independently compiled FiniteMap25Loader assembly, passed twelve named-instance checks. No map loader, PNG or player scene was rerun. Production code was not changed. The runtime's first diagnostic checks the production assembly MVID; the observer's own PE/PDB/MVID is only statically established, not separately observed loaded.

Cases cover layer/order/queue/source-axis precedence, both insertion directions, stable ties, cache-hit repair of an outside offset write, re-track identity, feet source-axis/motion, bounds-center source-axis and Forget. Two Z values come from Map25 metadata. Conflicting queue and precedence cases are explicitly synthetic; Map25 actually has queue 3000 throughout. This is twelve local checks, not verification of all 6965 draws, sourceOrder caller fallback, preview-world isolation, GPU appearance, Main or player Entry.

The initial compile guard r1 was never executed: review found over-broad process adoption and premature lock-release risk. A separate r2 corrected pid/start ancestry and clearance; that r2 compiled the unchanged four source files successfully. Native execution used the corrected ownership rules, direct reaping and three clear scans before lock release, followed by independent three scans/identity disappearance/lock reacquisition. Neither the static blocker nor its correction is a production sorter bug.

Actual compiler and dual runtime logs preserve original bytes. Receipt projections omit commands/environment to avoid machine paths and grant data; original raw hashes identify retained originals. No binaries/resources are republished. Full loader identity provenance is in docs/qa/map25-finite-loader-20261112.md.

`python -B reproduce.py` performs static package checks only. The optional `--sdk`, `--godot-api`, `--shared`, `--loader`, `--generator`, `--out` preparation prints a compiler command but never runs it. This optional path has not been executed; no rebuilt artifact/native reproduction is claimed. A reproduction needs matching dependency hashes, new raw PE/PDB/ScriptPath validation and separately bounded native deployment. Historical MVID values cannot simply be assigned to a rebuilt assembly.

## Actual observations

Native whole 9.262 s / work 0.647 s, observed peak RSS 154,910,720 single / 197,005,312 group bytes. Output 12,365,824 plus 8,192 external bytes. Both logs 567 bytes, SHA 1d419e46d4b9e1306eb9e0346ef54088a6e213ea7e797f98bc94e8db3e0fe401. Native and independent outer exited 0; runtime production MVID 3bbb23be-f568-40b0-a9fe-2abece979213. Observer static MVID 60ff43d0-b2ba-4334-af32-80f7e9f3c34a. Compile and runtime evidence remain separate.
