#!/usr/bin/env python3
"""Six bounded checks, serially; no original/native GS execution or PAK is needed."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import subprocess
import sys

ROOT=Path(__file__).resolve().parents[2]
COMPONENT='player-910d0-owned'
PROJECT='tests/GsFoundation.PlayerChild910d0/GsFoundation.PlayerChild910d0.Tests.csproj'
GOLDEN='docs/gs-foundation/player-910d0-owned/evidence/original-result.json'

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',required=True,type=Path)
    p.add_argument('--output',type=Path);p.add_argument('--bootstrap-new-golden',action='store_true');a=p.parse_args()
    dotnet=os.environ.get('DOTNET')
    if not dotnet:p.error('DOTNET must identify the separately approved managed SDK host')
    out=(a.output or ROOT/'runtime/checks').resolve();out.relative_to((ROOT/'runtime').resolve());out.mkdir(parents=True,exist_ok=False)
    golden=ROOT/GOLDEN
    if a.bootstrap_new_golden and golden.exists():raise ValueError('bootstrap requires absent golden')
    if not a.bootstrap_new_golden and not golden.is_file():raise ValueError('reviewed golden missing')
    old_golden=golden.read_bytes() if golden.exists() else None;records=[]
    def run(command,label):
        r=subprocess.run([str(x) for x in command],cwd=ROOT,capture_output=True)
        (out/(label+'.stdout.txt')).write_bytes(r.stdout);(out/(label+'.stderr.txt')).write_bytes(r.stderr)
        tail='\n'.join((r.stdout+r.stderr).decode(errors='replace').rstrip().splitlines()[-4:])
        records.append(dict(check=label,exit=r.returncode,stdoutSha256=hashlib.sha256(r.stdout).hexdigest(),stderrSha256=hashlib.sha256(r.stderr).hexdigest(),tail=tail))
        (out/'results.json').write_text(json.dumps(records,indent=2)+'\n');print(label+':\n'+tail,flush=True)
        if r.returncode:raise ValueError(label)
    run([sys.executable,'-B','tools/gs_player_910d0_contract/verify_elf.py','--elf',a.elf.resolve()],'published-static-proof')
    run([sys.executable,'-B','tools/gs_player_910d0_owned/check_contract.py'],'adapter-contract')
    for config in ('Debug','Release'):
        run([dotnet,'build',PROJECT,'-c',config,'-m:1'],'build-'+config)
        result=out/('managed-'+config+'.json')
        run([dotnet,f'runtime/gs-foundation/{COMPONENT}/bin/tests/{config}/net8.0/GsFoundation.PlayerChild910d0.Tests.dll',result],'managed-'+config)
        if a.bootstrap_new_golden and config=='Debug':
            with golden.open('xb') as f:f.write(result.read_bytes())
        if result.read_bytes()!=golden.read_bytes():raise ValueError('exact golden JSON mismatch '+config)
    if old_golden is not None and old_golden!=golden.read_bytes():raise ValueError('reviewed golden modified')
    if (out/'managed-Debug.stdout.txt').read_bytes()!=(out/'managed-Release.stdout.txt').read_bytes():raise ValueError('configuration stdout mismatch')
    if len(records)!=6:raise ValueError('exact six checks')
    print('PASS: six checks; serial Debug/Release exact JSON/stdout; original cleanup remains Unknown; inventory15')

if __name__=='__main__':main()
