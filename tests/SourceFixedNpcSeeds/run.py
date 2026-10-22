#!/usr/bin/env python3
"""Recreate the exact isolated fixed-seed test layout; never build the game projects."""
from pathlib import Path, PurePosixPath
import argparse, gzip, hashlib, json, os, shutil, subprocess, zipfile

HERE = Path(__file__).resolve().parent
REPO = HERE.parents[1]
NAMES = ("New.GsSourceSpawnCatalog.dll", "Recovered.GsFiles.dll", "Recovered.GsPak.dll")

def sha(data):
    return hashlib.sha256(data).hexdigest()

def blob(data):
    return hashlib.sha1(b"blob " + str(len(data)).encode("ascii") + b"\0" + data).hexdigest()

def write_json(path, value):
    path.write_text(json.dumps(value, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--suite", choices=("original", "review"), required=True)
    parser.add_argument("--catalog-binaries", type=Path, required=True,
                        help="Directory containing the three already-built catalog/Files/PAK managed DLLs")
    parser.add_argument("--output", type=Path, required=True, help="New disposable directory outside this repository")
    parser.add_argument("--dotnet", default="dotnet", help=".NET 8 SDK executable")
    args = parser.parse_args()
    output = args.output.resolve()
    if output.exists() or output == REPO or REPO in output.parents:
        raise ValueError("--output must be a new directory outside the repository")
    dependency = args.catalog_binaries.resolve()
    validation = json.loads((HERE / "evidence/VALIDATION.json").read_text(encoding="utf-8"))
    for item in validation["reproductionInputs"]:
        data = (REPO / item["path"]).read_bytes()
        if len(data) != item["bytes"] or sha(data) != item["sha256"]:
            raise ValueError("Frozen reproduction input changed: " + item["path"])
    assemblies = []
    for name in NAMES:
        data = (dependency / name).read_bytes()
        assemblies.append({"name": name, "bytes": len(data), "sha256": sha(data), "gitBlob": blob(data)})
    # These are observed identities, not a cross-machine compiler-output whitelist.
    measured = json.loads((HERE / "evidence/measured-catalog-assemblies.json").read_text(encoding="utf-8"))
    old_hashes = {Path(x["path"]).name: x["sha256"] for x in measured["assemblyFiles"]}
    measured_baseline = all(x["sha256"] == old_hashes.get(x["name"]) for x in assemblies)
    output.mkdir(parents=True)
    (output / "tests").mkdir()
    (output / "production").mkdir()
    (output / "evidence").mkdir()
    (output / "logs").mkdir()
    (output / "fixtures/catalog-dll").mkdir(parents=True)
    production = [x["path"] for x in validation["reproductionInputs"]
                  if x["path"].startswith("tools/gs-fixed-npc-seeds/production/")]
    if len(production) != 4:
        raise ValueError("Expected exactly four frozen production source files")
    for relative in production:
        file = REPO / relative
        shutil.copyfile(file, output / "production" / file.name)
    for name in ("SourceFixedNpcSeeds.Tests.csproj", "NuGet.Config"):
        shutil.copyfile(HERE / "original" / name, output / "tests" / name)
    shutil.copyfile(HERE / args.suite / "Program.cs", output / "tests/Program.cs")
    for name in NAMES:
        shutil.copyfile(dependency / name, output / "fixtures/catalog-dll" / name)
    source_inputs = json.loads((HERE / "fixtures/source-inputs.json").read_text(encoding="utf-8"))
    unique = {item["file"] for item in source_inputs["pins"]}
    with zipfile.ZipFile(HERE / "fixtures/source-fixtures.zip") as archive:
        names = archive.namelist()
        if len(names) != len(set(names)) or set(names) != unique:
            raise ValueError("Fixture ZIP is not the exact original-file set")
        if sum(i.file_size for i in archive.infolist()) > 1024 * 1024:
            raise ValueError("Fixture ZIP exceeds the bounded input size")
        for name in names:
            rel = PurePosixPath(name)
            if rel.is_absolute() or ".." in rel.parts or rel.parts[0] != "fixtures":
                raise ValueError("Invalid fixture path")
            target = output / name
            target.parent.mkdir(parents=True, exist_ok=True)
            target.write_bytes(archive.read(name))
    witnesses = []
    for item in source_inputs["pins"]:
        data = (output / item["file"]).read_bytes()
        if item.get("gzip"):
            data = gzip.decompress(data)
        if len(data) != item["bytes"] or sha(data) != item["sha256"] or blob(data) != item["gitBlob"]:
            raise ValueError("Original witness mismatch: " + item["path"])
        witnesses.append({"path": item["path"], "bytes": len(data), "sha256": sha(data), "gitBlob": blob(data)})
    if len(witnesses) != 42 or len(unique) != 41:
        raise ValueError("Expected exactly 42 witness paths backed by 41 files")
    shutil.copyfile(HERE / "fixtures/source-inputs.json", output / "fixtures/source-inputs.json")
    shutil.copyfile(HERE / "evidence/defaults-fixed-npc-facts.json", output / "evidence/defaults-fixed-npc-facts.json")
    write_json(output / "ACTUAL_INPUTS.json", {"suite": args.suite, "dependencies": assemblies,
               "matchesMeasuredDependencyBaseline": measured_baseline,
               "reproductionInputs": validation["reproductionInputs"], "witnesses": witnesses})
    env = os.environ.copy()
    env.update({"DOTNET_CLI_HOME": str(output / ".dotnet-home"), "DOTNET_SKIP_FIRST_TIME_EXPERIENCE": "1",
                "DOTNET_CLI_TELEMETRY_OPTOUT": "1", "DOTNET_GENERATE_ASPNET_CERTIFICATE": "false",
                "MSBUILDDISABLENODEREUSE": "1"})
    commands = [
        ("build", [args.dotnet, "build", "tests/SourceFixedNpcSeeds.Tests.csproj", "--configfile", "tests/NuGet.Config",
                   "-m:1", "-p:UseSharedCompilation=false", "-p:BuildProjectReferences=false", "-v:minimal"]),
        ("tests", [args.dotnet, "tests/bin/Debug/net8.0/SourceFixedNpcSeeds.Tests.dll", str(output)])
    ]
    for name, command in commands:
        with (output / "logs" / (name + ".log")).open("wb") as log:
            process = subprocess.run(command, cwd=output, env=env, stdout=log, stderr=subprocess.STDOUT)
        write_json(output / (name.upper() + "_PROCESS.json"), {"command": command, "exitCode": process.returncode})
        if process.returncode:
            raise SystemExit("Failed " + name + "; inspect the retained output directory")
    result = json.loads((output / "evidence/test-result.json").read_text(encoding="utf-8"))
    expected = validation["suiteExpectations"][args.suite]
    if result["checks"] != expected["checks"] or result["rejections"] != expected["rejections"]:
        raise ValueError("Managed test count differs from the documented suite")
    write_json(output / "RUNNER_RESULT.json", {"status": "PASS", "suite": args.suite, "checks": result["checks"],
               "rejections": result["rejections"], "witnessPaths": 42, "uniqueOriginalFiles": 41,
               "matchesMeasuredDependencyBaseline": measured_baseline, "assemblies": assemblies,
               "fullProductBuild": False, "runtimeOrDisplayActivation": False})
    print(json.dumps({"status": "PASS", "suite": args.suite, "checks": result["checks"],
                      "rejections": result["rejections"], "measuredDependencyBaseline": measured_baseline}))

if __name__ == "__main__":
    main()
