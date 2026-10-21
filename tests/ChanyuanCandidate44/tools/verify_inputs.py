#!/usr/bin/env python3
"""Read-only exact historical artifact/input/source pins, never game execution."""
from pathlib import Path
import os,sys,json,hashlib
here=Path(__file__).resolve().parents[1]
kind=sys.argv[1] if len(sys.argv)==2 else ''
if kind not in ('MixedCold','FourRootMixed','TypedForeignCold'):raise SystemExit('exact_project_required')
variables={'root44':'ROOT','host44':'HOST_SNAPSHOT','maps':'MAPS','native':'NATIVE_LUA'}
variables.update({'source43':'READONLY43_SAVE','source42':'READONLY42_SAVE'} if kind=='MixedCold' else {'source184':'READONLY184_SAVE'} if kind=='TypedForeignCold' else {'networking44':'NETWORKING'})
bases={k:Path(os.environ[v]).resolve(strict=True) for k,v in variables.items()}
x=json.loads((here/'inputs'/f'{kind}.json').read_text())
for r in x['files']:
 p=bases[r['base']]/r['path'] if r['path'] else bases[r['base']]
 b=p.read_bytes()
 if len(b)!=r['bytes'] or hashlib.sha256(b).hexdigest()!=r['sha256']:raise SystemExit('input_pin_mismatch:'+r['base']+':'+r['path'])
for r in x['sets']:
 p=bases[r['base']]/r['directory'];got=sorted(str(f.relative_to(p))for f in p.rglob('*')if f.is_file())
 if got!=r['files']:raise SystemExit('input_fileset_mismatch:'+r['base'])
s=json.loads((here/'SOURCE_INPUTS.json').read_text())
for r in s['files']:
 p=here/r['path'];b=p.read_bytes()
 if len(b)!=r['bytes'] or hashlib.sha256(b).hexdigest()!=r['sha256']:raise SystemExit('portable_source_mismatch:'+r['path'])
print('FIXED_PORTABLE_INPUTS_EXACT kind='+kind+' inputs='+str(len(x['files']))+' source='+str(len(s['files']))+'; not runtime validation')
