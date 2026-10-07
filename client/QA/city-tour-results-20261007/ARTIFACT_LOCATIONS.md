# Evidence files and rendered artifacts

The Git overlay contains test code, exact original resources, final/historical JSON reports, logs and source/binary hash records. It excludes all QA screenshots, raw video, private accounts, credentials, complete saves, runtime libraries and compiler output.

The original 68 PNGs from graphical r1/r2/r3 are retained in the cloud working candidate, with file hashes in the render reports, visual review and client increment index. The final r3 contains 29 individually inspected PNGs. Their absence from a repository checkout is intentional; the index is a dependency/evidence inventory, not a promise that every local rendered artifact is committed. The live harness reproduces these images using the verified source assets and tools.

Source NPC PNG textures under `client/assets/characters/` are actual runtime resources and are included in the bounded resource closure. They are distinct from QA screenshots. Historical failed or pixel-rejected runs remain labeled as such; only r3 supplies final city visual acceptance.
