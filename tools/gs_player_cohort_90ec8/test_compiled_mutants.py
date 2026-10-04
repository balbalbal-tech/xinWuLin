#!/usr/bin/env python3
"""Fourteen bounded behavioral mutants in a separate source-only copy.

Never run without the parent's managed validation window. Selector preflight
uses --check-selectors and does not build or execute anything.
"""
from __future__ import annotations

import argparse
import hashlib
import json
import os
import shutil
import subprocess
import sys
from pathlib import Path

sys.dont_write_bytecode = True
ROOT = Path(__file__).resolve().parents[2]
MEMBER = "server/GS/PlayerCohort90ec8/Recovered_Player90ec8Members.cs"
COHORT = "server/GS/PlayerCohort90ec8/New_OwnedPlayer90ec8Members.cs"
PROJECT = "tests/GsFoundation.PlayerCohort90ec8/GsFoundation.PlayerCohort90ec8.Tests.csproj"
MUTANTS = [
    ("first constructor clear shortened", MEMBER, "Array.Clear(member.raw,0,160);", "Array.Clear(member.raw,0,159);"),
    ("second constructor clear shortened", MEMBER, "Array.Clear(member.raw,160,80);", "Array.Clear(member.raw,160,79);"),
    ("second interval prematurely known", MEMBER, "member.knownSegments|=1;", "member.knownSegments|=3;"),
    ("constructed count nonzero", MEMBER, "member.countAtF0=0;", "member.countAtF0=1;"),
    ("placement gap fabricated zero", MEMBER, "if(offset>=RepresentedExtent)return default;", "if(offset>=RepresentedExtent)return Scalar(0,0);"),
    ("wrong constructor symbolic vtable", MEMBER, "member.vptr=0x1c20d50;", "member.vptr=0x1c20d58;"),
    ("third constructor final qword nonzero", MEMBER, "member.word30=0;", "member.word30=1;"),
    ("cleanup first clear shortened", MEMBER, "Array.Clear(raw,0,160);", "Array.Clear(raw,0,159);"),
    ("actual count read replaced by zero", MEMBER, "int count=countAtF0;", "int count=0;"),
    ("negative count allowed outside fresh scope", MEMBER, "if(count!=0)throw", "if(count>0)throw"),
    ("scope refusal moved before source clear", MEMBER, "Array.Clear(raw,0,160);", "if(countAtF0!=0)throw new InvalidOperationException(\"early scope refusal\");Array.Clear(raw,0,160);"),
    ("cleanup final count nonzero", MEMBER, "countAtF0=0;countKnown=true;CleanupWrote(1);", "countAtF0=1;countKnown=true;CleanupWrote(1);"),
    ("NEW release does not clear actual backing bytes", MEMBER, "Array.Clear(raw);cleared=raw.Length;", "_ = raw;cleared=raw.Length;"),
    ("cohort cleanup order forwards", COHORT, "for (int i = completed - 1; i >= 0; i--)", "for (int i = 0; i < completed; i++)"),
]


def read_originals():
    originals = {rel: (ROOT / rel).read_text() for rel in (MEMBER, COHORT)}
    for name, rel, before, after in MUTANTS:
        if before == after or originals[rel].count(before) != 1:
            raise ValueError("unique mutant selector required: " + name)
    return originals


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--output", type=Path)
    p.add_argument("--check-selectors", action="store_true")
    args = p.parse_args()
    originals = read_originals()
    if args.check_selectors:
        print("PASS: fourteen unique bounded source selectors; no build or execution")
        return
    if args.output is None:
        p.error("--output is required unless --check-selectors")
    dotnet = os.environ.get("DOTNET")
    if not dotnet:
        p.error("DOTNET must identify the approved managed host")
    output = args.output.resolve()
    output.relative_to((ROOT / "runtime").resolve())
    output.mkdir(parents=True, exist_ok=False)
    root = output / "source"
    for top in ("server/GS/PlayerCohort90ec8", "tests/GsFoundation.PlayerCohort90ec8",
                "docs/gs-foundation/player-cohort-90ec8/evidence"):
        for source in (ROOT / top).rglob("*"):
            if source.is_symlink() or any(part in ("bin", "obj", "__pycache__") for part in source.relative_to(ROOT).parts):
                raise ValueError("non-source mutant input: " + str(source))
            if source.is_file():
                target = root / source.relative_to(ROOT)
                target.parent.mkdir(parents=True, exist_ok=True)
                shutil.copyfile(source, target)
    rows = []
    def save():
        (output / "results.json").write_text(json.dumps(rows, indent=2) + "\n")
    def run(label):
        build = subprocess.run([dotnet, "build", PROJECT, "-c", "Release", "-m:1"], cwd=root, text=True, capture_output=True)
        (output / (label + "-build.txt")).write_text((build.stdout + build.stderr).replace(str(root), "<mutant>"))
        if build.returncode:
            raise ValueError("mutant must compile: " + label)
        result_path = root / "runtime" / (label + "-managed-result.json")
        test = subprocess.run([dotnet, "runtime/gs-foundation/player-cohort-90ec8/bin/tests/Release/net8.0/GsFoundation.PlayerCohort90ec8.Tests.dll",
                               str(result_path)], cwd=root, text=True, capture_output=True)
        (output / (label + "-test.txt")).write_text((test.stdout + test.stderr).replace(str(root), "<mutant>"))
        return test, result_path
    baseline, result_path = run("baseline")
    if baseline.returncode:
        raise ValueError("baseline failed")
    golden = ROOT / "docs/gs-foundation/player-cohort-90ec8/evidence/original-result.json"
    if json.loads(result_path.read_text()) != json.loads(golden.read_text()):
        raise ValueError("baseline differs from existing golden")
    rows.append(dict(name="baseline", buildExit=0, testExit=0, goldenMatch=True, diagnostic=baseline.stdout.strip()))
    save()
    try:
        for index, (name, rel, before, after) in enumerate(MUTANTS, 1):
            for path, content in originals.items():
                (root / path).write_text(content)
            changed = originals[rel].replace(before, after, 1)
            (root / rel).write_text(changed)
            test, result_path = run(f"{index:02}")
            # This suite catches assertion failures and returns a structured report.
            # A nonzero exit alone (launch failure/crash) is not behavioral evidence.
            report = json.loads(result_path.read_text()) if result_path.is_file() else {}
            assertion_prefixes = ("System.Exception: FAIL: ", "System.Exception: FAIL missing exception: ",
                                  "System.Exception: FAIL wrong exception: ")
            assertions_failed = [row for row in report.get("tests", [])
                                 if row.get("passed") is False and (row.get("error") or "").startswith(assertion_prefixes)]
            if (test.returncode != 1 or report.get("schema") != "gs-player-cohort-90ec8-managed-result-v1"
                    or report.get("passed") is not False or not assertions_failed
                    or not any(prefix in test.stderr for prefix in assertion_prefixes)):
                raise ValueError("surviving or nonbehavioral mutant: " + name)
            rows.append(dict(name=name, path=rel, mutatedSha256=hashlib.sha256(changed.encode()).hexdigest(),
                             buildExit=0, testExit=test.returncode, diagnostic=test.stderr.splitlines()[0]))
            save()
            print("PASS mutant: " + name, flush=True)
    finally:
        for path, content in originals.items():
            (root / path).write_text(content)
    print("PASS: clean compiled baseline and fourteen compiled behavioral mutants rejected; original source untouched")


if __name__ == "__main__":
    main()
