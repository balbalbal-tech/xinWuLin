#!/usr/bin/env python3
"""Optional post-freeze actual runner. Only caller-supplied dotnet/DLL are executed;
never GS/ELF. One process/group, input gz stays compressed, harness writes gz actual.
Do not invoke until authorized SDK window. Source identity remains separately reviewed.
"""
import argparse,hashlib,json,pathlib,subprocess,sys
from verify_oracle import check_file,compare,HERE
p=argparse.ArgumentParser();p.add_argument('--dotnet',required=True);p.add_argument('--dll',type=pathlib.Path,required=True);p.add_argument('--output',type=pathlib.Path,required=True);a=p.parse_args()
f=json.loads((HERE/'FREEZE.json').read_text())
for r in f['files']:check_file(HERE,r)
a.output.mkdir(parents=True,exist_ok=True)
receipt=[]
for group in ['source','instrumentation']:
    name=f'{group}.inputs.jsonl.gz';r=next(x for x in f['files'] if x['path']==name)
    actual=a.output/f'{group}.actual.jsonl.gz'
    if actual.exists():raise SystemExit(f'Refusing to overwrite prior actual evidence: {actual}')
    cmd=[a.dotnet,str(a.dll.resolve()),str((HERE/name).resolve()),str(actual.resolve()),r['sha256']]
    subprocess.run(cmd,check=True)
    n=compare(HERE/f'{group}.expected.jsonl.gz',actual)
    receipt.append({'group':group,'rows':n,'actual':str(actual),'sha256':hashlib.sha256(actual.read_bytes()).hexdigest(),'command':cmd})
print(json.dumps({'result':'PASS_EXACT_ACTUAL','groups':receipt},indent=2))
