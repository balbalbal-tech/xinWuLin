#!/usr/bin/env python3
"""Recompile only WalkStep against a verified baseline's dependency DLLs.

This is a focused check, not a full solution/Host/client build. Never writes the
baseline. Use the normal test csproj for integration from a complete checkout.
"""
import argparse
import hashlib
import json
import os
from pathlib import Path
import subprocess
import xml.etree.ElementTree as ET

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("--baseline", required=True, type=Path)
parser.add_argument("--work", required=True, type=Path)
parser.add_argument("--dotnet", required=True, type=Path)
args = parser.parse_args()
baseline, work, dotnet = (p.resolve() for p in (args.baseline, args.work, args.dotnet))
test_dir = Path(__file__).resolve().parent
patch_root = test_dir.parents[1]
if work == baseline or baseline in work.parents or work == patch_root or patch_root in work.parents:
    raise SystemExit("Use an independent work directory outside source/baseline.")
deps = baseline / "runtime/gs-foundation/walk-step/bin/module/Debug/net8.0"
if not (deps / "GsFoundation.WalkStep.dll").is_file():
    raise SystemExit("Missing verified baseline WalkStep/dependency output.")
changed = {
    "NewMobilePopulationBudget.cs",
    "NewMobileRuntimeRegistry.SharedPlayerPool.cs",
    "NewMobileRuntimeRegistry.AvatarNpcPool.cs",
}
walk = baseline / "server/GS/WalkStep"
patch_walk = patch_root / "server/GS/WalkStep"
sources = [p for p in sorted(walk.glob("*.cs")) if p.name not in changed]
sources += [patch_walk / name for name in sorted(changed)]
sources += sorted((baseline / "server/GS/IdleContinuation").glob("*.cs"))
libraries = [p for p in sorted(deps.glob("*.dll")) if p.name != "GsFoundation.WalkStep.dll"]
resources = sorted((walk / "Resources").glob("*.gbk.base64")) + [walk / "Resources/npc_settings.ini"]
inputs = sources + libraries + resources + [test_dir / "Program.cs", test_dir / "source-counts.json"]
for path in inputs:
    if not path.is_file():
        raise SystemExit(f"Missing required input: {path}")
work.mkdir(parents=True, exist_ok=True)
(work / "NuGet.Config").write_text("<configuration><packageSources><clear/></packageSources></configuration>")
(work / "inputs.json").write_text(json.dumps([
    {"path": str(p), "sha256": hashlib.sha256(p.read_bytes()).hexdigest()}
    for p in inputs
], indent=2) + "\n")

def project(path, compile_sources, exe=False):
    root = ET.Element("Project", Sdk="Microsoft.NET.Sdk")
    props = ET.SubElement(root, "PropertyGroup")
    values = dict(TargetFramework="net8.0", ImplicitUsings="enable", Nullable="enable",
                  TreatWarningsAsErrors="true", CheckForOverflowUnderflow="true",
                  EnableDefaultCompileItems="false", UseSharedCompilation="false")
    if exe:
        values["OutputType"] = "Exe"
    else:
        values["AssemblyName"] = "GsFoundation.WalkStep"
    for name, value in values.items():
        ET.SubElement(props, name).text = value
    items = ET.SubElement(root, "ItemGroup")
    for source in compile_sources:
        ET.SubElement(items, "Compile", Include=str(source))
    for library in libraries:
        reference = ET.SubElement(items, "Reference", Include=library.stem)
        ET.SubElement(reference, "HintPath").text = str(library)
        ET.SubElement(reference, "Private").text = "true"
    if exe:
        ET.SubElement(items, "ProjectReference", Include=str(work / "module/WalkStep.csproj"))
        ET.SubElement(items, "EmbeddedResource", Include=str(test_dir / "source-counts.json"), LogicalName="SourcePopulationCounts.json")
    else:
        for resource in resources:
            logical = "OriginalNpcAiSettings.ini" if resource.suffix == ".ini" else "QueuedSkillCatalog." + resource.name
            ET.SubElement(items, "EmbeddedResource", Include=str(resource), LogicalName=logical)
    path.parent.mkdir(parents=True, exist_ok=True)
    ET.indent(root)
    ET.ElementTree(root).write(path, encoding="unicode")

project(work / "module/WalkStep.csproj", sources)
project(work / "test/SourcePopulationBudget.csproj", [test_dir / "Program.cs"], True)
env = os.environ.copy()
env.update(DOTNET_ROOT=str(dotnet.parent), DOTNET_CLI_HOME=str(work / "cli"),
           HOME=str(work / "home"), DOTNET_SKIP_FIRST_TIME_EXPERIENCE="1",
           DOTNET_NOLOGO="1", DOTNET_CLI_TELEMETRY_OPTOUT="1")
attempt = 1
while (work / f"build-attempt{attempt}.log").exists():
    attempt += 1

def run(label, command):
    with (work / f"{label}-attempt{attempt}.log").open("w") as log:
        result = subprocess.run([str(dotnet), *map(str, command)], env=env, stdout=log, stderr=subprocess.STDOUT)
    (work / f"{label}-attempt{attempt}.exit").write_text(str(result.returncode) + "\n")
    print((work / f"{label}-attempt{attempt}.log").read_text()[-3000:])
    if result.returncode:
        raise SystemExit(result.returncode)

run("build", ["build", work / "test/SourcePopulationBudget.csproj", "-m:1", "--disable-build-servers",
              "-p:UseSharedCompilation=false", "-p:NuGetAudit=false", f"-p:RestoreConfigFile={work / 'NuGet.Config'}"])
run("test", [work / "test/bin/Debug/net8.0/SourcePopulationBudget.dll",
             baseline / "server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz",
             work / f"metrics-attempt{attempt}.json"])
print(f"Focused build and lifecycle checks passed; evidence: {work}")
