"""Portable read-only client source/runtime dependency closure for serial runs."""
from pathlib import Path
import argparse
import hashlib
import json
from datetime import datetime, timezone

ROOT = Path(__file__).resolve().parents[2]


def digest(path):
    h = hashlib.sha256()
    with path.open("rb") as source:
        for block in iter(lambda: source.read(1024 * 1024), b""):
            h.update(block)
    return h.hexdigest()


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--output", type=Path, required=True)
    p.add_argument("--tools", type=Path, required=True)
    p.add_argument("--fixture", type=Path)
    p.add_argument("--label", required=True)
    a = p.parse_args()
    inputs = []

    def include(path, public_name=None):
        inputs.append({"path": public_name or path.relative_to(ROOT).as_posix(), "bytes": path.stat().st_size, "sha256": digest(path)})

    for path in sorted((ROOT / "client").rglob("*")):
        if not path.is_file():
            continue
        relative = path.relative_to(ROOT / "client")
        if ".godot" in relative.parts:
            # Actual texture/import bytes and the complete managed runtime set.
            if relative.parts[:2] == (".godot", "imported") or relative.parts[:5] == (".godot", "mono", "temp", "bin", "Debug"):
                include(path)
            continue
        if "QA" in relative.parts and path.suffix not in (".cs", ".tscn", ".uid"):
            continue
        include(path)
    for path in sorted((ROOT / "shared").glob("*")):
        if path.is_file():
            include(path)
    for name in ("Jianxia2.BusinessHost.dll", "Jianxia2.Shared.dll"):
        include(ROOT / "server-business/Online/bin/Debug/net8.0" / name)
    for path in sorted((ROOT / "tools/jiaye-visual").glob("*.py")):
        include(path)
    include(ROOT / "docs/JiayeSecondLesson/SOURCE_MANIFEST.json")
    tools = json.loads(a.tools.read_text())
    for name in ("godot", "dotnet", "native", "maps"):
        include(Path(tools[name]), "external:" + name)
    api = Path(tools["godot"]).parent / "GodotSharp/Api"
    for path in sorted(api.rglob("*.dll")):
        include(path, "external:godot-managed-api/" + path.relative_to(api).as_posix())
    if a.fixture:
        include(a.fixture, "external:identity-normalized-real-host-high-fetter-fixture")
    inputs.sort(key=lambda item: item["path"])
    canonical = json.dumps(inputs, sort_keys=True, separators=(",", ":")).encode()
    result = {"label": a.label, "capturedUtc": datetime.now(timezone.utc).isoformat(),
              "scope": "Conservative client source/assets/imported-cache/managed-runtime closure, shared sources, bound host DLLs, verified external tool/map inputs and optional normalized real-host fixture. Execution-time status is specified only by the label; a current capture is not retrospective pre-run evidence.",
              "count": len(inputs), "bytes": sum(item["bytes"] for item in inputs), "closureSha256": hashlib.sha256(canonical).hexdigest(), "inputs": inputs}
    a.output.parent.mkdir(parents=True, exist_ok=True)
    a.output.write_text(json.dumps(result, ensure_ascii=False, indent=2) + "\n")
    print(json.dumps({key: result[key] for key in ("label", "count", "bytes", "closureSha256")}))


if __name__ == "__main__":
    main()
