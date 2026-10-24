#!/usr/bin/env python3
"""Run a source-only bridge regression using an explicit reviewed input allowlist."""
import argparse
import hashlib
import json
import os
import pathlib
import shutil
import subprocess
import tempfile

EXPECTED = 'e7806996f2217aeb2ed97c903bf1dd60fd653d324363758efcb26a06a27c47fe'
SUPPORT = pathlib.Path(__file__).resolve().parent

def reject_symlinks(path):
    path = path.absolute()
    for candidate in [*reversed(path.parents), path]:
        if candidate.is_symlink():
            raise ValueError('Symlink inputs/outputs are not supported: ' + str(candidate))

def prepare_sources(checkout, output):
    # Validate before mkdir, reads, enumeration or copying. Never scan the checkout.
    reject_symlinks(checkout)
    reject_symlinks(output)
    repo, out = checkout.resolve(), output.resolve()
    if out == repo or repo in out.parents:
        raise ValueError('Output must be outside the checkout')
    inputs = json.loads((SUPPORT / 'SOURCE_INPUTS.json').read_text())
    for name in inputs:
        relative = pathlib.PurePosixPath(name)
        if relative.is_absolute() or '..' in relative.parts:
            raise ValueError('Unsafe allowlist entry: ' + name)
        reject_symlinks(repo / name)
        if not (repo / name).is_file():
            raise ValueError('Missing reviewed source input: ' + name)
    source = repo / 'server/GS/WalkStep/HeldRootCurrentBridge.cs'
    if hashlib.sha256(source.read_bytes()).hexdigest() != EXPECTED:
        raise ValueError('Apply the reviewed production leaf first; unexpected source hash')
    out.mkdir(parents=True, exist_ok=True)
    work = pathlib.Path(tempfile.mkdtemp(prefix='bridge-regression-', dir=out))
    for name in inputs:
        target = work / name
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(repo / name, target)
    (out / 'copied-inputs.json').write_text(json.dumps(inputs, indent=2) + '\n')
    return work, out

def main():
    p = argparse.ArgumentParser()
    p.add_argument('checkout', type=pathlib.Path)
    p.add_argument('--output', required=True, type=pathlib.Path)
    p.add_argument('--dotnet', default='dotnet')
    a = p.parse_args()
    work, out = prepare_sources(a.checkout, a.output)
    walk = work / 'server/GS/WalkStep'
    for name in ['PollBridgeOracle.TestOnly.cs', 'PollBridgeDifferential.TestOnly.cs']:
        shutil.copyfile(SUPPORT / name, walk / name)
    harness=work/'bridge-harness';harness.mkdir()
    (harness/'test.csproj').write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework></PropertyGroup><ItemGroup><ProjectReference Include="../server/GS/WalkStep/GsFoundation.WalkStep.csproj" /></ItemGroup></Project>')
    (harness/'Program.cs').write_text('System.Console.WriteLine(Jianxia2.Server.GS.WalkStep.FiniteWalkAuthority.RunPollBridgeDifferential());')
    env=dict(os.environ);env['DOTNET_CLI_HOME']=str(out/'dotnet-home');env['DOTNET_CLI_TELEMETRY_OPTOUT']='1'
    def run(args,log):
     with (out/log).open('w') as f:subprocess.run([a.dotnet,*map(str,args)],env=env,stdout=f,stderr=subprocess.STDOUT,check=True)
    run(['build',harness/'test.csproj','-m:1','-p:UseSharedCompilation=false'],'build.log')
    run([harness/'bin/Debug/net8.0/test.dll'],'differential.json')
    r=json.loads((out/'differential.json').read_text())
    assert r['status']=='passed' and r['checks']==87243 and len(r['cases'])==13,r
    assert r['oldBytes']==2480000 and r['newBytes']==0,r
    print(json.dumps(r,indent=2));print('Isolated build retained at',work)

if __name__ == '__main__':
    main()
