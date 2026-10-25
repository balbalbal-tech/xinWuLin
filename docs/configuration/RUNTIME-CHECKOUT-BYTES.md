# Runtime resource checkout bytes

Runtime readers intentionally verify raw SHA-256, not normalized JSON or lines.
Windows-style `core.autocrlf=true` can change LF text into CRLF before embedding
or copying it; parsing-equivalent JSON then fails its byte seal.

Append-only `.gitattributes` rules disable text conversion for `config/**`,
`shared/Resources/**` and `server-business/Online/**/Resources/**`. These are
runtime input families, including future configuration shards. They preserve
whatever bytes Git stores (including existing CRLF and binary data); they do
not impose LF, alter source inputs, relax runtime checks or change gameplay.
Existing exact-path rules remain unchanged. No `git add --renormalize` is needed.

## Read-only check of an existing worktree

From the repository root (Python 3 and Git required):

```text
python scripts/verify-runtime-checkout-bytes.py
python scripts/test-runtime-checkout-bytes.py
```

The verifier compares each committed scoped resource's raw Git blob with its
working file and checks that effective `text` is unset (`-text`). It exits
nonzero for missing files, byte differences or overridden attributes. It does
not write files, refresh the index, invoke filters or change Git configuration.
`--root PATH` and `--ref COMMIT` select a checkout and trusted committed tree.
Legitimate edits also report differences: this is an integrity preflight, not
an instruction to discard them or a proof that every runtime pin is correct.

**Pulling new attributes need not rewrite previously checked-out files.** A
clean-looking Git status can hide newline conversion. Run the raw-byte check
before rebuilding; previously built outputs can also retain old bytes.

If it fails, retain the report, inspect each difference and back up meaningful
edits outside the checkout. Safest optional recovery is a fresh checkout of the
correct commit into a separate directory, verify it, then carefully reapply
reviewed edits. Do not run blanket reset/restore, renormalize source files, or
change the user's global `core.autocrlf`. A targeted re-checkout of an existing
file is optional only after confirming it contains no meaningful edits and its
committed blob is the intended source. This change performs no such repair.

## Bounded evidence (2026-10-25)

Against main `bb71ba76bb5fffab087704e9918dc2a7bbdb5be0`, the existing root
attributes blob was `59c9899790907e63304638434dc8e17466b45b40`.
MSBuild 8.0.415 `-getItem:Content,EmbeddedResource` on the actual Host and Shared
projects evaluated 279 unique files. An isolated temporary Git index seeded
with their exact bytes (`core.autocrlf=false` during fixture staging) and then
checked out with `core.autocrlf=true` changed 37 files before these rules and
zero afterward. This includes map/portal/monster policy, task admission,
playable topology, inventory limits and child-level snapshots. The one-line
full-source item parts manifest did not currently transform; it is now covered
explicitly by the configuration family rule.

The focused regression uses only a disposable Git repository and verifies LF,
existing CRLF, binary bytes, nested/future resource paths, stale worktree bytes,
missing files and preservation of meaningful edits. No Host rebuild, game,
GUI, server or end-to-end tests were run for this byte-preservation change.
Coverage is the evaluated Host/Shared input set, not an audit of all project
references, client resources or every repository file.
