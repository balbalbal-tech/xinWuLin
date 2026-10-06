"""Verify static evidence bytes only. Never execute or load the GS ELF."""
from pathlib import Path
import hashlib
import json
import argparse

root = Path(__file__).resolve().parent
manifest = json.loads((root / "evidence-manifest.json").read_text())
parser=argparse.ArgumentParser(description=__doc__)
parser.add_argument("--elf", required=True, type=Path)
args=parser.parse_args()
elf=args.elf.read_bytes()
assert len(elf) == manifest["elf_bytes"]
assert hashlib.sha256(elf).hexdigest() == manifest["elf_sha256"]
source = (root / manifest["source_local_file"]).read_bytes()
assert len(source) == manifest["source_bytes"]
assert hashlib.sha256(source).hexdigest() == manifest["source_sha256"]
assert hashlib.sha1(b"blob " + str(len(source)).encode() + b"\0" + source).hexdigest() == manifest["source_git_blob"]
lines = source.decode("gbk").splitlines()
assert len(lines) == manifest["source_lines"]
assert lines[manifest["task0_line"] - 1].split("\t") == manifest["task0_fields"]
assert [int(line.split("\t")[0]) for line in lines[2:]] == list(range(5900))
assert lines[2].split("\t")[2] == "0"
for entry in manifest["ranges"]:
    offset = int(entry["file_offset"], 16)
    raw = elf[offset : offset + entry["byte_count"]]
    assert hashlib.sha256(raw).hexdigest() == entry["sha256"], entry["name"]
    assert hashlib.sha256((root / entry["name"]).read_bytes()).hexdigest() == entry["artifact_sha256"], entry["name"]
print(f"PASS: source blob/SHA256, ELF SHA256, task0 AccessCode0 and {len(manifest['ranges'])} static byte ranges")
