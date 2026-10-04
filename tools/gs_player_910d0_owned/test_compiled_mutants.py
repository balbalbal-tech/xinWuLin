#!/usr/bin/env python3
"""Fourteen bounded managed mutants; selector-only mode performs no builds."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import subprocess
import check_whitelist as whitelist

ROOT=whitelist.ROOT
SOURCE='server/GS/PlayerChild910d0/Recovered_PlayerChild910d0.cs'
PROJECT='tests/GsFoundation.PlayerChild910d0/GsFoundation.PlayerChild910d0.Tests.csproj'
DLL='runtime/gs-foundation/player-910d0-owned/bin/tests/Release/net8.0/GsFoundation.PlayerChild910d0.Tests.dll'
GOLDEN='docs/gs-foundation/player-910d0-owned/evidence/original-result.json'
MUTANTS=[
 ('omit first actual qword','BinaryPrimitives.WriteUInt64LittleEndian(owner.storage.AsSpan(0, 8), 0);','_ = owner.storage;'),
 ('omit actual dword at12','BinaryPrimitives.WriteUInt32LittleEndian(owner.storage.AsSpan(12, 4), 0);','_ = owner.storage;'),
 ('omit actual qword at16','BinaryPrimitives.WriteUInt64LittleEndian(owner.storage.AsSpan(16, 8), 0);','_ = owner.storage;'),
 ('omit actual dword at8','BinaryPrimitives.WriteUInt32LittleEndian(owner.storage.AsSpan(8, 4), 0);','_ = owner.storage;'),
 ('omit actual68-byte fill','Array.Clear(owner.storage, 24, 68);','_ = owner.storage;'),
 ('claim96-byte extent','public int RepresentedExtent => 92;','public int RepresentedExtent => 96;'),
 ('wrong completed-write prefix','owner.Wrote(1);','owner.Wrote(2);'),
 ('fabricate live observations','return new(Recovered_Player910d0ByteKind.Scalar, storage[offset]);','return new(Recovered_Player910d0ByteKind.Scalar, 0);'),
 ('claim original cleanup executed','Recovered_Player910d0CleanupKnowledge.Unknown, false,','Recovered_Player910d0CleanupKnowledge.Unknown, true,'),
 ('drop without actual NEW clear','Array.Clear(actual);','_ = actual;'),
 ('skip fresh-known-byte guard','if (value != 0)','if (value != 0 && newGuardReadBytes < 0)'),
 ('replace retained failed owner','new New_Player910d0CleanupException(owner, cleanup)','new New_Player910d0CleanupException(new Recovered_PlayerChild910d0(), cleanup)'),
 ('allow stale byte views','if (stage != New_Player910d0Stage.Live)','if (stage == New_Player910d0Stage.Constructing)'),
 ('repeat disposed cleanup','if (stage == New_Player910d0Stage.Disposed) return;','if (stage == New_Player910d0Stage.Disposed && cleanupAttempts < 0) return;')]

def selectors():
    source=(ROOT/SOURCE).read_text()
    if len(MUTANTS)!=14:raise ValueError('finite fourteen selectors')
    for name,before,after in MUTANTS:
        if source.count(before)!=1 or before==after:raise ValueError('unique selector '+name)
    return source

def behavioral_failure(stderr):
    if any(s in stderr for s in ('FileNotFoundException','FileLoadException','BadImageFormatException','OutOfMemoryException','DllNotFoundException','TypeLoadException')):return False
    return re.search(r'^(?:Unhandled exception\. )?System\.Exception: FAIL(?::| wrong error:| missing error:)',stderr,re.M) is not None

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--check-selectors',action='store_true');p.add_argument('--output',type=Path);a=p.parse_args();source=selectors()
    if a.check_selectors:print('PASS: fourteen unique source selectors; no managed execution');return
    if a.output is None:p.error('--output required')
    dotnet=os.environ.get('DOTNET')
    if not dotnet:p.error('DOTNET must identify separately approved host')
    m=whitelist.verify(ROOT);golden=(ROOT/GOLDEN).read_bytes();out=a.output.resolve();out.relative_to((ROOT/'runtime').resolve());out.mkdir(parents=True,exist_ok=False)
    tree=out/'source';tree.mkdir();paths=[r['path'] for k in ('newFiles','dependencies') for r in m[k]]+[whitelist.MANIFEST]
    for path in paths:
        dest=whitelist.safe_path(tree,path);dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(ROOT/path,dest)
    records=[]
    def save():(out/'results.json').write_text(json.dumps(records,indent=2)+'\n')
    def run(label):
        build=subprocess.run([dotnet,'build',PROJECT,'-c','Release','-m:1'],cwd=tree,text=True,capture_output=True)
        (out/(label+'-build.txt')).write_text(build.stdout+build.stderr)
        if build.returncode:raise ValueError('compile failure is not a behavioral kill '+label+'\n'+build.stdout[-1200:]+build.stderr[-1200:])
        result=tree/'runtime'/(label+'.json');test=subprocess.run([dotnet,DLL,str(result)],cwd=tree,text=True,capture_output=True)
        (out/(label+'-test.txt')).write_text(test.stdout+test.stderr);return test,result
    baseline,path=run('baseline')
    if baseline.returncode or path.read_bytes()!=golden:raise ValueError('passing exact baseline required\n'+baseline.stderr[-1600:])
    records.append(dict(name='baseline',buildExit=0,testExit=0,goldenMatch=True,resultSha256=hashlib.sha256(path.read_bytes()).hexdigest(),diagnostic=baseline.stdout.strip()));save()
    try:
        for index,(name,before,after) in enumerate(MUTANTS,1):
            (tree/SOURCE).write_text(source.replace(before,after,1));test,path=run(f'{index:02}')
            if test.returncode==0 or not behavioral_failure(test.stderr):raise ValueError('survived/nonbehavioral failure '+name+'\n'+test.stderr[-1800:])
            records.append(dict(name=name,buildExit=0,testExit=test.returncode,behavioralRejection=True,diagnostic=test.stderr.splitlines()[0]));save();print('PASS mutant: '+name,flush=True)
    finally:(tree/SOURCE).write_text(source)
    if (tree/SOURCE).read_bytes()!=(ROOT/SOURCE).read_bytes() or (ROOT/GOLDEN).read_bytes()!=golden:raise ValueError('source/golden preservation')
    if len(records)!=15:raise ValueError('baseline plus14 rejects')
    print('PASS: baseline plus14 compiled behavioral rejects; original cleanup Unknown; source restored')

if __name__=='__main__':main()
