# Publication versus retained audit scope

LOCAL_RETAINED_MANIFEST.json records the original immutable 324-file local audit snapshot (SHA256 eb1b8162bc51a35bde0d650a20397b67748459fe58dfbdce39bf64c790be9a96). It includes build outputs for audit and is not a list to commit.

The separate candidate-root PUBLISH_MANIFEST.json is the exact overlay scope. Only four new production/test source and project files are code changes. Existing six official dependency files are referenced, not copied over main. Documentation includes evidence, logs, provenance and actual compile-input/PDB hash records. No bin, obj, cache, native libraries, DLL/PDB, or executable artifacts are included. Raw ELF window .bin files remain local; the published complete disassembly and STRUCTURES/ASM_RANGES records preserve bytes/hashes. The source-study PINS is an archival identity, not a promise all its raw binary files are in the publication.

run-validation.sh runs the two configurations against repository dependencies. verify-source.py checks new four-file source pins and the exact six official dependency bytes. The retained PDB_CLOSURE describes original audited outputs, not freshly rebuilt byte equality. Logs and PDB evidence do not claim a live Host/socket test or original GS execution.

Independent review clarification: the test named `frame captured before sender mutation` changes an observer field rather than the actual Read32 backing value. That individual case only proves preservation of the already captured value across a sender-stage callback. The strict six-read trace, three distinct GOT bases, and compiled sender-before-frame negative control establish actual provider read ordering. No stronger mutable backing-store test is claimed.
