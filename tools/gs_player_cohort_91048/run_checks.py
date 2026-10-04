#!/usr/bin/env python3
"""Finite serial new Debug/Release plus only the affected Attribute before/current suite.

Invoke only after the parent grants a managed validation window. This runs our
managed server/tests only; it never executes the original ELF/native/Lua code.
The final source-only Debug/Release pass belongs to the parent (--managed-only).
"""
import argparse
import hashlib
import json
import os
import shutil
import subprocess
import sys
from pathlib import Path
sys.dont_write_bytecode=True
from check_whitelist import ROOT,DEPENDENCIES,SHARED,BEFORE,BEFORE_SHA,sha,require
PROJECT='tests/GsFoundation.PlayerCohort91048/GsFoundation.PlayerCohort91048.Tests.csproj'
ATTRIBUTE='tests/GsFoundation.AttributeConstruction/GsFoundation.AttributeConstruction.Tests.csproj'
GOLDEN='docs/gs-foundation/player-cohort-91048/evidence/original-result.json'


def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=Path)
    p.add_argument('--bootstrap-golden',action='store_true')
    modes=p.add_mutually_exclusive_group();modes.add_argument('--new-only',action='store_true')
    modes.add_argument('--attribute-only',action='store_true');modes.add_argument('--managed-only',action='store_true')
    p.add_argument('--output',type=Path,default=ROOT/'runtime/checks');args=p.parse_args()
    dotnet=os.environ.get('DOTNET')
    if not dotnet:p.error('DOTNET must identify the approved managed host')
    if not args.attribute_only and not args.managed_only and args.elf is None:p.error('--elf required for the three static/shared checks')
    golden=ROOT/GOLDEN
    if args.bootstrap_golden and args.attribute_only:p.error('Attribute-only does not generate the new golden')
    if args.bootstrap_golden and golden.exists():p.error('bootstrap requires absent golden; frozen evidence is never replaced')
    if not args.attribute_only and not args.bootstrap_golden and not golden.is_file():p.error('golden absent; explicitly bootstrap once from successful Debug')
    output=args.output.resolve();output.relative_to((ROOT/'runtime').resolve());output.mkdir(parents=True,exist_ok=False)
    rows=[]
    def save():(output/'results.json').write_text(json.dumps(rows,indent=2)+'\n')
    def run(command,label,cwd=ROOT):
        result=subprocess.run([str(x) for x in command],cwd=cwd,capture_output=True)
        (output/(label+'.stdout')).write_bytes(result.stdout);(output/(label+'.stderr')).write_bytes(result.stderr)
        diagnostic=(result.stdout+result.stderr).decode('utf-8',errors='replace').replace(str(ROOT),'<candidate>')
        (output/(label+'.txt')).write_text(diagnostic)
        rows.append(dict(check=label,exit=result.returncode,tail='\n'.join(diagnostic.rstrip().splitlines()[-4:])))
        save();print(label+':\n'+rows[-1]['tail'],flush=True)
        require(result.returncode==0,'check failed '+label);return result
    if not args.attribute_only and not args.managed_only:
        for flags in ([],['--negative']):
            run([sys.executable,'-B','tools/gs_player_cohort_91048/verify_elf.py','--elf',args.elf.resolve(),*flags],'static-negative' if flags else 'static')
        run([sys.executable,'-B','tools/gs_player_cohort_91048/check_shared_delta.py'],'shared-delta')
    for configuration in (() if args.attribute_only else ('Debug','Release')):
        run([dotnet,'build',PROJECT,'-c',configuration,'-m:1'],'PlayerCohort91048-build-'+configuration)
        report=output/('managed-'+configuration.lower()+'.json');require(not report.exists(),'fresh explicit managed result')
        run([dotnet,f'runtime/gs-foundation/player-cohort-91048/bin/tests/{configuration}/net8.0/GsFoundation.PlayerCohort91048.Tests.dll',report], 'PlayerCohort91048-'+configuration)
        require(report.is_file(),'successful test must write explicit JSON result');actual=json.loads(report.read_text())
        require(actual.get('passed') is True,'all new behavioral checks pass')
        if args.bootstrap_golden and configuration=='Debug':
            with golden.open('xb') as stream:stream.write(report.read_bytes())
        require(report.read_bytes()==golden.read_bytes(),'byte-identical frozen new managed result');rows[-1]['goldenByteMatch']=True;rows[-1]['resultSha256']=hashlib.sha256(report.read_bytes()).hexdigest();save()
    if not args.new_only and not args.managed_only:
        # Only pinned dependencies are copied. No historical cohort/matrix is run.
        before=output/'attribute-before-source';before.mkdir()
        for rel,digest in DEPENDENCIES.items():
            require(sha(ROOT/rel)==digest,'unchanged affected dependency '+rel)
            target=before/rel;target.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(ROOT/rel,target)
        require(sha(ROOT/BEFORE)==BEFORE_SHA,'exact before shared source')
        target=before/SHARED;target.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(ROOT/BEFORE,target)
        legacy={}
        for label,folder in [('current',ROOT),('before',before)]:
            for configuration in ('Debug','Release'):
                run([dotnet,'build',ATTRIBUTE,'-c',configuration,'-m:1'],f'Attribute-{label}-build-{configuration}',folder)
                result=run([dotnet,f'runtime/gs-foundation/attribute-construction/bin/tests/{configuration}/net8.0/GsFoundation.AttributeConstruction.Tests.dll'],f'Attribute-{label}-{configuration}',folder)
                legacy[(label,configuration)]=(result.stdout,result.stderr)
                require(result.stdout.rstrip().splitlines()[-1]==b'PASS 14/14; 713693 assertions','unchanged Attribute 14/14 and 713693 assertions')
                rows[-1]['legacyAssertions']=713693;rows[-1]['legacyTests']=14;save()
        comparison=[]
        for configuration in ('Debug','Release'):
            current=legacy[('current',configuration)];prior=legacy[('before',configuration)]
            require(current==prior,'byte-identical complete Attribute stdout and stderr '+configuration)
            stdout,stderr=current
            comparison.append(dict(configuration=configuration,stdoutByteMatch=True,stderrByteMatch=True,stdoutSha256=hashlib.sha256(stdout).hexdigest(),stderrSha256=hashlib.sha256(stderr).hexdigest(),combinedSha256=hashlib.sha256(stdout+stderr).hexdigest(),commonStdout=stdout.decode('utf-8'),commonStderr=stderr.decode('utf-8')))
        (output/'legacy-comparison.json').write_text(json.dumps(comparison,indent=2)+'\n')
    count=8 if args.attribute_only else 4 if args.managed_only else 7 if args.new_only else 15
    require(len(rows)==count,'finite planned step count')
    print(f'PASS: {count} finite serial checks; selected new and/or affected Attribute validation only')


if __name__=='__main__':main()
