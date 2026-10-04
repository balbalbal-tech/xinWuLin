#!/usr/bin/env python3
"""Fourteen finite production-source mutants, compiled in an isolated source copy.

--check-selectors only checks unique source locations and never invokes dotnet.
Actual runs require the parent's managed validation window and DOTNET host.
"""
from __future__ import annotations
import argparse
import hashlib
import json
import os
import subprocess
import sys
from pathlib import Path
sys.dont_write_bytecode=True
from check_whitelist import ROOT,require
from prepare_isolated_validation import copy_source
MEMBER='server/GS/PlayerCohort91048/Recovered_Player91048Members.cs'
COHORT='server/GS/PlayerCohort91048/New_OwnedPlayer91048Members.cs'
PROJECT='tests/GsFoundation.PlayerCohort91048/GsFoundation.PlayerCohort91048.Tests.csproj'
MUTANTS=[
 ('wrong actual vector source identity',MEMBER,'member.vector=Recovered_FreshVectorHeader.Recovered_ConstructAt988a88();','member.vector=Recovered_FreshVectorHeader.Recovered_ConstructAt4f3b66();'),
 ('wrong actual circular source identity',MEMBER,'member.circular=Recovered_FreshCircularHeader.Recovered_ConstructAtAbf088();','member.circular=Recovered_FreshCircularHeader.Recovered_ConstructAtA2c1ca();'),
 ('final second scalar nonzero',MEMBER,'member.dword50=0;','member.dword50=1;'),
 ('third inline qword nonzero',MEMBER,'member.qword00=0;member.knownScalars|=1;member.RecordWrites(0,1);member.At(New_Player91048Point.Construction,1);','member.qword00=1;member.knownScalars|=1;member.RecordWrites(0,1);member.At(New_Player91048Point.Construction,1);'),
 ('tree unknown holes fabricated zero',MEMBER,'if(relative>=40)return Scalar(t.CountAt28,relative-40);return default;','if(relative>=40)return Scalar(t.CountAt28,relative-40);return Scalar(0,0);'),
 ('actual tree construction trace drops final source write',MEMBER,'member.RecordWrites(1,9);','member.RecordWrites(1,8);'),
 ('actual vector end read replaced by null',MEMBER,'var end=v.PointerAt08;','object? end=null;'),
 ('actual vector begin read replaced by null',MEMBER,'var begin=v.PointerAt00;','object? begin=null;'),
 ('actual vector capacity read replaced by null',MEMBER,'var capacity=v.PointerAt10;','object? capacity=null;'),
 ('actual circular next read replaced by self',MEMBER,'var next=h.LinkAt00;','var next=h.Sentinel;'),
 ('actual tree root read replaced by null',MEMBER,'var root=t.RootAt10;','object? root=null;'),
 ('NEW reference drop retains actual vector',MEMBER,'if(vector is not null){vector=null;dropped++;}','if(vector is not null){_ = vector;dropped++;}'),
 ('refusal loses actual failed tree owner',MEMBER,'if(root is not null||t.DwordAt08!=0','if(root is not null){tree=null;throw new InvalidOperationException("mutant lost owner");}if(root is not null||t.DwordAt08!=0'),
 ('cohort reverse drain changed to forward',COHORT,'for (int i = completed - 1; i >= 0; i--)','for (int i = 0; i < completed; i++)'),
]


def read_originals():
    originals={p:(ROOT/p).read_text() for p in (MEMBER,COHORT)}
    require(len(MUTANTS)==14,'exact finite mutant count')
    for name,path,before,after in MUTANTS:
        require(before!=after and originals[path].count(before)==1,'unique production selector: '+name)
    return originals


def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--check-selectors',action='store_true')
    p.add_argument('--output',type=Path);p.add_argument('--published-root',type=Path);args=p.parse_args()
    originals=read_originals()
    if args.check_selectors:
        print('PASS: fourteen unique bounded production-source selectors; no compilation or execution');return
    if args.output is None or args.published_root is None:p.error('--output and --published-root required for isolated compilation')
    dotnet=os.environ.get('DOTNET')
    if not dotnet:p.error('DOTNET must identify the approved managed host')
    output=args.output.resolve();output.relative_to((ROOT/'runtime').resolve());output.mkdir(parents=True,exist_ok=False)
    root=output/'source';paths=copy_source(ROOT,args.published_root,root)
    rows=[]
    def save():(output/'results.json').write_text(json.dumps(rows,indent=2)+'\n')
    def run(label):
        build=subprocess.run([dotnet,'build',PROJECT,'-c','Release','-m:1'],cwd=root,text=True,capture_output=True)
        (output/(label+'-build.txt')).write_text((build.stdout+build.stderr).replace(str(root),'<mutant>'))
        require(build.returncode==0,'mutant must compile successfully: '+label)
        report=root/'runtime'/(label+'-managed-result.json');require(not report.exists(),'fresh explicit mutant result')
        test=subprocess.run([dotnet,'runtime/gs-foundation/player-cohort-91048/bin/tests/Release/net8.0/GsFoundation.PlayerCohort91048.Tests.dll',str(report)],cwd=root,text=True,capture_output=True)
        (output/(label+'-test.txt')).write_text((test.stdout+test.stderr).replace(str(root),'<mutant>'))
        raw=report.read_bytes() if report.is_file() else b''
        return test,json.loads(raw) if raw else {},raw
    baseline,report,raw=run('baseline');require(baseline.returncode==0 and report.get('passed') is True,'clean compiled baseline passes')
    golden=(ROOT/'docs/gs-foundation/player-cohort-91048/evidence/original-result.json').read_bytes()
    require(raw==golden,'clean compiled baseline byte-equals frozen result')
    rows.append(dict(name='baseline',buildExit=0,testExit=0,goldenByteMatch=True,sourceFileCount=len(paths)));save()
    try:
        for index,(name,path,before,after) in enumerate(MUTANTS,1):
            for rel,content in originals.items():(root/rel).write_text(content)
            changed=originals[path].replace(before,after,1);(root/path).write_text(changed)
            result,report,raw=run(f'{index:02}')
            prefixes=('System.Exception: FAIL: ','System.Exception: FAIL missing exception: ','System.Exception: FAIL wrong exception: ')
            failures=[test for test in report.get('tests',[]) if test.get('passed') is False and (test.get('error') or '').startswith(prefixes)]
            require(result.returncode==1 and report.get('schema')=='gs-player-cohort-91048-managed-result-v1' and report.get('passed') is False and failures and any(prefix in result.stderr for prefix in prefixes),'surviving or nonbehavioral mutant: '+name)
            rows.append(dict(name=name,path=path,mutatedSha256=hashlib.sha256(changed.encode()).hexdigest(),buildExit=0,testExit=1,failedTests=[t['name'] for t in failures],diagnostic=result.stderr.splitlines()[0]));save()
            print('PASS compiled behavioral mutant: '+name,flush=True)
    finally:
        for rel,content in originals.items():
            (root/rel).write_text(content);require((ROOT/rel).read_text()==content,'original production source changed during mutant validation')
    print('PASS: clean compiled baseline and fourteen compiled behavioral mutants rejected; original production/test/dependency source untouched')


if __name__=='__main__':main()
