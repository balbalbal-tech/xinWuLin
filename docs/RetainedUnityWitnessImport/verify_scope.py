#!/usr/bin/env python3
"""Read-only boundary regression; no engine, converter, build, or network call."""
from pathlib import Path
import argparse
import hashlib
import json
import sys


def require(condition, message):
    if not condition:
        raise ValueError(message)


def regular_file(root, relative):
    require(isinstance(relative, str) and relative and not Path(relative).is_absolute(), "Invalid relative path")
    parts = Path(relative).parts
    require(".." not in parts, "Parent path traversal is forbidden")
    cursor = root
    for part in parts:
        cursor = cursor / part
        require(not cursor.is_symlink(), "Symlink is outside this witness contract: " + relative)
    require(cursor.is_file(), "Missing regular file: " + relative)
    return cursor


def verify(root, scope):
    markers = scope["emptyMarkers"]
    witnesses = scope["sourceOnlyWitnesses"]
    payloads = scope["convertedRuntimePayloads"]
    validators = scope["unchangedSourceProofAndRuntimeValidators"]
    require(len(markers) == 2 and len(set(markers)) == 2, "Expected exactly two marker paths")
    require(len(witnesses) == 8 and len(payloads) == 15, "Unexpected scope size")
    actual = set()
    for relative in markers:
        marker = regular_file(root, relative)
        require(marker.read_bytes() == b"", "Marker must be empty: " + relative)
        for file in marker.parent.rglob("*"):
            require(not file.is_symlink(), "Symlink inside ignored witness scope")
            if file.is_file() and file != marker:
                actual.add(file.relative_to(root).as_posix())
    require(actual == {row["path"] for row in witnesses}, "Ignored directories must contain exactly eight pinned witnesses; no extra runtime files or nested markers")
    for row in witnesses + payloads + validators:
        path = regular_file(root, row["path"])
        raw = path.read_bytes()
        require(len(raw) == row["bytes"] and hashlib.sha256(raw).hexdigest() == row["sha256"], "Byte identity changed: " + row["path"])
        if "gitBlob" in row:
            blob = b"blob " + str(len(raw)).encode() + b"\0" + raw
            require(hashlib.sha1(blob).hexdigest() == row["gitBlob"], "Git blob identity changed: " + row["path"])
    # A new broader ignore must not silently hide the runtime payloads or expand
    # either source-only exclusion to the parent Source/Original tree.
    for row in payloads:
        cursor = (root / row["path"]).parent
        while cursor != root:
            require(not (cursor / ".gdignore").exists(), "Runtime payload is under an ignored directory: " + row["path"])
            cursor = cursor.parent
    for relative in markers:
        cursor = (root / relative).parent.parent
        while cursor != root:
            require(not (cursor / ".gdignore").exists(), "Broader ancestor ignore expands the witness boundary: " + relative)
            cursor = cursor.parent
    return {"success": True, "emptyMarkers": 2, "sourceOnlyWitnesses": len(witnesses), "byteExactRuntimePayloads": len(payloads), "unchangedSourceProofAndRuntimeValidators": len(validators), "engineRunPerformed": False}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--root", type=Path, default=Path(__file__).resolve().parents[2], help="Repository root (defaults to this document's repository)")
    args = parser.parse_args()
    scope = json.loads((Path(__file__).resolve().parent / "SCOPE.json").read_text(encoding="utf-8"))
    try:
        result = verify(args.root.resolve(), scope)
    except (ValueError, OSError, KeyError, TypeError) as error:
        print("RETAINED_UNITY_WITNESS_SCOPE_FAIL: " + str(error), file=sys.stderr)
        return 1
    print(json.dumps(result, indent=2))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
