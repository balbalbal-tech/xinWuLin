"""Verify this inert recovery capsule. Never applies a patch or runs candidate code."""
import hashlib
from pathlib import Path
root = Path(__file__).resolve().parent
count = 0
for line in (root / "SHA256SUMS").read_text().splitlines():
    expected, name = line.split("  ", 1)
    path = Path(name)
    assert not path.is_absolute() and ".." not in path.parts
    assert hashlib.sha256((root / path).read_bytes()).hexdigest() == expected, name
    count += 1
print(f"Verified {count} inert archive files; no patch applied and no candidate executed")
