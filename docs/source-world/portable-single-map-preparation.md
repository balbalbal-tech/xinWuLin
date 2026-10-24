# Portable retained source preparation

This increment adds only the `NEW-single-map-portable-population-v1` preparation envelope. It does not enable a listener, live profile, client connection, observer, combat, tasks, shops or travel. Existing absolute-envelope preparation and published component identity policies are unchanged. There is no migration of user saves.

`SourceSingleMapPopulationPreparation.PreparePortable(domain, definitions, envelopePath, expectedSha256, resourceRoot)` authenticates a canonical, root-independent envelope and exactly eight files: four loose source inputs plus dynamic and fixed visual catalog/evidence pairs. Each logical relative path has an exact byte count and SHA256. The existing generic source planner consumes retained bytes. Root locators never enter the preparation digest. Existing source, runtime-binding and public-contract identities remain content-derived.

The envelope is bounded to 64 KiB, each input to 16 MiB and their aggregate to 64 MiB. Duplicate/unknown JSON fields, unsupported source options, aliased paths, traversal, Windows device names, absolute logical paths and unlisted inputs are rejected before source input reads. The new Linux x64 reader opens each ancestor relative to a retained directory handle with `O_NOFOLLOW | O_NONBLOCK`, rejects nonregular or hard-linked leaves before reading and bounds allocation by held-file length. It rejects unsupported platforms. The old absolute reader is not silently changed.

Windows support is deliberately blocked pending a separately proven secure reader. This increment is not a runnable Windows launch feature or a claim that all converted client resources are present. Input snapshots establish source preparation, not all-map original-region completeness or runtime activation.

## Verification status

The independent minimal candidate builds against published E3-era sources without any new Live Shared contract or protocol dependency. Its schema/identity test entry is compiled, not newly executed after the user's priority change to configuration coverage before functional tests. Earlier, broader author snapshots exercised real GS108/client9 and GS100/client25 preparation: 32 checks and 19 refusals per map, including two absolute-root relocations, retained reads after path disappearance, FIFO/hardlink/link refusal. Those historical runs are not presented as execution of this reduced publication candidate.

The test accepts: definitions root, configuration JSON, pinned navigation, maps package, legacy source envelope, new scratch directory, result path. It reads source inputs only and creates its own test copies. It does not allocate a Host, read an old save, open a listener or start a client.
