# Finite ordinary experience evidence archive

This directory preserves the reviewed `experience-transition` evidence package
unchanged:62 files,183,127 bytes, including27 finite native ranges totaling7,374
bytes. It contains no complete GS executable, player save, authentication data,
private runtime fixture or connection file. The `.bin` files are bounded data
fragments, not runnable programs. No original GS was executed for this work.

- [HANDOFF.md](HANDOFF.md): original static analysis and implementation boundaries
- [evidence-manifest.json](evidence-manifest.json): original byte identities, VA/file
  offsets, registered API pairs, constants, source identity and artifact hashes
- [archive-manifest.json](archive-manifest.json): hashes of all62 copied files,
  including the unchanged original manifest itself
- [uplevel.txt](uplevel.txt):1,383 original GBK/LF bytes,100 ordinary data rows;
  SHA256 `48253d936e687e54cc4c52d7e2f0ece05809a68f249178680cab5e43f8eb8511`,
  Git blob `5bfe179827e1549ff43eb6aa71668dfb56fab64d`
- [golden-vectors.json](golden-vectors.json):21 conditional static vectors,33
  steps;20 ordinary award checks and4 award-gate early returns
- [source-player_level_up.lua](source-player_level_up.lua): exact original callback
  source bytes, Git blob `2af7147dd2bd61f193923cc1f525b8bb2e26f76f`
- [source-playerloginin-excerpt.json](source-playerloginin-excerpt.json): saved
  connector text and commit-pinned metadata for lines1527..1680; this is an excerpt,
  not reconstructed full original file bytes
- [verify_evidence.py](verify_evidence.py): unchanged static verifier

The manifest's original ELF path is historical provenance, not a required checkout
path or a distributed file. The archive preserves source/hash bytes rather than
rewriting those paths.

## Reproduce from a repository checkout

From the repository root:

```sh
python3 docs/server-behavior/wanted-experience-evidence/verify_evidence.py
```

The verifier resolves inputs relative to its own file, so it also works from
another working directory when its script path is absolute. It needs no local
analysis-input directory and no `--root` argument. This checks all archived
artifact identities, range hashes, original configuration/callback Git blobs and
the conditional arithmetic vectors. The new
[archive-verification-result.json](archive-verification-result.json) records this
successful self-contained run: `originalExecuted=false`,
`originalBytesChecked=false`.

If the separately held, authorized original ELF is available, the same verifier
can additionally compare all finite ranges, registration pairs and constants
against that file without executing it:

```sh
python3 docs/server-behavior/wanted-experience-evidence/verify_evidence.py \
  --elf /approved/path/to/SO2GameSvrD.unpacked
```

That optional file must have length26,589,960 and SHA256
`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.
It is intentionally absent from this archive. The unchanged
[verification-result.json](verification-result.json) belongs to the **earlier**
static audit that performed this byte comparison; its `originalBytesChecked=true`
does not describe the new repository-only run.

The Python arithmetic model also checks conditional explicit-LevelUp vectors to
preserve the original evidence. It is not a LevelUp implementation, an emulator,
an original-GS runtime test or proof of native callback/refresh completion. Runtime
scope and executed replacement-host checks are recorded separately in
[WANTED_EXPERIENCE_VALIDATION.md](../WANTED_EXPERIENCE_VALIDATION.md).
