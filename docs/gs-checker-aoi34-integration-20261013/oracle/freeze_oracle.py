#!/usr/bin/env python3
"""Freeze current source artifacts. Never run after implementation execution starts."""
import argparse,gzip,hashlib,json,pathlib
H=pathlib.Path(__file__).resolve().parent
p=argparse.ArgumentParser();p.add_argument('--timestamp',required=True);a=p.parse_args()
files=[]
for f in sorted(H.rglob('*')):
    if not f.is_file() or '__pycache__' in f.parts or f.name in ['FREEZE.json','VERIFICATION.json','PORTABLE_VERIFICATION.json']:continue
    b=f.read_bytes();r={'path':str(f.relative_to(H)),'bytes':len(b),'sha256':hashlib.sha256(b).hexdigest()}
    if f.suffix=='.gz':
        assert len(b)<=1024*1024
        raw=gzip.decompress(b);r.update(raw_bytes=len(raw),raw_sha256=hashlib.sha256(raw).hexdigest(),rows=len(raw.splitlines()))
    files.append(r)
freeze={'schema':'checker-aoi-integration-freeze-v1','status':'FROZEN_SOURCE_FIRST_PRE_ACTUAL','frozen_at_utc':a.timestamp,'revision':1,
'existing_reviewed_production_read_for_api':True,'new_integration_production_read':False,'new_integration_actual_read':False,'sdk_used':False,'original_elf_executed_or_cpu_emulated':False,'expected_source':'original static evidence plus pinned independent source specs; no actual result input','files':files}
p=H/'FREEZE.json';p.write_text(json.dumps(freeze,indent=2)+'\n');print(json.dumps({'freeze_sha256':hashlib.sha256(p.read_bytes()).hexdigest(),'files':len(files),'local_bytes':sum(x['bytes'] for x in files)},indent=2))
