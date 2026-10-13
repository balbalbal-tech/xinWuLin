#!/usr/bin/env python3
"""Pin source-only evidence and already-reviewed API identities, then static bytes.
Reads files as data; never starts the original ELF or any production executable.
"""
import datetime,gzip,hashlib,json,pathlib,re,struct
import os
ROOT=pathlib.Path(os.environ.get('GS_SOURCE_ROOT','/workspace/scratch/82170c2f696a'))
H=pathlib.Path(__file__).resolve().parent
D={}
def sha(p):
    h=hashlib.sha256();n=0
    with p.open('rb') as f:
        for b in iter(lambda:f.read(1024*1024),b''):h.update(b);n+=len(b)
    return n,h.hexdigest()
def add(path,role):
    p=ROOT/path;n,h=sha(p);r={'path':path,'bytes':n,'sha256':h,'role':role}
    if p.suffix=='.gz':
        b=gzip.decompress(p.read_bytes());r.update(raw_bytes=len(b),raw_sha256=hashlib.sha256(b).hexdigest())
    D[path]=r
prior=json.loads((ROOT/'gs-checker-composition-oracle-20261013/SOURCE_IDENTITY.json').read_text())
for r in prior['dependencies']:
    p=ROOT/r['path'];assert sha(p)==(r['bytes'],r['sha256']),('prior dependency changed',p)
    D[r['path']]=r
old='gs-checker-composition-oracle-20261013/'
for name in ['SOURCE_IDENTITY.json','FREEZE.json','source_model.py','build_fixtures.py','FORMAT.md','CONTRACT.md','MINIMAL_API.md','REPORT.md']:
    add(old+name,'frozen_independent_composition_source')
for name in ['INPUTS.json','EXPECTED_RAW_TRACES.json','ORACLE_FREEZE.json','prepare_raw_oracle.py','CONTRACT.json','RAW_MEMORY_CONTRACT.md','REPORT.md','EVIDENCE.json','SOURCE_DEPENDENCIES.json']:
    add('gs-aoi-modifier-readiness-20261013/'+name,'frozen_independent_aoi_source')
for p in (ROOT/'gs-aoi-modifier-readiness-20261013/asm').glob('*.asm'):add(str(p.relative_to(ROOT)),'original_machine_bytes')
production={
'GsFoundation.CheckerComposition':[
'gs-checker-composition-candidate-20261013/overlay/server/GS/CheckerComposition/Recovered_CheckerComposition.cs',
'gs-checker-composition-candidate-20261013/overlay/server/GS/CheckerComposition/GsFoundation.CheckerComposition.csproj'],
'GsFoundation.Aoi34Fanout':[
'gs-aoi34-fanout-candidate-20261013/overlay/server/GS/Aoi34Fanout/Recovered_Aoi34Fanout.cs',
'gs-aoi34-fanout-candidate-20261013/overlay/server/GS/Aoi34Fanout/GsFoundation.Aoi34Fanout.csproj']}
for owner,ps in production.items():
    for p in ps:add(p,'already_reviewed_api_only');D[p]['assembly_owner']=owner
elf=ROOT/prior['original_elf']['path'];n,h=sha(elf);assert h==prior['original_elf']['sha256']
files=rows=nb=0
with elf.open('rb') as f:
    head=f.read(64);ph=struct.unpack_from('<Q',head,32)[0];sz,nn=struct.unpack_from('<HH',head,54);segs=[]
    for i in range(nn):
        f.seek(ph+i*sz);typ,fl,off,va,pa,fs,ms,al=struct.unpack('<IIQQQQQQ',f.read(56))
        if typ==1:segs.append((va,va+fs,off))
    for r in D.values():
        if r.get('role')!='original_machine_bytes':continue
        files+=1
        for line in (ROOT/r['path']).read_text().splitlines():
            m=re.match(r'^\s*([0-9a-f]+):\s*((?:[0-9a-f]{2}(?:[ \t]+|$))+)',line)
            if not m:continue
            va=int(m[1],16);b=bytes.fromhex(m[2]);s=next((s for s in segs if s[0]<=va and va+len(b)<=s[1]),None);assert s
            f.seek(s[2]+va-s[0]);assert f.read(len(b))==b,(r['path'],hex(va));rows+=1;nb+=len(b)
result={'schema':'checker-aoi-source-identity-v1','original_elf':prior['original_elf'],
 'static_machine_bytes':{'status':'PASS','asm_files':files,'instruction_rows':rows,'bytes':nb},
 'existing_reviewed_production_read_for_api':True,'new_integration_production_read':False,'new_integration_actual_read':False,
 'sdk_used':False,'elf_executed_or_cpu_emulated':False,'expected_inputs':'original static evidence and frozen independent Python source models only',
 'api_owners':production,'dependencies':sorted(D.values(),key=lambda x:x['path'])}
(H/'SOURCE_IDENTITY.json').write_text(json.dumps(result,indent=2)+'\n')
print(json.dumps({'dependencies':len(D),'static':result['static_machine_bytes'],'elf_sha256':h},indent=2))
