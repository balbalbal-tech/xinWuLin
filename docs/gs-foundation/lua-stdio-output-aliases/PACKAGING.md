# Lossless evidence packaging

The eight large JSON datasets are stored as deterministic gzip files to keep connector uploads bounded. They retain every original byte. `evidence-packaging.json` records both compressed and original sizes and SHA-256 hashes. The original `SHA256SUMS`, worker delivery manifest and frozen reports describe the uncompressed candidate paths; they are preserved as point-in-time evidence. They are not a list of only directly present Git paths.

Run `python3 -B tools/gs_lua_stdio_output_aliases/verify_packaged_evidence.py --verify-only` from the repository to verify all 46 original frozen files, resolving these eight through gzip. Use `--output <new-empty-directory>` to materialize the original eight relative paths beneath a new directory. The source/model scripts accept those expanded JSON paths. The helper verifies both hashes and sizes before writing and refuses an existing destination.

The functional source and tests are unchanged from the accepted frozen candidate. Compression is delivery packaging, not another runtime implementation or an additional VM pass. Original raw datasets remain represented in full, including both first-input topology outputs and both final/default outputs.
