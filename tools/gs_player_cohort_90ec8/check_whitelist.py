#!/usr/bin/env python3
"""Verify the finite source-only delivery: zero shared changes, two pinned dependencies."""
from __future__ import annotations

import argparse
import hashlib
import json
import sys
from pathlib import Path

sys.dont_write_bytecode = True
ROOT = Path(__file__).resolve().parents[2]
MANIFEST = "docs/gs-foundation/player-cohort-90ec8/evidence/delivery-whitelist.json"
SCOPES = {"server/GS/PlayerCohort90ec8", "tests/GsFoundation.PlayerCohort90ec8",
          "tools/gs_player_cohort_90ec8", "docs/gs-foundation/player-cohort-90ec8"}
DEPENDENCIES = {
    "tools/gs_network/verify_elf.py": "d742da302eae3695b2d3dbce8f097af06dbfa7156f5600080127048384a1b0c4",
    "docs/gs-foundation/player-cohort-875a8/evidence/parent-cleanup-audit.json":
        "9de69f302a066d29a3f6cad8ca00227261225d3325211fd6cac62137f0a5e4bb",
}


def require(ok, message):
    if not ok:
        raise ValueError(message)


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def safe_path(root, rel):
    path = Path(rel)
    require(isinstance(rel, str) and path.as_posix() == rel and not path.is_absolute() and
            bool(path.parts) and all(p not in (".", "..", "bin", "obj", "__pycache__", ".git") for p in path.parts),
            "unsafe/generated manifest path: " + str(rel))
    for ancestor in [root / path, *(root / path).parents]:
        if ancestor == root:
            break
        require(not ancestor.is_symlink(), "symlink delivery path: " + rel)
    return root / path


def verify(root, published):
    root, published = root.resolve(), published.resolve()
    m = json.loads(safe_path(root, MANIFEST).read_text())
    require(m["schemaVersion"] == 1 and m["changedFiles"] == [], "zero shared changes required")
    require(len(m["scopedDirectories"]) == 4 and set(m["scopedDirectories"]) == SCOPES, "exact four delivery scopes")
    require(len(m["dependencies"]) == 2 and {x["path"] for x in m["dependencies"]} == set(DEPENDENCIES),
            "exact two unchanged dependencies required")
    seen = {MANIFEST}
    for key in ("newFiles", "dependencies"):
        for item in m[key]:
            rel = item["path"]
            require(rel not in seen, "duplicate manifest path: " + rel)
            seen.add(rel)
            path = safe_path(root, rel)
            require(path.is_file(), "missing source file: " + rel)
            if key == "newFiles":
                require(any(rel.startswith(scope + "/") for scope in SCOPES), "new file outside narrow scopes: " + rel)
                require(sha(path) == item["sha256"], "new file hash: " + rel)
            else:
                expected = DEPENDENCIES[rel]
                require(item["sha256"] == expected and item.get("oldSha256", expected) == expected and
                        item.get("newSha256", expected) == expected and sha(path) == expected and
                        sha(safe_path(published, rel)) == expected, "unchanged dependency hash: " + rel)
    expected_files = {rel for rel in seen if any(rel.startswith(scope + "/") for scope in SCOPES)}
    actual = set()
    for scope in SCOPES:
        require((root / scope).is_dir(), "missing scope: " + scope)
        for path in (root / scope).rglob("*"):
            require(not path.is_symlink(), "symlink in delivery scope")
            if path.is_file():
                actual.add(path.relative_to(root).as_posix())
    require(actual == expected_files, "strict delivery scope difference: " + str(sorted(actual ^ expected_files)))
    return m


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--published-root", required=True, type=Path)
    args = p.parse_args()
    manifest = verify(ROOT, args.published_root)
    print(f"PASS: {len(manifest['newFiles'])} exact new files; zero shared changes; two unchanged pinned dependencies")


if __name__ == "__main__":
    main()
