# Pure code regression record

Four existing projects were built and executed on commit 33c856e9999b960bbd437238292e8d8e6b68c57f with the seven Host compilation fixes later saved in c86aae8e7ac40c958b2f6034785472f1a9915113. Their actual logs report 0 warnings and 0 errors, with 41 owner-motion, 20 shop wire, 13 shared-visual parser, and 30 client preview checks passing (104 total).

The 15 listed direct test/linked production blobs and complete Shared subtree were independently checked against 265f4c617508acda49d1e7df8186d82285dbf675 and are unchanged. This records the existing run, not a new run at that later commit. Log hashes identify the original cloud output; private workspace paths and build artifacts are not included.

All four are code-level synthetic tests. They do not prove native FIFO, server/client networking, persistence, resource loading, Godot UI, map appearance or deployment. They do not exercise gameplay acceptance. No CI result is implied: the current commit had zero check runs, statuses and workflow runs when checked, and no .github/workflows directory.
