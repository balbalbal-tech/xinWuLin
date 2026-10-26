# Read-only script.bin review

Python 3.10+ standard library; tested on Linux/Python 3.12. No Lua interpreter,
Unity, Godot, APK, GS, dependency install, network access or original-code execution.

1. Provide the verified user-supplied `script.bin` (60,611 bytes; expected SHA is
   enforced in `script_bundle.py`). Never supply its Git LFS pointer instead.
2. Run:

```bash
python3 tools/configured-world-portal-script-review/script_bundle.py \
  /path/to/script.bin --output /path/to/review-output
python3 tools/configured-world-portal-script-review/test_script_bundle.py
```

The decoder writes a fixed-name decoded container, a per-entry inventory, and
literal-text scan evidence. It does not extract entries into unchecked paths and
never interprets their content. Keep decoded input/resource binary artifacts out
of the repository. Boundaries fail closed; 33 synthetic reader tests are separate
from actual-data and gameplay validation.

To reproduce the full plaintext scan and exact `main.lua` provider chain:

```bash
python3 tools/configured-world-portal-script-review/scan_script_text.py \
  --decoded /path/to/review-output/script-bundle.decoded.bin \
  --script-index /path/to/review-output/script-index.json \
  --catalog-json /path/to/catalog-exact.json \
  --catalog-index /path/to/catalog-decoded-index.json \
  --lfs-pointers /path/to/verified-lfs-pointers.json \
  --output /path/to/review-output
```

The last stage deliberately reuses the independently validated catalog index from
the catalog audit lane. It verifies the actual catalog blob/hash and PASS record;
it does not claim to decode compact catalog tables itself. The JSON/catalog index
and LFS pointer inputs are not bundled here. Supply those exact validated audit
outputs rather than inventing provider mappings from file names.

The publication packet contains source names/lengths/hashes, query results and
source provenance, not original script bodies or resource bundles. The actual data
contains 907 UTF-8 `skills/` entries, but this is not an execution/semantic proof.
Portal script16/373 and portal-to-FX bindings remain unestablished. An exact next
input is identified through source `main.lua` and catalog dependencies: the 11,328
byte `lua_assets_all.bundle`; its payload has not been read in this checkpoint.

See `docs/configured-world/portal-presentation-review/SCRIPT-BUNDLE-ACTUAL-REVIEW.md`.
Windows execution has not been tested; this is not a one-click game launcher.
