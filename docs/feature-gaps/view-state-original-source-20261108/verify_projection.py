"""Fixed original-file projection only, not a replacement KTab parser."""
import hashlib, json, pathlib, re
p = pathlib.Path(__file__).parent
b = (p / "skill_views.original.txt").read_bytes()
assert hashlib.sha1(b"blob " + str(len(b)).encode() + b"\0" + b).hexdigest() == "6a1cea7b7ea2d0cc0daa4554d35ccbaf8afbb5cb"
rows = b.splitlines()
assert len(rows) == 228
values = []
for row in rows[1:165]:
    cells = row.split(b"\t")
    cells = (cells[1:7] + [b""] * 6)[:6]
    assert all(not x.strip() or re.fullmatch(rb"[0-9]+", x) for x in cells)
    values.append([int(x) if x.strip() else 0 for x in cells])
assert len(values) == 164 and all(len(x) == 6 for x in values)
assert sum(x != 0 for row in values for x in row) == 336
assert max(x for row in values for x in row) == 2733
assert values == json.loads((p / "EXPECTED_164x6.json").read_text())
print("PASS fixed-source 164x6 projection; 336 nonzero; 63 extra source rows excluded")
