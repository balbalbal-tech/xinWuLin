"""Check legacy labels and execute only the reviewed CLI's early --help branch.

Build server/Jianxia2.Server.csproj first, then pass its DLL via --server-dll.
This does not exercise server startup, listeners, persistence, or GS readiness.
"""
import argparse
import json
import os
from pathlib import Path
import re
import subprocess
import tempfile


OPTIONS = (
    "--listen 127.0.0.1 [--allow-insecure-network] --port 9001 --data-dir PATH "
    "--rules PATH --map PATH --catalog PATH --world-rules PATH --economy-rules PATH "
    "--dungeon-rules PATH --unity-runtime --unity-data PATH "
    "[--unity-combat --native-combat-rules PATH]"
)
HELP = (
    "Jianxia2 legacy demo server v1 (loopback only)\n" + OPTIONS + "\n"
    "Historical demo fixture; the full GS reconstruction startup has not been validated.\n"
    "Rules and extension opcodes are a new design. No original game service is contacted.\n"
)


def check_source(root):
    source = (root / "server/Program.cs").read_text(encoding="utf-8")
    # Fail before execution if help no longer returns before any initialization.
    prefix = (
        "using Jianxia2.Server;\n"
        "string? Value(string option){int i=Array.IndexOf(args,option);"
        "return i>=0&&i+1<args.Length?args[i+1]:null;}\n"
    )
    branch = re.match(
        re.escape(prefix)
        + r'if\(args.Contains\("--help"\)\)\{Console.WriteLine\(("(?:[^"\\]|\\.)*")\);return;\}\n',
        source,
    )
    assert branch, "Refuse CLI execution: help must return before initialization"
    assert json.loads(branch.group(1)) + "\n" == HELP, "Help scope/options changed"
    assert "--legacy-demo" not in source, "No new opt-in gate is part of this change"
    ready = re.search(r'Console.WriteLine\(\$"([^"\n]* ready: [^"\n]*)"\);', source)
    assert ready, "Missing legacy ready log"
    label = ready.group(1)
    assert label.startswith("Jianxia2 legacy demo v1 ready: ")
    assert label.endswith("; legacy demo only; not a GS reconstruction readiness result")
    assert "ready: {options.ListenAddress}:{server.Port}" in label
    assert "map={server.Rules.MapId}; rules={server.Rules.Ruleset}" in label
    launcher = (root / "scripts/run-local.sh").read_text(encoding="utf-8")
    assert "grep -q 'ready: 127.0.0.1:'" in launcher
    example = label.replace("{options.ListenAddress}", "127.0.0.1").replace("{server.Port}", "9001")
    assert "ready: 127.0.0.1:" in example, "Preserve the historical launcher match"
    readme = (root / "README.md").read_text(encoding="utf-8")
    assert "`server/Program.cs`" in readme and "legacy demo" in readme
    assert "完整 GS 尚未就绪" in readme


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--source-root", type=Path, default=Path(__file__).resolve().parents[2])
    parser.add_argument("--server-dll", type=Path)
    parser.add_argument("--dotnet", default=os.environ.get("DOTNET", "dotnet"))
    parser.add_argument("--source-only", action="store_true")
    args = parser.parse_args()
    check_source(args.source_root)
    if args.source_only:
        print("PASS source labels, early help return, and historical launcher compatibility; CLI not run")
        return
    if args.server_dll is None:
        parser.error("--server-dll is required unless --source-only is selected")
    dll = args.server_dll.resolve(strict=True)
    with tempfile.TemporaryDirectory(prefix="jianxia2-legacy-help-") as temp:
        cwd = Path(temp)
        missing = cwd / "must-not-be-created"
        cases = [
            ["--help"],
            ["--port", "-1", "--data-dir", str(missing), "--rules", str(missing / "rules.json"), "--help"],
        ]
        for flags in cases:
            result = subprocess.run(
                [args.dotnet, str(dll), *flags], cwd=cwd,
                capture_output=True, text=True, timeout=10, check=False,
            )
            assert result.returncode == 0, result.stdout + result.stderr
            assert result.stdout == HELP, repr(result.stdout)
            assert result.stderr == "", result.stderr
            assert list(cwd.iterdir()) == [], "Help created runtime files"
    print("PASS 2 actual CLI help cases; legacy labels, unchanged options, early return, no runtime files")
    print("PASS source ready-label and historical launcher compatibility; startup was not executed")


if __name__ == "__main__":
    main()
