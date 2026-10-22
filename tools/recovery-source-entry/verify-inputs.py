"""Read-only validation of pinned source inputs. Does not download or execute code."""
from pathlib import Path, PurePosixPath
import argparse
import hashlib
import json


def git_blob(data):
    return hashlib.sha1(b"blob " + str(len(data)).encode("ascii") + b"\0" + data).hexdigest()


def unique_object(pairs):
    result = {}
    for key, value in pairs:
        if key in result:
            raise ValueError("Duplicate JSON key: " + key)
        result[key] = value
    return result


def load_json(path):
    return json.loads(Path(path).read_text(encoding="utf-8"), object_pairs_hook=unique_object)


def relative_name(name):
    if not isinstance(name, str) or not name or "\\" in name or "\0" in name or ":" in name:
        raise ValueError("Unsafe relative path")
    parts = name.split("/")
    if any(part in ("", ".", "..") for part in parts) or PurePosixPath(name).is_absolute():
        raise ValueError("Unsafe relative path")
    return name


def under(root, name):
    root = Path(root).resolve()
    path = (root / relative_name(name)).resolve()
    if root not in path.parents:
        raise ValueError("Input escapes the specified root")
    return path


def validate_rows(rows):
    seen = set()
    for row in rows:
        name = relative_name(row["path"])
        if name in seen:
            raise ValueError("Duplicate input path: " + name)
        seen.add(name)
        if type(row["bytes"]) is not int or row["bytes"] < 0:
            raise ValueError("Invalid byte length")
        for key, length in (("gitBlob", 40), ("sha256", 64)):
            value = row[key]
            if not isinstance(value, str) or len(value) != length or any(c not in "0123456789abcdef" for c in value):
                raise ValueError("Invalid content hash")
    return rows


def verify_file(path, row):
    data = Path(path).read_bytes()
    if (len(data) != row["bytes"] or git_blob(data) != row["gitBlob"]
            or hashlib.sha256(data).hexdigest() != row["sha256"]):
        raise ValueError("Input identity mismatch: " + row["path"])
    return data


def verify_rows(root, rows):
    validate_rows(rows)
    for row in rows:
        verify_file(under(root, row["path"]), row)
    return len(rows)


def new_output(path, protected_roots):
    output = Path(path).resolve()
    if output.exists():
        raise ValueError("Output already exists; never overwrite an earlier attempt")
    for source in protected_roots:
        source = Path(source).resolve()
        if output == source or source in output.parents or output in source.parents:
            raise ValueError("Output must be separate from all input roots")
    return output


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--pins", type=Path, default=Path(__file__).with_name("resource-pins.json"))
    parser.add_argument("--xinwulin-root", type=Path)
    parser.add_argument("--unity-root", type=Path)
    parser.add_argument("--group", action="append", choices=["maps", "models", "visual", "converter", "unity"])
    args = parser.parse_args()
    pins = load_json(args.pins)
    if pins["schema"] != "verified-recovery-resource-pins-v1":
        raise ValueError("Unsupported pin schema")
    x = pins["xinWuLin"]
    groups = {"maps": (args.xinwulin_root, x["mapInputs"]), "models": (args.xinwulin_root, x["modelInputs"]),
              "visual": (args.xinwulin_root, x["visualInputs"]), "converter": (args.xinwulin_root, [x["converter"]]),
              "unity": (args.unity_root, pins["originalUnity"]["inputs"])}
    result = {}
    for group in args.group or list(groups):
        root, rows = groups[group]
        if root is None:
            parser.error("Supply the explicit source root for " + group)
        result[group] = verify_rows(root, rows)
    print(json.dumps({"status": "PASS_BYTE_IDENTITY_ONLY", "verifiedFiles": result,
                      "runtimeOrGuiAcceptance": False}, sort_keys=True))


if __name__ == "__main__":
    main()
